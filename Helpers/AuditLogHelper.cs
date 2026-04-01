using System;
using System.IO;
using InventaPro.BLL;
using InventaPro.DAL;
using FirebirdSql.Data.FirebirdClient;

namespace InventaPro.Helpers
{
    /// <summary>
    /// تسجيل عمليات التدقيق: إلغاء، ترحيل، قفل فترة، حذف، تعديل حرج.
    /// يُكتب في ملف نصي وفي جدول AUDITLOGS عند توفره.
    /// </summary>
    public static class AuditLogHelper
    {
        private static readonly string LogFolder = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "InventaPro", "AuditLogs");
        private static readonly string LogFileName = "audit_" + DateTime.Now.ToString("yyyyMMdd") + ".log";
        private static readonly object Lock = new object();

        /// <summary>تسجيل عملية في سجل التدقيق (ملف + جدول AUDITLOGS إن وُجد).</summary>
        /// <param name="action">نوع العملية: ترحيل، إلغاء، قفل_فترة، حذف، تعديل، ...</param>
        /// <param name="entityType">نوع السجل/الجدول: قيد، فاتورة_بيع، فاتورة_شراء، سند_قبض، سند_صرف، فترة_محاسبية</param>
        /// <param name="entityId">معرف السجل إن وُجد (RecordId).</param>
        /// <param name="details">تفاصيل إضافية (تُخزّن في DETAILS/NEWVALUE).</param>
        /// <param name="userId">معرف المستخدم (إن وُجد من الجلسة).</param>
        public static void Log(string action, string entityType, int? entityId, string details = null, int? userId = null)
        {
            try
            {
                if (!Directory.Exists(LogFolder))
                    Directory.CreateDirectory(LogFolder);

                string path = Path.Combine(LogFolder, LogFileName);
                string line = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss}|{action}|{entityType}|{entityId?.ToString() ?? ""}|{userId?.ToString() ?? ""}|{details ?? ""}{Environment.NewLine}";
                lock (Lock)
                {
                    File.AppendAllText(path, line);
                }
            }
            catch
            {
                // عدم إيقاف العملية عند فشل الكتابة
            }

            LogToDatabase(action, entityType, entityId, details, userId);
        }

        /// <summary>تسجيل في جدول AUDITLOGS (من يعرف من عدّل ماذا ومتى).</summary>
        private static void LogToDatabase(string action, string tableName, int? recordId, string newValue, int? userId)
        {
            try
            {
                using (var conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    const string insertSql = @"
                        INSERT INTO AUDITLOGS (USERID, ACTION, TABLENAME, RECORDID, LOGDATE, NEWVALUE, DETAILS)
                        VALUES (@UserId, @Action, @TableName, @RecordId, CURRENT_TIMESTAMP, @NewValue, @Details)";
                    using (var cmd = new FbCommand(insertSql, conn))
                    {
                        cmd.Parameters.AddWithValue("@UserId", (object)userId ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@Action", action ?? "");
                        cmd.Parameters.AddWithValue("@TableName", (object)tableName ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@RecordId", (object)recordId ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@NewValue", (object)(newValue != null && newValue.Length > 4000 ? newValue.Substring(0, 4000) : newValue) ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@Details", (object)(newValue != null && newValue.Length > 1000 ? newValue.Substring(0, 1000) : newValue) ?? DBNull.Value);
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch
            {
                // عدم إيقاف العملية عند فشل كتابة DB (الجدول قد يكون غير موجود بعد)
            }
        }

        /// <summary>تسجيل عملية مع استخدام المستخدم الحالي من الجلسة</summary>
        public static void Log(string action, string entityType, int? entityId, string details = null)
        {
            int? uid = null;
            try
            {
                if (SessionManager.CurrentUser != null)
                    uid = SessionManager.CurrentUser.UserID;
            }
            catch { }
            Log(action, entityType, entityId, details, uid);
        }
    }
}
