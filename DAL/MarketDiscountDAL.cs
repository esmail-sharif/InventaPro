using System;
using System.Data;
using System.Collections.Generic;
using FirebirdSql.Data.FirebirdClient;
using InventaPro.Models;

namespace InventaPro.DAL
{
    /// <summary>
    /// وصول بيانات خصم البضاعة في السوق (MARKETDISCOUNTS).
    /// </summary>
    public class MarketDiscountDAL
    {
        public int Insert(MarketDiscount md, FbConnection conn, FbTransaction transaction)
        {
            // توليد رقم سند فريد للمورد
            md.VoucherNumber = GetNextVoucherNumber(md.SupplierID, conn, transaction);
            
            // حساب رقم التخفيض لهذه الفاتورة والمنتج
            int nextAdjNumber = 1;
            if (md.SaleID.HasValue && md.ProductID.HasValue)
            {
                using (var cmdCount = new FbCommand("SELECT COUNT(*) FROM MARKETDISCOUNTS WHERE SALEID = @S AND PRODUCTID = @P AND COALESCE(UNITID,0) = @U", conn, transaction))
                {
                    cmdCount.Parameters.AddWithValue("@S", md.SaleID.Value);
                    cmdCount.Parameters.AddWithValue("@P", md.ProductID.Value);
                    cmdCount.Parameters.AddWithValue("@U", md.UnitID ?? 0);
                    nextAdjNumber = Convert.ToInt32(cmdCount.ExecuteScalar()) + 1;
                }
            }

            const string sql = @"
                INSERT INTO MARKETDISCOUNTS (
                    VOUCHERNUMBER, CUSTOMERID, SUPPLIERID, PRODUCTID, UNITID, LAYERID, SALEID, SALEDETAILID, QTY, 
                    OLD_PURCHASE_PRICE, NEW_PURCHASE_PRICE, OLD_SALE_PRICE, NEW_SALE_PRICE, 
                    NEW_R_PRICE, NEW_W_PRICE, NEW_WW_PRICE,
                    CUSTOMER_DISCOUNT, SUPPLIER_DISCOUNT, AMOUNT, ADJUSTMENT_NUMBER, 
                    BATCHNUMBER, EXPIRYDATE, STOCKTYPE, PURCHASEDATE,
                    NOTES, CREATEDBY, CREATEDAT, PRICECATEGORYID)
                VALUES (
                    @VoucherNumber, @CustomerID, @SupplierID, @ProductID, @UnitID, @LayerID, @SaleID, @SaleDetailID, @Qty, 
                    @OldPurPrice, @NewPurPrice, @OldSalePrice, @NewSalePrice, 
                    @NewRPrice, @NewWPrice, @NewWWPrice,
                    @CustDisc, @SuppDisc, @Amount, @AdjNumber, 
                    @BatchNo, @Expiry, @SType, @PurchDate,
                    @Notes, @CreatedBy, CURRENT_TIMESTAMP, @PriceCatID)
                RETURNING MARKETDISCOUNTID";
            using (var cmd = new FbCommand(sql, conn, transaction))
            {
                cmd.Parameters.AddWithValue("@VoucherNumber", md.VoucherNumber);
                cmd.Parameters.AddWithValue("@CustomerID", md.CustomerID);
                cmd.Parameters.AddWithValue("@SupplierID", md.SupplierID);
                cmd.Parameters.AddWithValue("@ProductID", (object)md.ProductID ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@UnitID", (object)md.UnitID ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@LayerID", (object)md.LayerID ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@SaleID", (object)md.SaleID ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@SaleDetailID", (object)md.SaleDetailID ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Qty", (object)md.Quantity ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@OldPurPrice", (object)md.OldPurchasePrice ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@NewPurPrice", (object)md.NewPurchasePrice ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@OldSalePrice", (object)md.OldSalePrice ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@NewSalePrice", (object)md.NewSalePrice ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@NewRPrice", (object)md.NewRPrice ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@NewWPrice", (object)md.NewWPrice ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@NewWWPrice", (object)md.NewWWPrice ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@CustDisc", (object)md.CustomerDiscountAmount ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@SuppDisc", (object)md.SupplierDiscountAmount ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Amount", md.Amount);
                cmd.Parameters.AddWithValue("@AdjNumber", md.AdjustmentNumber > 0 ? md.AdjustmentNumber : nextAdjNumber);
                cmd.Parameters.AddWithValue("@BatchNo", (object)md.BatchNumber ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Expiry", (object)md.ExpiryDate ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@SType", (object)md.StockType ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@PurchDate", (object)md.PurchaseDate ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Notes", (object)md.Notes ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@CreatedBy", (object)md.CreatedBy ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@PriceCatID", (object)md.PriceCategoryID ?? DBNull.Value);
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        public void Update(MarketDiscount md, FbConnection conn, FbTransaction transaction)
        {
            const string sql = @"
                UPDATE MARKETDISCOUNTS SET 
                    QTY = @Qty, 
                    OLD_PURCHASE_PRICE = @OldPurPrice, NEW_PURCHASE_PRICE = @NewPurPrice, 
                    OLD_SALE_PRICE = @OldSalePrice, NEW_SALE_PRICE = @NewSalePrice, 
                    NEW_R_PRICE = @NewRPrice, NEW_W_PRICE = @NewWPrice, NEW_WW_PRICE = @NewWWPrice,
                    CUSTOMER_DISCOUNT = @CustDisc, SUPPLIER_DISCOUNT = @SuppDisc, 
                    AMOUNT = @Amount, ADJUSTMENT_NUMBER = @AdjNumber, 
                    STOCKTYPE = @SType, NOTES = @Notes
                WHERE MARKETDISCOUNTID = @Id";
            using (var cmd = new FbCommand(sql, conn, transaction))
            {
                cmd.Parameters.AddWithValue("@Qty", (object)md.Quantity ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@OldPurPrice", (object)md.OldPurchasePrice ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@NewPurPrice", (object)md.NewPurchasePrice ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@OldSalePrice", (object)md.OldSalePrice ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@NewSalePrice", (object)md.NewSalePrice ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@NewRPrice", (object)md.NewRPrice ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@NewWPrice", (object)md.NewWPrice ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@NewWWPrice", (object)md.NewWWPrice ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@CustDisc", (object)md.CustomerDiscountAmount ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@SuppDisc", (object)md.SupplierDiscountAmount ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Amount", md.Amount);
                cmd.Parameters.AddWithValue("@AdjNumber", md.AdjustmentNumber);
                cmd.Parameters.AddWithValue("@SType", (object)md.StockType ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Notes", (object)md.Notes ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Id", md.MarketDiscountID);
                cmd.ExecuteNonQuery();
            }
        }

        private string GetNextVoucherNumber(int supplierId, FbConnection conn, FbTransaction transaction)
        {
            string prefix = "MD";
            int lastNumber = 0;

            using (var cmd = new FbCommand("SELECT INVOICEPREFIX, LASTMARKETDISCOUNTNUMBER FROM SUPPLIERS WHERE SUPPLIERID = @Id", conn, transaction))
            {
                cmd.Parameters.AddWithValue("@Id", supplierId);
                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        string supPrefix = reader["INVOICEPREFIX"]?.ToString();
                        if (!string.IsNullOrWhiteSpace(supPrefix)) prefix = supPrefix + "-MD";
                        else prefix = "S" + supplierId + "-MD";

                        lastNumber = reader["LASTMARKETDISCOUNTNUMBER"] != DBNull.Value ? Convert.ToInt32(reader["LASTMARKETDISCOUNTNUMBER"]) : 0;
                    }
                }
            }

            int nextNumber = lastNumber + 1;
            
            // تحديث الرقم الأخير في جدول الموردين
            using (var updateCmd = new FbCommand("UPDATE SUPPLIERS SET LASTMARKETDISCOUNTNUMBER = @Next WHERE SUPPLIERID = @Id", conn, transaction))
            {
                updateCmd.Parameters.AddWithValue("@Next", nextNumber);
                updateCmd.Parameters.AddWithValue("@Id", supplierId);
                updateCmd.ExecuteNonQuery();
            }

            return $"{prefix}-{nextNumber:D5}";
        }

        public void UpdateTransactionId(int marketDiscountId, int transactionId, FbConnection conn, FbTransaction transaction)
        {
            using (var cmd = new FbCommand(
                "UPDATE MARKETDISCOUNTS SET TRANSACTIONID = @Tid WHERE MARKETDISCOUNTID = @Id", conn, transaction))
            {
                cmd.Parameters.AddWithValue("@Tid", transactionId);
                cmd.Parameters.AddWithValue("@Id", marketDiscountId);
                cmd.ExecuteNonQuery();
            }
        }

        public void ApplyCustomerInvoiceDiscount(int saleId, decimal customerDiscount, FbConnection conn, FbTransaction transaction)
        {
            using (var cmd = new FbCommand(
                "UPDATE SALEINVOICES SET DISCOUNTAMOUNT = COALESCE(DISCOUNTAMOUNT,0) + @Disc WHERE SALEID = @Id", conn, transaction))
            {
                cmd.Parameters.AddWithValue("@Disc", customerDiscount);
                cmd.Parameters.AddWithValue("@Id", saleId);
                cmd.ExecuteNonQuery();
            }
        }

        /// <summary>مجموع مبالغ خصم السوق لعميل معيّن (تخفيض مديونيته المعروضة).</summary>
        public decimal GetTotalAmountByCustomer(int customerID, FbConnection conn = null)
        {
            const string sql = @"SELECT COALESCE(SUM(AMOUNT), 0) FROM MARKETDISCOUNTS WHERE CUSTOMERID = @CustomerID";
            bool ownConn = conn == null;
            if (ownConn) conn = DatabaseConnection.GetConnection();
            try
            {
                if (ownConn) conn.Open();
                using (var cmd = new FbCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@CustomerID", customerID);
                    var r = cmd.ExecuteScalar();
                    return r != null && r != DBNull.Value ? Convert.ToDecimal(r) : 0;
                }
            }
            finally
            {
                if (ownConn) conn?.Dispose();
            }
        }

        /// <summary>مجموع مبالغ خصم السوق لمورد معيّن (لخصمها من المبلغ الآجل).</summary>
        public decimal GetTotalAmountBySupplier(int supplierID, FbConnection conn = null)
        {
            const string sql = @"
                SELECT COALESCE(SUM(AMOUNT), 0) FROM MARKETDISCOUNTS WHERE SUPPLIERID = @SupplierID";
            bool ownConn = conn == null;
            if (ownConn) conn = DatabaseConnection.GetConnection();
            try
            {
                if (ownConn) conn.Open();
                using (var cmd = new FbCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@SupplierID", supplierID);
                    var r = cmd.ExecuteScalar();
                    return r != null && r != DBNull.Value ? Convert.ToDecimal(r) : 0;
                }
            }
            finally
            {
                if (ownConn) conn?.Dispose();
            }
        }

        /// <summary>جلب بيانات الخصم لغرض الطباعة.</summary>
        public DataTable GetMarketDiscountById(int marketDiscountId)
        {
            const string sql = @"
                SELECT 
                    md.*, 
                    c.CUSTOMERNAME, 
                    s.SUPPLIERNAME, 
                    s.PHONE AS SUPPLIERPHONE,
                    s.ADDRESS AS SUPPLIERADDRESS,
                    p.PRODUCTNAME,
                    si.INVOICENUMBER AS SALEINVOICENUMBER
                FROM MARKETDISCOUNTS md
                LEFT JOIN CUSTOMERS c ON md.CUSTOMERID = c.CUSTOMERID
                LEFT JOIN SUPPLIERS s ON md.SUPPLIERID = s.SUPPLIERID
                LEFT JOIN PRODUCTS p ON md.PRODUCTID = p.PRODUCTID
                LEFT JOIN SALEINVOICES si ON md.SALEID = si.SALEID
                WHERE md.MARKETDISCOUNTID = @Id";
            
            using (var conn = DatabaseConnection.GetConnection())
            {
                conn.Open();
                var dt = new DataTable();
                using (var cmd = new FbCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@Id", marketDiscountId);
                    using (var adapter = new FbDataAdapter(cmd))
                        adapter.Fill(dt);
                }
                return dt;
            }
        }
    }
}
