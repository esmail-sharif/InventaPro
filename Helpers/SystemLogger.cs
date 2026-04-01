using System;
using FirebirdSql.Data.FirebirdClient;
using InventaPro.BLL;
using InventaPro.DAL;

namespace InventaPro.Helpers
{
    /// <summary>
    /// تسجيل أحداث النظام والأخطاء في جدول SYSTEMLOGS (تقني).
    /// يختلف عن AuditLogHelper الذي يسجّل تدقيق الأعمال (من عدّل ماذا).
    /// </summary>
    public static class SystemLogger
    {
        /// <summary>أنواع السجل: Info, Warning, Error, Security.</summary>
        public const string LogTypeInfo = "Info";
        public const string LogTypeWarning = "Warning";
        public const string LogTypeError = "Error";
        public const string LogTypeSecurity = "Security";

        private static readonly object Lock = new object();

        /// <summary>
        /// تسجيل حدث أو خطأ في SYSTEMLOGS.
        /// </summary>
        /// <param name="logType">نوع السجل: Info, Warning, Error, Security.</param>
        /// <param name="message">الرسالة (حتى 1000 حرف).</param>
        /// <param name="stackTrace">تتبع الاستثناء إن وُجد (حتى 4000 حرف).</param>
        /// <param name="userId">معرف المستخدم (إن وُجد من الجلسة).</param>
        public static void Log(string logType, string message, string stackTrace = null, int? userId = null)
        {
            if (string.IsNullOrEmpty(logType)) logType = LogTypeInfo;
            if (message != null && message.Length > 1000) message = message.Substring(0, 1000);
            if (stackTrace != null && stackTrace.Length > 4000) stackTrace = stackTrace.Substring(0, 4000);
            if (!userId.HasValue && SessionManager.CurrentUser != null)
                userId = SessionManager.CurrentUser.UserID;

            lock (Lock)
            {
                try
                {
                    using (var conn = DatabaseConnection.GetConnection())
                    {
                        conn.Open();
                        const string sql = @"
                            INSERT INTO SYSTEMLOGS (LOGTYPE, MESSAGE, STACKTRACE, USERID)
                            VALUES (@LogType, @Message, @StackTrace, @UserId)";
                        using (var cmd = new FbCommand(sql, conn))
                        {
                            cmd.Parameters.AddWithValue("@LogType", logType);
                            cmd.Parameters.AddWithValue("@Message", (object)message ?? DBNull.Value);
                            cmd.Parameters.AddWithValue("@StackTrace", (object)stackTrace ?? DBNull.Value);
                            cmd.Parameters.AddWithValue("@UserId", userId.HasValue ? (object)userId.Value : DBNull.Value);
                            cmd.ExecuteNonQuery();
                        }
                    }
                }
                catch
                {
                    // عدم إيقاف التطبيق عند فشل كتابة السجل
                }
            }
        }

        /// <summary>تسجيل استثناء كـ Error مع الرسالة وتتبع المكدس.</summary>
        public static void LogException(Exception ex, string context = null)
        {
            string message = context != null ? $"{context}: {ex?.Message}" : ex?.Message;
            string stack = ex?.StackTrace;
            Log(LogTypeError, message, stack);
        }
    }
}
