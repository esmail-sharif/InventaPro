using System.Data;
using FirebirdSql.Data.FirebirdClient;
using InventaPro.Models;

namespace InventaPro.DAL
{
    public class BatchDAL
    {
        // ── الحصول على جميع الدفعات ──────────────────────────────────────────
        public static DataTable GetAllBatches()
        {
            const string sql = @"
                SELECT
                    pb.BATCHID,
                    pb.PRODUCTID,
                    p.PRODUCTNAME,
                    COALESCE(s.SUPPLIERNAME,'')  AS SUPPLIERNAME,
                    pb.BATCHNUMBER,
                    pb.MANUFACTUREDATE,
                    pb.EXPIRYDATE,
                    pb.QUANTITY,
                    pb.SUPPLIERID,
                    pb.PURCHASEID,
                    CASE
                        WHEN pb.EXPIRYDATE IS NULL THEN 999999
                        ELSE DATEDIFF(DAY, CURRENT_DATE, CAST(pb.EXPIRYDATE AS DATE))
                    END AS DAYSUNTILEXPIRY
                FROM PRODUCTBATCHES pb
                INNER JOIN PRODUCTS p ON pb.PRODUCTID = p.PRODUCTID
                LEFT  JOIN SUPPLIERS s ON pb.SUPPLIERID = s.SUPPLIERID
                ORDER BY DAYSUNTILEXPIRY, pb.EXPIRYDATE";
            return DatabaseConnection.ExecuteQuery(sql);
        }

        // ── دفعات منتج معين ───────────────────────────────────────────────────
        public static DataTable GetProductBatches(int productId)
        {
            const string sql = @"
                SELECT
                    BATCHID, BATCHNUMBER, MANUFACTUREDATE, EXPIRYDATE, QUANTITY,
                    CASE
                        WHEN EXPIRYDATE IS NULL THEN 999999
                        ELSE DATEDIFF(DAY, CURRENT_DATE, CAST(EXPIRYDATE AS DATE))
                    END AS DAYSUNTILEXPIRY
                FROM PRODUCTBATCHES
                WHERE PRODUCTID = @productId
                ORDER BY EXPIRYDATE";
            return DatabaseConnection.ExecuteQuery(sql, new[] { new FbParameter("@productId", productId) });
        }

        // ── إضافة دفعة ───────────────────────────────────────────────────────
        public static bool AddBatch(ProductBatch batch)
        {
            const string sql = @"
                INSERT INTO PRODUCTBATCHES
                    (PRODUCTID, BATCHNUMBER, MANUFACTUREDATE, EXPIRYDATE, QUANTITY, SUPPLIERID, PURCHASEID)
                VALUES (@pid, @bn, @md, @ed, @qty, @sid, @puid)";
            var p = new FbParameter[]
            {
                new FbParameter("@pid",  batch.ProductID),
                new FbParameter("@bn",   batch.BatchNumber),
                new FbParameter("@md",   batch.ManufactureDate.HasValue ? (object)batch.ManufactureDate.Value : System.DBNull.Value),
                new FbParameter("@ed",   batch.ExpiryDate.HasValue      ? (object)batch.ExpiryDate.Value      : System.DBNull.Value),
                new FbParameter("@qty",  batch.Quantity),
                new FbParameter("@sid",  batch.SupplierID  ?? (object)System.DBNull.Value),
                new FbParameter("@puid", batch.PurchaseID  ?? (object)System.DBNull.Value)
            };
            return DatabaseConnection.ExecuteNonQuery(sql, p) > 0;
        }

        // ── تحديث كمية ───────────────────────────────────────────────────────
        public static bool UpdateBatchQuantity(int batchId, decimal quantity)
        {
            const string sql = "UPDATE PRODUCTBATCHES SET QUANTITY = @qty WHERE BATCHID = @id";
            return DatabaseConnection.ExecuteNonQuery(sql,
                new[] { new FbParameter("@qty", quantity), new FbParameter("@id", batchId) }) > 0;
        }

        // ── حذف دفعة ─────────────────────────────────────────────────────────
        public static bool DeleteBatch(int batchId)
        {
            const string sql = "DELETE FROM PRODUCTBATCHES WHERE BATCHID = @id";
            return DatabaseConnection.ExecuteNonQuery(sql, new[] { new FbParameter("@id", batchId) }) > 0;
        }

        // ── الدفعات القريبة من الانتهاء ───────────────────────────────────────
        public static DataTable GetExpiringBatches(int daysThreshold = 30)
        {
            const string sql = @"
                SELECT
                    pb.BATCHID, pb.BATCHNUMBER,
                    p.PRODUCTNAME,
                    COALESCE(s.SUPPLIERNAME,'') AS SUPPLIERNAME,
                    pb.EXPIRYDATE, pb.QUANTITY,
                    DATEDIFF(DAY, CURRENT_DATE, CAST(pb.EXPIRYDATE AS DATE)) AS DAYSUNTILEXPIRY
                FROM PRODUCTBATCHES pb
                INNER JOIN PRODUCTS p ON pb.PRODUCTID = p.PRODUCTID
                LEFT  JOIN SUPPLIERS s ON pb.SUPPLIERID = s.SUPPLIERID
                WHERE pb.EXPIRYDATE IS NOT NULL
                  AND CAST(pb.EXPIRYDATE AS DATE) >= CURRENT_DATE
                  AND DATEDIFF(DAY, CURRENT_DATE, CAST(pb.EXPIRYDATE AS DATE)) <= @days
                ORDER BY pb.EXPIRYDATE";
            return DatabaseConnection.ExecuteQuery(sql, new[] { new FbParameter("@days", daysThreshold) });
        }

        // ── الدفعات المنتهية ──────────────────────────────────────────────────
        public static DataTable GetExpiredBatches()
        {
            const string sql = @"
                SELECT
                    pb.BATCHID, pb.BATCHNUMBER,
                    p.PRODUCTNAME,
                    COALESCE(s.SUPPLIERNAME,'') AS SUPPLIERNAME,
                    pb.EXPIRYDATE, pb.QUANTITY,
                    DATEDIFF(DAY, CAST(pb.EXPIRYDATE AS DATE), CURRENT_DATE) AS DAYSEXPIRED
                FROM PRODUCTBATCHES pb
                INNER JOIN PRODUCTS p ON pb.PRODUCTID = p.PRODUCTID
                LEFT  JOIN SUPPLIERS s ON pb.SUPPLIERID = s.SUPPLIERID
                WHERE pb.EXPIRYDATE IS NOT NULL
                  AND CAST(pb.EXPIRYDATE AS DATE) < CURRENT_DATE
                ORDER BY pb.EXPIRYDATE DESC";
            return DatabaseConnection.ExecuteQuery(sql);
        }
    }
}
