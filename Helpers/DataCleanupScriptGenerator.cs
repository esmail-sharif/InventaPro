using System;
using System.IO;
using System.Text;
using FirebirdSql.Data.FirebirdClient;
using InventaPro.DAL;
using System.Windows.Forms;

namespace InventaPro.Helpers
{
    public static class DataCleanupScriptGenerator
    {
        public struct Options
        {
            public bool SaleDetailsOrphans;
            public bool PurchaseDetailsOrphans;
            public bool StockTransactionsOrphans;
            public bool DuplicatedSaleInvoices;
            public bool DuplicatedPurchaseInvoices;
            public bool DuplicatedVouchers;
        }

        public static string GenerateAndSave(string fileName = "DataCleanupScript.sql")
        {
            var sb = new StringBuilder();
            sb.AppendLine("/* Data Cleanup Script - Review before execution */");
            sb.AppendLine("/* Generated: " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + " */");
            sb.AppendLine();
            AppendSaleDetailsOrphans(sb);
            AppendPurchaseDetailsOrphans(sb);
            AppendStockTransactionsOrphans(sb);
            AppendDuplicateInvoiceNumbers(sb, "SALEINVOICES", "INVOICENUMBER");
            AppendDuplicateInvoiceNumbers(sb, "PURCHASEINVOICES", "INVOICENUMBER");
            AppendDuplicateVouchers(sb);
            var path = Path.Combine(Application.StartupPath, fileName);
            File.WriteAllText(path, sb.ToString(), Encoding.UTF8);
            return path;
        }

        public static string GenerateWithOptionsAndSave(Options opts, string fileName = "DataCleanupScript.sql")
        {
            var sb = new StringBuilder();
            sb.AppendLine("/* Data Cleanup Script (Selective) - Review before execution */");
            sb.AppendLine("/* Generated: " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + " */");
            sb.AppendLine();
            if (opts.SaleDetailsOrphans) AppendSaleDetailsOrphans(sb);
            if (opts.PurchaseDetailsOrphans) AppendPurchaseDetailsOrphans(sb);
            if (opts.StockTransactionsOrphans) AppendStockTransactionsOrphans(sb);
            if (opts.DuplicatedSaleInvoices) AppendDuplicateInvoiceNumbers(sb, "SALEINVOICES", "INVOICENUMBER");
            if (opts.DuplicatedPurchaseInvoices) AppendDuplicateInvoiceNumbers(sb, "PURCHASEINVOICES", "INVOICENUMBER");
            if (opts.DuplicatedVouchers) AppendDuplicateVouchers(sb);
            var path = Path.Combine(Application.StartupPath, fileName);
            File.WriteAllText(path, sb.ToString(), Encoding.UTF8);
            return path;
        }

        private static void AppendSaleDetailsOrphans(StringBuilder sb)
        {
            sb.AppendLine("-- SALEDETAILS orphans (no parent SALEINVOICES)");
            sb.AppendLine("SELECT sd.* FROM SALEDETAILS sd LEFT JOIN SALEINVOICES si ON sd.SALEID = si.SALEID WHERE si.SALEID IS NULL;");
            sb.AppendLine("-- DELETE FROM SALEDETAILS WHERE SALEID IN (SELECT sd.SALEID FROM SALEDETAILS sd LEFT JOIN SALEINVOICES si ON sd.SALEID = si.SALEID WHERE si.SALEID IS NULL);");
            sb.AppendLine();
            sb.AppendLine("-- SALEDETAILS orphans (no PRODUCTS)");
            sb.AppendLine("SELECT sd.* FROM SALEDETAILS sd LEFT JOIN PRODUCTS p ON sd.PRODUCTID = p.PRODUCTID WHERE p.PRODUCTID IS NULL;");
            sb.AppendLine("-- DELETE FROM SALEDETAILS WHERE PRODUCTID IN (SELECT sd.PRODUCTID FROM SALEDETAILS sd LEFT JOIN PRODUCTS p ON sd.PRODUCTID = p.PRODUCTID WHERE p.PRODUCTID IS NULL);");
            sb.AppendLine();
        }

        private static void AppendPurchaseDetailsOrphans(StringBuilder sb)
        {
            sb.AppendLine("-- PURCHASEDETAILS orphans (no parent PURCHASEINVOICES)");
            sb.AppendLine("SELECT pd.* FROM PURCHASEDETAILS pd LEFT JOIN PURCHASEINVOICES pi ON pd.PURCHASEID = pi.PURCHASEID WHERE pi.PURCHASEID IS NULL;");
            sb.AppendLine("-- DELETE FROM PURCHASEDETAILS WHERE PURCHASEID IN (SELECT pd.PURCHASEID FROM PURCHASEDETAILS pd LEFT JOIN PURCHASEINVOICES pi ON pd.PURCHASEID = pi.PURCHASEID WHERE pi.PURCHASEID IS NULL);");
            sb.AppendLine();
            sb.AppendLine("-- PURCHASEDETAILS orphans (no PRODUCTS)");
            sb.AppendLine("SELECT pd.* FROM PURCHASEDETAILS pd LEFT JOIN PRODUCTS p ON pd.PRODUCTID = p.PRODUCTID WHERE p.PRODUCTID IS NULL;");
            sb.AppendLine("-- DELETE FROM PURCHASEDETAILS WHERE PRODUCTID IN (SELECT pd.PRODUCTID FROM PURCHASEDETAILS pd LEFT JOIN PRODUCTS p ON pd.PRODUCTID = p.PRODUCTID WHERE p.PRODUCTID IS NULL);");
            sb.AppendLine();
        }

        private static void AppendStockTransactionsOrphans(StringBuilder sb)
        {
            sb.AppendLine("-- STOCKTRANSACTIONS orphans (no PRODUCTS)");
            sb.AppendLine("SELECT st.* FROM STOCKTRANSACTIONS st LEFT JOIN PRODUCTS p ON st.PRODUCTID = p.PRODUCTID WHERE p.PRODUCTID IS NULL;");
            sb.AppendLine("-- DELETE FROM STOCKTRANSACTIONS WHERE PRODUCTID IN (SELECT st.PRODUCTID FROM STOCKTRANSACTIONS st LEFT JOIN PRODUCTS p ON st.PRODUCTID = p.PRODUCTID WHERE p.PRODUCTID IS NULL);");
            sb.AppendLine();
        }

        private static void AppendDuplicateInvoiceNumbers(StringBuilder sb, string table, string column)
        {
            sb.AppendLine("-- Duplicated " + table + "." + column);
            sb.AppendLine("SELECT " + column + ", COUNT(*) FROM " + table + " WHERE " + column + " IS NOT NULL GROUP BY " + column + " HAVING COUNT(*) > 1;");
            sb.AppendLine("-- Example: SELECT * FROM " + table + " WHERE " + column + " = 'VALUE';");
            sb.AppendLine();
        }

        private static void AppendDuplicateVouchers(StringBuilder sb)
        {
            sb.AppendLine("-- Duplicated PAYMENTVOUCHERS by (VOUCHERTYPE, VOUCHERNUMBER)");
            sb.AppendLine("SELECT VOUCHERTYPE, VOUCHERNUMBER, COUNT(*) FROM PAYMENTVOUCHERS GROUP BY VOUCHERTYPE, VOUCHERNUMBER HAVING COUNT(*) > 1;");
            sb.AppendLine("-- Example: SELECT * FROM PAYMENTVOUCHERS WHERE VOUCHERTYPE='Receipt' AND VOUCHERNUMBER='RCV000001';");
            sb.AppendLine();
        }
    }
}
