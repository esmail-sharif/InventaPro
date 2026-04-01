using System;
using System.Collections.Generic;
using FirebirdSql.Data.FirebirdClient;
using InventaPro.Models;

namespace InventaPro.DAL
{
    public class PurchaseDAL : IPurchaseDAL
    {
        public List<PurchaseInvoice> GetAllPurchases()
        {
            List<PurchaseInvoice> purchases = new List<PurchaseInvoice>();
            
            using (FbConnection conn = new FbConnection(FirebirdConnection.GetConnectionString()))
            {
                string query = @"SELECT p.*, s.SupplierName 
                                FROM PurchaseInvoices p
                                INNER JOIN Suppliers s ON p.SupplierID = s.SupplierID
                                ORDER BY p.InvoiceDate DESC";
                
                using (FbCommand cmd = new FbCommand(query, conn))
                {
                    conn.Open();
                    using (FbDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            purchases.Add(new PurchaseInvoice
                            {
                                PurchaseID = Convert.ToInt32(reader["PurchaseID"]),
                                SupplierID = Convert.ToInt32(reader["SupplierID"]),
                                SupplierName = reader["SupplierName"].ToString(),
                                InvoiceNumber = reader["InvoiceNumber"].ToString(),
                                InvoiceDate = Convert.ToDateTime(reader["InvoiceDate"]),
                                TotalAmount = Convert.ToDecimal(reader["TotalAmount"]),
                                PaidAmount = Convert.ToDecimal(reader["PaidAmount"]),
                                PaymentType = reader["PaymentType"].ToString(),
                                Status = reader["Status"].ToString()
                            });
                        }
                    }
                }
            }
            
            return purchases;
        }

        public int CreatePurchaseWithDetails(PurchaseInvoice purchase, List<PurchaseDetail> details)
        {
            if (details == null || details.Count == 0)
                throw new ArgumentException("يجب إضافة منتج واحد على الأقل");

            using (FbConnection conn = new FbConnection(FirebirdConnection.GetConnectionString()))
            {
                conn.Open();
                
                FbTransaction transaction = conn.BeginTransaction();
                
                try
                {
                    // 1. إنشاء الفاتورة
                    string insertInvoiceQuery = @"
                        INSERT INTO PurchaseInvoices (SupplierID, InvoiceNumber, SupplierInvoiceNumber, InvoiceDate, TotalAmount, PaidAmount, PaymentType, Notes, Status, CreatedBy)
                        VALUES (@SupplierID, @InvoiceNumber, @SupplierInvoiceNumber, CURRENT_TIMESTAMP, @TotalAmount, @PaidAmount, @PaymentType, @Notes, 'مكتمل', @CreatedBy)
                        RETURNING PurchaseID";
                    
                    int purchaseID;
                    using (FbCommand cmd = new FbCommand(insertInvoiceQuery, conn, transaction))
                    {
                        cmd.CommandTimeout = 30;
                        cmd.Parameters.AddWithValue("@SupplierID", purchase.SupplierID);
                        cmd.Parameters.AddWithValue("@InvoiceNumber", purchase.InvoiceNumber);
                        cmd.Parameters.AddWithValue("@SupplierInvoiceNumber", (object)purchase.SupplierInvoiceNumber ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@TotalAmount", purchase.TotalAmount);
                        cmd.Parameters.AddWithValue("@PaidAmount", purchase.PaidAmount);
                        cmd.Parameters.AddWithValue("@PaymentType", purchase.PaymentType);
                        cmd.Parameters.AddWithValue("@Notes", (object)purchase.Notes ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@CreatedBy", purchase.CreatedBy);
                        
                        purchaseID = Convert.ToInt32(cmd.ExecuteScalar());
                    }
                    
                    // 2. إضافة جميع التفاصيل وتحديث المخزون وطبقات FIFO
                    bool useFifo = InventoryFIFODAL.FifoLayersTableExists(conn, transaction);
                    var fifoDAL = useFifo ? new InventoryFIFODAL() : null;
                    foreach (var detail in details)
                    {
                        // 1. حساب معامل التحويل للوحدة الأساسية
                        decimal conversionFactor = 1m;
                        if (detail.UnitID.HasValue)
                        {
                            using (FbCommand convCmd = new FbCommand("SELECT ConversionFactor FROM ProductUnits WHERE UnitID = @UnitID", conn, transaction))
                            {
                                convCmd.Parameters.AddWithValue("@UnitID", detail.UnitID.Value);
                                object cf = convCmd.ExecuteScalar();
                                if (cf != null && cf != DBNull.Value) conversionFactor = Convert.ToDecimal(cf);
                            }
                        }

                        // 2. تحويل القيم للوحدة الأساسية (تخزين كل شيء بالوحدة الصغرى)
                        decimal quantityInBase = detail.Quantity * conversionFactor;
                        decimal unitPriceInBase = detail.UnitPrice / conversionFactor;
                        decimal totalPrice = detail.TotalPrice; // الإجمالي يبقى كما هو (السعر × الكمية)

                        // 3. توليد رقم الدفعة تلقائياً (تاريخ + رقم الفاتورة + تسلسلي)
                        string batchNumber = detail.BatchNumber;
                        if (string.IsNullOrEmpty(batchNumber))
                        {
                            batchNumber = DateTime.Now.ToString("yyMMdd") + "-" + purchaseID + "-" + (details.IndexOf(detail) + 1);
                        }

                        // إضافة تفاصيل الشراء (بالوحدة الأساسية ورقم الدفعة الآلي)
                        string insertDetailQuery = @"
                            INSERT INTO PurchaseDetails (PurchaseID, ProductID, Quantity, UnitPrice, TotalPrice, ProductionDate, ExpiryDate, BatchNumber, UnitID, ADJ_COUNT)
                            VALUES (@PurchaseID, @ProductID, @Quantity, @UnitPrice, @TotalPrice, @ProductionDate, @ExpiryDate, @BatchNumber, @UnitID, 0)
                            RETURNING PurchaseDetailID";
                        int purchaseDetailID = 0;
                        using (FbCommand cmd = new FbCommand(insertDetailQuery, conn, transaction))
                        {
                            cmd.CommandTimeout = 30;
                            cmd.Parameters.AddWithValue("@PurchaseID", purchaseID);
                            cmd.Parameters.AddWithValue("@ProductID", detail.ProductID);
                            cmd.Parameters.AddWithValue("@Quantity", quantityInBase);
                            cmd.Parameters.AddWithValue("@UnitPrice", unitPriceInBase);
                            cmd.Parameters.AddWithValue("@TotalPrice", totalPrice);
                            cmd.Parameters.AddWithValue("@ProductionDate", (object)detail.ProductionDate ?? DBNull.Value);
                            cmd.Parameters.AddWithValue("@ExpiryDate", (object)detail.ExpiryDate ?? DBNull.Value);
                            cmd.Parameters.AddWithValue("@BatchNumber", batchNumber);
                            cmd.Parameters.AddWithValue("@UnitID", (object)detail.UnitID ?? DBNull.Value);
                            object idObj = cmd.ExecuteScalar();
                            if (idObj != null && idObj != DBNull.Value)
                                purchaseDetailID = Convert.ToInt32(idObj);
                        }
                        
                        // إضافة حركة مخزون (دخول) بالوحدة الأساسية
                        string insertStockQuery = @"
                            INSERT INTO StockTransactions (ProductID, TransactionType, Quantity, ReferenceID, ReferenceType, TransactionDate)
                            VALUES (@ProductID, 'دخول', @Quantity, @PurchaseID, 'Purchase', CURRENT_TIMESTAMP)";
                        using (FbCommand cmd = new FbCommand(insertStockQuery, conn, transaction))
                        {
                            cmd.CommandTimeout = 30;
                            cmd.Parameters.AddWithValue("@ProductID", detail.ProductID);
                            cmd.Parameters.AddWithValue("@Quantity", quantityInBase);
                            cmd.Parameters.AddWithValue("@PurchaseID", purchaseID);
                            cmd.ExecuteNonQuery();
                        }

                        // دفتر المخزون بالوحدة الأساسية
                        string insertLedgerQuery = @"
                            INSERT INTO InventoryLedger (PRODUCTID, TRANSACTIONDATE, REFERENCETYPE, REFERENCEID, QTYIN, QTYOUT, UNITCOST, TOTALCOST)
                            VALUES (@ProductID, CURRENT_DATE, 'Purchase', @RefId, @QtyIn, 0, @UnitCost, @TotalCost)";
                        using (FbCommand cmd = new FbCommand(insertLedgerQuery, conn, transaction))
                        {
                            cmd.CommandTimeout = 30;
                            cmd.Parameters.AddWithValue("@ProductID", detail.ProductID);
                            cmd.Parameters.AddWithValue("@RefId", purchaseID);
                            cmd.Parameters.AddWithValue("@QtyIn", quantityInBase);
                            cmd.Parameters.AddWithValue("@UnitCost", unitPriceInBase);
                            cmd.Parameters.AddWithValue("@TotalCost", totalPrice);
                            cmd.ExecuteNonQuery();
                        }

                        // طبقة FIFO (أول وارد أول صادر) بالوحدة الأساسية
                        if (useFifo && fifoDAL != null && quantityInBase > 0)
                            fifoDAL.AddLayer(conn, transaction, detail.ProductID, "Purchase", purchaseID, purchaseDetailID > 0 ? (int?)purchaseDetailID : null, DateTime.Now, quantityInBase, unitPriceInBase, null, null, null, purchase.SupplierID, batchNumber, detail.ExpiryDate);
                    }
                    
                    transaction.Commit();
                    
                    // مسح Cache بعد نجاح العملية
                    ProductDAL productDAL = new ProductDAL();
                    productDAL.ClearProductsCache();
                    
                    return purchaseID;
                }
                catch
                {
                    transaction.Rollback();
                    throw;
                }
            }
        }
        
        private decimal CalculateQuantityInPacks(PurchaseDetail detail, FbConnection conn, FbTransaction transaction)
        {
            decimal quantityInPacks = detail.Quantity;
            
            if (detail.UnitID.HasValue)
            {
                string conversionQuery = @"
                    SELECT ConversionFactor 
                    FROM ProductUnits 
                    WHERE UnitID = @UnitID AND ProductID = @ProductID";
                
                using (FbCommand cmd = new FbCommand(conversionQuery, conn, transaction))
                {
                    cmd.Parameters.AddWithValue("@UnitID", detail.UnitID.Value);
                    cmd.Parameters.AddWithValue("@ProductID", detail.ProductID);
                    
                    using (FbDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            decimal conversionFactor = Convert.ToDecimal(reader["ConversionFactor"]);
                            quantityInPacks = detail.Quantity * conversionFactor;
                        }
                    }
                }
            }
            
            return quantityInPacks;
        }

        public List<Supplier> GetAllSuppliers()
        {
            List<Supplier> suppliers = new List<Supplier>();
            
            using (FbConnection conn = new FbConnection(FirebirdConnection.GetConnectionString()))
            {
                string query = "SELECT * FROM Suppliers WHERE IsActive = 1 ORDER BY SupplierName";
                using (FbCommand cmd = new FbCommand(query, conn))
                {
                    conn.Open();
                    using (FbDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            suppliers.Add(new Supplier
                            {
                                SupplierID = Convert.ToInt32(reader["SupplierID"]),
                                SupplierName = reader["SupplierName"].ToString(),
                                ContactPerson = reader["ContactPerson"].ToString(),
                                Phone = reader["Phone"].ToString(),
                                Email = reader["Email"].ToString(),
                                Address = reader["Address"].ToString(),
                                IsActive = Convert.ToBoolean(reader["IsActive"])
                            });
                        }
                    }
                }
            }
            
            return suppliers;
        }

        public int AddSupplier(Supplier supplier)
        {
            using (FbConnection conn = new FbConnection(FirebirdConnection.GetConnectionString()))
            {
                conn.Open();
                string insertQuery = @"
                    INSERT INTO Suppliers (SupplierName, ContactPerson, Phone, Email, Address, IsActive)
                    VALUES (@SupplierName, @ContactPerson, @Phone, @Email, @Address, 1)
                    RETURNING SupplierID";
                
                using (FbCommand cmd = new FbCommand(insertQuery, conn))
                {
                    cmd.Parameters.AddWithValue("@SupplierName", supplier.SupplierName);
                    cmd.Parameters.AddWithValue("@ContactPerson", (object)supplier.ContactPerson ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Phone", (object)supplier.Phone ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Email", (object)supplier.Email ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Address", (object)supplier.Address ?? DBNull.Value);
                    
                    return Convert.ToInt32(cmd.ExecuteScalar());
                }
            }
        }

        public List<PurchaseDetail> GetPurchaseDetails(int purchaseId)
        {
            List<PurchaseDetail> details = new List<PurchaseDetail>();
            
            using (FbConnection conn = new FbConnection(FirebirdConnection.GetConnectionString()))
            {
                string query = @"SELECT pd.*, p.ProductName 
                                FROM PurchaseDetails pd
                                INNER JOIN Products p ON pd.ProductID = p.ProductID
                                WHERE pd.PurchaseID = @PurchaseID";
                
                using (FbCommand cmd = new FbCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@PurchaseID", purchaseId);
                    conn.Open();
                    
                    using (FbDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            details.Add(new PurchaseDetail
                            {
                                PurchaseDetailID = Convert.ToInt32(reader["PurchaseDetailID"]),
                                PurchaseID = Convert.ToInt32(reader["PurchaseID"]),
                                ProductID = Convert.ToInt32(reader["ProductID"]),
                                ProductName = reader["ProductName"].ToString(),
                                Quantity = Convert.ToDecimal(reader["Quantity"]),
                                UnitPrice = Convert.ToDecimal(reader["UnitPrice"]),
                                TotalPrice = Convert.ToDecimal(reader["TotalPrice"]),
                                ProductionDate = reader["ProductionDate"] != DBNull.Value ? Convert.ToDateTime(reader["ProductionDate"]) : (DateTime?)null,
                                ExpiryDate = reader["ExpiryDate"] != DBNull.Value ? Convert.ToDateTime(reader["ExpiryDate"]) : (DateTime?)null,
                                BatchNumber = reader["BatchNumber"].ToString()
                            });
                        }
                    }
                }
            }
            
            return details;
        }
    }
}
