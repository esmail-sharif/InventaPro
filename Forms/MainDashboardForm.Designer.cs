using System.Drawing;
using System.Windows.Forms;

namespace InventaPro.Forms
{
    partial class MainDashboardForm
    {
        private System.ComponentModel.IContainer components = null;
        
        // Header
        private Panel panelHeader;
        private Label lblAppTitle;
        private Label lblUserName;
        private Label lblUserRole;
        private Button btnLogout;
        private Button btnRefresh;
        
        // Stats Panel
        private Panel panelStats;
        private Panel cardTodaySales;
        private Panel cardTodayPurchases;
        private Panel cardLowStock;
        private Panel cardPendingPayments;
        private Panel cardTotalProducts;
        private Panel cardNearExpiry;
        
        private Label lblTodaySalesTitle;
        private Label lblTodaySalesValue;
        private Label lblTodayPurchasesTitle;
        private Label lblTodayPurchasesValue;
        private Label lblLowStockTitle;
        private Label lblLowStockValue;
        private Label lblPendingPaymentsTitle;
        private Label lblPendingPaymentsValue;
        private Label lblTotalProductsTitle;
        private Label lblTotalProductsValue;
        private Label lblNearExpiryTitle;
        private Label lblNearExpiryValue;
        
        // Main Buttons Panel
        private FlowLayoutPanel panelButtons;
        private Button btnSales;
        private Button btnPurchases;
        private Button btnProducts;
        private Button btnInventory;
        private Button btnReports;
        private Button btnAccounts;
        private Button btnAccounting;
        private Button btnSettings;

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
            this.panelHeader = new System.Windows.Forms.Panel();
            this.lblAppTitle = new System.Windows.Forms.Label();
            this.lblUserName = new System.Windows.Forms.Label();
            this.lblUserRole = new System.Windows.Forms.Label();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.btnLogout = new System.Windows.Forms.Button();
            this.panelStats = new System.Windows.Forms.Panel();
            this.cardTodaySales = new System.Windows.Forms.Panel();
            this.lblTodaySalesTitle = new System.Windows.Forms.Label();
            this.lblTodaySalesValue = new System.Windows.Forms.Label();
            this.cardTodayPurchases = new System.Windows.Forms.Panel();
            this.lblTodayPurchasesTitle = new System.Windows.Forms.Label();
            this.lblTodayPurchasesValue = new System.Windows.Forms.Label();
            this.cardLowStock = new System.Windows.Forms.Panel();
            this.lblLowStockTitle = new System.Windows.Forms.Label();
            this.lblLowStockValue = new System.Windows.Forms.Label();
            this.cardPendingPayments = new System.Windows.Forms.Panel();
            this.lblPendingPaymentsTitle = new System.Windows.Forms.Label();
            this.lblPendingPaymentsValue = new System.Windows.Forms.Label();
            this.cardTotalProducts = new System.Windows.Forms.Panel();
            this.lblTotalProductsTitle = new System.Windows.Forms.Label();
            this.lblTotalProductsValue = new System.Windows.Forms.Label();
            this.cardNearExpiry = new System.Windows.Forms.Panel();
            this.lblNearExpiryTitle = new System.Windows.Forms.Label();
            this.lblNearExpiryValue = new System.Windows.Forms.Label();
            this.panelButtons = new System.Windows.Forms.FlowLayoutPanel();
            this.btnSales = new System.Windows.Forms.Button();
            this.btnPurchases = new System.Windows.Forms.Button();
            this.btnProducts = new System.Windows.Forms.Button();
            this.btnInventory = new System.Windows.Forms.Button();
            this.btnReports = new System.Windows.Forms.Button();
            this.btnAccounts = new System.Windows.Forms.Button();
            this.btnAccounting = new System.Windows.Forms.Button();
            this.btnSettings = new System.Windows.Forms.Button();
            this.panelHeader.SuspendLayout();
            this.panelStats.SuspendLayout();
            this.cardTodaySales.SuspendLayout();
            this.cardTodayPurchases.SuspendLayout();
            this.cardLowStock.SuspendLayout();
            this.cardPendingPayments.SuspendLayout();
            this.cardTotalProducts.SuspendLayout();
            this.cardNearExpiry.SuspendLayout();
            this.panelButtons.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelHeader
            // 
            this.panelHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(73)))), ((int)(((byte)(94)))));
            this.panelHeader.Controls.Add(this.lblAppTitle);
            this.panelHeader.Controls.Add(this.lblUserName);
            this.panelHeader.Controls.Add(this.lblUserRole);
            this.panelHeader.Controls.Add(this.btnRefresh);
            this.panelHeader.Controls.Add(this.btnLogout);
            this.panelHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelHeader.Location = new System.Drawing.Point(0, 0);
            this.panelHeader.Name = "panelHeader";
            this.panelHeader.Size = new System.Drawing.Size(1600, 80);
            this.panelHeader.TabIndex = 0;
            // 
            // lblAppTitle
            // 
            this.lblAppTitle.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblAppTitle.ForeColor = System.Drawing.Color.White;
            this.lblAppTitle.Location = new System.Drawing.Point(20, 15);
            this.lblAppTitle.Name = "lblAppTitle";
            this.lblAppTitle.Size = new System.Drawing.Size(600, 50);
            this.lblAppTitle.TabIndex = 0;
            this.lblAppTitle.Text = "📦 InventaPro - نظام إدارة المخزون والمبيعات";
            this.lblAppTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblUserName
            // 
            this.lblUserName.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblUserName.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblUserName.ForeColor = System.Drawing.Color.White;
            this.lblUserName.Location = new System.Drawing.Point(1000, 15);
            this.lblUserName.Name = "lblUserName";
            this.lblUserName.Size = new System.Drawing.Size(200, 25);
            this.lblUserName.TabIndex = 1;
            this.lblUserName.Text = "المستخدم";
            this.lblUserName.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblUserRole
            // 
            this.lblUserRole.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblUserRole.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblUserRole.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(189)))), ((int)(((byte)(195)))), ((int)(((byte)(199)))));
            this.lblUserRole.Location = new System.Drawing.Point(1000, 40);
            this.lblUserRole.Name = "lblUserRole";
            this.lblUserRole.Size = new System.Drawing.Size(200, 25);
            this.lblUserRole.TabIndex = 2;
            this.lblUserRole.Text = "الصلاحية";
            this.lblUserRole.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // btnRefresh
            // 
            this.btnRefresh.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnRefresh.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(152)))), ((int)(((byte)(219)))));
            this.btnRefresh.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRefresh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRefresh.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnRefresh.ForeColor = System.Drawing.Color.White;
            this.btnRefresh.Location = new System.Drawing.Point(1220, 20);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(120, 40);
            this.btnRefresh.TabIndex = 3;
            this.btnRefresh.Text = "🔄 تحديث";
            this.btnRefresh.UseVisualStyleBackColor = false;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            // 
            // btnLogout
            // 
            this.btnLogout.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnLogout.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(76)))), ((int)(((byte)(60)))));
            this.btnLogout.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogout.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnLogout.ForeColor = System.Drawing.Color.White;
            this.btnLogout.Location = new System.Drawing.Point(1360, 20);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Size = new System.Drawing.Size(140, 40);
            this.btnLogout.TabIndex = 4;
            this.btnLogout.Text = "🚪 تسجيل خروج";
            this.btnLogout.UseVisualStyleBackColor = false;
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);
            // 
            // panelStats
            // 
            this.panelStats.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(240)))), ((int)(((byte)(241)))));
            this.panelStats.Controls.Add(this.cardTodaySales);
            this.panelStats.Controls.Add(this.cardTodayPurchases);
            this.panelStats.Controls.Add(this.cardLowStock);
            this.panelStats.Controls.Add(this.cardPendingPayments);
            this.panelStats.Controls.Add(this.cardTotalProducts);
            this.panelStats.Controls.Add(this.cardNearExpiry);
            this.panelStats.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelStats.Location = new System.Drawing.Point(0, 80);
            this.panelStats.Name = "panelStats";
            this.panelStats.Padding = new System.Windows.Forms.Padding(20, 20, 20, 10);
            this.panelStats.Size = new System.Drawing.Size(1600, 150);
            this.panelStats.TabIndex = 1;
            // 
            // cardTodaySales
            // 
            this.cardTodaySales.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(204)))), ((int)(((byte)(113)))));
            this.cardTodaySales.Controls.Add(this.lblTodaySalesTitle);
            this.cardTodaySales.Controls.Add(this.lblTodaySalesValue);
            this.cardTodaySales.Location = new System.Drawing.Point(20, 20);
            this.cardTodaySales.Name = "cardTodaySales";
            this.cardTodaySales.Size = new System.Drawing.Size(250, 110);
            this.cardTodaySales.TabIndex = 0;
            // 
            // lblTodaySalesTitle
            // 
            this.lblTodaySalesTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblTodaySalesTitle.ForeColor = System.Drawing.Color.White;
            this.lblTodaySalesTitle.Location = new System.Drawing.Point(10, 15);
            this.lblTodaySalesTitle.Name = "lblTodaySalesTitle";
            this.lblTodaySalesTitle.Size = new System.Drawing.Size(230, 30);
            this.lblTodaySalesTitle.TabIndex = 0;
            this.lblTodaySalesTitle.Text = "مبيعات اليوم";
            this.lblTodaySalesTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblTodaySalesValue
            // 
            this.lblTodaySalesValue.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold);
            this.lblTodaySalesValue.ForeColor = System.Drawing.Color.White;
            this.lblTodaySalesValue.Location = new System.Drawing.Point(10, 45);
            this.lblTodaySalesValue.Name = "lblTodaySalesValue";
            this.lblTodaySalesValue.Size = new System.Drawing.Size(230, 50);
            this.lblTodaySalesValue.TabIndex = 1;
            this.lblTodaySalesValue.Text = "0";
            this.lblTodaySalesValue.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // cardTodayPurchases
            // 
            this.cardTodayPurchases.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(152)))), ((int)(((byte)(219)))));
            this.cardTodayPurchases.Controls.Add(this.lblTodayPurchasesTitle);
            this.cardTodayPurchases.Controls.Add(this.lblTodayPurchasesValue);
            this.cardTodayPurchases.Location = new System.Drawing.Point(290, 20);
            this.cardTodayPurchases.Name = "cardTodayPurchases";
            this.cardTodayPurchases.Size = new System.Drawing.Size(250, 110);
            this.cardTodayPurchases.TabIndex = 1;
            // 
            // lblTodayPurchasesTitle
            // 
            this.lblTodayPurchasesTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblTodayPurchasesTitle.ForeColor = System.Drawing.Color.White;
            this.lblTodayPurchasesTitle.Location = new System.Drawing.Point(10, 15);
            this.lblTodayPurchasesTitle.Name = "lblTodayPurchasesTitle";
            this.lblTodayPurchasesTitle.Size = new System.Drawing.Size(230, 30);
            this.lblTodayPurchasesTitle.TabIndex = 0;
            this.lblTodayPurchasesTitle.Text = "التوريد اليوم";
            this.lblTodayPurchasesTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblTodayPurchasesValue
            // 
            this.lblTodayPurchasesValue.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold);
            this.lblTodayPurchasesValue.ForeColor = System.Drawing.Color.White;
            this.lblTodayPurchasesValue.Location = new System.Drawing.Point(10, 45);
            this.lblTodayPurchasesValue.Name = "lblTodayPurchasesValue";
            this.lblTodayPurchasesValue.Size = new System.Drawing.Size(230, 50);
            this.lblTodayPurchasesValue.TabIndex = 1;
            this.lblTodayPurchasesValue.Text = "0";
            this.lblTodayPurchasesValue.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // cardLowStock
            // 
            this.cardLowStock.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(126)))), ((int)(((byte)(34)))));
            this.cardLowStock.Controls.Add(this.lblLowStockTitle);
            this.cardLowStock.Controls.Add(this.lblLowStockValue);
            this.cardLowStock.Location = new System.Drawing.Point(560, 20);
            this.cardLowStock.Name = "cardLowStock";
            this.cardLowStock.Size = new System.Drawing.Size(250, 110);
            this.cardLowStock.TabIndex = 2;
            // 
            // lblLowStockTitle
            // 
            this.lblLowStockTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblLowStockTitle.ForeColor = System.Drawing.Color.White;
            this.lblLowStockTitle.Location = new System.Drawing.Point(10, 15);
            this.lblLowStockTitle.Name = "lblLowStockTitle";
            this.lblLowStockTitle.Size = new System.Drawing.Size(230, 30);
            this.lblLowStockTitle.TabIndex = 0;
            this.lblLowStockTitle.Text = "منتجات منخفضة";
            this.lblLowStockTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblLowStockValue
            // 
            this.lblLowStockValue.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold);
            this.lblLowStockValue.ForeColor = System.Drawing.Color.White;
            this.lblLowStockValue.Location = new System.Drawing.Point(10, 45);
            this.lblLowStockValue.Name = "lblLowStockValue";
            this.lblLowStockValue.Size = new System.Drawing.Size(230, 50);
            this.lblLowStockValue.TabIndex = 1;
            this.lblLowStockValue.Text = "0";
            this.lblLowStockValue.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // cardPendingPayments
            // 
            this.cardPendingPayments.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(76)))), ((int)(((byte)(60)))));
            this.cardPendingPayments.Controls.Add(this.lblPendingPaymentsTitle);
            this.cardPendingPayments.Controls.Add(this.lblPendingPaymentsValue);
            this.cardPendingPayments.Location = new System.Drawing.Point(830, 20);
            this.cardPendingPayments.Name = "cardPendingPayments";
            this.cardPendingPayments.Size = new System.Drawing.Size(250, 110);
            this.cardPendingPayments.TabIndex = 3;
            // 
            // lblPendingPaymentsTitle
            // 
            this.lblPendingPaymentsTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblPendingPaymentsTitle.ForeColor = System.Drawing.Color.White;
            this.lblPendingPaymentsTitle.Location = new System.Drawing.Point(10, 15);
            this.lblPendingPaymentsTitle.Name = "lblPendingPaymentsTitle";
            this.lblPendingPaymentsTitle.Size = new System.Drawing.Size(230, 30);
            this.lblPendingPaymentsTitle.TabIndex = 0;
            this.lblPendingPaymentsTitle.Text = "مدفوعات معلقة";
            this.lblPendingPaymentsTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblPendingPaymentsValue
            // 
            this.lblPendingPaymentsValue.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold);
            this.lblPendingPaymentsValue.ForeColor = System.Drawing.Color.White;
            this.lblPendingPaymentsValue.Location = new System.Drawing.Point(10, 45);
            this.lblPendingPaymentsValue.Name = "lblPendingPaymentsValue";
            this.lblPendingPaymentsValue.Size = new System.Drawing.Size(230, 50);
            this.lblPendingPaymentsValue.TabIndex = 1;
            this.lblPendingPaymentsValue.Text = "0";
            this.lblPendingPaymentsValue.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // cardTotalProducts
            // 
            this.cardTotalProducts.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(155)))), ((int)(((byte)(89)))), ((int)(((byte)(182)))));
            this.cardTotalProducts.Controls.Add(this.lblTotalProductsTitle);
            this.cardTotalProducts.Controls.Add(this.lblTotalProductsValue);
            this.cardTotalProducts.Location = new System.Drawing.Point(1100, 20);
            this.cardTotalProducts.Name = "cardTotalProducts";
            this.cardTotalProducts.Size = new System.Drawing.Size(250, 110);
            this.cardTotalProducts.TabIndex = 4;
            // 
            // lblTotalProductsTitle
            // 
            this.lblTotalProductsTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblTotalProductsTitle.ForeColor = System.Drawing.Color.White;
            this.lblTotalProductsTitle.Location = new System.Drawing.Point(10, 15);
            this.lblTotalProductsTitle.Name = "lblTotalProductsTitle";
            this.lblTotalProductsTitle.Size = new System.Drawing.Size(230, 30);
            this.lblTotalProductsTitle.TabIndex = 0;
            this.lblTotalProductsTitle.Text = "إجمالي المنتجات";
            this.lblTotalProductsTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblTotalProductsValue
            // 
            this.lblTotalProductsValue.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold);
            this.lblTotalProductsValue.ForeColor = System.Drawing.Color.White;
            this.lblTotalProductsValue.Location = new System.Drawing.Point(10, 45);
            this.lblTotalProductsValue.Name = "lblTotalProductsValue";
            this.lblTotalProductsValue.Size = new System.Drawing.Size(230, 50);
            this.lblTotalProductsValue.TabIndex = 1;
            this.lblTotalProductsValue.Text = "0";
            this.lblTotalProductsValue.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // cardNearExpiry
            // 
            this.cardNearExpiry.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(57)))), ((int)(((byte)(43)))));
            this.cardNearExpiry.Controls.Add(this.lblNearExpiryTitle);
            this.cardNearExpiry.Controls.Add(this.lblNearExpiryValue);
            this.cardNearExpiry.Location = new System.Drawing.Point(1370, 20);
            this.cardNearExpiry.Name = "cardNearExpiry";
            this.cardNearExpiry.Size = new System.Drawing.Size(210, 110);
            this.cardNearExpiry.TabIndex = 5;
            // 
            // lblNearExpiryTitle
            // 
            this.lblNearExpiryTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblNearExpiryTitle.ForeColor = System.Drawing.Color.White;
            this.lblNearExpiryTitle.Location = new System.Drawing.Point(10, 15);
            this.lblNearExpiryTitle.Name = "lblNearExpiryTitle";
            this.lblNearExpiryTitle.Size = new System.Drawing.Size(190, 30);
            this.lblNearExpiryTitle.TabIndex = 0;
            this.lblNearExpiryTitle.Text = "قرب الانتهاء";
            this.lblNearExpiryTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblNearExpiryTitle.Click += new System.EventHandler(this.lblNearExpiryTitle_Click);
            // 
            // lblNearExpiryValue
            // 
            this.lblNearExpiryValue.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold);
            this.lblNearExpiryValue.ForeColor = System.Drawing.Color.White;
            this.lblNearExpiryValue.Location = new System.Drawing.Point(10, 45);
            this.lblNearExpiryValue.Name = "lblNearExpiryValue";
            this.lblNearExpiryValue.Size = new System.Drawing.Size(190, 50);
            this.lblNearExpiryValue.TabIndex = 1;
            this.lblNearExpiryValue.Text = "0";
            this.lblNearExpiryValue.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblNearExpiryValue.Click += new System.EventHandler(this.lblNearExpiryValue_Click);
            // 
            // panelButtons
            // 
            this.panelButtons.BackColor = System.Drawing.Color.White;
            this.panelButtons.Controls.Add(this.btnSales);
            this.panelButtons.Controls.Add(this.btnPurchases);
            this.panelButtons.Controls.Add(this.btnProducts);
            this.panelButtons.Controls.Add(this.btnInventory);
            this.panelButtons.Controls.Add(this.btnReports);
            this.panelButtons.Controls.Add(this.btnAccounts);
            this.panelButtons.Controls.Add(this.btnAccounting);
            this.panelButtons.Controls.Add(this.btnSettings);
            this.panelButtons.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelButtons.Location = new System.Drawing.Point(0, 230);
            this.panelButtons.Name = "panelButtons";
            this.panelButtons.Padding = new System.Windows.Forms.Padding(20);
            this.panelButtons.Size = new System.Drawing.Size(1600, 670);
            this.panelButtons.TabIndex = 2;
            // 
            // btnSales
            // 
            this.btnSales.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(204)))), ((int)(((byte)(113)))));
            this.btnSales.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSales.FlatAppearance.BorderSize = 0;
            this.btnSales.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSales.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.btnSales.ForeColor = System.Drawing.Color.White;
            this.btnSales.Location = new System.Drawing.Point(1370, 30);
            this.btnSales.Margin = new System.Windows.Forms.Padding(10);
            this.btnSales.Name = "btnSales";
            this.btnSales.Size = new System.Drawing.Size(180, 200);
            this.btnSales.TabIndex = 0;
            this.btnSales.Text = "🛒\nالمبيعات\n(F2)";
            this.btnSales.UseVisualStyleBackColor = false;
            this.btnSales.Click += new System.EventHandler(this.btnSales_Click);
            // 
            // btnPurchases
            // 
            this.btnPurchases.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(152)))), ((int)(((byte)(219)))));
            this.btnPurchases.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnPurchases.FlatAppearance.BorderSize = 0;
            this.btnPurchases.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPurchases.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.btnPurchases.ForeColor = System.Drawing.Color.White;
            this.btnPurchases.Location = new System.Drawing.Point(1170, 30);
            this.btnPurchases.Margin = new System.Windows.Forms.Padding(10);
            this.btnPurchases.Name = "btnPurchases";
            this.btnPurchases.Size = new System.Drawing.Size(180, 200);
            this.btnPurchases.TabIndex = 1;
            this.btnPurchases.Text = "📦\nالتوريد المخزني\n(F3)";
            this.btnPurchases.UseVisualStyleBackColor = false;
            this.btnPurchases.Click += new System.EventHandler(this.btnPurchases_Click);
            // 
            // btnProducts
            // 
            this.btnProducts.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(155)))), ((int)(((byte)(89)))), ((int)(((byte)(182)))));
            this.btnProducts.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnProducts.FlatAppearance.BorderSize = 0;
            this.btnProducts.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnProducts.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.btnProducts.ForeColor = System.Drawing.Color.White;
            this.btnProducts.Location = new System.Drawing.Point(970, 30);
            this.btnProducts.Margin = new System.Windows.Forms.Padding(10);
            this.btnProducts.Name = "btnProducts";
            this.btnProducts.Size = new System.Drawing.Size(180, 200);
            this.btnProducts.TabIndex = 2;
            this.btnProducts.Text = "📋\nالمنتجات\n(F4)";
            this.btnProducts.UseVisualStyleBackColor = false;
            this.btnProducts.Click += new System.EventHandler(this.btnProducts_Click);
            // 
            // btnInventory
            // 
            this.btnInventory.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(126)))), ((int)(((byte)(34)))));
            this.btnInventory.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnInventory.FlatAppearance.BorderSize = 0;
            this.btnInventory.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnInventory.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.btnInventory.ForeColor = System.Drawing.Color.White;
            this.btnInventory.Location = new System.Drawing.Point(770, 30);
            this.btnInventory.Margin = new System.Windows.Forms.Padding(10);
            this.btnInventory.Name = "btnInventory";
            this.btnInventory.Size = new System.Drawing.Size(180, 200);
            this.btnInventory.TabIndex = 3;
            this.btnInventory.Text = "📊\nالمخزون\n(F7)";
            this.btnInventory.UseVisualStyleBackColor = false;
            this.btnInventory.Click += new System.EventHandler(this.btnInventory_Click);
            // 
            // btnReports
            // 
            this.btnReports.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(73)))), ((int)(((byte)(94)))));
            this.btnReports.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnReports.FlatAppearance.BorderSize = 0;
            this.btnReports.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReports.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.btnReports.ForeColor = System.Drawing.Color.White;
            this.btnReports.Location = new System.Drawing.Point(570, 30);
            this.btnReports.Margin = new System.Windows.Forms.Padding(10);
            this.btnReports.Name = "btnReports";
            this.btnReports.Size = new System.Drawing.Size(180, 200);
            this.btnReports.TabIndex = 4;
            this.btnReports.Text = "📈\nالتقارير\n(F6)";
            this.btnReports.UseVisualStyleBackColor = false;
            this.btnReports.Click += new System.EventHandler(this.btnReports_Click);
            // 
            // btnAccounts
            // 
            this.btnAccounts.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(128)))), ((int)(((byte)(185)))));
            this.btnAccounts.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAccounts.FlatAppearance.BorderSize = 0;
            this.btnAccounts.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAccounts.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.btnAccounts.ForeColor = System.Drawing.Color.White;
            this.btnAccounts.Location = new System.Drawing.Point(370, 30);
            this.btnAccounts.Margin = new System.Windows.Forms.Padding(10);
            this.btnAccounts.Name = "btnAccounts";
            this.btnAccounts.Size = new System.Drawing.Size(180, 200);
            this.btnAccounts.TabIndex = 5;
            this.btnAccounts.Text = "💰\nالحسابات";
            this.btnAccounts.UseVisualStyleBackColor = false;
            this.btnAccounts.Click += new System.EventHandler(this.btnAccounts_Click);
            // 
            // btnAccounting
            // 
            this.btnAccounting.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(142)))), ((int)(((byte)(68)))), ((int)(((byte)(173)))));
            this.btnAccounting.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAccounting.FlatAppearance.BorderSize = 0;
            this.btnAccounting.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAccounting.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.btnAccounting.ForeColor = System.Drawing.Color.White;
            this.btnAccounting.Location = new System.Drawing.Point(170, 30);
            this.btnAccounting.Margin = new System.Windows.Forms.Padding(10);
            this.btnAccounting.Name = "btnAccounting";
            this.btnAccounting.Size = new System.Drawing.Size(180, 200);
            this.btnAccounting.TabIndex = 6;
            this.btnAccounting.Text = "📊\nالمحاسبة";
            this.btnAccounting.UseVisualStyleBackColor = false;
            this.btnAccounting.Visible = false;
            this.btnAccounting.Click += new System.EventHandler(this.btnAccounting_Click);
            // 
            // btnSettings
            // 
            this.btnSettings.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(127)))), ((int)(((byte)(140)))), ((int)(((byte)(141)))));
            this.btnSettings.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSettings.FlatAppearance.BorderSize = 0;
            this.btnSettings.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSettings.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.btnSettings.ForeColor = System.Drawing.Color.White;
            this.btnSettings.Location = new System.Drawing.Point(1400, 250);
            this.btnSettings.Margin = new System.Windows.Forms.Padding(10);
            this.btnSettings.Name = "btnSettings";
            this.btnSettings.Size = new System.Drawing.Size(150, 200);
            this.btnSettings.TabIndex = 7;
            this.btnSettings.Text = "⚙️\nالإعدادات";
            this.btnSettings.UseVisualStyleBackColor = false;
            this.btnSettings.Click += new System.EventHandler(this.btnSettings_Click);
            // 
            // MainDashboardForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.AutoScroll = true;
            this.ClientSize = new System.Drawing.Size(1600, 900);
            this.Controls.Add(this.panelButtons);
            this.Controls.Add(this.panelStats);
            this.Controls.Add(this.panelHeader);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.MinimumSize = new System.Drawing.Size(1024, 600);
            this.Name = "MainDashboardForm";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.RightToLeftLayout = true;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "InventaPro - الواجهة الرئيسية";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.MainDashboardForm_Load);
            this.panelHeader.ResumeLayout(false);
            this.panelStats.ResumeLayout(false);
            this.cardTodaySales.ResumeLayout(false);
            this.cardTodayPurchases.ResumeLayout(false);
            this.cardLowStock.ResumeLayout(false);
            this.cardPendingPayments.ResumeLayout(false);
            this.cardTotalProducts.ResumeLayout(false);
            this.cardNearExpiry.ResumeLayout(false);
            this.panelButtons.ResumeLayout(false);
            this.ResumeLayout(false);

        }
    }
}
