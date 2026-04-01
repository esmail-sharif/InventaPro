namespace InventaPro.Forms
{
    partial class ReportsForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel panelTop;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Panel panelButtons;
        private System.Windows.Forms.Button btnProductsReport;
        private System.Windows.Forms.Button btnLowStockReport;
        private System.Windows.Forms.Button btnSalesReport;
        private System.Windows.Forms.Button btnPurchasesReport;
        private System.Windows.Forms.Button btnProfitReport;
        private System.Windows.Forms.Button btnPurchaseReturnsReport;
        private System.Windows.Forms.Button btnExport;
        private System.Windows.Forms.Button btnInventoryReport;
        private System.Windows.Forms.Button btnTopProductsReport;
        private System.Windows.Forms.Button btnTopCustomersReport;
        private System.Windows.Forms.Button btnExportExcel;
        private System.Windows.Forms.Button btnExportHTML;
        private System.Windows.Forms.Button btnSupplierPaymentProfit;
        private System.Windows.Forms.Button btnPricingHistory;
        private System.Windows.Forms.Button btnMarketDiscounts;
        private System.Windows.Forms.Button btnMarketDiscountsManage;
        private System.Windows.Forms.Button btnArchivedBatches;
        private System.Windows.Forms.Button btnOwnerDraw;
        private System.Windows.Forms.Button btnDiscountedBatches;
        private System.Windows.Forms.Button btnSupplierRebate;
        private System.Windows.Forms.Button btnRebateSummarySupplier;
        private System.Windows.Forms.Button btnRebateSummaryProduct;
        private System.Windows.Forms.Button btnSystemLogs;
        private System.Windows.Forms.Button btnSupplierDiscountBySupplier;
        private System.Windows.Forms.Button btnSupplierDiscountByCustomer;
        private System.Windows.Forms.Button btnSupplierDiscountByProduct;
        private System.Windows.Forms.Button btnDetailedSupplierDiscounts;
        private System.Windows.Forms.Button btnRefreshReport;
        private System.Windows.Forms.Button btnPrintReport;
        private System.Windows.Forms.Button btnPricingManagement;
        private System.Windows.Forms.Button btnDrawings;
        private System.Windows.Forms.Panel panelFilters;
        private System.Windows.Forms.Label lblFrom;
        private System.Windows.Forms.DateTimePicker dtpFrom;
        private System.Windows.Forms.Label lblTo;
        private System.Windows.Forms.DateTimePicker dtpTo;
        private System.Windows.Forms.Label lblSearch;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Button btnSaleReturnsReport;
        private System.Windows.Forms.Panel panelReport;
        private System.Windows.Forms.Label lblReportTitle;
        private System.Windows.Forms.DataGridView dgvReport;

        private System.Windows.Forms.TabControl tabControlReports;
        private System.Windows.Forms.TabPage tabPageSales;
        private System.Windows.Forms.TabPage tabPageInventory;
        private System.Windows.Forms.TabPage tabPageFinancial;
        private System.Windows.Forms.TabPage tabPageDiscounts;
        private System.Windows.Forms.TabPage tabPageManagement;
        private System.Windows.Forms.FlowLayoutPanel flowSales;
        private System.Windows.Forms.FlowLayoutPanel flowInventory;
        private System.Windows.Forms.FlowLayoutPanel flowFinancial;
        private System.Windows.Forms.FlowLayoutPanel flowDiscounts;
        private System.Windows.Forms.FlowLayoutPanel flowManagement;
        private System.Windows.Forms.Panel panelExport;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.panelTop = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.panelButtons = new System.Windows.Forms.Panel();
            this.tabControlReports = new System.Windows.Forms.TabControl();
            this.tabPageSales = new System.Windows.Forms.TabPage();
            this.flowSales = new System.Windows.Forms.FlowLayoutPanel();
            this.btnSalesReport = new System.Windows.Forms.Button();
            this.btnSaleReturnsReport = new System.Windows.Forms.Button();
            this.btnTopProductsReport = new System.Windows.Forms.Button();
            this.btnTopCustomersReport = new System.Windows.Forms.Button();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.lblSearch = new System.Windows.Forms.Label();
            this.tabPageInventory = new System.Windows.Forms.TabPage();
            this.flowInventory = new System.Windows.Forms.FlowLayoutPanel();
            this.btnProductsReport = new System.Windows.Forms.Button();
            this.btnInventoryReport = new System.Windows.Forms.Button();
            this.btnLowStockReport = new System.Windows.Forms.Button();
            this.btnArchivedBatches = new System.Windows.Forms.Button();
            this.btnDiscountedBatches = new System.Windows.Forms.Button();
            this.tabPageFinancial = new System.Windows.Forms.TabPage();
            this.flowFinancial = new System.Windows.Forms.FlowLayoutPanel();
            this.btnPurchasesReport = new System.Windows.Forms.Button();
            this.btnProfitReport = new System.Windows.Forms.Button();
            this.btnPurchaseReturnsReport = new System.Windows.Forms.Button();
            this.btnSupplierPaymentProfit = new System.Windows.Forms.Button();
            this.btnOwnerDraw = new System.Windows.Forms.Button();
            this.btnDrawings = new System.Windows.Forms.Button();
            this.tabPageDiscounts = new System.Windows.Forms.TabPage();
            this.flowDiscounts = new System.Windows.Forms.FlowLayoutPanel();
            this.btnMarketDiscounts = new System.Windows.Forms.Button();
            this.btnMarketDiscountsManage = new System.Windows.Forms.Button();
            this.btnSupplierRebate = new System.Windows.Forms.Button();
            this.btnRebateSummarySupplier = new System.Windows.Forms.Button();
            this.btnRebateSummaryProduct = new System.Windows.Forms.Button();
            this.btnSupplierDiscountBySupplier = new System.Windows.Forms.Button();
            this.btnSupplierDiscountByCustomer = new System.Windows.Forms.Button();
            this.btnSupplierDiscountByProduct = new System.Windows.Forms.Button();
            this.btnDetailedSupplierDiscounts = new System.Windows.Forms.Button();
            this.tabPageManagement = new System.Windows.Forms.TabPage();
            this.flowManagement = new System.Windows.Forms.FlowLayoutPanel();
            this.btnPricingHistory = new System.Windows.Forms.Button();
            this.btnPricingManagement = new System.Windows.Forms.Button();
            this.btnSystemLogs = new System.Windows.Forms.Button();
            this.btnRefreshReport = new System.Windows.Forms.Button();
            this.btnPrintReport = new System.Windows.Forms.Button();
            this.panelExport = new System.Windows.Forms.Panel();
            this.btnExportExcel = new System.Windows.Forms.Button();
            this.btnExportHTML = new System.Windows.Forms.Button();
            this.btnExport = new System.Windows.Forms.Button();
            this.panelFilters = new System.Windows.Forms.Panel();
            this.dtpTo = new System.Windows.Forms.DateTimePicker();
            this.lblTo = new System.Windows.Forms.Label();
            this.dtpFrom = new System.Windows.Forms.DateTimePicker();
            this.lblFrom = new System.Windows.Forms.Label();
            this.panelReport = new System.Windows.Forms.Panel();
            this.dgvReport = new System.Windows.Forms.DataGridView();
            this.lblReportTitle = new System.Windows.Forms.Label();
            this.panelTop.SuspendLayout();
            this.panelButtons.SuspendLayout();
            this.tabControlReports.SuspendLayout();
            this.tabPageSales.SuspendLayout();
            this.flowSales.SuspendLayout();
            this.tabPageInventory.SuspendLayout();
            this.flowInventory.SuspendLayout();
            this.tabPageFinancial.SuspendLayout();
            this.flowFinancial.SuspendLayout();
            this.tabPageDiscounts.SuspendLayout();
            this.flowDiscounts.SuspendLayout();
            this.tabPageManagement.SuspendLayout();
            this.flowManagement.SuspendLayout();
            this.panelExport.SuspendLayout();
            this.panelFilters.SuspendLayout();
            this.panelReport.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvReport)).BeginInit();
            this.SuspendLayout();
            // 
            // panelTop
            // 
            this.panelTop.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(152)))), ((int)(((byte)(219)))));
            this.panelTop.Controls.Add(this.lblTitle);
            this.panelTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTop.Location = new System.Drawing.Point(0, 0);
            this.panelTop.Name = "panelTop";
            this.panelTop.Size = new System.Drawing.Size(1200, 60);
            this.panelTop.TabIndex = 0;
            // 
            // lblTitle
            // 
            this.lblTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(0, 0);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(1200, 60);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "📊 التقارير";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // panelButtons
            // 
            this.panelButtons.BackColor = System.Drawing.Color.White;
            this.panelButtons.Controls.Add(this.tabControlReports);
            this.panelButtons.Controls.Add(this.panelExport);
            this.panelButtons.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelButtons.Location = new System.Drawing.Point(0, 60);
            this.panelButtons.Name = "panelButtons";
            this.panelButtons.Size = new System.Drawing.Size(1200, 250);
            this.panelButtons.TabIndex = 1;
            // 
            // tabControlReports
            // 
            this.tabControlReports.Controls.Add(this.tabPageSales);
            this.tabControlReports.Controls.Add(this.tabPageInventory);
            this.tabControlReports.Controls.Add(this.tabPageFinancial);
            this.tabControlReports.Controls.Add(this.tabPageDiscounts);
            this.tabControlReports.Controls.Add(this.tabPageManagement);
            this.tabControlReports.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControlReports.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.tabControlReports.Location = new System.Drawing.Point(0, 0);
            this.tabControlReports.Name = "tabControlReports";
            this.tabControlReports.RightToLeftLayout = true;
            this.tabControlReports.SelectedIndex = 0;
            this.tabControlReports.Size = new System.Drawing.Size(1200, 200);
            this.tabControlReports.TabIndex = 0;
            // 
            // tabPageSales
            // 
            this.tabPageSales.Controls.Add(this.flowSales);
            this.tabPageSales.Location = new System.Drawing.Point(4, 26);
            this.tabPageSales.Name = "tabPageSales";
            this.tabPageSales.Padding = new System.Windows.Forms.Padding(10);
            this.tabPageSales.Size = new System.Drawing.Size(1192, 170);
            this.tabPageSales.TabIndex = 0;
            this.tabPageSales.Text = "المبيعات والعملاء";
            this.tabPageSales.UseVisualStyleBackColor = true;
            // 
            // flowSales
            // 
            this.flowSales.Controls.Add(this.btnSalesReport);
            this.flowSales.Controls.Add(this.btnSaleReturnsReport);
            this.flowSales.Controls.Add(this.btnTopProductsReport);
            this.flowSales.Controls.Add(this.btnTopCustomersReport);
            this.flowSales.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flowSales.Location = new System.Drawing.Point(10, 10);
            this.flowSales.Name = "flowSales";
            this.flowSales.Size = new System.Drawing.Size(1172, 150);
            this.flowSales.TabIndex = 0;
            // 
            // btnSalesReport
            // 
            this.btnSalesReport.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(204)))), ((int)(((byte)(113)))));
            this.btnSalesReport.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSalesReport.ForeColor = System.Drawing.Color.White;
            this.btnSalesReport.Location = new System.Drawing.Point(992, 10);
            this.btnSalesReport.Margin = new System.Windows.Forms.Padding(10);
            this.btnSalesReport.Name = "btnSalesReport";
            this.btnSalesReport.Size = new System.Drawing.Size(170, 45);
            this.btnSalesReport.TabIndex = 0;
            this.btnSalesReport.Text = "تقرير المبيعات";
            this.btnSalesReport.UseVisualStyleBackColor = false;
            this.btnSalesReport.Click += new System.EventHandler(this.btnSalesReport_Click);
            // 
            // btnSaleReturnsReport
            // 
            this.btnSaleReturnsReport.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(76)))), ((int)(((byte)(60)))));
            this.btnSaleReturnsReport.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSaleReturnsReport.ForeColor = System.Drawing.Color.White;
            this.btnSaleReturnsReport.Location = new System.Drawing.Point(812, 10);
            this.btnSaleReturnsReport.Margin = new System.Windows.Forms.Padding(10);
            this.btnSaleReturnsReport.Name = "btnSaleReturnsReport";
            this.btnSaleReturnsReport.Size = new System.Drawing.Size(170, 45);
            this.btnSaleReturnsReport.TabIndex = 3;
            this.btnSaleReturnsReport.Text = "تقرير مرتجع المبيعات";
            this.btnSaleReturnsReport.UseVisualStyleBackColor = false;
            this.btnSaleReturnsReport.Click += new System.EventHandler(this.btnSaleReturnsReport_Click);
            // 
            // btnTopProductsReport
            // 
            this.btnTopProductsReport.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(126)))), ((int)(((byte)(34)))));
            this.btnTopProductsReport.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTopProductsReport.ForeColor = System.Drawing.Color.White;
            this.btnTopProductsReport.Location = new System.Drawing.Point(632, 10);
            this.btnTopProductsReport.Margin = new System.Windows.Forms.Padding(10);
            this.btnTopProductsReport.Name = "btnTopProductsReport";
            this.btnTopProductsReport.Size = new System.Drawing.Size(170, 45);
            this.btnTopProductsReport.TabIndex = 1;
            this.btnTopProductsReport.Text = "أكثر المنتجات مبيعاً";
            this.btnTopProductsReport.UseVisualStyleBackColor = false;
            this.btnTopProductsReport.Click += new System.EventHandler(this.btnTopProductsReport_Click);
            // 
            // btnTopCustomersReport
            // 
            this.btnTopCustomersReport.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(57)))), ((int)(((byte)(43)))));
            this.btnTopCustomersReport.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTopCustomersReport.ForeColor = System.Drawing.Color.White;
            this.btnTopCustomersReport.Location = new System.Drawing.Point(452, 10);
            this.btnTopCustomersReport.Margin = new System.Windows.Forms.Padding(10);
            this.btnTopCustomersReport.Name = "btnTopCustomersReport";
            this.btnTopCustomersReport.Size = new System.Drawing.Size(170, 45);
            this.btnTopCustomersReport.TabIndex = 2;
            this.btnTopCustomersReport.Text = "أكثر العملاء شراءً";
            this.btnTopCustomersReport.UseVisualStyleBackColor = false;
            this.btnTopCustomersReport.Click += new System.EventHandler(this.btnTopCustomersReport_Click);
            // 
            // tabPageInventory
            // 
            this.tabPageInventory.Controls.Add(this.flowInventory);
            this.tabPageInventory.Location = new System.Drawing.Point(4, 26);
            this.tabPageInventory.Name = "tabPageInventory";
            this.tabPageInventory.Padding = new System.Windows.Forms.Padding(10);
            this.tabPageInventory.Size = new System.Drawing.Size(1192, 170);
            this.tabPageInventory.TabIndex = 1;
            this.tabPageInventory.Text = "المخزون والمستودعات";
            this.tabPageInventory.UseVisualStyleBackColor = true;
            // 
            // flowInventory
            // 
            this.flowInventory.Controls.Add(this.btnProductsReport);
            this.flowInventory.Controls.Add(this.btnInventoryReport);
            this.flowInventory.Controls.Add(this.btnLowStockReport);
            this.flowInventory.Controls.Add(this.btnArchivedBatches);
            this.flowInventory.Controls.Add(this.btnDiscountedBatches);
            this.flowInventory.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flowInventory.Location = new System.Drawing.Point(10, 10);
            this.flowInventory.Name = "flowInventory";
            this.flowInventory.Size = new System.Drawing.Size(1172, 150);
            this.flowInventory.TabIndex = 0;
            // 
            // btnProductsReport
            // 
            this.btnProductsReport.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(152)))), ((int)(((byte)(219)))));
            this.btnProductsReport.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnProductsReport.ForeColor = System.Drawing.Color.White;
            this.btnProductsReport.Location = new System.Drawing.Point(992, 10);
            this.btnProductsReport.Margin = new System.Windows.Forms.Padding(10);
            this.btnProductsReport.Name = "btnProductsReport";
            this.btnProductsReport.Size = new System.Drawing.Size(170, 45);
            this.btnProductsReport.TabIndex = 0;
            this.btnProductsReport.Text = "تقرير المنتجات";
            this.btnProductsReport.UseVisualStyleBackColor = false;
            this.btnProductsReport.Click += new System.EventHandler(this.btnProductsReport_Click);
            // 
            // btnInventoryReport
            // 
            this.btnInventoryReport.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(188)))), ((int)(((byte)(156)))));
            this.btnInventoryReport.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnInventoryReport.ForeColor = System.Drawing.Color.White;
            this.btnInventoryReport.Location = new System.Drawing.Point(812, 10);
            this.btnInventoryReport.Margin = new System.Windows.Forms.Padding(10);
            this.btnInventoryReport.Name = "btnInventoryReport";
            this.btnInventoryReport.Size = new System.Drawing.Size(170, 45);
            this.btnInventoryReport.TabIndex = 1;
            this.btnInventoryReport.Text = "تقرير المخزون";
            this.btnInventoryReport.UseVisualStyleBackColor = false;
            this.btnInventoryReport.Click += new System.EventHandler(this.btnInventoryReport_Click);
            // 
            // btnLowStockReport
            // 
            this.btnLowStockReport.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(76)))), ((int)(((byte)(60)))));
            this.btnLowStockReport.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLowStockReport.ForeColor = System.Drawing.Color.White;
            this.btnLowStockReport.Location = new System.Drawing.Point(632, 10);
            this.btnLowStockReport.Margin = new System.Windows.Forms.Padding(10);
            this.btnLowStockReport.Name = "btnLowStockReport";
            this.btnLowStockReport.Size = new System.Drawing.Size(170, 45);
            this.btnLowStockReport.TabIndex = 2;
            this.btnLowStockReport.Text = "نقص المخزون";
            this.btnLowStockReport.UseVisualStyleBackColor = false;
            this.btnLowStockReport.Click += new System.EventHandler(this.btnLowStockReport_Click);
            // 
            // btnArchivedBatches
            // 
            this.btnArchivedBatches.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(127)))), ((int)(((byte)(140)))), ((int)(((byte)(141)))));
            this.btnArchivedBatches.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnArchivedBatches.ForeColor = System.Drawing.Color.White;
            this.btnArchivedBatches.Location = new System.Drawing.Point(452, 10);
            this.btnArchivedBatches.Margin = new System.Windows.Forms.Padding(10);
            this.btnArchivedBatches.Name = "btnArchivedBatches";
            this.btnArchivedBatches.Size = new System.Drawing.Size(170, 45);
            this.btnArchivedBatches.TabIndex = 3;
            this.btnArchivedBatches.Text = "دفعات مؤرشفة/نشطة";
            this.btnArchivedBatches.UseVisualStyleBackColor = false;
            this.btnArchivedBatches.Click += new System.EventHandler(this.btnArchivedBatches_Click);
            // 
            // btnDiscountedBatches
            // 
            this.btnDiscountedBatches.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(76)))), ((int)(((byte)(60)))));
            this.btnDiscountedBatches.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDiscountedBatches.ForeColor = System.Drawing.Color.White;
            this.btnDiscountedBatches.Location = new System.Drawing.Point(272, 10);
            this.btnDiscountedBatches.Margin = new System.Windows.Forms.Padding(10);
            this.btnDiscountedBatches.Name = "btnDiscountedBatches";
            this.btnDiscountedBatches.Size = new System.Drawing.Size(170, 45);
            this.btnDiscountedBatches.TabIndex = 4;
            this.btnDiscountedBatches.Text = "عرض الدفعات المخفضة";
            this.btnDiscountedBatches.UseVisualStyleBackColor = false;
            this.btnDiscountedBatches.Click += new System.EventHandler(this.btnDiscountedBatches_Click);
            // 
            // tabPageFinancial
            // 
            this.tabPageFinancial.Controls.Add(this.flowFinancial);
            this.tabPageFinancial.Location = new System.Drawing.Point(4, 26);
            this.tabPageFinancial.Name = "tabPageFinancial";
            this.tabPageFinancial.Padding = new System.Windows.Forms.Padding(10);
            this.tabPageFinancial.Size = new System.Drawing.Size(1192, 170);
            this.tabPageFinancial.TabIndex = 2;
            this.tabPageFinancial.Text = "المحاسبة والمالية";
            this.tabPageFinancial.UseVisualStyleBackColor = true;
            // 
            // flowFinancial
            // 
            this.flowFinancial.Controls.Add(this.btnPurchasesReport);
            this.flowFinancial.Controls.Add(this.btnPurchaseReturnsReport);
            this.flowFinancial.Controls.Add(this.btnProfitReport);
            this.flowFinancial.Controls.Add(this.btnSupplierPaymentProfit);
            this.flowFinancial.Controls.Add(this.btnOwnerDraw);
            this.flowFinancial.Controls.Add(this.btnDrawings);
            this.flowFinancial.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flowFinancial.Location = new System.Drawing.Point(10, 10);
            this.flowFinancial.Name = "flowFinancial";
            this.flowFinancial.Size = new System.Drawing.Size(1172, 150);
            this.flowFinancial.TabIndex = 0;
            // 
            // btnPurchasesReport
            // 
            this.btnPurchasesReport.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(155)))), ((int)(((byte)(89)))), ((int)(((byte)(182)))));
            this.btnPurchasesReport.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPurchasesReport.ForeColor = System.Drawing.Color.White;
            this.btnPurchasesReport.Location = new System.Drawing.Point(992, 10);
            this.btnPurchasesReport.Margin = new System.Windows.Forms.Padding(10);
            this.btnPurchasesReport.Name = "btnPurchasesReport";
            this.btnPurchasesReport.Size = new System.Drawing.Size(170, 45);
            this.btnPurchasesReport.TabIndex = 0;
            this.btnPurchasesReport.Text = "تقرير التوريد";
            this.btnPurchasesReport.UseVisualStyleBackColor = false;
            this.btnPurchasesReport.Click += new System.EventHandler(this.btnPurchasesReport_Click);
            // 
            // btnPurchaseReturnsReport
            // 
            this.btnPurchaseReturnsReport.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(57)))), ((int)(((byte)(43)))));
            this.btnPurchaseReturnsReport.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPurchaseReturnsReport.ForeColor = System.Drawing.Color.White;
            this.btnPurchaseReturnsReport.Location = new System.Drawing.Point(812, 10);
            this.btnPurchaseReturnsReport.Margin = new System.Windows.Forms.Padding(10);
            this.btnPurchaseReturnsReport.Name = "btnPurchaseReturnsReport";
            this.btnPurchaseReturnsReport.Size = new System.Drawing.Size(170, 45);
            this.btnPurchaseReturnsReport.TabIndex = 5;
            this.btnPurchaseReturnsReport.Text = "تقرير مرتجع المشتريات";
            this.btnPurchaseReturnsReport.UseVisualStyleBackColor = false;
            this.btnPurchaseReturnsReport.Click += new System.EventHandler(this.btnPurchaseReturnsReport_Click);
            // 
            // btnProfitReport
            // 
            this.btnProfitReport.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(196)))), ((int)(((byte)(15)))));
            this.btnProfitReport.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnProfitReport.ForeColor = System.Drawing.Color.White;
            this.btnProfitReport.Location = new System.Drawing.Point(632, 10);
            this.btnProfitReport.Margin = new System.Windows.Forms.Padding(10);
            this.btnProfitReport.Name = "btnProfitReport";
            this.btnProfitReport.Size = new System.Drawing.Size(170, 45);
            this.btnProfitReport.TabIndex = 1;
            this.btnProfitReport.Text = "تقرير الأرباح";
            this.btnProfitReport.UseVisualStyleBackColor = false;
            this.btnProfitReport.Click += new System.EventHandler(this.btnProfitReport_Click);
            // 
            // btnSupplierPaymentProfit
            // 
            this.btnSupplierPaymentProfit.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(188)))), ((int)(((byte)(156)))));
            this.btnSupplierPaymentProfit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSupplierPaymentProfit.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.btnSupplierPaymentProfit.ForeColor = System.Drawing.Color.White;
            this.btnSupplierPaymentProfit.Location = new System.Drawing.Point(92, 10);
            this.btnSupplierPaymentProfit.Margin = new System.Windows.Forms.Padding(10);
            this.btnSupplierPaymentProfit.Name = "btnSupplierPaymentProfit";
            this.btnSupplierPaymentProfit.Size = new System.Drawing.Size(170, 45);
            this.btnSupplierPaymentProfit.TabIndex = 2;
            this.btnSupplierPaymentProfit.Text = "إيرادات (عمولات الشركات)";
            this.btnSupplierPaymentProfit.UseVisualStyleBackColor = false;
            this.btnSupplierPaymentProfit.Click += new System.EventHandler(this.btnSupplierPaymentProfit_Click);
            // 
            // btnOwnerDraw
            // 
            this.btnOwnerDraw.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(152)))), ((int)(((byte)(219)))));
            this.btnOwnerDraw.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnOwnerDraw.ForeColor = System.Drawing.Color.White;
            this.btnOwnerDraw.Location = new System.Drawing.Point(452, 10);
            this.btnOwnerDraw.Margin = new System.Windows.Forms.Padding(10);
            this.btnOwnerDraw.Name = "btnOwnerDraw";
            this.btnOwnerDraw.Size = new System.Drawing.Size(170, 45);
            this.btnOwnerDraw.TabIndex = 3;
            this.btnOwnerDraw.Text = "تقرير المسحوبات";
            this.btnOwnerDraw.UseVisualStyleBackColor = false;
            this.btnOwnerDraw.Click += new System.EventHandler(this.btnOwnerDraw_Click);
            // 
            // btnDrawings
            // 
            this.btnDrawings.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(76)))), ((int)(((byte)(60)))));
            this.btnDrawings.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDrawings.ForeColor = System.Drawing.Color.White;
            this.btnDrawings.Location = new System.Drawing.Point(272, 10);
            this.btnDrawings.Margin = new System.Windows.Forms.Padding(10);
            this.btnDrawings.Name = "btnDrawings";
            this.btnDrawings.Size = new System.Drawing.Size(170, 45);
            this.btnDrawings.TabIndex = 4;
            this.btnDrawings.Text = "سند مسحوبات";
            this.btnDrawings.UseVisualStyleBackColor = false;
            this.btnDrawings.Click += new System.EventHandler(this.btnDrawings_Click);
            // 
            // tabPageDiscounts
            // 
            this.tabPageDiscounts.Controls.Add(this.flowDiscounts);
            this.tabPageDiscounts.Location = new System.Drawing.Point(4, 26);
            this.tabPageDiscounts.Name = "tabPageDiscounts";
            this.tabPageDiscounts.Padding = new System.Windows.Forms.Padding(10);
            this.tabPageDiscounts.Size = new System.Drawing.Size(1192, 170);
            this.tabPageDiscounts.TabIndex = 3;
            this.tabPageDiscounts.Text = "الخصومات والبونصة";
            this.tabPageDiscounts.UseVisualStyleBackColor = true;
            // 
            // flowDiscounts
            // 
            this.flowDiscounts.Controls.Add(this.btnMarketDiscounts);
            this.flowDiscounts.Controls.Add(this.btnMarketDiscountsManage);
            this.flowDiscounts.Controls.Add(this.btnSupplierRebate);
            this.flowDiscounts.Controls.Add(this.btnRebateSummarySupplier);
            this.flowDiscounts.Controls.Add(this.btnRebateSummaryProduct);
            this.flowDiscounts.Controls.Add(this.btnSupplierDiscountBySupplier);
            this.flowDiscounts.Controls.Add(this.btnSupplierDiscountByCustomer);
            this.flowDiscounts.Controls.Add(this.btnSupplierDiscountByProduct);
            this.flowDiscounts.Controls.Add(this.btnDetailedSupplierDiscounts);
            this.flowDiscounts.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flowDiscounts.Location = new System.Drawing.Point(10, 10);
            this.flowDiscounts.Name = "flowDiscounts";
            this.flowDiscounts.Size = new System.Drawing.Size(1172, 150);
            this.flowDiscounts.TabIndex = 0;
            // 
            // btnMarketDiscounts
            // 
            this.btnMarketDiscounts.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(155)))), ((int)(((byte)(89)))), ((int)(((byte)(182)))));
            this.btnMarketDiscounts.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMarketDiscounts.ForeColor = System.Drawing.Color.White;
            this.btnMarketDiscounts.Location = new System.Drawing.Point(992, 10);
            this.btnMarketDiscounts.Margin = new System.Windows.Forms.Padding(10);
            this.btnMarketDiscounts.Name = "btnMarketDiscounts";
            this.btnMarketDiscounts.Size = new System.Drawing.Size(170, 45);
            this.btnMarketDiscounts.TabIndex = 0;
            this.btnMarketDiscounts.Text = "خصومات السوق";
            this.btnMarketDiscounts.UseVisualStyleBackColor = false;
            this.btnMarketDiscounts.Click += new System.EventHandler(this.btnMarketDiscounts_Click);
            // 
            // btnMarketDiscountsManage
            // 
            this.btnMarketDiscountsManage.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(73)))), ((int)(((byte)(94)))));
            this.btnMarketDiscountsManage.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMarketDiscountsManage.ForeColor = System.Drawing.Color.White;
            this.btnMarketDiscountsManage.Location = new System.Drawing.Point(812, 10);
            this.btnMarketDiscountsManage.Margin = new System.Windows.Forms.Padding(10);
            this.btnMarketDiscountsManage.Name = "btnMarketDiscountsManage";
            this.btnMarketDiscountsManage.Size = new System.Drawing.Size(170, 45);
            this.btnMarketDiscountsManage.TabIndex = 1;
            this.btnMarketDiscountsManage.Text = "إدارة خصومات السوق";
            this.btnMarketDiscountsManage.UseVisualStyleBackColor = false;
            this.btnMarketDiscountsManage.Click += new System.EventHandler(this.btnMarketDiscountsManage_Click);
            // 
            // btnSupplierRebate
            // 
            this.btnSupplierRebate.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(160)))), ((int)(((byte)(133)))));
            this.btnSupplierRebate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSupplierRebate.ForeColor = System.Drawing.Color.White;
            this.btnSupplierRebate.Location = new System.Drawing.Point(632, 10);
            this.btnSupplierRebate.Margin = new System.Windows.Forms.Padding(10);
            this.btnSupplierRebate.Name = "btnSupplierRebate";
            this.btnSupplierRebate.Size = new System.Drawing.Size(170, 45);
            this.btnSupplierRebate.TabIndex = 2;
            this.btnSupplierRebate.Text = "واجهة البونصة";
            this.btnSupplierRebate.UseVisualStyleBackColor = false;
            this.btnSupplierRebate.Click += new System.EventHandler(this.btnSupplierRebate_Click);
            // 
            // btnRebateSummarySupplier
            // 
            this.btnRebateSummarySupplier.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(39)))), ((int)(((byte)(174)))), ((int)(((byte)(96)))));
            this.btnRebateSummarySupplier.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRebateSummarySupplier.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.btnRebateSummarySupplier.ForeColor = System.Drawing.Color.White;
            this.btnRebateSummarySupplier.Location = new System.Drawing.Point(452, 10);
            this.btnRebateSummarySupplier.Margin = new System.Windows.Forms.Padding(10);
            this.btnRebateSummarySupplier.Name = "btnRebateSummarySupplier";
            this.btnRebateSummarySupplier.Size = new System.Drawing.Size(170, 45);
            this.btnRebateSummarySupplier.TabIndex = 3;
            this.btnRebateSummarySupplier.Text = "ملخص البونصة (شركة)";
            this.btnRebateSummarySupplier.UseVisualStyleBackColor = false;
            this.btnRebateSummarySupplier.Click += new System.EventHandler(this.btnRebateSummarySupplier_Click);
            // 
            // btnRebateSummaryProduct
            // 
            this.btnRebateSummaryProduct.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(142)))), ((int)(((byte)(68)))), ((int)(((byte)(173)))));
            this.btnRebateSummaryProduct.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRebateSummaryProduct.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.btnRebateSummaryProduct.ForeColor = System.Drawing.Color.White;
            this.btnRebateSummaryProduct.Location = new System.Drawing.Point(272, 10);
            this.btnRebateSummaryProduct.Margin = new System.Windows.Forms.Padding(10);
            this.btnRebateSummaryProduct.Name = "btnRebateSummaryProduct";
            this.btnRebateSummaryProduct.Size = new System.Drawing.Size(170, 45);
            this.btnRebateSummaryProduct.TabIndex = 4;
            this.btnRebateSummaryProduct.Text = "ملخص البونصة (منتج)";
            this.btnRebateSummaryProduct.UseVisualStyleBackColor = false;
            this.btnRebateSummaryProduct.Click += new System.EventHandler(this.btnRebateSummaryProduct_Click);
            // 
            // btnSupplierDiscountBySupplier
            // 
            this.btnSupplierDiscountBySupplier.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(39)))), ((int)(((byte)(174)))), ((int)(((byte)(96)))));
            this.btnSupplierDiscountBySupplier.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSupplierDiscountBySupplier.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.btnSupplierDiscountBySupplier.ForeColor = System.Drawing.Color.White;
            this.btnSupplierDiscountBySupplier.Location = new System.Drawing.Point(92, 10);
            this.btnSupplierDiscountBySupplier.Margin = new System.Windows.Forms.Padding(10);
            this.btnSupplierDiscountBySupplier.Name = "btnSupplierDiscountBySupplier";
            this.btnSupplierDiscountBySupplier.Size = new System.Drawing.Size(170, 45);
            this.btnSupplierDiscountBySupplier.TabIndex = 5;
            this.btnSupplierDiscountBySupplier.Text = "خصم الشركات (شركة)";
            this.btnSupplierDiscountBySupplier.UseVisualStyleBackColor = false;
            this.btnSupplierDiscountBySupplier.Click += new System.EventHandler(this.btnSupplierDiscountBySupplier_Click);
            // 
            // btnSupplierDiscountByCustomer
            // 
            this.btnSupplierDiscountByCustomer.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(128)))), ((int)(((byte)(185)))));
            this.btnSupplierDiscountByCustomer.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSupplierDiscountByCustomer.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.btnSupplierDiscountByCustomer.ForeColor = System.Drawing.Color.White;
            this.btnSupplierDiscountByCustomer.Location = new System.Drawing.Point(992, 75);
            this.btnSupplierDiscountByCustomer.Margin = new System.Windows.Forms.Padding(10);
            this.btnSupplierDiscountByCustomer.Name = "btnSupplierDiscountByCustomer";
            this.btnSupplierDiscountByCustomer.Size = new System.Drawing.Size(170, 45);
            this.btnSupplierDiscountByCustomer.TabIndex = 6;
            this.btnSupplierDiscountByCustomer.Text = "خصم الشركات (عميل)";
            this.btnSupplierDiscountByCustomer.UseVisualStyleBackColor = false;
            this.btnSupplierDiscountByCustomer.Click += new System.EventHandler(this.btnSupplierDiscountByCustomer_Click);
            // 
            // btnSupplierDiscountByProduct
            // 
            this.btnSupplierDiscountByProduct.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(142)))), ((int)(((byte)(68)))), ((int)(((byte)(173)))));
            this.btnSupplierDiscountByProduct.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSupplierDiscountByProduct.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.btnSupplierDiscountByProduct.ForeColor = System.Drawing.Color.White;
            this.btnSupplierDiscountByProduct.Location = new System.Drawing.Point(812, 75);
            this.btnSupplierDiscountByProduct.Margin = new System.Windows.Forms.Padding(10);
            this.btnSupplierDiscountByProduct.Name = "btnSupplierDiscountByProduct";
            this.btnSupplierDiscountByProduct.Size = new System.Drawing.Size(170, 45);
            this.btnSupplierDiscountByProduct.TabIndex = 7;
            this.btnSupplierDiscountByProduct.Text = "خصم الشركات (منتج)";
            this.btnSupplierDiscountByProduct.UseVisualStyleBackColor = false;
            this.btnSupplierDiscountByProduct.Click += new System.EventHandler(this.btnSupplierDiscountByProduct_Click);
            // 
            // btnDetailedSupplierDiscounts
            // 
            this.btnDetailedSupplierDiscounts.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.btnDetailedSupplierDiscounts.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDetailedSupplierDiscounts.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.btnDetailedSupplierDiscounts.ForeColor = System.Drawing.Color.White;
            this.btnDetailedSupplierDiscounts.Location = new System.Drawing.Point(632, 75);
            this.btnDetailedSupplierDiscounts.Margin = new System.Windows.Forms.Padding(10);
            this.btnDetailedSupplierDiscounts.Name = "btnDetailedSupplierDiscounts";
            this.btnDetailedSupplierDiscounts.Size = new System.Drawing.Size(170, 45);
            this.btnDetailedSupplierDiscounts.TabIndex = 8;
            this.btnDetailedSupplierDiscounts.Text = "خصومات الشركات (تفصيلي)";
            this.btnDetailedSupplierDiscounts.UseVisualStyleBackColor = false;
            this.btnDetailedSupplierDiscounts.Click += new System.EventHandler(this.btnDetailedSupplierDiscounts_Click);
            // 
            // tabPageManagement
            // 
            this.tabPageManagement.Controls.Add(this.flowManagement);
            this.tabPageManagement.Location = new System.Drawing.Point(4, 26);
            this.tabPageManagement.Name = "tabPageManagement";
            this.tabPageManagement.Padding = new System.Windows.Forms.Padding(10);
            this.tabPageManagement.Size = new System.Drawing.Size(1192, 170);
            this.tabPageManagement.TabIndex = 4;
            this.tabPageManagement.Text = "الإدارة والنظام";
            this.tabPageManagement.UseVisualStyleBackColor = true;
            // 
            // flowManagement
            // 
            this.flowManagement.Controls.Add(this.btnPricingHistory);
            this.flowManagement.Controls.Add(this.btnPricingManagement);
            this.flowManagement.Controls.Add(this.btnSystemLogs);
            this.flowManagement.Controls.Add(this.btnRefreshReport);
            this.flowManagement.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flowManagement.Location = new System.Drawing.Point(10, 10);
            this.flowManagement.Name = "flowManagement";
            this.flowManagement.Size = new System.Drawing.Size(1172, 150);
            this.flowManagement.TabIndex = 0;
            // 
            // btnPricingHistory
            // 
            this.btnPricingHistory.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(152)))), ((int)(((byte)(219)))));
            this.btnPricingHistory.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPricingHistory.ForeColor = System.Drawing.Color.White;
            this.btnPricingHistory.Location = new System.Drawing.Point(992, 10);
            this.btnPricingHistory.Margin = new System.Windows.Forms.Padding(10);
            this.btnPricingHistory.Name = "btnPricingHistory";
            this.btnPricingHistory.Size = new System.Drawing.Size(170, 45);
            this.btnPricingHistory.TabIndex = 0;
            this.btnPricingHistory.Text = "سجل الأسعار";
            this.btnPricingHistory.UseVisualStyleBackColor = false;
            this.btnPricingHistory.Click += new System.EventHandler(this.btnPricingHistory_Click);
            // 
            // btnPricingManagement
            // 
            this.btnPricingManagement.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(196)))), ((int)(((byte)(15)))));
            this.btnPricingManagement.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPricingManagement.ForeColor = System.Drawing.Color.White;
            this.btnPricingManagement.Location = new System.Drawing.Point(812, 10);
            this.btnPricingManagement.Margin = new System.Windows.Forms.Padding(10);
            this.btnPricingManagement.Name = "btnPricingManagement";
            this.btnPricingManagement.Size = new System.Drawing.Size(170, 45);
            this.btnPricingManagement.TabIndex = 1;
            this.btnPricingManagement.Text = "إدارة سجل الأسعار";
            this.btnPricingManagement.UseVisualStyleBackColor = false;
            this.btnPricingManagement.Click += new System.EventHandler(this.btnPricingManagement_Click);
            // 
            // btnSystemLogs
            // 
            this.btnSystemLogs.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(73)))), ((int)(((byte)(94)))));
            this.btnSystemLogs.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSystemLogs.ForeColor = System.Drawing.Color.White;
            this.btnSystemLogs.Location = new System.Drawing.Point(632, 10);
            this.btnSystemLogs.Margin = new System.Windows.Forms.Padding(10);
            this.btnSystemLogs.Name = "btnSystemLogs";
            this.btnSystemLogs.Size = new System.Drawing.Size(170, 45);
            this.btnSystemLogs.TabIndex = 2;
            this.btnSystemLogs.Text = "سجلات النظام";
            this.btnSystemLogs.UseVisualStyleBackColor = false;
            this.btnSystemLogs.Click += new System.EventHandler(this.btnSystemLogs_Click);
            // 
            // btnRefreshReport
            // 
            this.btnRefreshReport.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(73)))), ((int)(((byte)(94)))));
            this.btnRefreshReport.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRefreshReport.ForeColor = System.Drawing.Color.White;
            this.btnRefreshReport.Location = new System.Drawing.Point(452, 10);
            this.btnRefreshReport.Margin = new System.Windows.Forms.Padding(10);
            this.btnRefreshReport.Name = "btnRefreshReport";
            this.btnRefreshReport.Size = new System.Drawing.Size(170, 45);
            this.btnRefreshReport.TabIndex = 3;
            this.btnRefreshReport.Text = "تحديث التقرير";
            this.btnRefreshReport.UseVisualStyleBackColor = false;
            this.btnRefreshReport.Click += new System.EventHandler(this.btnRefreshReport_Click);
            // 
            // btnPrintReport
            // 
            this.btnPrintReport.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(155)))), ((int)(((byte)(89)))), ((int)(((byte)(182)))));
            this.btnPrintReport.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPrintReport.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnPrintReport.ForeColor = System.Drawing.Color.White;
            this.btnPrintReport.Location = new System.Drawing.Point(400, 5);
            this.btnPrintReport.Name = "btnPrintReport";
            this.btnPrintReport.Size = new System.Drawing.Size(150, 35);
            this.btnPrintReport.TabIndex = 3;
            this.btnPrintReport.Text = "🖨️ طباعة التقرير";
            this.btnPrintReport.UseVisualStyleBackColor = false;
            this.btnPrintReport.Click += new System.EventHandler(this.btnPrintReport_Click);
            // 
            // panelExport
            // 
            this.panelExport.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(240)))), ((int)(((byte)(241)))));
            this.panelExport.Controls.Add(this.btnPrintReport);
            this.panelExport.Controls.Add(this.btnExportExcel);
            this.panelExport.Controls.Add(this.btnExportHTML);
            this.panelExport.Controls.Add(this.btnExport);
            this.panelExport.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelExport.Location = new System.Drawing.Point(0, 190);
            this.panelExport.Name = "panelExport";
            this.panelExport.Size = new System.Drawing.Size(1200, 60);
            this.panelExport.TabIndex = 1;
            // 
            // btnExportExcel
            // 
            this.btnExportExcel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(39)))), ((int)(((byte)(174)))), ((int)(((byte)(96)))));
            this.btnExportExcel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExportExcel.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnExportExcel.ForeColor = System.Drawing.Color.White;
            this.btnExportExcel.Location = new System.Drawing.Point(1000, 10);
            this.btnExportExcel.Name = "btnExportExcel";
            this.btnExportExcel.Size = new System.Drawing.Size(150, 40);
            this.btnExportExcel.TabIndex = 0;
            this.btnExportExcel.Text = "📊 تصدير Excel";
            this.btnExportExcel.UseVisualStyleBackColor = false;
            this.btnExportExcel.Click += new System.EventHandler(this.btnExportExcel_Click);
            // 
            // btnExportHTML
            // 
            this.btnExportHTML.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(128)))), ((int)(((byte)(185)))));
            this.btnExportHTML.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExportHTML.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnExportHTML.ForeColor = System.Drawing.Color.White;
            this.btnExportHTML.Location = new System.Drawing.Point(840, 10);
            this.btnExportHTML.Name = "btnExportHTML";
            this.btnExportHTML.Size = new System.Drawing.Size(150, 40);
            this.btnExportHTML.TabIndex = 1;
            this.btnExportHTML.Text = "🌐 تصدير HTML";
            this.btnExportHTML.UseVisualStyleBackColor = false;
            this.btnExportHTML.Click += new System.EventHandler(this.btnExportHTML_Click);
            // 
            // btnExport
            // 
            this.btnExport.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(149)))), ((int)(((byte)(165)))), ((int)(((byte)(166)))));
            this.btnExport.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExport.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnExport.ForeColor = System.Drawing.Color.White;
            this.btnExport.Location = new System.Drawing.Point(680, 10);
            this.btnExport.Name = "btnExport";
            this.btnExport.Size = new System.Drawing.Size(150, 40);
            this.btnExport.TabIndex = 2;
            this.btnExport.Text = "📝 تصدير CSV";
            this.btnExport.UseVisualStyleBackColor = false;
            this.btnExport.Click += new System.EventHandler(this.btnExport_Click);
            // 
            // btnPrintReport
            // 
            this.btnPrintReport.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(155)))), ((int)(((byte)(89)))), ((int)(((byte)(182)))));
            this.btnPrintReport.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPrintReport.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnPrintReport.ForeColor = System.Drawing.Color.White;
            this.btnPrintReport.Location = new System.Drawing.Point(520, 10);
            this.btnPrintReport.Name = "btnPrintReport";
            this.btnPrintReport.Size = new System.Drawing.Size(150, 40);
            this.btnPrintReport.TabIndex = 3;
            this.btnPrintReport.Text = "🖨️ طباعة";
            this.btnPrintReport.UseVisualStyleBackColor = false;
            this.btnPrintReport.Click += new System.EventHandler(this.btnPrintReport_Click);
            // 
            // panelFilters
            // 
            this.panelFilters.BackColor = System.Drawing.Color.White;
            this.panelFilters.Controls.Add(this.txtSearch);
            this.panelFilters.Controls.Add(this.lblSearch);
            this.panelFilters.Controls.Add(this.dtpTo);
            this.panelFilters.Controls.Add(this.lblTo);
            this.panelFilters.Controls.Add(this.dtpFrom);
            this.panelFilters.Controls.Add(this.lblFrom);
            this.panelFilters.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelFilters.Location = new System.Drawing.Point(0, 310);
            this.panelFilters.Name = "panelFilters";
            this.panelFilters.Padding = new System.Windows.Forms.Padding(20);
            this.panelFilters.Size = new System.Drawing.Size(1200, 60);
            this.panelFilters.TabIndex = 2;
            // 
            // txtSearch
            // 
            this.txtSearch.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtSearch.Location = new System.Drawing.Point(20, 17);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(350, 25);
            this.txtSearch.TabIndex = 5;
            this.txtSearch.TextChanged += new System.EventHandler(this.txtSearch_TextChanged);
            // 
            // lblSearch
            // 
            this.lblSearch.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblSearch.Location = new System.Drawing.Point(380, 20);
            this.lblSearch.Name = "lblSearch";
            this.lblSearch.Size = new System.Drawing.Size(100, 25);
            this.lblSearch.TabIndex = 4;
            this.lblSearch.Text = "بحث سريع:";
            this.lblSearch.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // dtpTo
            // 
            this.dtpTo.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.dtpTo.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpTo.Location = new System.Drawing.Point(650, 17);
            this.dtpTo.Name = "dtpTo";
            this.dtpTo.Size = new System.Drawing.Size(190, 25);
            this.dtpTo.TabIndex = 3;
            // 
            // lblTo
            // 
            this.lblTo.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblTo.Location = new System.Drawing.Point(850, 20);
            this.lblTo.Name = "lblTo";
            this.lblTo.Size = new System.Drawing.Size(40, 25);
            this.lblTo.TabIndex = 2;
            this.lblTo.Text = "إلى:";
            this.lblTo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // dtpFrom
            // 
            this.dtpFrom.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.dtpFrom.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpFrom.Location = new System.Drawing.Point(900, 17);
            this.dtpFrom.Name = "dtpFrom";
            this.dtpFrom.Size = new System.Drawing.Size(190, 25);
            this.dtpFrom.TabIndex = 1;
            // 
            // lblFrom
            // 
            this.lblFrom.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblFrom.Location = new System.Drawing.Point(1100, 20);
            this.lblFrom.Name = "lblFrom";
            this.lblFrom.Size = new System.Drawing.Size(50, 25);
            this.lblFrom.TabIndex = 0;
            this.lblFrom.Text = "من:";
            this.lblFrom.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // panelReport
            // 
            this.panelReport.BackColor = System.Drawing.Color.White;
            this.panelReport.Controls.Add(this.dgvReport);
            this.panelReport.Controls.Add(this.lblReportTitle);
            this.panelReport.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelReport.Location = new System.Drawing.Point(0, 370);
            this.panelReport.Name = "panelReport";
            this.panelReport.Padding = new System.Windows.Forms.Padding(20);
            this.panelReport.Size = new System.Drawing.Size(1200, 332);
            this.panelReport.TabIndex = 3;
            this.panelReport.Paint += new System.Windows.Forms.PaintEventHandler(this.panelReport_Paint);
            // 
            // dgvReport
            // 
            this.dgvReport.AllowUserToAddRows = false;
            this.dgvReport.AllowUserToDeleteRows = false;
            this.dgvReport.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvReport.BackgroundColor = System.Drawing.Color.White;
            this.dgvReport.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvReport.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvReport.Location = new System.Drawing.Point(20, 50);
            this.dgvReport.Name = "dgvReport";
            this.dgvReport.ReadOnly = true;
            this.dgvReport.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvReport.Size = new System.Drawing.Size(1160, 262);
            this.dgvReport.TabIndex = 1;
            // 
            // lblReportTitle
            // 
            this.lblReportTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblReportTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblReportTitle.Location = new System.Drawing.Point(20, 20);
            this.lblReportTitle.Name = "lblReportTitle";
            this.lblReportTitle.Size = new System.Drawing.Size(1160, 30);
            this.lblReportTitle.TabIndex = 0;
            this.lblReportTitle.Text = "اختر نوع التقرير";
            this.lblReportTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // ReportsForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.AutoScroll = true;
            this.ClientSize = new System.Drawing.Size(1200, 702);
            this.Controls.Add(this.panelReport);
            this.Controls.Add(this.panelFilters);
            this.Controls.Add(this.panelButtons);
            this.Controls.Add(this.panelTop);
            this.Name = "ReportsForm";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.RightToLeftLayout = true;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "التقارير - InventaPro";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.ReportsForm_Load);
            this.panelTop.ResumeLayout(false);
            this.panelButtons.ResumeLayout(false);
            this.tabControlReports.ResumeLayout(false);
            this.tabPageSales.ResumeLayout(false);
            this.flowSales.ResumeLayout(false);
            this.tabPageInventory.ResumeLayout(false);
            this.flowInventory.ResumeLayout(false);
            this.tabPageFinancial.ResumeLayout(false);
            this.flowFinancial.ResumeLayout(false);
            this.tabPageDiscounts.ResumeLayout(false);
            this.flowDiscounts.ResumeLayout(false);
            this.tabPageManagement.ResumeLayout(false);
            this.flowManagement.ResumeLayout(false);
            this.panelExport.ResumeLayout(false);
            this.panelFilters.ResumeLayout(false);
            this.panelReport.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvReport)).EndInit();
            this.ResumeLayout(false);

        }
    }
}
