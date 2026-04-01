using System;
using System.Collections.Generic;
using System.Data;
using FirebirdSql.Data.FirebirdClient;
using InventaPro.Models;

namespace InventaPro.DAL
{
    public class PaymentDAL
    {
        public int CreatePaymentVoucher(PaymentVoucher voucher, List<PaymentVoucherDetail> details)
        {
            using (FbConnection conn = new FbConnection(FirebirdConnection.GetConnectionString()))
            {
                conn.Open();
                FbTransaction transaction = conn.BeginTransaction();
                
                try
                {
                    string insertVoucherQuery = @"
                        INSERT INTO PaymentVouchers (
                            VoucherNumber, VoucherType, VoucherDate, CustomerID, SupplierID, PartyName,
                            TotalAmount, PaymentMethod, CheckNumber, CheckDate, BankName, TransferReference,
                            Notes, Status, IsActive, CreatedBy
                        ) VALUES (
                            @VoucherNumber, @VoucherType, @VoucherDate, @CustomerID, @SupplierID, @PartyName,
                            @TotalAmount, @PaymentMethod, @CheckNumber, @CheckDate, @BankName, @TransferReference,
                            @Notes, @Status, 1, @CreatedBy
                        )
                        RETURNING VoucherID";
                    
                    int voucherID;
                    using (FbCommand cmd = new FbCommand(insertVoucherQuery, conn, transaction))
                    {
                        cmd.Parameters.AddWithValue("@VoucherNumber", voucher.VoucherNumber);
                        cmd.Parameters.AddWithValue("@VoucherType", voucher.VoucherType);
                        cmd.Parameters.AddWithValue("@VoucherDate", voucher.VoucherDate);
                        cmd.Parameters.AddWithValue("@CustomerID", (object)voucher.CustomerID ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@SupplierID", (object)voucher.SupplierID ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@PartyName", (object)voucher.PartyName ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@TotalAmount", voucher.TotalAmount);
                        cmd.Parameters.AddWithValue("@PaymentMethod", (object)voucher.PaymentMethod ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@CheckNumber", (object)voucher.CheckNumber ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@CheckDate", (object)voucher.CheckDate ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@BankName", (object)voucher.BankName ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@TransferReference", (object)voucher.TransferReference ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@Notes", (object)voucher.Notes ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@Status", voucher.Status ?? "Active");
                        cmd.Parameters.AddWithValue("@CreatedBy", voucher.CreatedBy);
                        
                        voucherID = Convert.ToInt32(cmd.ExecuteScalar());
                    }
                    
                    string insertDetailQuery = @"
                        INSERT INTO PaymentVoucherDetails (
                            VoucherID, SaleInvoiceID, PurchaseInvoiceID, InvoiceNumber,
                            InvoiceTotalAmount, PreviousPaidAmount, PaidAmount, RemainingAmount, Notes
                        ) VALUES (
                            @VoucherID, @SaleInvoiceID, @PurchaseInvoiceID, @InvoiceNumber,
                            @InvoiceTotalAmount, @PreviousPaidAmount, @PaidAmount, @RemainingAmount, @Notes
                        )";
                    
                    foreach (var detail in details)
                    {
                        decimal prevPaid = 0m, total = 0m, discount = 0m, returns = 0m, remaining = 0m;
                        string invoiceNumber = detail.InvoiceNumber ?? "";
                        if (detail.SaleInvoiceID.HasValue)
                        {
                            using (FbCommand chk = new FbCommand(@"
                                SELECT TotalAmount, COALESCE(DiscountAmount,0), COALESCE(PaidAmount,0),
                                       COALESCE((SELECT SUM(TOTALAMOUNT) FROM SALERETURNS r WHERE r.SALEID = s.SALEID), 0)
                                FROM SaleInvoices s WHERE SaleID = @Id", conn, transaction))
                            {
                                chk.Parameters.AddWithValue("@Id", detail.SaleInvoiceID.Value);
                                using (var rdr = chk.ExecuteReader())
                                {
                                    if (rdr.Read())
                                    {
                                        total = rdr.GetDecimal(0);
                                        discount = rdr.GetDecimal(1);
                                        prevPaid = rdr.GetDecimal(2);
                                        returns = rdr.GetDecimal(3);
                                    }
                                }
                            }
                            decimal net = total - discount - returns - prevPaid;
                            if (detail.PaidAmount > net + 0.0001m)
                                throw new InvalidOperationException($"مبلغ السداد ({detail.PaidAmount:N2}) يتجاوز المتبقي للفاتورة ({net:N2}).");
                            remaining = Math.Max(0m, net - detail.PaidAmount);
                            invoiceNumber = string.IsNullOrEmpty(invoiceNumber) ? GetInvoiceNumber(conn, transaction, "SaleInvoices", "SaleID", detail.SaleInvoiceID.Value) : invoiceNumber;
                        }
                        else if (detail.PurchaseInvoiceID.HasValue)
                        {
                            using (FbCommand chk = new FbCommand(@"
                                SELECT 
                                    p.TotalAmount, 
                                    COALESCE(p.PaidAmount,0),
                                    COALESCE(p.DiscountAmount,0),
                                    COALESCE((SELECT SUM(TOTALRETURNAMOUNT) FROM PURCHASERETURNS r WHERE r.PURCHASEID = p.PURCHASEID), 0)
                                FROM PurchaseInvoices p WHERE p.PurchaseID = @Id", conn, transaction))
                            {
                                chk.Parameters.AddWithValue("@Id", detail.PurchaseInvoiceID.Value);
                                using (var rdr = chk.ExecuteReader())
                                {
                                    if (rdr.Read())
                                    {
                                        total = rdr.GetDecimal(0);
                                        prevPaid = rdr.GetDecimal(1);
                                        discount = rdr.GetDecimal(2);
                                        returns = rdr.GetDecimal(3);
                                    }
                                }
                            }
                            decimal net = total - discount - returns - prevPaid;
                            if (detail.PaidAmount > net + 0.0001m)
                                throw new InvalidOperationException($"مبلغ السداد ({detail.PaidAmount:N2}) يتجاوز المتبقي للفاتورة ({net:N2}).");
                            remaining = Math.Max(0m, net - detail.PaidAmount);
                            invoiceNumber = string.IsNullOrEmpty(invoiceNumber) ? GetInvoiceNumber(conn, transaction, "PurchaseInvoices", "PurchaseID", detail.PurchaseInvoiceID.Value) : invoiceNumber;
                        }

                        using (FbCommand cmd = new FbCommand(insertDetailQuery, conn, transaction))
                        {
                            cmd.Parameters.AddWithValue("@VoucherID", voucherID);
                            cmd.Parameters.AddWithValue("@SaleInvoiceID", (object)detail.SaleInvoiceID ?? DBNull.Value);
                            cmd.Parameters.AddWithValue("@PurchaseInvoiceID", (object)detail.PurchaseInvoiceID ?? DBNull.Value);
                            cmd.Parameters.AddWithValue("@InvoiceNumber", (object)invoiceNumber ?? DBNull.Value);
                            cmd.Parameters.AddWithValue("@InvoiceTotalAmount", total);
                            cmd.Parameters.AddWithValue("@PreviousPaidAmount", prevPaid);
                            cmd.Parameters.AddWithValue("@PaidAmount", detail.PaidAmount);
                            cmd.Parameters.AddWithValue("@RemainingAmount", remaining);
                            cmd.Parameters.AddWithValue("@Notes", (object)detail.Notes ?? DBNull.Value);
                            
                            cmd.ExecuteNonQuery();
                        }
                        
                        if (detail.SaleInvoiceID.HasValue)
                        {
                            string updateSaleQuery = @"
                                UPDATE SaleInvoices 
                                SET PaidAmount = COALESCE(PaidAmount, 0) + @PaidAmount
                                WHERE SaleID = @SaleID";
                            
                            using (FbCommand cmd = new FbCommand(updateSaleQuery, conn, transaction))
                            {
                                cmd.Parameters.AddWithValue("@PaidAmount", detail.PaidAmount);
                                cmd.Parameters.AddWithValue("@SaleID", detail.SaleInvoiceID.Value);
                                cmd.ExecuteNonQuery();
                            }
                        }
                        else if (detail.PurchaseInvoiceID.HasValue)
                        {
                            string updatePurchaseQuery = @"
                                UPDATE PurchaseInvoices 
                                SET PaidAmount = COALESCE(PaidAmount, 0) + @PaidAmount
                                WHERE PurchaseID = @PurchaseID";
                            
                            using (FbCommand cmd = new FbCommand(updatePurchaseQuery, conn, transaction))
                            {
                                cmd.Parameters.AddWithValue("@PaidAmount", detail.PaidAmount);
                                cmd.Parameters.AddWithValue("@PurchaseID", detail.PurchaseInvoiceID.Value);
                                cmd.ExecuteNonQuery();
                            }
                        }
                    }
                    
                    transaction.Commit();
                    return voucherID;
                }
                catch
                {
                    transaction.Rollback();
                    throw;
                }
            }
        }

        private string GetInvoiceNumber(FbConnection conn, FbTransaction tran, string table, string idColumn, int id)
        {
            using (var cmd = new FbCommand($"SELECT INVOICENUMBER FROM {table} WHERE {idColumn} = @Id", conn, tran))
            {
                cmd.Parameters.AddWithValue("@Id", id);
                object o = cmd.ExecuteScalar();
                return o != null && o != DBNull.Value ? o.ToString() : null;
            }
        }
        
        public string GenerateVoucherNumber(string voucherType, int? supplierId = null)
        {
            if (voucherType == "قبض" && supplierId.HasValue && supplierId.Value > 0)
            {
                using (var conn = new FbConnection(FirebirdConnection.GetConnectionString()))
                {
                    conn.Open();
                    using (var tran = conn.BeginTransaction())
                    {
                        try
                        {
                            string prefix = "RCV";
                            int lastNumber = 0;

                            using (var cmd = new FbCommand("SELECT INVOICEPREFIX, LASTPAYMENTVOUCHERNUMBER FROM SUPPLIERS WHERE SUPPLIERID = @Id", conn, tran))
                            {
                                cmd.Parameters.AddWithValue("@Id", supplierId.Value);
                                using (var reader = cmd.ExecuteReader())
                                {
                                    if (reader.Read())
                                    {
                                        string supPrefix = reader["INVOICEPREFIX"]?.ToString();
                                        if (!string.IsNullOrWhiteSpace(supPrefix)) prefix = supPrefix + "-RCV";
                                        else prefix = "S" + supplierId + "-RCV";

                                        lastNumber = reader["LASTPAYMENTVOUCHERNUMBER"] != DBNull.Value ? Convert.ToInt32(reader["LASTPAYMENTVOUCHERNUMBER"]) : 0;
                                    }
                                }
                            }

                            int nextNumber = lastNumber + 1;
                            using (var updateCmd = new FbCommand("UPDATE SUPPLIERS SET LASTPAYMENTVOUCHERNUMBER = @Next WHERE SUPPLIERID = @Id", conn, tran))
                            {
                                updateCmd.Parameters.AddWithValue("@Next", nextNumber);
                                updateCmd.Parameters.AddWithValue("@Id", supplierId.Value);
                                updateCmd.ExecuteNonQuery();
                            }

                            tran.Commit();
                            return $"{prefix}-{nextNumber:D5}";
                        }
                        catch
                        {
                            tran.Rollback();
                        }
                    }
                }
            }

            string generalPrefix = voucherType == "قبض" ? "RCV" : "PAY";
            return $"{generalPrefix}-{DateTime.Now:yyyyMMdd}-{DateTime.Now:HHmmssfff}";
        }
        
        public DataTable GetPendingSaleInvoices(int customerID, int? supplierID = null)
        {
            using (FbConnection conn = new FbConnection(FirebirdConnection.GetConnectionString()))
            {
                string query = @"
                    SELECT 
                        s.SaleID, s.InvoiceNumber, s.SupplierInvoiceNumber, s.InvoiceDate,
                        s.SupplierID, sp.SupplierName,
                        s.TotalAmount,
                        COALESCE(s.DiscountAmount, 0) AS DiscountAmount,
                        (SELECT COALESCE(SUM(r.TOTALAMOUNT), 0) FROM SALERETURNS r WHERE r.SALEID = s.SALEID) AS ReturnAmount,
                        (s.TotalAmount - COALESCE(s.DiscountAmount, 0) - (SELECT COALESCE(SUM(r.TOTALAMOUNT), 0) FROM SALERETURNS r WHERE r.SALEID = s.SALEID)) AS NetAmount,
                        COALESCE(s.PaidAmount, 0) AS PaidAmount,
                        (s.TotalAmount - COALESCE(s.DiscountAmount, 0) - (SELECT COALESCE(SUM(r.TOTALAMOUNT), 0) FROM SALERETURNS r WHERE r.SALEID = s.SALEID) - COALESCE(s.PaidAmount, 0)) AS RemainingAmount
                    FROM SaleInvoices s
                    LEFT JOIN Suppliers sp ON s.SupplierID = sp.SupplierID
                    WHERE s.CustomerID = @CustomerID AND s.IsActive = 1
                      AND (s.TotalAmount - COALESCE(s.DiscountAmount, 0) - (SELECT COALESCE(SUM(r.TOTALAMOUNT), 0) FROM SALERETURNS r WHERE r.SALEID = s.SALEID) - COALESCE(s.PaidAmount, 0)) > 0";
                if (supplierID.HasValue && supplierID.Value > 0)
                {
                    query += " AND s.SupplierID = @SupplierID";
                }
                query += @"
                    ORDER BY s.InvoiceDate";
                
                FbDataAdapter adapter = new FbDataAdapter(query, conn);
                adapter.SelectCommand.Parameters.AddWithValue("@CustomerID", customerID);
                if (supplierID.HasValue && supplierID.Value > 0)
                    adapter.SelectCommand.Parameters.AddWithValue("@SupplierID", supplierID.Value);
                
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                return dt;
            }
        }
        
        public DataTable GetPendingPurchaseInvoices(int supplierID)
        {
            using (FbConnection conn = new FbConnection(FirebirdConnection.GetConnectionString()))
            {
                string query = @"
                    SELECT 
                        p.PurchaseID, p.InvoiceNumber, p.InvoiceDate, 
                        p.TotalAmount,
                        COALESCE(p.DiscountAmount, 0) AS DiscountAmount,
                        (SELECT COALESCE(SUM(r.TOTALRETURNAMOUNT), 0) FROM PURCHASERETURNS r WHERE r.PURCHASEID = p.PURCHASEID) AS ReturnAmount,
                        (p.TotalAmount - COALESCE(p.DiscountAmount, 0) - (SELECT COALESCE(SUM(r.TOTALRETURNAMOUNT), 0) FROM PURCHASERETURNS r WHERE r.PURCHASEID = p.PURCHASEID)) AS NetAmount,
                        COALESCE(p.PaidAmount, 0) AS PaidAmount,
                        (p.TotalAmount - COALESCE(p.DiscountAmount, 0) - (SELECT COALESCE(SUM(r.TOTALRETURNAMOUNT), 0) FROM PURCHASERETURNS r WHERE r.PURCHASEID = p.PURCHASEID) - COALESCE(p.PaidAmount, 0)) AS RemainingAmount
                    FROM PurchaseInvoices p
                    WHERE SupplierID = @SupplierID AND IsActive = 1
                      AND (p.TotalAmount - COALESCE(p.DiscountAmount, 0) - (SELECT COALESCE(SUM(r.TOTALRETURNAMOUNT), 0) FROM PURCHASERETURNS r WHERE r.PURCHASEID = p.PURCHASEID) - COALESCE(p.PaidAmount, 0)) > 0
                    ORDER BY p.InvoiceDate";
                
                FbDataAdapter adapter = new FbDataAdapter(query, conn);
                adapter.SelectCommand.Parameters.AddWithValue("@SupplierID", supplierID);
                
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                return dt;
            }
        }
        
        public List<PaymentVoucher> GetAllReceiptVouchers()
        {
            return GetVouchersByType("قبض");
        }
        
        public List<PaymentVoucher> GetAllPaymentVouchers()
        {
            return GetVouchersByType("صرف");
        }
        
        private List<PaymentVoucher> GetVouchersByType(string voucherType)
        {
            List<PaymentVoucher> vouchers = new List<PaymentVoucher>();
            
            using (FbConnection conn = new FbConnection(FirebirdConnection.GetConnectionString()))
            {
                string query = @"
                    SELECT pv.*, c.CustomerName, s.SupplierName
                    FROM PaymentVouchers pv
                    LEFT JOIN Customers c ON pv.CustomerID = c.CustomerID
                    LEFT JOIN Suppliers s ON pv.SupplierID = s.SupplierID
                    WHERE pv.VoucherType = @VoucherType AND pv.IsActive = 1
                    ORDER BY pv.VoucherDate DESC";
                
                using (FbCommand cmd = new FbCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@VoucherType", voucherType);
                    conn.Open();
                    
                    using (FbDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            vouchers.Add(new PaymentVoucher
                            {
                                VoucherID = Convert.ToInt32(reader["VoucherID"]),
                                VoucherNumber = reader["VoucherNumber"].ToString(),
                                VoucherType = reader["VoucherType"].ToString(),
                                VoucherDate = Convert.ToDateTime(reader["VoucherDate"]),
                                CustomerID = reader["CustomerID"] != DBNull.Value ? Convert.ToInt32(reader["CustomerID"]) : (int?)null,
                                SupplierID = reader["SupplierID"] != DBNull.Value ? Convert.ToInt32(reader["SupplierID"]) : (int?)null,
                                PartyName = reader["PartyName"]?.ToString() ?? reader["CustomerName"]?.ToString() ?? reader["SupplierName"]?.ToString(),
                                TotalAmount = Convert.ToDecimal(reader["TotalAmount"]),
                                PaymentMethod = reader["PaymentMethod"]?.ToString(),
                                Notes = reader["Notes"]?.ToString(),
                                Status = reader["Status"].ToString()
                            });
                        }
                    }
                }
            }
            
            return vouchers;
        }
        
        public List<PaymentVoucherDetail> GetVoucherDetails(int voucherID)
        {
            List<PaymentVoucherDetail> details = new List<PaymentVoucherDetail>();
            
            using (FbConnection conn = new FbConnection(FirebirdConnection.GetConnectionString()))
            {
                string query = "SELECT * FROM PaymentVoucherDetails WHERE VoucherID = @VoucherID";
                
                using (FbCommand cmd = new FbCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@VoucherID", voucherID);
                    conn.Open();
                    
                    using (FbDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            details.Add(new PaymentVoucherDetail
                            {
                                DetailID = Convert.ToInt32(reader["DetailID"]),
                                VoucherID = Convert.ToInt32(reader["VoucherID"]),
                                SaleInvoiceID = reader["SaleInvoiceID"] != DBNull.Value ? Convert.ToInt32(reader["SaleInvoiceID"]) : (int?)null,
                                PurchaseInvoiceID = reader["PurchaseInvoiceID"] != DBNull.Value ? Convert.ToInt32(reader["PurchaseInvoiceID"]) : (int?)null,
                                InvoiceNumber = reader["InvoiceNumber"]?.ToString(),
                                InvoiceTotalAmount = Convert.ToDecimal(reader["InvoiceTotalAmount"]),
                                PreviousPaidAmount = Convert.ToDecimal(reader["PreviousPaidAmount"]),
                                PaidAmount = Convert.ToDecimal(reader["PaidAmount"]),
                                RemainingAmount = Convert.ToDecimal(reader["RemainingAmount"]),
                                Notes = reader["Notes"]?.ToString()
                            });
                        }
                    }
                }
            }
            
            return details;
        }
    }
}
