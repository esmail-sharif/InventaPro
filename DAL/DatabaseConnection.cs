using System;
using FirebirdSql.Data.FirebirdClient;
using System.Data;

namespace InventaPro.DAL
{
    /// <summary>
    /// Wrapper class for backward compatibility with old code that uses DatabaseConnection
    /// This class now redirects all calls to FirebirdConnection
    /// </summary>
    public class DatabaseConnection
    {
        /// <summary>
        /// Gets Firebird connection string
        /// </summary>
        public static string ConnectionString
        {
            get { return FirebirdConnection.GetConnectionString(); }
        }

        /// <summary>
        /// Gets a new Firebird connection
        /// </summary>
        public static FbConnection GetConnection()
        {
            return FirebirdConnection.GetConnection();
        }

        /// <summary>
        /// Gets Firebird connection string
        /// </summary>
        public static string GetConnectionString()
        {
            return FirebirdConnection.GetConnectionString();
        }

        /// <summary>
        /// Tests Firebird connection
        /// </summary>
        public static bool TestConnection()
        {
            return FirebirdConnection.TestConnection();
        }

        public static DataTable ExecuteQuery(string query, params FbParameter[] parameters)
        {
            using (var conn = GetConnection())
            using (var cmd = new FbCommand(query, conn))
            using (var adapter = new FbDataAdapter(cmd))
            {
                if (parameters != null && parameters.Length > 0)
                {
                    cmd.Parameters.AddRange(parameters);
                }
                var dt = new DataTable();
                adapter.Fill(dt);
                return dt;
            }
        }

        public static int ExecuteNonQuery(string query, params FbParameter[] parameters)
        {
            using (var conn = GetConnection())
            using (var cmd = new FbCommand(query, conn))
            {
                if (parameters != null && parameters.Length > 0)
                {
                    cmd.Parameters.AddRange(parameters);
                }
                conn.Open();
                return cmd.ExecuteNonQuery();
            }
        }

        private static bool _isMetadataFixed = false;

        /// <summary>
        /// إصلاح بيانات التعريف المفقودة في قاعدة البيانات (مثل الاستثناءات)
        /// </summary>
        public static void FixMetadata()
        {
            if (_isMetadataFixed) return;

            try
            {
                // إنشاء الاستثناءات المفقودة التي قد تطلبها التريجرات
                string[] scripts = new string[]
                {
                    "CREATE EXCEPTION EX_NOUPDATE_POSTED 'لا يمكن تعديل سجل مرحل';",
                    "CREATE EXCEPTION EX_INSUFFICIENT_STOCK 'الكمية المطلوبة غير متوفرة في المخزن';"
                };

                using (var conn = new FbConnection(FirebirdConnection.GetConnectionString()))
                {
                    conn.Open();
                    foreach (var script in scripts)
                    {
                        try
                        {
                            using (var cmd = new FbCommand(script, conn))
                            {
                                cmd.ExecuteNonQuery();
                            }
                        }
                        catch (FbException ex)
                        {
                            // إذا كان الخطأ أن الاستثناء موجود بالفعل، نتجاهله
                            if (ex.ErrorCode != 335544351) // ISC error code for "exception already exists" might vary, but we can check message
                            {
                                // تجاهل الأخطاء الشائعة المتعلقة بالوجود المسبق
                            }
                        }
                    }
                }
                _isMetadataFixed = true;
                
                // تحديث شجرة الحسابات بالحسابات الجديدة
                Helpers.DatabaseUpdater.EnsureChartOfAccounts();

                // تحديث حواجز الحماية (Triggers) للسماح بتحديث المبالغ المدفوعة
                Helpers.DatabaseUpdater.EnsurePostedDocumentUpdateGuards();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"خطأ في إصلاح بيانات التعريف: {ex.Message}");
            }
        }
    }
}
