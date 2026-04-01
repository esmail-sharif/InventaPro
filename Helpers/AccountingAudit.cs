using System;
using System.Collections.Generic;
using FirebirdSql.Data.FirebirdClient;
using InventaPro.DAL;

namespace InventaPro.Helpers
{
    /// <summary>
    /// التحقق المحاسبي (Audit): التأكد من توازن القيود، ووجود قيد تكلفة لكل بيع، وعكس التكلفة لكل مرتجع.
    /// </summary>
    public static class AccountingAudit
    {
        /// <summary>
        /// نتيجة فحص واحد: نجاح أو رسالة خطأ.
        /// </summary>
        public class AuditItem
        {
            public bool IsValid { get; set; }
            public string Message { get; set; }
            public string TransactionNumber { get; set; }
            public int? TransactionID { get; set; }
        }

        /// <summary>
        /// تشغيل التحقق المحاسبي النهائي:
        /// 1) مجموع مدين = مجموع دائن لكل قيد (TRANSACTION).
        /// 2) لا يوجد Transaction بدون قيد (بدون JOURNALENTRIES).
        /// </summary>
        public static List<AuditItem> RunFullAudit()
        {
            var results = new List<AuditItem>();
            try
            {
                using (var conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();

                    // 1) قيود غير متوازنة (مجموع مدين <> مجموع دائن)
                    string unbalanced = @"
                        SELECT at.TRANSACTIONID, at.TRANSACTIONNUMBER,
                          SUM(je.DEBITAMOUNT) AS TDEB, SUM(je.CREDITAMOUNT) AS TCRE
                        FROM ACCOUNTINGTRANSACTIONS at
                        INNER JOIN JOURNALENTRIES je ON je.TRANSACTIONID = at.TRANSACTIONID
                        WHERE at.STATUS IN ('Posted', 'مكتمل')
                        GROUP BY at.TRANSACTIONID, at.TRANSACTIONNUMBER
                        HAVING ABS(SUM(je.DEBITAMOUNT) - SUM(je.CREDITAMOUNT)) > 0.01";
                    using (var cmd = new FbCommand(unbalanced, conn))
                    using (var r = cmd.ExecuteReader())
                    {
                        while (r.Read())
                        {
                            results.Add(new AuditItem
                            {
                                IsValid = false,
                                TransactionID = r.GetInt32(0),
                                TransactionNumber = r.GetString(1),
                                Message = $"قيد غير متوازن: مدين={r.GetDecimal(2):N2}, دائن={r.GetDecimal(3):N2}"
                            });
                        }
                    }

                    // 2) معاملات بدون قيود (لا توجد JOURNALENTRIES)
                    string noEntries = @"
                        SELECT at.TRANSACTIONID, at.TRANSACTIONNUMBER
                        FROM ACCOUNTINGTRANSACTIONS at
                        LEFT JOIN JOURNALENTRIES je ON je.TRANSACTIONID = at.TRANSACTIONID
                        WHERE at.STATUS IN ('Posted', 'مكتمل')
                        GROUP BY at.TRANSACTIONID, at.TRANSACTIONNUMBER
                        HAVING COUNT(je.ENTRYID) = 0";
                    using (var cmd = new FbCommand(noEntries, conn))
                    using (var r = cmd.ExecuteReader())
                    {
                        while (r.Read())
                        {
                            results.Add(new AuditItem
                            {
                                IsValid = false,
                                TransactionID = r.GetInt32(0),
                                TransactionNumber = r.GetString(1),
                                Message = "معاملة بدون قيود يومية"
                            });
                        }
                    }

                    if (results.Count == 0)
                        results.Add(new AuditItem { IsValid = true, Message = "التحقق المحاسبي: جميع الفحوصات نجحت." });
                }
            }
            catch (Exception ex)
            {
                results.Add(new AuditItem { IsValid = false, Message = $"خطأ أثناء التحقق: {ex.Message}" });
            }

            return results;
        }
    }
}
