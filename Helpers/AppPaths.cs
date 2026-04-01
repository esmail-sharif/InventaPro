using System;
using System.IO;

namespace InventaPro.Helpers
{
    /// <summary>
    /// مركز إدارة مسارات التطبيق — البيانات منفصلة عن ملفات البرنامج.
    /// الهيكل: D:\InventaPro\App\  D:\InventaPro\Data\  D:\InventaPro\Backup\  ...
    /// </summary>
    public static class AppPaths
    {
        // جذر التطبيق = المجلد الأب لمجلد App (أي D:\InventaPro\)
        private static readonly string _root = GetRootFolder();

        private static string GetRootFolder()
        {
            // exe يكون في App\ → نصعد مستوى واحد
            string exeDir = AppDomain.CurrentDomain.BaseDirectory.TrimEnd('\\', '/');
            string parent  = Path.GetDirectoryName(exeDir);
            // إذا كان الـ exe مباشرة في الجذر (تطوير) نستخدمه كجذر
            return string.IsNullOrEmpty(parent) ? exeDir : parent;
        }

        public static string Root       => _root;
        public static string DataFolder => Path.Combine(_root, "Data");
        public static string BackupFolder => Path.Combine(_root, "Backup");
        public static string LogsFolder => Path.Combine(_root, "Logs");
        public static string UpdateFolder => Path.Combine(_root, "Update");
        public static string LicenseFile  => Path.Combine(_root, "license.dat");
        public static string DatabaseFile => Path.Combine(DataFolder, "INVENTAPRO.FDB");

        /// <summary>إنشاء جميع المجلدات المطلوبة عند أول تشغيل.</summary>
        public static void EnsureDirectories()
        {
            foreach (var dir in new[] { DataFolder, BackupFolder, LogsFolder, UpdateFolder })
            {
                if (!Directory.Exists(dir))
                    Directory.CreateDirectory(dir);
            }
        }
    }
}
