using System;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using FirebirdSql.Data.FirebirdClient;

namespace InventaPro.Helpers
{
    /// <summary>
    /// إدارة النسخ الاحتياطية — يستخدم AppPaths للمسارات.
    /// يحتفظ بآخر 10 نسخ فقط، اسم كل نسخة: Backup_yyyy_MM_dd.fdb
    /// </summary>
    public static class BackupManager
    {
        private const int MaxBackups = 10;
        private static System.Threading.Timer _autoTimer;

        // ─── المسارات ────────────────────────────────────────────────────────
        public static string GetBackupFolder() => AppPaths.BackupFolder;

        private static string GetDbPath() => AppPaths.DatabaseFile;

        // ─── إنشاء نسخة احتياطية ─────────────────────────────────────────────
        public static bool CreateBackup(out string message)
        {
            try
            {
                string dbPath = GetDbPath();
                if (!File.Exists(dbPath))
                { message = "قاعدة البيانات غير موجودة."; return false; }

                Directory.CreateDirectory(AppPaths.BackupFolder);

                string date       = DateTime.Now.ToString("yyyy_MM_dd");
                string backupName = $"Backup_{date}.fdb";
                string backupPath = Path.Combine(AppPaths.BackupFolder, backupName);

                // إغلاق الاتصالات قبل النسخ
                FbConnection.ClearAllPools();
                GC.Collect();
                GC.WaitForPendingFinalizers();

                File.Copy(dbPath, backupPath, overwrite: true);

                KeepLastN(MaxBackups);
                LogBackup($"نسخة احتياطية ناجحة: {backupName}");

                message = $"✅ تم إنشاء النسخة الاحتياطية:\n{backupPath}";
                return true;
            }
            catch (Exception ex)
            {
                message = $"❌ خطأ في النسخ الاحتياطي:\n{ex.Message}";
                return false;
            }
        }

        // ─── استعادة نسخة ────────────────────────────────────────────────────
        public static bool RestoreBackup(string backupFilePath, out string message)
        {
            try
            {
                if (!File.Exists(backupFilePath))
                { message = "ملف النسخة الاحتياطية غير موجود."; return false; }

                if (MessageBox.Show(
                    $"تحذير: سيتم استبدال قاعدة البيانات الحالية بـ:\n{Path.GetFileName(backupFilePath)}\n\nهل أنت متأكد؟",
                    "تأكيد الاستعادة", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                { message = "تم إلغاء الاستعادة."; return false; }

                string dbPath = GetDbPath();

                // إغلاق كل الاتصالات وتحرير الملف
                FbConnection.ClearAllPools();
                GC.Collect();
                GC.WaitForPendingFinalizers();
                System.Threading.Thread.Sleep(500); // انتظار تحرير الملف

                // نسخة احتياطية مؤقتة قبل الاستعادة
                string temp = dbPath + ".bak_restore";
                if (File.Exists(dbPath))
                    File.Copy(dbPath, temp, overwrite: true);

                try
                {
                    File.Copy(backupFilePath, dbPath, overwrite: true);
                    if (File.Exists(temp)) File.Delete(temp);
                    LogBackup($"استعادة ناجحة من: {Path.GetFileName(backupFilePath)}");
                    message = $"✅ تمت الاستعادة بنجاح من:\n{Path.GetFileName(backupFilePath)}";
                    return true;
                }
                catch (Exception copyEx)
                {
                    // استرجاع النسخة الأصلية عند الفشل
                    if (File.Exists(temp))
                    {
                        try { File.Copy(temp, dbPath, overwrite: true); File.Delete(temp); } catch { }
                    }
                    throw new Exception($"فشل نسخ الملف: {copyEx.Message}", copyEx);
                }
            }
            catch (Exception ex)
            {
                message = $"❌ خطأ في الاستعادة:\n{ex.Message}";
                return false;
            }
        }

        // ─── نسخة عند الإغلاق ────────────────────────────────────────────────
        public static void BackupOnExit()
        {
            try
            {
                string dbPath = GetDbPath();
                if (!File.Exists(dbPath)) return;

                Directory.CreateDirectory(AppPaths.BackupFolder);
                string date       = DateTime.Now.ToString("yyyy_MM_dd");
                string backupPath = Path.Combine(AppPaths.BackupFolder, $"Backup_{date}.fdb");

                FbConnection.ClearAllPools();
                File.Copy(dbPath, backupPath, overwrite: true);
                KeepLastN(MaxBackups);
                LogBackup($"نسخة عند الإغلاق: Backup_{date}.fdb");
            }
            catch { /* لا نوقف الإغلاق */ }
        }

        // ─── النسخ التلقائي اليومي ───────────────────────────────────────────
        public static void StartAutoBackup()
        {
            StopAutoBackup();
            // أول نسخة بعد 10 دقائق، ثم كل 24 ساعة
            _autoTimer = new System.Threading.Timer(_ =>
            {
                string msg;
                CreateBackup(out msg);
            }, null, TimeSpan.FromMinutes(10), TimeSpan.FromHours(24));
        }

        public static void StopAutoBackup()
        {
            _autoTimer?.Dispose();
            _autoTimer = null;
        }

        // ─── معلومات ─────────────────────────────────────────────────────────
        public static string[] GetAvailableBackups()
        {
            try
            {
                if (!Directory.Exists(AppPaths.BackupFolder)) return new string[0];
                return Directory.GetFiles(AppPaths.BackupFolder, "Backup_*.fdb")
                    .OrderByDescending(f => f).ToArray();
            }
            catch { return new string[0]; }
        }

        public static DateTime? GetLastBackupDate()
        {
            var backups = GetAvailableBackups();
            if (backups.Length == 0) return null;
            return File.GetLastWriteTime(backups[0]);
        }

        public static bool ShouldRemindBackup(int maxDaysOld = 7)
        {
            var last = GetLastBackupDate();
            return !last.HasValue || (DateTime.Now - last.Value).TotalDays > maxDaysOld;
        }

        public static string GetDatabaseSize()
        {
            try
            {
                var fi = new FileInfo(GetDbPath());
                if (!fi.Exists) return "غير موجود";
                long b = fi.Length;
                if (b < 1024) return $"{b} B";
                if (b < 1024 * 1024) return $"{b / 1024.0:F1} KB";
                return $"{b / (1024.0 * 1024):F1} MB";
            }
            catch { return "غير معروف"; }
        }

        public static void VerifyLastBackupSanityAndLog()
        {
            try
            {
                var last = GetLastBackupDate();
                string status = last.HasValue
                    ? $"آخر نسخة: {last.Value:yyyy-MM-dd HH:mm}"
                    : "لا توجد نسخ احتياطية";
                LogBackup($"فحص عند التشغيل — {status}");
            }
            catch { }
        }

        // ─── مساعدات ─────────────────────────────────────────────────────────
        private static void KeepLastN(int n)
        {
            var files = Directory.GetFiles(AppPaths.BackupFolder, "Backup_*.fdb")
                .OrderByDescending(f => f).ToArray();
            for (int i = n; i < files.Length; i++)
                try { File.Delete(files[i]); } catch { }
        }

        private static void LogBackup(string msg)
        {
            try
            {
                Directory.CreateDirectory(AppPaths.LogsFolder);
                string logFile = Path.Combine(AppPaths.LogsFolder, "BackupLog.txt");
                File.AppendAllText(logFile, $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {msg}\n");
            }
            catch { }
        }
    }
}
