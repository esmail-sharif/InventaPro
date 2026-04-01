using System;
using System.Data;
using System.IO;
using System.Text;
using FirebirdSql.Data.FirebirdClient;
using InventaPro.DAL;
using System.Windows.Forms;

namespace InventaPro.Helpers
{
    public static class DataQualityChecker
    {
        public static string GenerateReport()
        {
            var sb = new StringBuilder();
            sb.AppendLine("تقرير جودة البيانات");
            sb.AppendLine($"التاريخ: {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
            sb.AppendLine(new string('=', 50));
            try
            {
                using (var conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    AppendCount(sb, conn, "SALEDETAILS يتامى (SaleID غير موجود)", @"
                        SELECT COUNT(*) 
                        FROM SALEDETAILS sd 
                        LEFT JOIN SALEINVOICES si ON sd.SALEID = si.SALEID 
                        WHERE si.SALEID IS NULL");
                    AppendCount(sb, conn, "SALEDETAILS يتامى (ProductID غير موجود)", @"
                        SELECT COUNT(*) 
                        FROM SALEDETAILS sd 
                        LEFT JOIN PRODUCTS p ON sd.PRODUCTID = p.PRODUCTID 
                        WHERE p.PRODUCTID IS NULL");
                    AppendCount(sb, conn, "PURCHASEDETAILS يتامى (PurchaseID غير موجود)", @"
                        SELECT COUNT(*) 
                        FROM PURCHASEDETAILS pd 
                        LEFT JOIN PURCHASEINVOICES pi ON pd.PURCHASEID = pi.PURCHASEID 
                        WHERE pi.PURCHASEID IS NULL");
                    AppendCount(sb, conn, "PURCHASEDETAILS يتامى (ProductID غير موجود)", @"
                        SELECT COUNT(*) 
                        FROM PURCHASEDETAILS pd 
                        LEFT JOIN PRODUCTS p ON pd.PRODUCTID = p.PRODUCTID 
                        WHERE p.PRODUCTID IS NULL");
                    AppendCount(sb, conn, "STOCKTRANSACTIONS يتامى (ProductID غير موجود)", @"
                        SELECT COUNT(*) 
                        FROM STOCKTRANSACTIONS st 
                        LEFT JOIN PRODUCTS p ON st.PRODUCTID = p.PRODUCTID 
                        WHERE p.PRODUCTID IS NULL");
                    AppendCount(sb, conn, "MARKETDISCOUNTS مبالغ سالبة", @"
                        SELECT COUNT(*) FROM MARKETDISCOUNTS WHERE AMOUNT < 0");
                    AppendCount(sb, conn, "مخزون سالب (إجمالي لكل منتج)", @"
                        SELECT COUNT(*) FROM (
                          SELECT ProductID, COALESCE(SUM(Quantity), 0) AS CurrentStock
                          FROM STOCKTRANSACTIONS
                          GROUP BY ProductID
                          HAVING COALESCE(SUM(Quantity),0) < 0
                        ) T");
                    if (TableExists(conn, "BATCHES") && ColumnExists(conn, "BATCHES", "LOCATIONID"))
                    {
                        AppendCount(sb, conn, "مخزون سالب حسب الموقع (Batches)", @"
                            SELECT COUNT(*) FROM (
                              SELECT ProductID, LocationID, COALESCE(SUM(Quantity),0) AS Qty
                              FROM Batches
                              GROUP BY ProductID, LocationID
                              HAVING COALESCE(SUM(Quantity),0) < 0
                            ) X");
                    }
                    if (TableExists(conn, "USERS") && ColumnExists(conn, "USERS", "USERNAME"))
                        AppendDuplicates(sb, conn, "تكرار أسماء المستخدمين", @"
                            SELECT USERNAME, COUNT(*) AS C 
                            FROM USERS 
                            WHERE USERNAME IS NOT NULL 
                            GROUP BY USERNAME HAVING COUNT(*) > 1
                            ROWS 10");
                    if (TableExists(conn, "PRODUCTS") && ColumnExists(conn, "PRODUCTS", "INTERNALCODE"))
                        AppendDuplicates(sb, conn, "تكرار الأكواد الداخلية للمنتجات", @"
                            SELECT INTERNALCODE, COUNT(*) AS C 
                            FROM PRODUCTS 
                            WHERE INTERNALCODE IS NOT NULL 
                            GROUP BY INTERNALCODE HAVING COUNT(*) > 1
                            ROWS 10");
                    AppendDuplicates(sb, conn, "تكرار أرقام فواتير البيع", @"
                        SELECT INVOICENUMBER, COUNT(*) AS C 
                        FROM SALEINVOICES 
                        WHERE INVOICENUMBER IS NOT NULL 
                        GROUP BY INVOICENUMBER HAVING COUNT(*) > 1
                        ROWS 10");
                    AppendDuplicates(sb, conn, "تكرار أرقام فواتير الشراء", @"
                        SELECT INVOICENUMBER, COUNT(*) AS C 
                        FROM PURCHASEINVOICES 
                        WHERE INVOICENUMBER IS NOT NULL 
                        GROUP BY INVOICENUMBER HAVING COUNT(*) > 1
                        ROWS 10");
                    AppendDuplicates(sb, conn, "تكرار أرقام السندات حسب النوع", @"
                        SELECT VOUCHERTYPE || '|' || VOUCHERNUMBER AS KEY, COUNT(*) AS C
                        FROM PAYMENTVOUCHERS 
                        GROUP BY VOUCHERTYPE, VOUCHERNUMBER HAVING COUNT(*) > 1
                        ROWS 10");
                }
            }
            catch (Exception ex)
            {
                sb.AppendLine($"خطأ أثناء توليد التقرير: {ex.Message}");
            }
            return sb.ToString();
        }

        public static void SaveReportToFile(string report, string fileName = "DataQualityReport.txt")
        {
            try
            {
                var path = Path.Combine(Application.StartupPath, fileName);
                File.WriteAllText(path, report, Encoding.UTF8);
            }
            catch { }
        }

        private static void AppendCount(StringBuilder sb, FbConnection conn, string title, string sql)
        {
            try
            {
                using (var cmd = new FbCommand(sql, conn))
                {
                    var count = Convert.ToInt32(cmd.ExecuteScalar());
                    sb.AppendLine($"{title}: {count}");
                }
            }
            catch (Exception ex)
            {
                sb.AppendLine($"{title}: خطأ - {ex.Message}");
            }
        }

        private static void AppendDuplicates(StringBuilder sb, FbConnection conn, string title, string sql)
        {
            sb.AppendLine(title + ":");
            try
            {
                using (var cmd = new FbCommand(sql, conn))
                using (var rdr = cmd.ExecuteReader())
                {
                    int printed = 0;
                    while (rdr.Read())
                    {
                        var key = rdr.GetValue(0)?.ToString() ?? "";
                        var c = Convert.ToInt32(rdr.GetValue(1));
                        sb.AppendLine($"- {key} → {c}");
                        printed++;
                    }
                    if (printed == 0) sb.AppendLine("- لا يوجد");
                }
            }
            catch (Exception ex)
            {
                sb.AppendLine($"- خطأ: {ex.Message}");
            }
        }

        private static bool TableExists(FbConnection conn, string table)
        {
            try
            {
                const string q = "SELECT COUNT(*) FROM RDB$RELATIONS WHERE RDB$RELATION_NAME = @T AND RDB$SYSTEM_FLAG = 0";
                using (var cmd = new FbCommand(q, conn))
                {
                    cmd.Parameters.AddWithValue("@T", table);
                    return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
                }
            }
            catch { return false; }
        }

        private static bool ColumnExists(FbConnection conn, string table, string column)
        {
            try
            {
                const string q = @"
                    SELECT COUNT(*) FROM RDB$RELATION_FIELDS 
                    WHERE RDB$RELATION_NAME = @T AND RDB$FIELD_NAME = @C";
                using (var cmd = new FbCommand(q, conn))
                {
                    cmd.Parameters.AddWithValue("@T", table);
                    cmd.Parameters.AddWithValue("@C", column);
                    return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
                }
            }
            catch { return false; }
        }
    }
}
