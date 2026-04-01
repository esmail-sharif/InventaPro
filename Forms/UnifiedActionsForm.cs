using System;
using System.Drawing;
using System.Windows.Forms;
using InventaPro.BLL;
using InventaPro.Helpers;

namespace InventaPro.Forms
{
    public partial class UnifiedActionsForm : Form
    {
        private string currentCategory = "";

        public UnifiedActionsForm(string category = "المبيعات")
        {
            InitializeComponent();
            currentCategory = category;
        }

        private void UnifiedActionsForm_Load(object sender, EventArgs e)
        {
            // عرض الفئة المحددة
            ShowCategory(currentCategory);
            var _ = typeof(SessionManager);
            InventaPro.Helpers.FormSmartHelper.SetTabOrderRightToLeft(this);
        }

        private void ShowCategory(string category)
        {
            currentCategory = category;
            
            // تحديث العنوان مع أيقونة مناسبة
            string icon = GetCategoryIcon(category);
            lblTitle.Text = $"{icon} {category}";
            
            // إخفاء جميع الأزرار
            HideAllButtons();
            
            // عرض الأزرار حسب الفئة
            switch (category)
            {
                case "المبيعات":
                    ShowSalesButtons();
                    break;
                case "المشتريات":
                    ShowPurchasesButtons();
                    break;
                case "المنتجات":
                    ShowProductsButtons();
                    break;
                case "المخزون":
                    ShowInventoryButtons();
                    break;
                case "التقارير":
                    ShowReportsButtons();
                    break;
                case "الحسابات":
                    ShowAccountsButtons();
                    break;
                case "الإدارة":
                    ShowManagementButtons();
                    break;
            }
        }
        
        private string GetCategoryIcon(string category)
        {
            switch (category)
            {
                case "المبيعات": return "🛒";
                case "المشتريات": return "📦";
                case "المنتجات": return "📋";
                case "المخزون": return "🏪";
                case "التقارير": return "📊";
                case "الحسابات": return "💰";
                case "الإدارة": return "⚙️";
                default: return "📋";
            }
        }

        private void HideAllButtons()
        {
            foreach (Control control in panelActions.Controls)
            {
                if (control is Button)
                {
                    control.Visible = false;
                }
            }
        }

        private void ShowSalesButtons()
        {
            btnNewSale.Visible = true;
            btnSaleReturns.Visible = true;
            btnSaleReturns1.Visible = true;
            btnInvoiceSearch.Visible = true;
            btnReceiptVoucherSearch.Visible = true; // بحث سندات القبض (مبيعات)
            btnCustomerPayment.Visible = true;
            btnMarketDiscount.Visible = true;
        }

        private void ShowPurchasesButtons()
        {
            btnNewPurchase.Visible = true;
            btnPurchaseReturns.Visible = true;
            btnSupplierPayment.Visible = true;
            btnBatchCostAdjustment.Visible = true;
            
            btnPurchaseInvoiceSearch.Visible = true;
        }

        private void ShowProductsButtons()
        {
            btnManageProducts.Visible = true;
            btnCategories.Visible = true;
            
            btnBarcodes.Visible = true;
        }

        private void ShowInventoryButtons()
        {
            btnViewInventory.Visible = true;
            btnPriceManagement.Visible = true;
        }

        private void ShowReportsButtons()
        {
            btnGeneralReports.Visible = true;
            btnProfitReport.Visible = true;
            
            btnAnalyticsDashboard.Visible = true;
        }

        private void ShowAccountsButtons()
        {
            btnAccounts.Visible = true;
            btnPaymentVouchers.Visible = true;
            
        }

        private void ShowManagementButtons()
        {
            btnUsers.Visible = true;
            btnSettings.Visible = true;
            btnBackup.Visible = true;
            btnAlerts.Visible = true;
            
        }

        // أزرار المبيعات
        private void btnNewSale_Click(object sender, EventArgs e)
        {
            if (!SessionManager.HasPermission("SALE_CREATE"))
            {
                MessageBox.Show("ليس لديك صلاحية إنشاء فواتير البيع", "تنبيه", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            SalesForm salesForm = new SalesForm();
            salesForm.ShowDialog();
        }

        private void btnSaleReturns_Click(object sender, EventArgs e)
        {
            SaleReturnsForm form = new SaleReturnsForm();
            form.ShowDialog();
        }
        private void btnSaleReturns1_Click(object sender, EventArgs e)
        {
            InvoiceSearchForm form = new InvoiceSearchForm();
            form.ShowDialog();
        }

        private void btnInvoiceSearch_Click(object sender, EventArgs e)
        {
            // في قسم المبيعات: فتح بحث فواتير المبيعات المخصص
            if (currentCategory == "المبيعات")
            {
                SalesInvoiceSearchForm form = new SalesInvoiceSearchForm();
                form.ShowDialog();
            }
            else
            {
                InvoiceSearchForm form = new InvoiceSearchForm();
                form.ShowDialog();
            }
        }

        private void btnCustomerPayment_Click(object sender, EventArgs e)
        {
            CustomerPaymentForm form = new CustomerPaymentForm();
            form.ShowDialog();
        }

        private void btnMarketDiscount_Click(object sender, EventArgs e)
        {
            Forms.MarketDiscountForm form = new Forms.MarketDiscountForm();
            form.ShowDialog();
        }

        // أزرار المشتريات
        private void btnNewPurchase_Click(object sender, EventArgs e)
        {
            if (!SessionManager.HasPermission("PURCHASE_CREATE"))
            {
                MessageBox.Show("ليس لديك صلاحية إنشاء فواتير الشراء", "تنبيه", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            PurchasesForm form = new PurchasesForm();
            form.ShowDialog();
        }

        private void btnPurchaseReturns_Click(object sender, EventArgs e)
        {
            PurchaseReturnsForm form = new PurchaseReturnsForm();
            form.ShowDialog();
        }

        private void btnSupplierPayment_Click(object sender, EventArgs e)
        {
            SupplierPaymentVouchersForm form = new SupplierPaymentVouchersForm();
            form.ShowDialog();
        }

        private void btnPurchasesReport_Click(object sender, EventArgs e)
        {
            ReportsForm form = new ReportsForm();
            form.ShowDialog();
        }

        // أزرار المنتجات
        private void btnManageProducts_Click(object sender, EventArgs e)
        {
            ProductsForm form = new ProductsForm();
            form.ShowDialog();
        }

        private void btnCategories_Click(object sender, EventArgs e)
        {
            BatchManagementForm form = new BatchManagementForm();
            form.ShowDialog();
        }

        private void btnPriceManagement_Click(object sender, EventArgs e)
        {
            DiscountedBatchesForm form = new DiscountedBatchesForm();
            form.ShowDialog();
        }

        private void btnBarcodes_Click(object sender, EventArgs e)
        {
            BarcodesForm form = new BarcodesForm();
            form.ShowDialog();
        }

        // أزرار المخزون
        private void btnViewInventory_Click(object sender, EventArgs e)
        {
            InventoryForm form = new InventoryForm();
            form.ShowDialog();
        }

      

        private void btnLowStockAlert_Click(object sender, EventArgs e)
        {
            AlertsForm form = new AlertsForm();
            form.ShowDialog();
        }

        private void btnExpiryAlert_Click(object sender, EventArgs e)
        {
            AlertsForm form = new AlertsForm();
            form.ShowDialog();
        }

        // أزرار التقارير
        private void btnGeneralReports_Click(object sender, EventArgs e)
        {
            ReportsForm form = new ReportsForm();
            form.ShowDialog();
        }

        private void btnProfitReport_Click(object sender, EventArgs e)
        {
            ProfitReportForm form = new ProfitReportForm();
            form.ShowDialog();
        }

        private void btnInventoryReport_Click(object sender, EventArgs e)
        {
            ReportsForm form = new ReportsForm();
            form.ShowDialog();
        }

        private void btnTopProducts_Click(object sender, EventArgs e)
        {
            ReportsForm form = new ReportsForm();
            form.ShowDialog();
        }

        private void btnTopCustomers_Click(object sender, EventArgs e)
        {
            ReportsForm form = new ReportsForm();
            form.ShowDialog();
        }

        private void btnAnalyticsDashboard_Click(object sender, EventArgs e)
        {
            AnalyticsDashboardForm form = new AnalyticsDashboardForm();
            form.ShowDialog();
        }

        // أزرار الحسابات
       

        private void btnPaymentVouchers_Click(object sender, EventArgs e)
        {
            SupplierPaymentVouchersForm form = new SupplierPaymentVouchersForm();
            form.ShowDialog();
        }

        

        private void btnReceiptVoucherSearch_Click(object sender, EventArgs e)
        {
            // استخدام نموذج البحث العام مع فلترة سندات القبض فقط
            ReceiptVoucherSearchForm form = new ReceiptVoucherSearchForm();
            
            form.ShowDialog();
        }

        private void btnPurchaseInvoiceSearch_Click(object sender, EventArgs e)
        {
            // استخدام نموذج البحث العام مع فلترة فواتير المشتريات فقط
            PurchaseInvoiceSearchForm form = new PurchaseInvoiceSearchForm();
            
            form.ShowDialog();
        }

        // أزرار الإدارة
        private void btnUsers_Click(object sender, EventArgs e)
        {
            if (!SessionManager.HasPermission("USER_MANAGE"))
            {
                MessageBox.Show("ليس لديك صلاحية إدارة المستخدمين", "تنبيه", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            UsersManagementForm form = new UsersManagementForm();
            form.ShowDialog();
        }

        private void btnSettings_Click(object sender, EventArgs e)
        {
            SettingsForm form = new SettingsForm();
            form.ShowDialog();
        }

        private void btnBackup_Click(object sender, EventArgs e)
        {
            BackupForm form = new BackupForm();
            form.ShowDialog();
        }

        private void btnAlerts_Click(object sender, EventArgs e)
        {
            AlertsForm form = new AlertsForm();
            form.ShowDialog();
        }

        private void btnDiagnostic_Click(object sender, EventArgs e)
        {
            DiagnosticForm form = new DiagnosticForm();
            form.ShowDialog();
        }

        // أزرار المخزون الإضافية
        private void btnInventoryAnalytics_Click(object sender, EventArgs e)
        {
            MessageBox.Show("سيتم إضافة نموذج تحليلات المخزون قريباً", "قريباً",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnBatchManagement_Click(object sender, EventArgs e)
        {
            MessageBox.Show("سيتم إضافة نموذج إدارة الدفعات قريباً", "قريباً",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnLocationManagement_Click(object sender, EventArgs e)
        {
            MessageBox.Show("سيتم إضافة نموذج إدارة المواقع قريباً", "قريباً",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // أزرار الحسابات الإضافية
        private void btnPaymentForm_Click(object sender, EventArgs e)
        {
            // يحتاج accountID - سنفتحه بدون معرف
            MessageBox.Show("الرجاء فتح نموذج الدفع من خلال الحسابات", "تنبيه",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnPaymentInvoice_Click(object sender, EventArgs e)
        {
            SupplierPaymentVouchersForm form = new SupplierPaymentVouchersForm();
            form.ShowDialog();
        }

        // أزرار الإدارة الإضافية
        private void btnDatabaseMigration_Click(object sender, EventArgs e)
        {
            MessageBox.Show("تم إزالة أداة الترحيل. يرجى استخدام DiagnosticForm لإنشاء قاعدة البيانات.", "معلومات",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.Escape)
            {
                this.Close();
                return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        private void btnBatchCostAdjustment_Click(object sender, EventArgs e)
        {
            Forms.BatchCostAdjustmentForm form = new Forms.BatchCostAdjustmentForm();
            form.ShowDialog();
        }
    }
}
