using System;
using System.IO;

namespace InventaPro.Core.Logging
{
    /// <summary>
    /// نظام تسجيل الأحداث والأخطاء
    /// </summary>
    public class Logger
    {
        private static readonly string logDirectory = "logs";
        private static readonly string logFile = Path.Combine(logDirectory, "app.log");
        private static readonly object lockObject = new object();
        
        static Logger()
        {
            // إنشاء مجلد logs إذا لم يكن موجوداً
            if (!Directory.Exists(logDirectory))
            {
                Directory.CreateDirectory(logDirectory);
            }
        }
        
        /// <summary>
        /// تسجيل خطأ
        /// </summary>
        public static void LogError(Exception ex)
        {
            LogError(ex.Message, ex);
        }
        
        /// <summary>
        /// تسجيل خطأ مع رسالة مخصصة
        /// </summary>
        public static void LogError(string message, Exception ex = null)
        {
            lock (lockObject)
            {
                try
                {
                    string logEntry = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] ERROR: {message}";
                    
                    if (ex != null)
                    {
                        logEntry += $"\nException: {ex.GetType().Name}";
                        logEntry += $"\nMessage: {ex.Message}";
                        logEntry += $"\nStackTrace: {ex.StackTrace}";
                        
                        if (ex.InnerException != null)
                        {
                            logEntry += $"\nInner Exception: {ex.InnerException.Message}";
                        }
                    }
                    
                    logEntry += "\n" + new string('-', 80) + "\n";
                    
                    File.AppendAllText(logFile, logEntry);
                }
                catch
                {
                    // تجاهل أخطاء التسجيل
                }
            }
        }
        
        /// <summary>
        /// تسجيل معلومة
        /// </summary>
        public static void LogInfo(string message)
        {
            lock (lockObject)
            {
                try
                {
                    string logEntry = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] INFO: {message}\n";
                    File.AppendAllText(logFile, logEntry);
                }
                catch
                {
                    // تجاهل أخطاء التسجيل
                }
            }
        }
        
        /// <summary>
        /// تسجيل تحذير
        /// </summary>
        public static void LogWarning(string message)
        {
            lock (lockObject)
            {
                try
                {
                    string logEntry = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] WARNING: {message}\n";
                    File.AppendAllText(logFile, logEntry);
                }
                catch
                {
                    // تجاهل أخطاء التسجيل
                }
            }
        }
        
        /// <summary>
        /// مسح ملف السجل
        /// </summary>
        public static void ClearLog()
        {
            lock (lockObject)
            {
                try
                {
                    if (File.Exists(logFile))
                    {
                        File.Delete(logFile);
                    }
                }
                catch
                {
                    // تجاهل أخطاء المسح
                }
            }
        }
        
        /// <summary>
        /// الحصول على محتوى السجل
        /// </summary>
        public static string GetLog()
        {
            lock (lockObject)
            {
                try
                {
                    if (File.Exists(logFile))
                    {
                        return File.ReadAllText(logFile);
                    }
                    return string.Empty;
                }
                catch
                {
                    return string.Empty;
                }
            }
        }
    }
}
