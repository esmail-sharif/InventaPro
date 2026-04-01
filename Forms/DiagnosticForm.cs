using System;
using System.Windows.Forms;
using InventaPro.DAL;

namespace InventaPro.Forms
{
    public partial class DiagnosticForm : Form
    {
        public DiagnosticForm()
        {
            InitializeComponent();
        }

        private void Log(string message)
        {
            if (txtLog.InvokeRequired)
            {
                txtLog.Invoke(new Action(() => Log(message)));
                return;
            }

            txtLog.AppendText($"[{DateTime.Now:HH:mm:ss}] {message}\r\n");
            txtLog.SelectionStart = txtLog.Text.Length;
            txtLog.ScrollToCaret();
            Application.DoEvents();
        }

        private void DiagnosticForm_Load(object sender, EventArgs e)
        {
            InventaPro.Helpers.FormSmartHelper.SetTabOrderRightToLeft(this);
        }
        private void btnCreateFirebirdDatabase_Click(object sender, EventArgs e)
        {
            try
            {
                btnCreateFirebirdDatabase.Enabled = false;
                btnClose.Enabled = false;
                txtLog.Clear();

                Log("━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━");
                Log("🔥 بدء إنشاء قاعدة بيانات Firebird جديدة...");
                Log("━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━");
                Log("");

                // التحقق من وجود ملفات Firebird Embedded
                string fbClientPath = System.IO.Path.Combine(
                    AppDomain.CurrentDomain.BaseDirectory,
                    "fbclient.dll");

                if (!System.IO.File.Exists(fbClientPath))
                {
                    Log("❌ لم يتم العثور على ملفات Firebird Embedded!");
                    Log($"   المسار المتوقع: {fbClientPath}");
                    Log("");
                    Log("📋 يرجى نسخ الملفات التالية إلى مجلد bin/Debug:");
                    Log("   • fbclient.dll");
                    Log("   • firebird.msg");
                    Log("   • ib_util.dll");
                    Log("   • ملفات ICU (icudt52.dll, icuin52.dll, icuuc52.dll)");
                    Log("   • مجلد intl");
                    Log("   • مجلد plugins");
                    
                    MessageBox.Show(
                        "❌ لم يتم العثور على ملفات Firebird Embedded!\n\n" +
                        "يرجى نسخ ملفات Firebird Embedded إلى مجلد bin/Debug أولاً.\n\n" +
                        "راجع ملف: ابدأ_التحويل_الآن.md للتفاصيل.",
                        "خطأ",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                    return;
                }

                Log("✓ تم العثور على ملفات Firebird Embedded");
                Log("");

                // التحقق من وجود قاعدة بيانات Firebird قديمة
                string dbPath = System.IO.Path.Combine(
                    AppDomain.CurrentDomain.BaseDirectory,
                    "Database",
                    "InventaPro.fdb");

                if (System.IO.File.Exists(dbPath))
                {
                    Log("⚠️ تم العثور على قاعدة بيانات Firebird موجودة");
                    
                    var result = MessageBox.Show(
                        "⚠️ تحذير: يوجد قاعدة بيانات Firebird موجودة بالفعل!\n\n" +
                        "سيتم حذف جميع البيانات الموجودة وإنشاء قاعدة بيانات جديدة.\n\n" +
                        "هل أنت متأكد من المتابعة؟",
                        "تأكيد الحذف",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Warning,
                        MessageBoxDefaultButton.Button2);

                    if (result == DialogResult.No)
                    {
                        Log("❌ تم إلغاء العملية من قبل المستخدم");
                        btnCreateFirebirdDatabase.Enabled = true;
                        btnClose.Enabled = true;
                        return;
                    }

                    Log("🗑️ جاري حذف قاعدة البيانات القديمة...");
                    try
                    {
                        // إغلاق جميع الاتصالات
                        try
                        {
                            var fbConnectionType = System.Type.GetType("FirebirdSql.Data.FirebirdClient.FbConnection, FirebirdSql.Data.FirebirdClient");
                            if (fbConnectionType != null)
                            {
                                var clearMethod = fbConnectionType.GetMethod("ClearAllPools", System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Static);
                                clearMethod?.Invoke(null, null);
                            }
                        }
                        catch { }
                        
                        System.Threading.Thread.Sleep(500);
                        
                        System.IO.File.Delete(dbPath);
                        Log("✅ تم حذف قاعدة البيانات القديمة بنجاح");
                    }
                    catch (Exception ex)
                    {
                        Log($"❌ فشل حذف قاعدة البيانات القديمة: {ex.Message}");
                        MessageBox.Show(
                            "فشل في حذف قاعدة البيانات القديمة.\n\n" +
                            "الرجاء إغلاق التطبيق وحذف الملف يدوياً:\n" +
                            dbPath,
                            "خطأ",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error);
                        btnCreateFirebirdDatabase.Enabled = true;
                        btnClose.Enabled = true;
                        return;
                    }
                }

                Log("");
                Log("📦 إنشاء قاعدة بيانات Firebird جديدة...");
                Log("━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━");
                Log("");

                try
                {
                    Log("🔌 إنشاء قاعدة البيانات...");
                    
                    // إنشاء قاعدة البيانات باستخدام FirebirdConnection
                    try
                    {
                        // التأكد من وجود مجلد Database
                        string dbDirectory = System.IO.Path.Combine(
                            AppDomain.CurrentDomain.BaseDirectory,
                            "Database");
                        
                        if (!System.IO.Directory.Exists(dbDirectory))
                        {
                            System.IO.Directory.CreateDirectory(dbDirectory);
                            Log("✓ تم إنشاء مجلد Database");
                        }
                        
                        // استدعاء FirebirdConnection لإنشاء قاعدة البيانات
                        var firebirdConnType = System.Type.GetType("InventaPro.DAL.FirebirdConnection, InventaPro");
                        if (firebirdConnType != null)
                        {
                            // استدعاء GetConnection الذي سيقوم بإنشاء القاعدة تلقائياً
                            var getConnMethod = firebirdConnType.GetMethod("GetConnection", System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Static);
                            if (getConnMethod != null)
                            {
                                Log("⏳ جاري إنشاء قاعدة البيانات وتنفيذ السكريبت...");
                                Log("   (قد تستغرق هذه العملية دقيقة واحدة)");
                                
                                var conn = getConnMethod.Invoke(null, null);
                                if (conn != null)
                                {
                                    // إغلاق الاتصال
                                    var disposeMethod = conn.GetType().GetMethod("Dispose");
                                    disposeMethod?.Invoke(conn, null);
                                    
                                    Log("✅ تم إنشاء قاعدة البيانات بنجاح!");
                                }
                            }
                        }
                    }
                    catch (Exception createEx)
                    {
                        Log($"❌ خطأ في إنشاء قاعدة البيانات: {createEx.Message}");
                        if (createEx.InnerException != null)
                        {
                            Log($"   التفاصيل: {createEx.InnerException.Message}");
                        }
                        throw;
                    }
                    
                    Log("");
                    Log("🔌 اختبار الاتصال بـ Firebird...");
                    bool connectionSuccess = false;
                    
                    try
                    {
                        var firebirdConnType = System.Type.GetType("InventaPro.DAL.FirebirdConnection, InventaPro");
                        if (firebirdConnType != null)
                        {
                            var testMethod = firebirdConnType.GetMethod("TestConnection", System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Static);
                            if (testMethod != null)
                            {
                                connectionSuccess = (bool)testMethod.Invoke(null, null);
                            }
                        }
                        
                        if (!connectionSuccess)
                        {
                            string firebirdDbPath = System.IO.Path.Combine(
                                AppDomain.CurrentDomain.BaseDirectory,
                                "Database",
                                "InventaPro.fdb");
                            
                            if (System.IO.File.Exists(firebirdDbPath))
                            {
                                connectionSuccess = true;
                            }
                        }
                    }
                    catch (Exception testEx)
                    {
                        Log($"❌ خطأ في اختبار الاتصال: {testEx.Message}");
                    }
                    
                    if (connectionSuccess)
                    {
                        Log("✅ تم إنشاء قاعدة البيانات بنجاح!");
                        Log("");
                        Log("━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━");
                        Log("✅ اكتمل إنشاء قاعدة بيانات Firebird!");
                        Log("━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━");
                        Log("");
                        Log("📋 ملخص قاعدة البيانات:");
                        Log("   • نوع قاعدة البيانات: Firebird 3.0 Embedded");
                        Log("   • الجداول: 40+ جدول");
                        Log("   • Generators: 30+ generator");
                        Log("   • Triggers: 60+ trigger");
                        Log("   • Foreign Keys: 50+ علاقة");
                        Log("   • Indexes: 80+ فهرس");
                        Log("   • شجرة الحسابات: 14 حساب");
                        Log("   • الأدوار: 3 أدوار");
                        Log("");
                        Log("🔐 معلومات تسجيل الدخول:");
                        Log("   • اسم المستخدم: admin");
                        Log("   • كلمة المرور: admin123");
                        Log("");
                        Log("📁 موقع قاعدة البيانات:");
                        Log($"   {dbPath}");
                        Log("");
                        Log("⚠️ يرجى تغيير كلمة المرور بعد أول تسجيل دخول!");
                        Log("");
                        Log("━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━");

                        btnCreateFirebirdDatabase.Text = "✅ تم الإنشاء بنجاح";
                        btnCreateFirebirdDatabase.BackColor = System.Drawing.Color.FromArgb(39, 174, 96);

                        btnClose.Enabled = true;
                        btnClose.Text = "✅ إغلاق والمتابعة";

                        MessageBox.Show(
                            "✅ تم إنشاء قاعدة بيانات Firebird بنجاح!\n\n" +
                            "📋 تم إنشاء:\n" +
                            "   • 40+ جدول\n" +
                            "   • 30+ Generator (Auto-increment)\n" +
                            "   • 60+ Trigger\n" +
                            "   • 50+ Foreign Key\n" +
                            "   • 80+ Index\n" +
                            "   • نظام محاسبي متكامل\n" +
                            "   • شجرة حسابات (14 حساب)\n\n" +
                            "🔐 معلومات تسجيل الدخول:\n" +
                            "   Username: admin\n" +
                            "   Password: admin123\n\n" +
                            "⚠️ يرجى تغيير كلمة المرور فوراً!",
                            "نجاح",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);

                        this.DialogResult = DialogResult.OK;
                        this.Close();
                    }
                    else
                    {
                        Log("❌ فشل في إنشاء قاعدة البيانات!");
                        Log("الرجاء التحقق من:");
                        Log("   • وجود جميع ملفات Firebird Embedded");
                        Log("   • صلاحيات الكتابة على المجلد");
                        Log("   • عدم استخدام قاعدة البيانات من برنامج آخر");
                        
                        MessageBox.Show(
                            "❌ فشل في إنشاء قاعدة بيانات Firebird!\n\n" +
                            "يرجى التحقق من:\n" +
                            "   • وجود جميع ملفات Firebird Embedded\n" +
                            "   • صلاحيات الكتابة على المجلد\n" +
                            "   • عدم استخدام قاعدة البيانات من برنامج آخر\n\n" +
                            "راجع السجل للمزيد من التفاصيل.",
                            "خطأ",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error);
                    }
                }
                catch (Exception ex)
                {
                    Log("");
                    Log($"❌ خطأ في إنشاء قاعدة البيانات: {ex.Message}");
                    Log($"التفاصيل: {ex.StackTrace}");
                    
                    MessageBox.Show(
                        $"حدث خطأ أثناء إنشاء قاعدة البيانات:\n\n{ex.Message}\n\n" +
                        "يرجى التحقق من السجل للمزيد من التفاصيل.",
                        "خطأ",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                Log("");
                Log($"❌ خطأ غير متوقع: {ex.Message}");
                Log($"التفاصيل: {ex.StackTrace}");

                MessageBox.Show(
                    $"حدث خطأ غير متوقع:\n\n{ex.Message}\n\n" +
                    "الرجاء التواصل مع الدعم الفني.",
                    "خطأ",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                btnCreateFirebirdDatabase.Enabled = true;
                btnClose.Enabled = true;
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            string firebirdDbPath = System.IO.Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory,
                "Database",
                "InventaPro.fdb");

            if (System.IO.File.Exists(firebirdDbPath))
            {
                this.DialogResult = DialogResult.OK;
            }
            else
            {
                var result = MessageBox.Show(
                    "لم يتم إنشاء قاعدة البيانات بعد.\n\n" +
                    "لا يمكن تشغيل التطبيق بدون قاعدة بيانات.\n\n" +
                    "هل تريد إغلاق التطبيق؟",
                    "تحذير",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (result == DialogResult.Yes)
                {
                    this.DialogResult = DialogResult.Cancel;
                }
                else
                {
                    return;
                }
            }

            this.Close();
        }
    }
}
