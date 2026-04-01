using System;
using System.Collections.Generic;
using System.Windows.Forms;
using InventaPro.Forms;
using InventaPro.Helpers;
using InventaPro.BLL;
using System.Threading;
using InventaPro.DAL;
using InventaPro.Core.DependencyInjection;

namespace InventaPro
{
    internal static class Program
    {
        private static readonly HashSet<IntPtr> _formsInitialized = new HashSet<IntPtr>();
        private static System.Threading.Timer _maintenanceTimer;
        /// <summary>تسجيل وحدات DAL و BLL للحقن (يمكن استدعاء ServiceContainer.Resolve&lt;ISaleDAL&gt; أو Resolve&lt;SaleBLL&gt;).</summary>
        private static void RegisterServices()
        {
            ServiceContainer.RegisterSingleton<IAccountingDAL, AccountingDAL>();
            ServiceContainer.RegisterSingleton<ISaleDAL, SaleDAL>();
            ServiceContainer.RegisterSingleton<IPurchaseDAL, PurchaseDAL>();
            ServiceContainer.RegisterSingleton<IProductDAL, ProductDAL>();

            ServiceContainer.RegisterInstance(new AccountingBLL(ServiceContainer.Resolve<IAccountingDAL>()));
            ServiceContainer.RegisterInstance(new ProductBLL(ServiceContainer.Resolve<IProductDAL>()));
            ServiceContainer.RegisterInstance(new SaleBLL(ServiceContainer.Resolve<ISaleDAL>(), ServiceContainer.Resolve<ProductBLL>()));
            ServiceContainer.RegisterInstance(new PurchaseBLL(ServiceContainer.Resolve<IPurchaseDAL>()));
        }
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main(string[] args)
        {
            DpiHelper.EnsureInitialized();
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // ── Culture: أرقام إنجليزية + تاريخ ميلادي ──────────────────────
            var culture = new System.Globalization.CultureInfo("en-US");
            culture.NumberFormat.NumberDecimalSeparator = ".";
            culture.NumberFormat.NumberGroupSeparator   = ",";
            culture.DateTimeFormat.ShortDatePattern     = "yyyy/MM/dd";
            culture.DateTimeFormat.LongDatePattern      = "yyyy/MM/dd";
            culture.DateTimeFormat.DateSeparator        = "/";

            System.Globalization.CultureInfo.DefaultThreadCurrentCulture   = culture;
            System.Globalization.CultureInfo.DefaultThreadCurrentUICulture = culture;
            System.Threading.Thread.CurrentThread.CurrentCulture   = culture;
            System.Threading.Thread.CurrentThread.CurrentUICulture = culture;
            Application.CurrentCulture = culture;

            // تطبيق Culture + ToolTips على كل نموذج جديد عند فتحه
            Application.Idle += (s, e) =>
            {
                foreach (Form f in Application.OpenForms)
                {
                    if (f.Tag as string == "__culture_applied") continue;
                    f.Tag = "__culture_applied";
                    FormSmartHelper.ApplyEnglishCulture(f);
                    FormSmartHelper.ApplyAutoTooltips(f);
                }
            };

            UIHelper.StylingEnabled = true;

            // ── 1. إنشاء المجلدات ────────────────────────────────────────────
            AppPaths.EnsureDirectories();

            // ── 2. إنشاء قاعدة البيانات إن لم تكن موجودة ───────────────────
            bool isFirstRun = !System.IO.File.Exists(AppPaths.DatabaseFile);
            try
            {
                FirebirdConnection.EnsureDatabaseCreation();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"فشل إنشاء قاعدة البيانات:\n{ex.Message}\n\nتأكد من وجود ملف FirebirdDatabaseSchema.sql في مجلد Database.",
                    "خطأ فادح", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // ── 3. التحقق من الترخيص ────────────────────────────────────────
            var licStatus = LicenseManager.Validate();
            if (licStatus == LicenseManager.LicenseStatus.NotFound ||
                licStatus == LicenseManager.LicenseStatus.Invalid ||
                licStatus == LicenseManager.LicenseStatus.Expired)
            {
                using (var licForm = new LicenseForm())
                {
                    if (licForm.ShowDialog() != DialogResult.OK)
                    {
                        string msg = licStatus == LicenseManager.LicenseStatus.Expired
                            ? "انتهت الفترة التجريبية للبرنامج."
                            : "البرنامج غير مرخّص.";
                        MessageBox.Show($"{msg}\nMachine ID: {MachineIdHelper.GetMachineId()}\n\nتواصل مع المطوّر للحصول على كود التفعيل.",
                            "تفعيل البرنامج", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                }
            }

            if (LicenseManager.Validate() == LicenseManager.LicenseStatus.Trial)
            {
                int remaining = LicenseManager.GetRemainingTrialDays();
                MessageBox.Show($"أنت تستخدم النسخة التجريبية.\nمتبقي لديك {remaining} أيام مجانية.",
                    "تنبيه الفترة التجريبية", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

            // ── 4. إعداد المسؤول الرئيسي (أول تشغيل فقط) ───────────────────
            if (isFirstRun)
            {
                using (var firstRunForm = new InventaPro.Forms.FirstRunAdminForm())
                {
                    if (firstRunForm.ShowDialog() != DialogResult.OK)
                        return;
                }
            }

            // ── 5. تحديث قاعدة البيانات ──────────────────────────────────────
            try
            {
                DatabaseUpdater.UpdatePaymentVouchersTable();
                DatabaseUpdater.CreateSupplierBalancesTable();
                DatabaseUpdater.AddPriceCategoryToSaleDetails();
                DatabaseUpdater.AddCostProfitToSaleInvoices();
                DatabaseUpdater.EnsurePurchaseInvoicesDiscountAmount();
                DatabaseUpdater.AddSupplierIDToPurchaseReturns();
                DatabaseUpdater.EnsureAccountingChartAndGeneralLedgerView();
                DatabaseUpdater.EnsureAuditLogsTable();
                DatabaseUpdater.EnsureSystemLogsTable();
                DatabaseUpdater.EnsureFIFOLayersAndSaleDetailCost();
                DatabaseUpdater.EnsureFifoLayersIsArchived();
                DatabaseUpdater.EnsureBatchCostAdjustmentsTable();
                DatabaseUpdater.EnsureBatchCostAdjustmentsNewSalePrice();
                DatabaseUpdater.EnsureBatchCostAdjustmentsOldSalePrice();
                DatabaseUpdater.EnsureBatchCostAdjustmentsNewPrices();
                DatabaseUpdater.EnsureBatchCostAdjustmentsApplyScope();
                DatabaseUpdater.EnsureBatchCostAdjustmentsVoucherNumber();
                DatabaseUpdater.EnsureMarketDiscountsTable();
                DatabaseUpdater.EnsureMarketDiscountDetailsColumns();
                DatabaseUpdater.EnsureSupplierSalesSupport();
                DatabaseUpdater.EnsureProductsHasSupplierDiscount();
                DatabaseUpdater.EnsureProductPricingHistoryTable();
                DatabaseUpdater.EnsureOperationalIndexes();
                DatabaseUpdater.EnsureDataIntegrityConstraints();
                DatabaseUpdater.ArchiveConsumedFifoLayers();
                DatabaseUpdater.EnsurePostedDocumentUpdateGuards();
                DatabaseUpdater.EnsureSaleDetailsIsDiscounted();
                DatabaseUpdater.EnsureDeveloperAccount();

                var dqReport = DataQualityChecker.GenerateReport();
                DataQualityChecker.SaveReportToFile(dqReport);
                BackupManager.VerifyLastBackupSanityAndLog();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"تحذير: فشل تحديث قاعدة البيانات\n{ex.Message}",
                    "تحذير", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

            RegisterServices();

            // ── 6. النسخ الاحتياطي التلقائي اليومي ──────────────────────────
            BackupManager.StartAutoBackup();

            // ── 7. نسخة احتياطية عند الإغلاق ────────────────────────────────
            Application.ApplicationExit += (s, e) => BackupManager.BackupOnExit();

            // ── 8. صيانة دورية FIFO ──────────────────────────────────────────
            _maintenanceTimer = new System.Threading.Timer(_ =>
            {
                try { DatabaseUpdater.ArchiveConsumedFifoLayers(); } catch { }
            }, null, TimeSpan.FromMinutes(10), TimeSpan.FromHours(6));

            Application.Idle += (s, e) =>
            {
                foreach (Form f in Application.OpenForms)
                {
                    if (f == null || _formsInitialized.Contains(f.Handle)) continue;
                    _formsInitialized.Add(f.Handle);
                }
            };

            LoginForm loginForm = new LoginForm();
            if (loginForm.ShowDialog() == DialogResult.OK)
                Application.Run(new MainDashboardForm());

            BackupManager.StopAutoBackup();
        }
    }
}
