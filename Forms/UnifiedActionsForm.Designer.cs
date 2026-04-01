namespace InventaPro.Forms
{
    partial class UnifiedActionsForm
    {
        private System.ComponentModel.IContainer components = null;
        
        // العناصر الرئيسية
        private System.Windows.Forms.Panel panelTop;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Panel panelActions;
        private System.Windows.Forms.Button btnClose;
        
        // أزرار المبيعات
        private System.Windows.Forms.Button btnNewSale;
        private System.Windows.Forms.Button btnSaleReturns;
        private System.Windows.Forms.Button btnInvoiceSearch;
        private System.Windows.Forms.Button btnCustomerPayment;
        private System.Windows.Forms.Button btnMarketDiscount;
        
        // أزرار المشتريات
        private System.Windows.Forms.Button btnNewPurchase;
        private System.Windows.Forms.Button btnPurchaseReturns;
        private System.Windows.Forms.Button btnSupplierPayment;
        private System.Windows.Forms.Button btnBatchCostAdjustment;
        private System.Windows.Forms.Button btnReceiptVoucherSearch;
        private System.Windows.Forms.Button btnPurchaseInvoiceSearch;
        
        // أزرار المنتجات
        private System.Windows.Forms.Button btnManageProducts;
        private System.Windows.Forms.Button btnCategories;
        private System.Windows.Forms.Button btnPriceManagement;
        private System.Windows.Forms.Button btnBarcodes;
        
        // أزرار المخزون
        private System.Windows.Forms.Button btnViewInventory;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        // أزرار التقارير
        private System.Windows.Forms.Button btnGeneralReports;
        private System.Windows.Forms.Button btnProfitReport;
        private System.Windows.Forms.Button btnAnalyticsDashboard;
        
        // أزرار الحسابات
        private System.Windows.Forms.Button btnAccounts;
        private System.Windows.Forms.Button btnPaymentVouchers;
        
        // أزرار الإدارة
        private System.Windows.Forms.Button btnUsers;
        private System.Windows.Forms.Button btnSettings;
        private System.Windows.Forms.Button btnBackup;
        private System.Windows.Forms.Button btnAlerts;

        private void InitializeComponent()
        {
            this.panelTop = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.panelActions = new System.Windows.Forms.Panel();
            this.btnNewSale = new System.Windows.Forms.Button();
            this.btnSaleReturns1 = new System.Windows.Forms.Button();
            this.btnSaleReturns = new System.Windows.Forms.Button();
            this.btnInvoiceSearch = new System.Windows.Forms.Button();
            this.btnCustomerPayment = new System.Windows.Forms.Button();
            this.btnMarketDiscount = new System.Windows.Forms.Button();
            this.btnNewPurchase = new System.Windows.Forms.Button();
            this.btnPurchaseReturns = new System.Windows.Forms.Button();
            this.btnSupplierPayment = new System.Windows.Forms.Button();
            this.btnBatchCostAdjustment = new System.Windows.Forms.Button();
            this.btnReceiptVoucherSearch = new System.Windows.Forms.Button();
            this.btnPurchaseInvoiceSearch = new System.Windows.Forms.Button();
            this.btnManageProducts = new System.Windows.Forms.Button();
            this.btnCategories = new System.Windows.Forms.Button();
            this.btnPriceManagement = new System.Windows.Forms.Button();
            this.btnBarcodes = new System.Windows.Forms.Button();
            this.btnViewInventory = new System.Windows.Forms.Button();
            this.btnGeneralReports = new System.Windows.Forms.Button();
            this.btnProfitReport = new System.Windows.Forms.Button();
            this.btnAnalyticsDashboard = new System.Windows.Forms.Button();
            this.btnAccounts = new System.Windows.Forms.Button();
            this.btnPaymentVouchers = new System.Windows.Forms.Button();
            this.btnUsers = new System.Windows.Forms.Button();
            this.btnSettings = new System.Windows.Forms.Button();
            this.btnBackup = new System.Windows.Forms.Button();
            this.btnAlerts = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            this.panelTop.SuspendLayout();
            this.panelActions.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelTop
            // 
            this.panelTop.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(152)))), ((int)(((byte)(219)))));
            this.panelTop.Controls.Add(this.lblTitle);
            this.panelTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTop.Location = new System.Drawing.Point(0, 0);
            this.panelTop.Name = "panelTop";
            this.panelTop.Size = new System.Drawing.Size(980, 70);
            this.panelTop.TabIndex = 1;
            // 
            // lblTitle
            // 
            this.lblTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(0, 0);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(980, 70);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "📋 العمليات";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // panelActions
            // 
            this.panelActions.BackColor = System.Drawing.Color.White;
            this.panelActions.Controls.Add(this.btnNewSale);
            this.panelActions.Controls.Add(this.btnSaleReturns1);
            this.panelActions.Controls.Add(this.btnSaleReturns);
            this.panelActions.Controls.Add(this.btnInvoiceSearch);
            this.panelActions.Controls.Add(this.btnCustomerPayment);
            this.panelActions.Controls.Add(this.btnMarketDiscount);
            this.panelActions.Controls.Add(this.btnNewPurchase);
            this.panelActions.Controls.Add(this.btnPurchaseReturns);
            this.panelActions.Controls.Add(this.btnSupplierPayment);
            this.panelActions.Controls.Add(this.btnBatchCostAdjustment);
            this.panelActions.Controls.Add(this.btnReceiptVoucherSearch);
            this.panelActions.Controls.Add(this.btnPurchaseInvoiceSearch);
            this.panelActions.Controls.Add(this.btnManageProducts);
            this.panelActions.Controls.Add(this.btnCategories);
            this.panelActions.Controls.Add(this.btnPriceManagement);
            this.panelActions.Controls.Add(this.btnBarcodes);
            this.panelActions.Controls.Add(this.btnViewInventory);
            this.panelActions.Controls.Add(this.btnGeneralReports);
            this.panelActions.Controls.Add(this.btnProfitReport);
            this.panelActions.Controls.Add(this.btnAnalyticsDashboard);
            this.panelActions.Controls.Add(this.btnAccounts);
            this.panelActions.Controls.Add(this.btnPaymentVouchers);
            this.panelActions.Controls.Add(this.btnUsers);
            this.panelActions.Controls.Add(this.btnSettings);
            this.panelActions.Controls.Add(this.btnBackup);
            this.panelActions.Controls.Add(this.btnAlerts);
            this.panelActions.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelActions.Location = new System.Drawing.Point(0, 70);
            this.panelActions.Name = "panelActions";
            this.panelActions.Padding = new System.Windows.Forms.Padding(20);
            this.panelActions.Size = new System.Drawing.Size(980, 630);
            this.panelActions.TabIndex = 0;
            // 
            // btnNewSale
            // 
            this.btnNewSale.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(204)))), ((int)(((byte)(113)))));
            this.btnNewSale.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNewSale.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnNewSale.ForeColor = System.Drawing.Color.White;
            this.btnNewSale.Location = new System.Drawing.Point(670, 30);
            this.btnNewSale.Name = "btnNewSale";
            this.btnNewSale.Size = new System.Drawing.Size(280, 100);
            this.btnNewSale.TabIndex = 0;
            this.btnNewSale.Text = "🛒 فاتورة بيع جديدة";
            this.btnNewSale.UseVisualStyleBackColor = false;
            this.btnNewSale.Visible = false;
            this.btnNewSale.Click += new System.EventHandler(this.btnNewSale_Click);
            // 
            // btnSaleReturns1
            // 
            this.btnSaleReturns1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(76)))), ((int)(((byte)(60)))));
            this.btnSaleReturns1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSaleReturns1.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnSaleReturns1.ForeColor = System.Drawing.Color.White;
            this.btnSaleReturns1.Location = new System.Drawing.Point(350, 274);
            this.btnSaleReturns1.Name = "btnSaleReturns1";
            this.btnSaleReturns1.Size = new System.Drawing.Size(280, 100);
            this.btnSaleReturns1.TabIndex = 1;
            this.btnSaleReturns1.Text = "بحث شامل";
            this.btnSaleReturns1.UseVisualStyleBackColor = false;
            this.btnSaleReturns1.Visible = false;
            this.btnSaleReturns1.Click += new System.EventHandler(this.btnSaleReturns1_Click);
            // 
            // btnSaleReturns
            // 
            this.btnSaleReturns.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(76)))), ((int)(((byte)(60)))));
            this.btnSaleReturns.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSaleReturns.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnSaleReturns.ForeColor = System.Drawing.Color.White;
            this.btnSaleReturns.Location = new System.Drawing.Point(350, 30);
            this.btnSaleReturns.Name = "btnSaleReturns";
            this.btnSaleReturns.Size = new System.Drawing.Size(280, 100);
            this.btnSaleReturns.TabIndex = 1;
            this.btnSaleReturns.Text = "↩️ مرتجعات المبيعات";
            this.btnSaleReturns.UseVisualStyleBackColor = false;
            this.btnSaleReturns.Visible = false;
            this.btnSaleReturns.Click += new System.EventHandler(this.btnSaleReturns_Click);
            // 
            // btnInvoiceSearch
            // 
            this.btnInvoiceSearch.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(152)))), ((int)(((byte)(219)))));
            this.btnInvoiceSearch.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnInvoiceSearch.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnInvoiceSearch.ForeColor = System.Drawing.Color.White;
            this.btnInvoiceSearch.Location = new System.Drawing.Point(31, 30);
            this.btnInvoiceSearch.Name = "btnInvoiceSearch";
            this.btnInvoiceSearch.Size = new System.Drawing.Size(280, 100);
            this.btnInvoiceSearch.TabIndex = 2;
            this.btnInvoiceSearch.Text = "🔍 البحث عن فاتورة";
            this.btnInvoiceSearch.UseVisualStyleBackColor = false;
            this.btnInvoiceSearch.Visible = false;
            this.btnInvoiceSearch.Click += new System.EventHandler(this.btnInvoiceSearch_Click);
            // 
            // btnCustomerPayment
            // 
            this.btnCustomerPayment.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(155)))), ((int)(((byte)(89)))), ((int)(((byte)(182)))));
            this.btnCustomerPayment.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCustomerPayment.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnCustomerPayment.ForeColor = System.Drawing.Color.White;
            this.btnCustomerPayment.Location = new System.Drawing.Point(670, 151);
            this.btnCustomerPayment.Name = "btnCustomerPayment";
            this.btnCustomerPayment.Size = new System.Drawing.Size(280, 100);
            this.btnCustomerPayment.TabIndex = 3;
            this.btnCustomerPayment.Text = "💵 تسجيل دفعة عميل";
            this.btnCustomerPayment.UseVisualStyleBackColor = false;
            this.btnCustomerPayment.Visible = false;
            this.btnCustomerPayment.Click += new System.EventHandler(this.btnCustomerPayment_Click);
            // 
            // btnMarketDiscount
            // 
            this.btnMarketDiscount.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(196)))), ((int)(((byte)(15)))));
            this.btnMarketDiscount.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMarketDiscount.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnMarketDiscount.ForeColor = System.Drawing.Color.White;
            this.btnMarketDiscount.Location = new System.Drawing.Point(31, 151);
            this.btnMarketDiscount.Name = "btnMarketDiscount";
            this.btnMarketDiscount.Size = new System.Drawing.Size(280, 100);
            this.btnMarketDiscount.TabIndex = 4;
            this.btnMarketDiscount.Text = "🏷️ خصم على البضاعة في السوق";
            this.btnMarketDiscount.UseVisualStyleBackColor = false;
            this.btnMarketDiscount.Visible = false;
            this.btnMarketDiscount.Click += new System.EventHandler(this.btnMarketDiscount_Click);
            // 
            // btnNewPurchase
            // 
            this.btnNewPurchase.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(152)))), ((int)(((byte)(219)))));
            this.btnNewPurchase.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNewPurchase.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnNewPurchase.ForeColor = System.Drawing.Color.White;
            this.btnNewPurchase.Location = new System.Drawing.Point(670, 30);
            this.btnNewPurchase.Name = "btnNewPurchase";
            this.btnNewPurchase.Size = new System.Drawing.Size(280, 100);
            this.btnNewPurchase.TabIndex = 5;
            this.btnNewPurchase.Text = "📦 فاتورة شراء جديدة";
            this.btnNewPurchase.UseVisualStyleBackColor = false;
            this.btnNewPurchase.Visible = false;
            this.btnNewPurchase.Click += new System.EventHandler(this.btnNewPurchase_Click);
            // 
            // btnPurchaseReturns
            // 
            this.btnPurchaseReturns.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(76)))), ((int)(((byte)(60)))));
            this.btnPurchaseReturns.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPurchaseReturns.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnPurchaseReturns.ForeColor = System.Drawing.Color.White;
            this.btnPurchaseReturns.Location = new System.Drawing.Point(350, 30);
            this.btnPurchaseReturns.Name = "btnPurchaseReturns";
            this.btnPurchaseReturns.Size = new System.Drawing.Size(280, 100);
            this.btnPurchaseReturns.TabIndex = 6;
            this.btnPurchaseReturns.Text = "↩️ مرتجعات التوريد";
            this.btnPurchaseReturns.UseVisualStyleBackColor = false;
            this.btnPurchaseReturns.Visible = false;
            this.btnPurchaseReturns.Click += new System.EventHandler(this.btnPurchaseReturns_Click);
            // 
            // btnSupplierPayment
            // 
            this.btnSupplierPayment.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(155)))), ((int)(((byte)(89)))), ((int)(((byte)(182)))));
            this.btnSupplierPayment.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSupplierPayment.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnSupplierPayment.ForeColor = System.Drawing.Color.White;
            this.btnSupplierPayment.Location = new System.Drawing.Point(31, 30);
            this.btnSupplierPayment.Name = "btnSupplierPayment";
            this.btnSupplierPayment.Size = new System.Drawing.Size(280, 100);
            this.btnSupplierPayment.TabIndex = 7;
            this.btnSupplierPayment.Text = "💵 تسجيل دفعة لشركة";
            this.btnSupplierPayment.UseVisualStyleBackColor = false;
            this.btnSupplierPayment.Visible = false;
            this.btnSupplierPayment.Click += new System.EventHandler(this.btnSupplierPayment_Click);
            // 
            // btnBatchCostAdjustment
            // 
            this.btnBatchCostAdjustment.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(196)))), ((int)(((byte)(15)))));
            this.btnBatchCostAdjustment.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBatchCostAdjustment.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnBatchCostAdjustment.ForeColor = System.Drawing.Color.White;
            this.btnBatchCostAdjustment.Location = new System.Drawing.Point(671, 151);
            this.btnBatchCostAdjustment.Name = "btnBatchCostAdjustment";
            this.btnBatchCostAdjustment.Size = new System.Drawing.Size(280, 100);
            this.btnBatchCostAdjustment.TabIndex = 8;
            this.btnBatchCostAdjustment.Text = "📦 تعديل تكلفة الدفعات";
            this.btnBatchCostAdjustment.UseVisualStyleBackColor = false;
            this.btnBatchCostAdjustment.Visible = false;
            this.btnBatchCostAdjustment.Click += new System.EventHandler(this.btnBatchCostAdjustment_Click);
            // 
            // btnReceiptVoucherSearch
            // 
            this.btnReceiptVoucherSearch.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(152)))), ((int)(((byte)(219)))));
            this.btnReceiptVoucherSearch.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReceiptVoucherSearch.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnReceiptVoucherSearch.ForeColor = System.Drawing.Color.White;
            this.btnReceiptVoucherSearch.Location = new System.Drawing.Point(350, 150);
            this.btnReceiptVoucherSearch.Name = "btnReceiptVoucherSearch";
            this.btnReceiptVoucherSearch.Size = new System.Drawing.Size(280, 100);
            this.btnReceiptVoucherSearch.TabIndex = 9;
            this.btnReceiptVoucherSearch.Text = "🔍 بحث سندات القبض";
            this.btnReceiptVoucherSearch.UseVisualStyleBackColor = false;
            this.btnReceiptVoucherSearch.Visible = false;
            this.btnReceiptVoucherSearch.Click += new System.EventHandler(this.btnReceiptVoucherSearch_Click);
            // 
            // btnPurchaseInvoiceSearch
            // 
            this.btnPurchaseInvoiceSearch.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(152)))), ((int)(((byte)(219)))));
            this.btnPurchaseInvoiceSearch.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPurchaseInvoiceSearch.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnPurchaseInvoiceSearch.ForeColor = System.Drawing.Color.White;
            this.btnPurchaseInvoiceSearch.Location = new System.Drawing.Point(350, 150);
            this.btnPurchaseInvoiceSearch.Name = "btnPurchaseInvoiceSearch";
            this.btnPurchaseInvoiceSearch.Size = new System.Drawing.Size(280, 100);
            this.btnPurchaseInvoiceSearch.TabIndex = 10;
            this.btnPurchaseInvoiceSearch.Text = "🔍 بحث فواتير التوريد";
            this.btnPurchaseInvoiceSearch.UseVisualStyleBackColor = false;
            this.btnPurchaseInvoiceSearch.Visible = false;
            this.btnPurchaseInvoiceSearch.Click += new System.EventHandler(this.btnPurchaseInvoiceSearch_Click);
            // 
            // btnManageProducts
            // 
            this.btnManageProducts.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(152)))), ((int)(((byte)(219)))));
            this.btnManageProducts.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnManageProducts.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnManageProducts.ForeColor = System.Drawing.Color.White;
            this.btnManageProducts.Location = new System.Drawing.Point(670, 30);
            this.btnManageProducts.Name = "btnManageProducts";
            this.btnManageProducts.Size = new System.Drawing.Size(280, 100);
            this.btnManageProducts.TabIndex = 11;
            this.btnManageProducts.Text = "📋 إدارة المنتجات";
            this.btnManageProducts.UseVisualStyleBackColor = false;
            this.btnManageProducts.Visible = false;
            this.btnManageProducts.Click += new System.EventHandler(this.btnManageProducts_Click);
            // 
            // btnCategories
            // 
            this.btnCategories.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(204)))), ((int)(((byte)(113)))));
            this.btnCategories.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCategories.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnCategories.ForeColor = System.Drawing.Color.White;
            this.btnCategories.Location = new System.Drawing.Point(350, 30);
            this.btnCategories.Name = "btnCategories";
            this.btnCategories.Size = new System.Drawing.Size(280, 100);
            this.btnCategories.TabIndex = 12;
            this.btnCategories.Text = "📁 إدارة دفعات المنتجات";
            this.btnCategories.UseVisualStyleBackColor = false;
            this.btnCategories.Visible = false;
            this.btnCategories.Click += new System.EventHandler(this.btnCategories_Click);
            // 
            // btnPriceManagement
            // 
            this.btnPriceManagement.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(196)))), ((int)(((byte)(15)))));
            this.btnPriceManagement.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPriceManagement.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnPriceManagement.ForeColor = System.Drawing.Color.White;
            this.btnPriceManagement.Location = new System.Drawing.Point(350, 31);
            this.btnPriceManagement.Name = "btnPriceManagement";
            this.btnPriceManagement.Size = new System.Drawing.Size(280, 100);
            this.btnPriceManagement.TabIndex = 13;
            this.btnPriceManagement.Text = "💲 إدارة الدفعات المخفضة";
            this.btnPriceManagement.UseVisualStyleBackColor = false;
            this.btnPriceManagement.Visible = false;
            this.btnPriceManagement.Click += new System.EventHandler(this.btnPriceManagement_Click);
            // 
            // btnBarcodes
            // 
            this.btnBarcodes.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(155)))), ((int)(((byte)(89)))), ((int)(((byte)(182)))));
            this.btnBarcodes.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBarcodes.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnBarcodes.ForeColor = System.Drawing.Color.White;
            this.btnBarcodes.Location = new System.Drawing.Point(31, 30);
            this.btnBarcodes.Name = "btnBarcodes";
            this.btnBarcodes.Size = new System.Drawing.Size(280, 100);
            this.btnBarcodes.TabIndex = 14;
            this.btnBarcodes.Text = "🏷️ إدارة الباركود";
            this.btnBarcodes.UseVisualStyleBackColor = false;
            this.btnBarcodes.Visible = false;
            this.btnBarcodes.Click += new System.EventHandler(this.btnBarcodes_Click);
            // 
            // btnViewInventory
            // 
            this.btnViewInventory.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(152)))), ((int)(((byte)(219)))));
            this.btnViewInventory.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnViewInventory.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnViewInventory.ForeColor = System.Drawing.Color.White;
            this.btnViewInventory.Location = new System.Drawing.Point(670, 30);
            this.btnViewInventory.Name = "btnViewInventory";
            this.btnViewInventory.Size = new System.Drawing.Size(280, 100);
            this.btnViewInventory.TabIndex = 15;
            this.btnViewInventory.Text = "📦 عرض المخزون";
            this.btnViewInventory.UseVisualStyleBackColor = false;
            this.btnViewInventory.Visible = false;
            this.btnViewInventory.Click += new System.EventHandler(this.btnViewInventory_Click);
            // 
            // btnGeneralReports
            // 
            this.btnGeneralReports.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(152)))), ((int)(((byte)(219)))));
            this.btnGeneralReports.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGeneralReports.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnGeneralReports.ForeColor = System.Drawing.Color.White;
            this.btnGeneralReports.Location = new System.Drawing.Point(670, 30);
            this.btnGeneralReports.Name = "btnGeneralReports";
            this.btnGeneralReports.Size = new System.Drawing.Size(280, 100);
            this.btnGeneralReports.TabIndex = 23;
            this.btnGeneralReports.Text = "📊 التقارير العامة";
            this.btnGeneralReports.UseVisualStyleBackColor = false;
            this.btnGeneralReports.Visible = false;
            this.btnGeneralReports.Click += new System.EventHandler(this.btnGeneralReports_Click);
            // 
            // btnProfitReport
            // 
            this.btnProfitReport.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(204)))), ((int)(((byte)(113)))));
            this.btnProfitReport.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnProfitReport.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnProfitReport.ForeColor = System.Drawing.Color.White;
            this.btnProfitReport.Location = new System.Drawing.Point(350, 30);
            this.btnProfitReport.Name = "btnProfitReport";
            this.btnProfitReport.Size = new System.Drawing.Size(280, 100);
            this.btnProfitReport.TabIndex = 24;
            this.btnProfitReport.Text = "💰 تقرير الأرباح";
            this.btnProfitReport.UseVisualStyleBackColor = false;
            this.btnProfitReport.Visible = false;
            this.btnProfitReport.Click += new System.EventHandler(this.btnProfitReport_Click);
            // 
            // btnAnalyticsDashboard
            // 
            this.btnAnalyticsDashboard.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(188)))), ((int)(((byte)(156)))));
            this.btnAnalyticsDashboard.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAnalyticsDashboard.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnAnalyticsDashboard.ForeColor = System.Drawing.Color.White;
            this.btnAnalyticsDashboard.Location = new System.Drawing.Point(31, 31);
            this.btnAnalyticsDashboard.Name = "btnAnalyticsDashboard";
            this.btnAnalyticsDashboard.Size = new System.Drawing.Size(280, 100);
            this.btnAnalyticsDashboard.TabIndex = 28;
            this.btnAnalyticsDashboard.Text = "📈 لوحة التحليل";
            this.btnAnalyticsDashboard.UseVisualStyleBackColor = false;
            this.btnAnalyticsDashboard.Visible = false;
            this.btnAnalyticsDashboard.Click += new System.EventHandler(this.btnAnalyticsDashboard_Click);
            // 
            // btnAccounts
            // 
            this.btnAccounts.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(152)))), ((int)(((byte)(219)))));
            this.btnAccounts.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAccounts.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnAccounts.ForeColor = System.Drawing.Color.White;
            this.btnAccounts.Location = new System.Drawing.Point(670, 30);
            this.btnAccounts.Name = "btnAccounts";
            this.btnAccounts.Size = new System.Drawing.Size(280, 100);
            this.btnAccounts.TabIndex = 29;
            this.btnAccounts.Text = "💰 الحسابات";
            this.btnAccounts.UseVisualStyleBackColor = false;
            this.btnAccounts.Visible = false;
            // 
            // btnPaymentVouchers
            // 
            this.btnPaymentVouchers.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(76)))), ((int)(((byte)(60)))));
            this.btnPaymentVouchers.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPaymentVouchers.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnPaymentVouchers.ForeColor = System.Drawing.Color.White;
            this.btnPaymentVouchers.Location = new System.Drawing.Point(350, 30);
            this.btnPaymentVouchers.Name = "btnPaymentVouchers";
            this.btnPaymentVouchers.Size = new System.Drawing.Size(280, 100);
            this.btnPaymentVouchers.TabIndex = 30;
            this.btnPaymentVouchers.Text = "📄 سندات الصرف";
            this.btnPaymentVouchers.UseVisualStyleBackColor = false;
            this.btnPaymentVouchers.Visible = false;
            this.btnPaymentVouchers.Click += new System.EventHandler(this.btnPaymentVouchers_Click);
            // 
            // btnUsers
            // 
            this.btnUsers.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(152)))), ((int)(((byte)(219)))));
            this.btnUsers.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUsers.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnUsers.ForeColor = System.Drawing.Color.White;
            this.btnUsers.Location = new System.Drawing.Point(670, 30);
            this.btnUsers.Name = "btnUsers";
            this.btnUsers.Size = new System.Drawing.Size(280, 100);
            this.btnUsers.TabIndex = 34;
            this.btnUsers.Text = "👥 إدارة المستخدمين";
            this.btnUsers.UseVisualStyleBackColor = false;
            this.btnUsers.Visible = false;
            this.btnUsers.Click += new System.EventHandler(this.btnUsers_Click);
            // 
            // btnSettings
            // 
            this.btnSettings.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(149)))), ((int)(((byte)(165)))), ((int)(((byte)(166)))));
            this.btnSettings.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSettings.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnSettings.ForeColor = System.Drawing.Color.White;
            this.btnSettings.Location = new System.Drawing.Point(350, 30);
            this.btnSettings.Name = "btnSettings";
            this.btnSettings.Size = new System.Drawing.Size(280, 100);
            this.btnSettings.TabIndex = 35;
            this.btnSettings.Text = "⚙️ الإعدادات";
            this.btnSettings.UseVisualStyleBackColor = false;
            this.btnSettings.Visible = false;
            this.btnSettings.Click += new System.EventHandler(this.btnSettings_Click);
            // 
            // btnBackup
            // 
            this.btnBackup.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(204)))), ((int)(((byte)(113)))));
            this.btnBackup.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBackup.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnBackup.ForeColor = System.Drawing.Color.White;
            this.btnBackup.Location = new System.Drawing.Point(31, 31);
            this.btnBackup.Name = "btnBackup";
            this.btnBackup.Size = new System.Drawing.Size(280, 100);
            this.btnBackup.TabIndex = 36;
            this.btnBackup.Text = "💾 النسخ الاحتياطي";
            this.btnBackup.UseVisualStyleBackColor = false;
            this.btnBackup.Visible = false;
            this.btnBackup.Click += new System.EventHandler(this.btnBackup_Click);
            // 
            // btnAlerts
            // 
            this.btnAlerts.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(196)))), ((int)(((byte)(15)))));
            this.btnAlerts.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAlerts.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnAlerts.ForeColor = System.Drawing.Color.White;
            this.btnAlerts.Location = new System.Drawing.Point(671, 151);
            this.btnAlerts.Name = "btnAlerts";
            this.btnAlerts.Size = new System.Drawing.Size(280, 100);
            this.btnAlerts.TabIndex = 37;
            this.btnAlerts.Text = "🔔 التنبيهات";
            this.btnAlerts.UseVisualStyleBackColor = false;
            this.btnAlerts.Visible = false;
            this.btnAlerts.Click += new System.EventHandler(this.btnAlerts_Click);
            // 
            // btnClose
            // 
            this.btnClose.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(57)))), ((int)(((byte)(43)))));
            this.btnClose.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClose.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnClose.ForeColor = System.Drawing.Color.White;
            this.btnClose.Location = new System.Drawing.Point(0, 700);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(980, 50);
            this.btnClose.TabIndex = 2;
            this.btnClose.Text = "إغلاق (ESC)";
            this.btnClose.UseVisualStyleBackColor = false;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // UnifiedActionsForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.AutoScroll = true;
            this.ClientSize = new System.Drawing.Size(980, 750);
            this.Controls.Add(this.panelActions);
            this.Controls.Add(this.panelTop);
            this.Controls.Add(this.btnClose);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Name = "UnifiedActionsForm";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.RightToLeftLayout = true;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "العمليات - InventaPro";
            this.Load += new System.EventHandler(this.UnifiedActionsForm_Load);
            this.panelTop.ResumeLayout(false);
            this.panelActions.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        private System.Windows.Forms.Button btnSaleReturns1;
    }
}
