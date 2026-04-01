using System;
using System.Drawing;
using System.Windows.Forms;
using InventaPro.BLL;
using InventaPro.Models;
using InventaPro.Helpers;

namespace InventaPro.Forms
{
    public partial class MainDashboardForm : Form
    {
        private DashboardBLL dashboardBLL = new DashboardBLL();
        private System.Windows.Forms.Timer refreshTimer;

        public MainDashboardForm()
        {
            InitializeComponent();
            InitializeRefreshTimer();
        }

        private void ApplyCardStyles()
        {
            // تأثير Hover للأزرار الرئيسية
            foreach (Button btn in new[] { btnSales, btnPurchases, btnProducts, btnInventory, btnReports, btnAccounts, btnAccounting, btnSettings })
            {
                var origColor = btn.BackColor;
                btn.MouseEnter += (s, e) => btn.BackColor = ControlPaint.Light(origColor, 0.2f);
                btn.MouseLeave += (s, e) => btn.BackColor = origColor;
            }

            // تحسين مظهر بطاقات الإحصائيات (الرصيد، المبيعات اليومية)
            foreach (Control ctrl in panelStats.Controls)
            {
                if (ctrl is Panel card && card.Name.StartsWith("card"))
                {
                    card.BackColor = Color.White;
                    card.BorderStyle = BorderStyle.FixedSingle;
                    card.Cursor = Cursors.Hand;
                    
                    // إضافة تأثير Hover للبطاقة
                    card.MouseEnter += (s, e) => { card.BackColor = Color.FromArgb(248, 249, 250); };
                    card.MouseLeave += (s, e) => { card.BackColor = Color.White; };
                }
            }
        }

        private void InitializeRefreshTimer()
        {
            refreshTimer = new Timer();
            refreshTimer.Interval = 60000; // تحديث كل دقيقة
            refreshTimer.Tick += RefreshTimer_Tick;
            refreshTimer.Start();
        }

        private void RefreshTimer_Tick(object sender, EventArgs e)
        {
            LoadDashboardStats();
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            switch (keyData)
            {
                case Keys.F1:
                    btnSales.PerformClick();
                    return true;
                case Keys.F2:
                    btnPurchases.PerformClick();
                    return true;
                case Keys.F3:
                    btnProducts.PerformClick();
                    return true;
                case Keys.F4:
                    btnInventory.PerformClick();
                    return true;
                case Keys.F5:
                    LoadDashboardStats();
                    return true;
                case Keys.F6:
                    btnReports.PerformClick();
                    return true;
                case Keys.F7:
                    btnAccounts.PerformClick();
                    return true;
                case Keys.F10:
                    btnSettings.PerformClick();
                    return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        private void MainDashboardForm_Load(object sender, EventArgs e)
        {
            ThemeManager.ApplyTheme(this);
            ApplyCardStyles();
            
            if (!SessionManager.IsLoggedIn)
            {
                this.Close();
                return;
            }

            lblUserName.Text = SessionManager.CurrentUser.FullName;
            lblUserRole.Text = "مستخدم النظام";
            LoadDashboardStats();
            BackupManager.StartAutoBackup();
            FormSmartHelper.SetTabOrderRightToLeft(this);
        }

        private void LoadDashboardStats()
        {
            try
            {
                DashboardStats stats = dashboardBLL.GetDashboardStats();

                // تحديث بطاقات الإحصائيات
                lblTodaySalesValue.Text = stats.TodaySales.ToString("N0") + " ريال";
                lblTodayPurchasesValue.Text = stats.TodayPurchases.ToString("N0") + " ريال";
                lblLowStockValue.Text = stats.LowStockCount.ToString();
                lblPendingPaymentsValue.Text = stats.TotalPendingPayments.ToString("N0") + " ريال";
                lblTotalProductsValue.Text = stats.TotalProducts.ToString();
                
                // تحديث بطاقة صافي الربح بشكل صريح
                lblNearExpiryTitle.Text = "صافي ربح اليوم";
                lblNearExpiryTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
                lblNearExpiryValue.Text = stats.TodayNetProfit.ToString("N0") + " ريال";
                lblNearExpiryValue.ForeColor = stats.TodayNetProfit >= 0 ? System.Drawing.Color.White : System.Drawing.Color.Yellow;
                
                // تغيير لون البطاقة لتمييزها (مثلاً لون أزرق غامق للربح)
                cardNearExpiry.BackColor = stats.TodayNetProfit >= 0 ? System.Drawing.Color.FromArgb(41, 128, 185) : System.Drawing.Color.FromArgb(192, 57, 43);

                // تغيير لون البطاقات الأخرى حسب الحالة
                if (stats.LowStockCount > 0)
                {
                    cardLowStock.BackColor = System.Drawing.Color.FromArgb(231, 76, 60); // أحمر للتنبيه
                }
                else
                {
                    cardLowStock.BackColor = System.Drawing.Color.FromArgb(230, 126, 34); // برتقالي عادي
                }

                if (stats.NearExpiryCount > 0)
                {
                    cardNearExpiry.BackColor = System.Drawing.Color.FromArgb(192, 57, 43); // أحمر داكن للتنبيه
                }
                else
                {
                    cardNearExpiry.BackColor = System.Drawing.Color.FromArgb(155, 89, 182); // بنفسجي عادي
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في تحميل البيانات:\n{ex.Message}\n\nتأكد من الاتصال بقاعدة البيانات.", 
                    "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);

                // عرض قيم افتراضية
                lblTodaySalesValue.Text = "0 ريال";
                lblTodayPurchasesValue.Text = "0 ريال";
                lblLowStockValue.Text = "0";
                lblPendingPaymentsValue.Text = "0 ريال";
                lblTotalProductsValue.Text = "0";
                lblNearExpiryValue.Text = "0";
            }
        }


        // أزرار الفئات الرئيسية - تفتح UnifiedActionsForm
        private void btnSales_Click(object sender, EventArgs e)
        {
            UnifiedActionsForm form = new UnifiedActionsForm("المبيعات");
            form.ShowDialog();
            LoadDashboardStats();
        }

        private void btnPurchases_Click(object sender, EventArgs e)
        {
            UnifiedActionsForm form = new UnifiedActionsForm("المشتريات");
            form.ShowDialog();
            LoadDashboardStats();
        }

        private void btnProducts_Click(object sender, EventArgs e)
        {
            UnifiedActionsForm form = new UnifiedActionsForm("المنتجات");
            form.ShowDialog();
            LoadDashboardStats();
        }

        private void btnInventory_Click(object sender, EventArgs e)
        {
            UnifiedActionsForm form = new UnifiedActionsForm("المخزون");
            form.ShowDialog();
            LoadDashboardStats();
        }

        private void btnReports_Click(object sender, EventArgs e)
        {
            UnifiedActionsForm form = new UnifiedActionsForm("التقارير");
            form.ShowDialog();
        }

        private void btnAccounts_Click(object sender, EventArgs e)
        {
            UnifiedActionsForm form = new UnifiedActionsForm("الحسابات");
            form.ShowDialog();
            LoadDashboardStats();
        }

        private void btnAccounting_Click(object sender, EventArgs e)
        {
            // عرض قائمة المحاسبة
            ContextMenuStrip menu = new ContextMenuStrip();
            menu.Items.Add("📝 القيود المحاسبية", null, (s, ev) => {
                Forms.AccountingTransactionsForm form = new Forms.AccountingTransactionsForm();
                form.ShowDialog();
            });
            menu.Items.Add("⚖️ ميزان المراجعة", null, (s, ev) => {
                Forms.TrialBalanceForm form = new Forms.TrialBalanceForm();
                form.ShowDialog();
            });
            menu.Items.Add("📊 الميزانية العمومية", null, (s, ev) => {
                Forms.BalanceSheetForm form = new Forms.BalanceSheetForm();
                form.ShowDialog();
            });
            menu.Items.Add("💰 قائمة الدخل", null, (s, ev) => {
                Forms.IncomeStatementForm form = new Forms.IncomeStatementForm();
                form.ShowDialog();
            });
            menu.Items.Add("🔒 الفترات المحاسبية (قفل الفترات)", null, (s, ev) => {
                Forms.AccountingPeriodsForm form = new Forms.AccountingPeriodsForm();
                form.ShowDialog();
            });
            menu.Items.Add("📦 تعديل تكلفة الدفعات", null, (s, ev) => {
                Forms.BatchCostAdjustmentForm form = new Forms.BatchCostAdjustmentForm();
                form.ShowDialog();
            });
            menu.Items.Add("🏷️ خصم على البضاعة في السوق", null, (s, ev) => {
                Forms.MarketDiscountForm form = new Forms.MarketDiscountForm();
                form.ShowDialog();
            });
            menu.Show(btnAccounting, new Point(0, btnAccounting.Height));
        }

        private void btnSettings_Click(object sender, EventArgs e)
        {
            UnifiedActionsForm form = new UnifiedActionsForm("الإدارة");
            form.ShowDialog();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "هل أنت متأكد من تسجيل الخروج من النظام؟\n\nسيتم إغلاق جميع النوافذ المفتوحة.",
                "تأكيد تسجيل الخروج",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question,
                MessageBoxDefaultButton.Button2);

            if (result == DialogResult.Yes)
            {
                try
                {
                    // إيقاف التحديث التلقائي
                    if (refreshTimer != null)
                    {
                        refreshTimer.Stop();
                    }
                    
                    // تسجيل الخروج
                    SessionManager.Logout();
                    
                    // إغلاق النموذج
                    this.Close();
                    
                    // فتح نموذج تسجيل الدخول
                    LoginForm loginForm = new LoginForm();
                    loginForm.Show();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"حدث خطأ أثناء تسجيل الخروج: {ex.Message}", 
                        "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadDashboardStats();
            MessageBox.Show("تم تحديث البيانات بنجاح", "تحديث",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void panelButtons_Paint(object sender, PaintEventArgs e)
        {

        }

        private void lblNearExpiryValue_Click(object sender, EventArgs e)
        {

        }

        private void lblNearExpiryTitle_Click(object sender, EventArgs e)
        {

        }
    }
}
