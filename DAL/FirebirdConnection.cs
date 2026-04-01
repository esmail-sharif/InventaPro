using System;
using System.Configuration;
using System.IO;
using System.Linq;
using FirebirdSql.Data.FirebirdClient;
using InventaPro.Helpers;

namespace InventaPro.DAL
{
    /// <summary>
    /// كلاس إدارة الاتصال بقاعدة بيانات Firebird Embedded
    /// </summary>
    public class FirebirdConnection
    {
        private static string connectionString;
        private static readonly object lockObject = new object();

        public static string ConnectionString
        {
            get
            {
                if (string.IsNullOrEmpty(connectionString))
                {
                    lock (lockObject)
                    {
                        if (string.IsNullOrEmpty(connectionString))
                        {
                            // المسار الجديد: D:\InventaPro\Data\INVENTAPRO.FDB
                            string dbPath = AppPaths.DatabaseFile;

                            var builder = new FbConnectionStringBuilder
                            {
                                Database         = dbPath,
                                ServerType       = FbServerType.Embedded,
                                UserID           = "SYSDBA",
                                Password         = "masterkey",
                                Charset          = "UTF8",
                                Pooling          = true,
                                ConnectionLifeTime = 30,
                                MinPoolSize      = 0,
                                MaxPoolSize      = 50,
                                PacketSize       = 8192,
                                Dialect          = 3
                            };
                            connectionString = builder.ToString();
                        }
                    }
                }
                return connectionString;
            }
            set { connectionString = value; }
        }

        /// <summary>
        /// الحصول على اتصال جديد بقاعدة البيانات
        /// </summary>
        public static FbConnection GetConnection()
        {
            EnsureDatabaseExists();
            DatabaseConnection.FixMetadata();
            return new FbConnection(ConnectionString);
        }

        /// <summary>
        /// الحصول على نص الاتصال
        /// </summary>
        public static string GetConnectionString()
        {
            return ConnectionString;
        }

        /// <summary>
        /// اختبار الاتصال بقاعدة البيانات
        /// </summary>
        public static bool TestConnection()
        {
            try
            {
                using (FbConnection conn = GetConnection())
                {
                    conn.Open();
                    return conn.State == System.Data.ConnectionState.Open;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"خطأ في اختبار الاتصال: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// استدعاء عام لإنشاء قاعدة البيانات إن لم تكن موجودة — يُستدعى من Program.cs قبل أي BLL/DAL.
        /// </summary>
        public static void EnsureDatabaseCreation()
        {
            EnsureDatabaseExists();
        }

        private static void EnsureDatabaseExists()
        {
            // إنشاء المجلدات عند أول تشغيل
            AppPaths.EnsureDirectories();

            string dbPath = AppPaths.DatabaseFile;

            if (!File.Exists(dbPath))
            {
                System.Windows.Forms.MessageBox.Show(
                    "مرحباً بك في InventaPro!\n\nسيتم إنشاء قاعدة بيانات جديدة.",
                    "إعداد قاعدة البيانات",
                    System.Windows.Forms.MessageBoxButtons.OK,
                    System.Windows.Forms.MessageBoxIcon.Information);
                try { CreateNewDatabase(dbPath); }
                catch (Exception ex) { throw new Exception($"فشل إنشاء قاعدة البيانات: {ex.Message}", ex); }
            }
        }

        /// <summary>
        /// إنشاء قاعدة بيانات Firebird جديدة
        /// </summary>
        private static void CreateNewDatabase(string dbPath)
        {
            // إعداد نص الاتصال لإنشاء قاعدة البيانات
            var builder = new FbConnectionStringBuilder
            {
                Database = dbPath,
                ServerType = FbServerType.Embedded,
                UserID = "SYSDBA",
                Password = "masterkey",
                Charset = "UTF8",
                Dialect = 3
            };

            // إنشاء قاعدة البيانات
            FbConnection.CreateDatabase(builder.ToString(), overwrite: false);

            // تنفيذ سكريبت إنشاء الجداول
            string scriptPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Database", "FirebirdDatabaseSchema.sql");
            
            if (File.Exists(scriptPath))
            {
                ExecuteSqlScript(scriptPath, builder.ToString());
            }
            else
            {
                throw new FileNotFoundException(
                    "لم يتم العثور على ملف السكريبت: FirebirdDatabaseSchema.sql\n" +
                    "يرجى التأكد من وجود الملف في مجلد Database",
                    scriptPath);
            }
        }

        /// <summary>
        /// تنفيذ سكريبت SQL من ملف
        /// </summary>
        private static void ExecuteSqlScript(string scriptPath, string connectionString)
        {
            try
            {
                string script = File.ReadAllText(scriptPath);
                
                using (FbConnection conn = new FbConnection(connectionString))
                {
                    conn.Open();

                    // تقسيم السكريبت إلى أوامر منفصلة
                    string[] commands = SplitSqlScript(script);
                    
                    System.Diagnostics.Debug.WriteLine($"عدد الأوامر المقسمة: {commands.Length}");
                    
                    // حفظ الأوامر في ملف للفحص
                    string debugPath = Path.Combine(Path.GetDirectoryName(scriptPath), "commands_debug.txt");
                    File.WriteAllLines(debugPath, commands.Select((cmd, idx) => $"=== الأمر {idx + 1} ===\n{cmd}\n"));

                    // تنفيذ الأوامر بدون Transaction لأوامر DDL
                    // Firebird يقوم بعمل auto-commit لأوامر DDL
                    int commandIndex = 0;
                    foreach (string commandText in commands)
                    {
                        if (!string.IsNullOrWhiteSpace(commandText))
                        {
                            try
                            {
                                System.Diagnostics.Debug.WriteLine($"تنفيذ الأمر {commandIndex + 1}: {commandText.Substring(0, Math.Min(50, commandText.Length))}...");
                                
                                using (FbCommand cmd = new FbCommand(commandText, conn))
                                {
                                    cmd.CommandTimeout = 120;
                                    cmd.ExecuteNonQuery();
                                }
                                commandIndex++;
                            }
                            catch (Exception cmdEx)
                            {
                                // عرض الأمر الذي سبب المشكلة
                                string preview = commandText.Length > 200 
                                    ? commandText.Substring(0, 200) + "..." 
                                    : commandText;
                                throw new Exception(
                                    $"خطأ في تنفيذ الأمر رقم {commandIndex + 1}:\n" +
                                    $"الأمر: {preview}\n" +
                                    $"الخطأ: {cmdEx.Message}", 
                                    cmdEx);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"خطأ في تنفيذ السكريبت: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// تقسيم سكريبت SQL إلى أوامر منفصلة
        /// </summary>
        private static string[] SplitSqlScript(string script)
        {
            var commands = new System.Collections.Generic.List<string>();
            var currentCommand = new System.Text.StringBuilder();
            bool inBlockComment = false;
            int beginCount = 0;
            int endCount = 0;

            string[] lines = script.Split(new[] { '\r', '\n' }, StringSplitOptions.None);

            foreach (string line in lines)
            {
                string trimmedLine = line.Trim();
                
                // تخطي الأسطر الفارغة
                if (string.IsNullOrWhiteSpace(trimmedLine))
                    continue;

                // تخطي SET TERM (غير مدعوم في ADO.NET)
                if (trimmedLine.StartsWith("SET TERM", StringComparison.OrdinalIgnoreCase))
                    continue;

                // معالجة COMMIT
                if (trimmedLine.Equals("COMMIT", StringComparison.OrdinalIgnoreCase) ||
                    trimmedLine.Equals("COMMIT;", StringComparison.OrdinalIgnoreCase))
                {
                    if (currentCommand.Length > 0)
                    {
                        string cmd = currentCommand.ToString().Trim();
                        if (!string.IsNullOrWhiteSpace(cmd))
                        {
                            commands.Add(cmd);
                        }
                        currentCommand.Clear();
                        beginCount = 0;
                        endCount = 0;
                    }
                    continue;
                }

                // تخطي التعليقات السطرية
                if (trimmedLine.StartsWith("--"))
                    continue;

                // تخطي التعليقات الكتلية
                if (trimmedLine.StartsWith("/*"))
                {
                    inBlockComment = true;
                }
                if (inBlockComment)
                {
                    if (trimmedLine.EndsWith("*/"))
                    {
                        inBlockComment = false;
                    }
                    continue;
                }

                // إضافة السطر للأمر الحالي
                currentCommand.AppendLine(line);

                // حساب BEGIN و END
                beginCount += System.Text.RegularExpressions.Regex.Matches(trimmedLine, @"\bBEGIN\b", System.Text.RegularExpressions.RegexOptions.IgnoreCase).Count;
                
                // التحقق من END; أو END (بدون فاصلة منقوطة)
                if (System.Text.RegularExpressions.Regex.IsMatch(trimmedLine, @"\bEND\s*;?\s*$", System.Text.RegularExpressions.RegexOptions.IgnoreCase))
                {
                    endCount++;
                }

                // التحقق من نهاية الأمر
                if (trimmedLine.EndsWith(";"))
                {
                    // إذا كنا داخل BEGIN...END block، لا نقطع الأمر
                    if (beginCount > 0 && beginCount > endCount)
                    {
                        // لا نزال داخل block، استمر
                        continue;
                    }
                    
                    // انتهى الأمر
                    string cmd = currentCommand.ToString().Trim();
                    
                    // إزالة ; المكرر إذا وجد
                    while (cmd.EndsWith(";;"))
                    {
                        cmd = cmd.Substring(0, cmd.Length - 1);
                    }
                    
                    if (!string.IsNullOrWhiteSpace(cmd))
                    {
                        commands.Add(cmd);
                    }
                    
                    currentCommand.Clear();
                    beginCount = 0;
                    endCount = 0;
                }
            }

            // إضافة آخر أمر إذا كان موجوداً
            if (currentCommand.Length > 0)
            {
                string cmd = currentCommand.ToString().Trim();
                if (!string.IsNullOrWhiteSpace(cmd))
                {
                    commands.Add(cmd);
                }
            }

            return commands.ToArray();
        }

        public static bool BackupDatabase(string backupPath)
        {
            try
            {
                string dbPath = AppPaths.DatabaseFile;
                if (!File.Exists(dbPath)) return false;
                File.Copy(dbPath, backupPath, true);
                return true;
            }
            catch { return false; }
        }

        public static bool RestoreDatabase(string backupPath)
        {
            try
            {
                string dbPath = AppPaths.DatabaseFile;
                if (!File.Exists(backupPath)) return false;
                FbConnection.ClearAllPools();
                File.Copy(backupPath, dbPath, true);
                return true;
            }
            catch { return false; }
        }

        /// <summary>
        /// تحسين قاعدة البيانات (Sweep)
        /// </summary>
        public static void OptimizeDatabase()
        {
            try
            {
                using (FbConnection conn = GetConnection())
                {
                    conn.Open();
                    using (FbCommand cmd = new FbCommand("DELETE FROM RDB$DATABASE WHERE 1=0", conn))
                    {
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"خطأ في التحسين: {ex.Message}");
            }
        }
    }
}
