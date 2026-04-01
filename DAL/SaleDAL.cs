using System;
using System.Collections.Generic;
using FirebirdSql.Data.FirebirdClient;
using InventaPro.Models;

namespace InventaPro.DAL
{
    public class SaleDAL : ISaleDAL
    {
        public List<SaleInvoice> GetAllSales()
        {
            List<SaleInvoice> sales = new List<SaleInvoice>();
            
            using (FbConnection conn = new FbConnection(FirebirdConnection.GetConnectionString()))
            {
                string query = @"SELECT s.*, c.CustomerName, supp.SupplierName, supp.Phone AS SupplierPhone, supp.Address AS SupplierAddress
                                FROM SaleInvoices s
                                LEFT JOIN Customers c ON s.CustomerID = c.CustomerID
                                LEFT JOIN Suppliers supp ON s.SupplierID = supp.SupplierID
                                ORDER BY s.InvoiceDate DESC";
                
                using (FbCommand cmd = new FbCommand(query, conn))
                {
                    conn.Open();
                    using (FbDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            sales.Add(new SaleInvoice
                            {
                                SaleID = Convert.ToInt32(reader["SALEID"]),
                                CustomerID = reader["CUSTOMERID"] != DBNull.Value ? Convert.ToInt32(reader["CUSTOMERID"]) : (int?)null,
                                CustomerName = reader["CUSTOMERNAME"]?.ToString() ?? "نقدي",
                                InvoiceNumber = reader["INVOICENUMBER"].ToString(),
                                InvoiceDate = Convert.ToDateTime(reader["INVOICEDATE"]),
                                TotalAmount = Convert.ToDecimal(reader["TOTALAMOUNT"]),
                                DiscountAmount = Convert.ToDecimal(reader["DISCOUNTAMOUNT"]),
                                NetAmount = Convert.ToDecimal(reader["TOTALAMOUNT"]) - Convert.ToDecimal(reader["DISCOUNTAMOUNT"]),
                                PaidAmount = Convert.ToDecimal(reader["PAIDAMOUNT"]),
                                PaymentType = reader["PAYMENTTYPE"].ToString(),
                                Status = reader["STATUS"].ToString(),
                                SupplierID = reader["SUPPLIERID"] != DBNull.Value ? Convert.ToInt32(reader["SUPPLIERID"]) : (int?)null,
                                SupplierName = reader["SUPPLIERNAME"]?.ToString(),
                                SupplierPhone = reader["SUPPLIERPHONE"]?.ToString(),
                                SupplierAddress = reader["SUPPLIERADDRESS"]?.ToString(),
                                SupplierInvoiceNumber = reader["SUPPLIERINVOICENUMBER"]?.ToString()
                            });
                        }
                    }
                }
            }
            
            return sales;
        }

        public int CreateSaleWithDetails(SaleInvoice sale, List<SaleDetail> details)
        {
            if (details == null || details.Count == 0)
                throw new ArgumentException("يجب إضافة منتج واحد على الأقل");
            using (FbConnection conn = new FbConnection(FirebirdConnection.GetConnectionString()))
            {
                conn.Open();
                FbTransaction transaction = conn.BeginTransaction();
                try
                {
                    int saleID = CreateSaleWithDetailsCore(sale, details, conn, transaction);
                    transaction.Commit();
                    var productDAL = new ProductDAL();
                    productDAL.ClearProductsCache();
                    return saleID;
                }
                catch
                {
                    transaction.Rollback();
                    throw;
                }
            }
        }

        /// <summary>إنشاء فاتورة بيع مع التفاصيل باستخدام اتصال ومعاملة خارجيين (لوحدة العمل الواحدة - لا يُنفّذ Commit).</summary>
        public int CreateSaleWithDetails(SaleInvoice sale, List<SaleDetail> details, FbConnection conn, FbTransaction transaction)
        {
            if (details == null || details.Count == 0)
                throw new ArgumentException("يجب إضافة منتج واحد على الأقل");
            return CreateSaleWithDetailsCore(sale, details, conn, transaction);
        }

        private int CreateSaleWithDetailsCore(SaleInvoice sale, List<SaleDetail> details, FbConnection conn, FbTransaction transaction)
        {
                    // التحقق من أن تاريخ الفاتورة ضمن فترة محاسبية مفتوحة
                    InventaPro.Helpers.AccountingPeriodGuard.ValidateOrThrow(conn, transaction, sale.InvoiceDate);

                    // 1. إنشاء الفاتورة
                    string insertInvoiceQuery = @"
                        INSERT INTO SaleInvoices (CustomerID, InvoiceNumber, InvoiceDate, TotalAmount, DiscountAmount, PaidAmount, PaymentType, TotalCost, TotalProfit, Status, IsActive, CreatedBy, SUPPLIERID, SUPPLIERINVOICENUMBER)
                        VALUES (@CustomerID, @InvoiceNumber, @InvoiceDate, @TotalAmount, @DiscountAmount, @PaidAmount, @PaymentType, @TotalCost, @TotalProfit, 'مكتمل', 1, @CreatedBy, @SupplierID, @SupplierInvoiceNumber)
                        RETURNING SaleID";
                    
                    int saleID;
                    using (FbCommand cmd = new FbCommand(insertInvoiceQuery, conn, transaction))
                    {
                        cmd.CommandTimeout = 30;
                        cmd.Parameters.AddWithValue("@CustomerID", (object)sale.CustomerID ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@InvoiceNumber", sale.InvoiceNumber);
                        cmd.Parameters.AddWithValue("@InvoiceDate", sale.InvoiceDate);
                        cmd.Parameters.AddWithValue("@TotalAmount", sale.TotalAmount);
                        cmd.Parameters.AddWithValue("@DiscountAmount", sale.DiscountAmount);
                        cmd.Parameters.AddWithValue("@PaidAmount", sale.PaidAmount);
                        cmd.Parameters.AddWithValue("@PaymentType", sale.PaymentType ?? "");
                        cmd.Parameters.AddWithValue("@TotalCost", sale.TotalCost);
                        cmd.Parameters.AddWithValue("@TotalProfit", sale.TotalProfit);
                        cmd.Parameters.AddWithValue("@CreatedBy", sale.CreatedBy == 0 ? 1 : sale.CreatedBy);
                        cmd.Parameters.AddWithValue("@SupplierID", (object)sale.SupplierID ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@SupplierInvoiceNumber", (object)sale.SupplierInvoiceNumber ?? DBNull.Value);
                        
                        saleID = Convert.ToInt32(cmd.ExecuteScalar());
                    }
                    
                    // 2. إضافة جميع التفاصيل وتحديث المخزون وتجميع التكلفة (FIFO أو متوسط متحرك)
                    // فحص الأعمدة مرة واحدة قبل الـ loop لتجنب N+1 queries
                    bool hasUnitId        = ColumnExists(conn, transaction, "SALEDETAILS", "UNITID");
                    bool hasPriceCategoryId = ColumnExists(conn, transaction, "SALEDETAILS", "PRICECATEGORYID");
                    bool hasUnitCost      = ColumnExists(conn, transaction, "SALEDETAILS", "UNITCOST");
                    bool hasIsDiscounted  = ColumnExists(conn, transaction, "SALEDETAILS", "IS_DISCOUNTED");
                    bool useFifo          = InventoryFIFODAL.FifoLayersTableExists(conn, transaction);
                    var fifoDAL = useFifo ? new InventoryFIFODAL() : null;
                    decimal totalCostSum = 0m;
                    foreach (var detail in details)
                    {
                        decimal currentStock = GetCurrentStockInTransaction(detail.ProductID, conn, transaction);
                        decimal quantityInPacks = CalculateQuantityInPacks(detail, conn, transaction);
                        if (currentStock < quantityInPacks)
                            throw new InvalidOperationException(
                                $"المخزون غير كافٍ للمنتج ID: {detail.ProductID}\nالمتوفر: {currentStock} باكت، المطلوب: {quantityInPacks} باكت");

                        if (useFifo && fifoDAL != null)
                        {
                            ConsumeResult consumeResult;
                            if (detail.ConsumePreference == 1)
                                consumeResult = fifoDAL.ConsumeFIFOWithType(conn, transaction, detail.ProductID, quantityInPacks, "Discounted");
                            else if (detail.ConsumePreference == 2)
                                consumeResult = fifoDAL.ConsumeFIFOWithType(conn, transaction, detail.ProductID, quantityInPacks, "Regular");
                            else if (detail.ConsumePreference > 2)
                                consumeResult = fifoDAL.ConsumeFIFOWithType(conn, transaction, detail.ProductID, quantityInPacks, (detail.ConsumePreference - 1).ToString());
                            else
                                consumeResult = fifoDAL.ConsumeFIFO(conn, transaction, detail.ProductID, quantityInPacks);

                            totalCostSum += consumeResult.TotalCost;
                            decimal conversionFactor = quantityInPacks / (detail.Quantity > 0 ? detail.Quantity : 1);

                            // تقسيم سطر التفاصيل في قاعدة البيانات لكل دفعة تم استهلاكها لضمان تتبع دقيق
                            foreach (var layer in consumeResult.ConsumedLayers)
                            {
                                // حساب الكمية المتناسبة بالوحدة الأصلية
                                decimal layerQtyOriginalUnit = conversionFactor > 0 ? Math.Round(layer.Quantity / conversionFactor, 4) : layer.Quantity;
                                decimal layerTotalPrice = Math.Round(layerQtyOriginalUnit * detail.UnitPrice, 4);
                                
                                int isDiscounted = (detail.ConsumePreference == 1 || layer.AdjustmentCount > 0) ? 1 : 0;

                                string insertDetailQuery = @"INSERT INTO SaleDetails (SaleID, ProductID, Quantity, UnitPrice, TotalPrice, UnitID, PriceCategoryID, UNITCOST, IS_DISCOUNTED, BATCHNUMBER, EXPIRYDATE, ADJ_COUNT, LAYERID)
                                        VALUES (@SaleID, @ProductID, @Quantity, @UnitPrice, @TotalPrice, @UnitID, @PriceCategoryID, @UnitCost, @IsDiscounted, @Batch, @Expiry, @AdjCount, @LayerID)";

                                using (FbCommand cmd = new FbCommand(insertDetailQuery, conn, transaction))
                                {
                                    cmd.CommandTimeout = 30;
                                    cmd.Parameters.AddWithValue("@SaleID", saleID);
                                    cmd.Parameters.AddWithValue("@ProductID", detail.ProductID);
                                    cmd.Parameters.AddWithValue("@Quantity", layerQtyOriginalUnit);
                                    cmd.Parameters.AddWithValue("@UnitPrice", detail.UnitPrice);
                                    cmd.Parameters.AddWithValue("@TotalPrice", layerTotalPrice);
                                    cmd.Parameters.AddWithValue("@UnitID", (object)detail.UnitID ?? DBNull.Value);
                                    cmd.Parameters.AddWithValue("@PriceCategoryID", (object)detail.PriceCategoryID ?? DBNull.Value);
                                    cmd.Parameters.AddWithValue("@UnitCost", layer.UnitCost); // التكلفة بالوحدة الأساسية
                                    cmd.Parameters.AddWithValue("@IsDiscounted", isDiscounted);
                                    cmd.Parameters.AddWithValue("@Batch", (object)layer.BatchNumber ?? "");
                                    cmd.Parameters.AddWithValue("@Expiry", (object)layer.ExpiryDate ?? DBNull.Value);
                                    cmd.Parameters.AddWithValue("@AdjCount", layer.AdjustmentCount);
                                    cmd.Parameters.AddWithValue("@LayerID", layer.LayerID);
                                    cmd.ExecuteNonQuery();
                                }
                            }
                        }
                        else
                        {
                            decimal saleUnitCost;
                            decimal saleTotalCost;
                            // ... (rest of the code for non-FIFO)
                            decimal currentQty = 0m, currentCost = 0m, currentAvg = 0m;
                            using (FbCommand avgCmd = new FbCommand(@"
                                SELECT COALESCE(SUM(QTYIN - QTYOUT), 0) AS QTY,
                                       COALESCE(SUM(CASE WHEN QTYIN > 0 THEN TOTALCOST ELSE -TOTALCOST END), 0) AS COST
                                FROM INVENTORYLEDGER WHERE PRODUCTID = @P", conn, transaction))
                            {
                                avgCmd.Parameters.AddWithValue("@P", detail.ProductID);
                                using (var r = avgCmd.ExecuteReader())
                                {
                                    if (r.Read()) { currentQty = r.GetDecimal(0); currentCost = r.GetDecimal(1); }
                                }
                            }
                            if (currentQty > 0) currentAvg = Math.Round(currentCost / currentQty, 4);
                            saleUnitCost = currentAvg;
                            saleTotalCost = Math.Round(currentAvg * quantityInPacks, 4);
                            totalCostSum += saleTotalCost;

                            string insertDetailQuery = @"INSERT INTO SaleDetails (SaleID, ProductID, Quantity, UnitPrice, TotalPrice, UnitID, PriceCategoryID, UNITCOST, IS_DISCOUNTED, BATCHNUMBER, EXPIRYDATE, ADJ_COUNT)
                                    VALUES (@SaleID, @ProductID, @Quantity, @UnitPrice, @TotalPrice, @UnitID, @PriceCategoryID, @UnitCost, @IsDiscounted, @Batch, @Expiry, @AdjCount)";

                            using (FbCommand cmd = new FbCommand(insertDetailQuery, conn, transaction))
                            {
                                cmd.CommandTimeout = 30;
                                cmd.Parameters.AddWithValue("@SaleID", saleID);
                                cmd.Parameters.AddWithValue("@ProductID", detail.ProductID);
                                cmd.Parameters.AddWithValue("@Quantity", detail.Quantity);
                                cmd.Parameters.AddWithValue("@UnitPrice", detail.UnitPrice);
                                cmd.Parameters.AddWithValue("@TotalPrice", detail.TotalPrice);
                                cmd.Parameters.AddWithValue("@UnitID", (object)detail.UnitID ?? DBNull.Value);
                                cmd.Parameters.AddWithValue("@PriceCategoryID", (object)detail.PriceCategoryID ?? DBNull.Value);
                                cmd.Parameters.AddWithValue("@UnitCost", saleUnitCost);
                                cmd.Parameters.AddWithValue("@IsDiscounted", 0);
                                cmd.Parameters.AddWithValue("@Batch", "");
                                cmd.Parameters.AddWithValue("@Expiry", DBNull.Value);
                                cmd.Parameters.AddWithValue("@AdjCount", 0);
                                cmd.ExecuteNonQuery();
                            }
                        }

                        string insertStockQuery = @"
                            INSERT INTO StockTransactions (ProductID, TransactionType, Quantity, ReferenceID, ReferenceType, TransactionDate)
                            VALUES (@ProductID, 'خروج', @Quantity, @SaleID, 'Sale', CURRENT_TIMESTAMP)";
                        using (FbCommand cmd = new FbCommand(insertStockQuery, conn, transaction))
                        {
                            cmd.CommandTimeout = 30;
                            cmd.Parameters.AddWithValue("@ProductID", detail.ProductID);
                            cmd.Parameters.AddWithValue("@Quantity", -quantityInPacks);
                            cmd.Parameters.AddWithValue("@SaleID", saleID);
                            cmd.ExecuteNonQuery();
                        }

                        string insertLedgerQuery = @"
                            INSERT INTO InventoryLedger (PRODUCTID, TRANSACTIONDATE, REFERENCETYPE, REFERENCEID, QTYIN, QTYOUT, UNITCOST, TOTALCOST)
                            VALUES (@ProductID, CURRENT_DATE, 'Sale', @RefId, 0, @QtyOut, @UnitCost, @TotalCost)";
                        using (FbCommand cmd = new FbCommand(insertLedgerQuery, conn, transaction))
                        {
                            cmd.CommandTimeout = 30;
                            cmd.Parameters.AddWithValue("@ProductID", detail.ProductID);
                            cmd.Parameters.AddWithValue("@RefId", saleID);
                            cmd.Parameters.AddWithValue("@QtyOut", quantityInPacks);
                            cmd.Parameters.AddWithValue("@UnitCost", DBNull.Value);
                            cmd.Parameters.AddWithValue("@TotalCost", DBNull.Value);
                            cmd.ExecuteNonQuery();
                        }
                    }

                    // تحديث إجمالي التكلفة والربح على الفاتورة (للقيد المحاسبي وتقارير قائمة الدخل)
                    decimal totalProfit = Math.Round((sale.TotalAmount - sale.DiscountAmount) - totalCostSum, 4);
                    using (FbCommand updateCmd = new FbCommand(
                        "UPDATE SaleInvoices SET TotalCost = @TotalCost, TotalProfit = @TotalProfit WHERE SaleID = @SaleID",
                        conn, transaction))
                    {
                        updateCmd.Parameters.AddWithValue("@TotalCost", totalCostSum);
                        updateCmd.Parameters.AddWithValue("@TotalProfit", totalProfit);
                        updateCmd.Parameters.AddWithValue("@SaleID", saleID);
                        updateCmd.ExecuteNonQuery();
                    }

                    return saleID;
        }

        /// <summary>الحصول على إجمالي تكلفة فاتورة بيع (للقيد المحاسبي).</summary>
        public decimal GetSaleTotalCost(int saleID)
        {
            using (FbConnection conn = new FbConnection(FirebirdConnection.GetConnectionString()))
            {
                conn.Open();
                using (FbCommand cmd = new FbCommand("SELECT COALESCE(TotalCost, 0) FROM SaleInvoices WHERE SaleID = @SaleID", conn))
                {
                    cmd.Parameters.AddWithValue("@SaleID", saleID);
                    object o = cmd.ExecuteScalar();
                    return (o != null && o != DBNull.Value) ? Convert.ToDecimal(o) : 0m;
                }
            }
        }
        
        private bool ColumnExists(FbConnection conn, FbTransaction tran, string tableName, string columnName)
        {
            using (var cmd = new FbCommand(@"
                SELECT COUNT(*) 
                FROM RDB$RELATION_FIELDS 
                WHERE RDB$RELATION_NAME = @T AND RDB$FIELD_NAME = @C", conn, tran))
            {
                cmd.Parameters.AddWithValue("@T", tableName.ToUpperInvariant());
                cmd.Parameters.AddWithValue("@C", columnName.ToUpperInvariant());
                int count = Convert.ToInt32(cmd.ExecuteScalar());
                return count > 0;
            }
        }
        
        private decimal GetCurrentStockInTransaction(int productId, FbConnection conn, FbTransaction transaction)
        {
            string query = "SELECT COALESCE(SUM(Quantity), 0) FROM StockTransactions WHERE ProductID = @ProductID";
            
            using (FbCommand cmd = new FbCommand(query, conn, transaction))
            {
                cmd.Parameters.AddWithValue("@ProductID", productId);
                object result = cmd.ExecuteScalar();
                return result != null ? Convert.ToDecimal(result) : 0;
            }
        }
        
        private decimal CalculateQuantityInPacks(SaleDetail detail, FbConnection conn, FbTransaction transaction)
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
                            decimal conversionFactor = Convert.ToDecimal(reader["CONVERSIONFACTOR"]);
                            quantityInPacks = detail.Quantity * conversionFactor;
                        }
                    }
                }
            }
            
            return quantityInPacks;
        }


        public List<Customer> GetAllCustomers()
        {
            List<Customer> customers = new List<Customer>();
            
            using (FbConnection conn = new FbConnection(FirebirdConnection.GetConnectionString()))
            {
                string query = "SELECT * FROM Customers WHERE IsActive = 1 ORDER BY CustomerName";
                using (FbCommand cmd = new FbCommand(query, conn))
                {
                    conn.Open();
                    using (FbDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            customers.Add(new Customer
                            {
                                CustomerID = Convert.ToInt32(reader["CUSTOMERID"]),
                                CustomerName = reader["CUSTOMERNAME"].ToString(),
                                Phone = reader["PHONE"].ToString(),
                                Email = reader["EMAIL"].ToString(),
                                Address = reader["ADDRESS"].ToString(),
                                CreditLimit = Convert.ToDecimal(reader["CREDITLIMIT"]),
                                IsActive = Convert.ToBoolean(reader["ISACTIVE"])
                            });
                        }
                    }
                }
            }
            
            return customers;
        }

        public int AddCustomer(Customer customer)
        {
            using (FbConnection conn = new FbConnection(FirebirdConnection.GetConnectionString()))
            {
                conn.Open();
                string insertQuery = @"
                    INSERT INTO Customers (CustomerName, Phone, Email, Address, CreditLimit, IsActive)
                    VALUES (@CustomerName, @Phone, @Email, @Address, @CreditLimit, 1)
                    RETURNING CustomerID";
                
                using (FbCommand cmd = new FbCommand(insertQuery, conn))
                {
                    cmd.Parameters.AddWithValue("@CustomerName", customer.CustomerName);
                    cmd.Parameters.AddWithValue("@Phone", (object)customer.Phone ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Email", (object)customer.Email ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Address", (object)customer.Address ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@CreditLimit", customer.CreditLimit);
                    
                    return Convert.ToInt32(cmd.ExecuteScalar());
                }
            }
        }

        public List<SaleDetail> GetSaleDetails(int saleId)
        {
            List<SaleDetail> details = new List<SaleDetail>();
            
            using (FbConnection conn = new FbConnection(FirebirdConnection.GetConnectionString()))
            {
                string query = @"SELECT sd.*, p.ProductName 
                                FROM SaleDetails sd
                                INNER JOIN Products p ON sd.ProductID = p.ProductID
                                WHERE sd.SaleID = @SaleID";
                
                using (FbCommand cmd = new FbCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@SaleID", saleId);
                    conn.Open();
                    
                    using (FbDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            details.Add(new SaleDetail
                            {
                                SaleDetailID = Convert.ToInt32(reader["SALEDETAILID"]),
                                SaleID = Convert.ToInt32(reader["SALEID"]),
                                ProductID = Convert.ToInt32(reader["PRODUCTID"]),
                                ProductName = reader["PRODUCTNAME"].ToString(),
                                Quantity = Convert.ToDecimal(reader["QUANTITY"]),
                                UnitPrice = Convert.ToDecimal(reader["UNITPRICE"]),
                                TotalPrice = Convert.ToDecimal(reader["TOTALPRICE"])
                            });
                        }
                    }
                }
            }
            
            return details;
        }
    }
}
