namespace InventaPro.Forms
{
    partial class AnalyticsDashboardForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.lblTitle = new System.Windows.Forms.Label();
            this.grpKPIs = new System.Windows.Forms.GroupBox();
            this.panelKPI1 = new System.Windows.Forms.Panel();
            this.lblTodaySales = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.panelKPI2 = new System.Windows.Forms.Panel();
            this.lblMonthSales = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.panelKPI3 = new System.Windows.Forms.Panel();
            this.lblTotalCustomers = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.panelKPI4 = new System.Windows.Forms.Panel();
            this.lblTotalProducts = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.panelKPI5 = new System.Windows.Forms.Panel();
            this.lblAvgInvoice = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.panelKPI6 = new System.Windows.Forms.Panel();
            this.lblGrowthRate = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.grpSalesChart = new System.Windows.Forms.GroupBox();
            this.lstSalesChart = new System.Windows.Forms.ListBox();
            this.grpTopProducts = new System.Windows.Forms.GroupBox();
            this.lstTopProducts = new System.Windows.Forms.ListBox();
            this.grpRecentActivity = new System.Windows.Forms.GroupBox();
            this.lstRecentActivity = new System.Windows.Forms.ListBox();
            this.grpCategoryDist = new System.Windows.Forms.GroupBox();
            this.lstCategoryDist = new System.Windows.Forms.ListBox();
            this.grpMonthlyComp = new System.Windows.Forms.GroupBox();
            this.lstMonthlyComp = new System.Windows.Forms.ListBox();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            this.lblLastUpdate = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            this.grpKPIs.SuspendLayout();
            this.panelKPI1.SuspendLayout();
            this.panelKPI2.SuspendLayout();
            this.panelKPI3.SuspendLayout();
            this.panelKPI4.SuspendLayout();
            this.panelKPI5.SuspendLayout();
            this.panelKPI6.SuspendLayout();
            this.grpSalesChart.SuspendLayout();
            this.grpTopProducts.SuspendLayout();
            this.grpRecentActivity.SuspendLayout();
            this.grpCategoryDist.SuspendLayout();
            this.grpMonthlyComp.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(122)))), ((int)(((byte)(204)))));
            this.lblTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(0, 0);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(1400, 50);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "📈 لوحة التحليل المتقدمة";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // grpKPIs
            // 
            this.grpKPIs.Controls.Add(this.panelKPI1);
            this.grpKPIs.Controls.Add(this.panelKPI2);
            this.grpKPIs.Controls.Add(this.panelKPI3);
            this.grpKPIs.Controls.Add(this.panelKPI4);
            this.grpKPIs.Controls.Add(this.panelKPI5);
            this.grpKPIs.Controls.Add(this.panelKPI6);
            this.grpKPIs.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.grpKPIs.Location = new System.Drawing.Point(12, 60);
            this.grpKPIs.Name = "grpKPIs";
            this.grpKPIs.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.grpKPIs.Size = new System.Drawing.Size(1376, 120);
            this.grpKPIs.TabIndex = 1;
            this.grpKPIs.TabStop = false;
            this.grpKPIs.Text = "المؤشرات الرئيسية";
            // 
            // panelKPI1
            // 
            this.panelKPI1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(204)))), ((int)(((byte)(113)))));
            this.panelKPI1.Controls.Add(this.lblTodaySales);
            this.panelKPI1.Controls.Add(this.label1);
            this.panelKPI1.Location = new System.Drawing.Point(1150, 25);
            this.panelKPI1.Name = "panelKPI1";
            this.panelKPI1.Size = new System.Drawing.Size(210, 80);
            this.panelKPI1.TabIndex = 0;
            // 
            // lblTodaySales
            // 
            this.lblTodaySales.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblTodaySales.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTodaySales.ForeColor = System.Drawing.Color.White;
            this.lblTodaySales.Location = new System.Drawing.Point(0, 40);
            this.lblTodaySales.Name = "lblTodaySales";
            this.lblTodaySales.Size = new System.Drawing.Size(210, 40);
            this.lblTodaySales.TabIndex = 1;
            this.lblTodaySales.Text = "0";
            this.lblTodaySales.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label1
            // 
            this.label1.Dock = System.Windows.Forms.DockStyle.Top;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(0, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(210, 30);
            this.label1.TabIndex = 0;
            this.label1.Text = "مبيعات اليوم";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // panelKPI2
            // 
            this.panelKPI2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(152)))), ((int)(((byte)(219)))));
            this.panelKPI2.Controls.Add(this.lblMonthSales);
            this.panelKPI2.Controls.Add(this.label2);
            this.panelKPI2.Location = new System.Drawing.Point(930, 25);
            this.panelKPI2.Name = "panelKPI2";
            this.panelKPI2.Size = new System.Drawing.Size(210, 80);
            this.panelKPI2.TabIndex = 1;
            // 
            // lblMonthSales
            // 
            this.lblMonthSales.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblMonthSales.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblMonthSales.ForeColor = System.Drawing.Color.White;
            this.lblMonthSales.Location = new System.Drawing.Point(0, 40);
            this.lblMonthSales.Name = "lblMonthSales";
            this.lblMonthSales.Size = new System.Drawing.Size(210, 40);
            this.lblMonthSales.TabIndex = 1;
            this.lblMonthSales.Text = "0";
            this.lblMonthSales.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label2
            // 
            this.label2.Dock = System.Windows.Forms.DockStyle.Top;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.label2.ForeColor = System.Drawing.Color.White;
            this.label2.Location = new System.Drawing.Point(0, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(210, 30);
            this.label2.TabIndex = 0;
            this.label2.Text = "مبيعات الشهر";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // panelKPI3
            // 
            this.panelKPI3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(155)))), ((int)(((byte)(89)))), ((int)(((byte)(182)))));
            this.panelKPI3.Controls.Add(this.lblTotalCustomers);
            this.panelKPI3.Controls.Add(this.label3);
            this.panelKPI3.Location = new System.Drawing.Point(710, 25);
            this.panelKPI3.Name = "panelKPI3";
            this.panelKPI3.Size = new System.Drawing.Size(210, 80);
            this.panelKPI3.TabIndex = 2;
            // 
            // lblTotalCustomers
            // 
            this.lblTotalCustomers.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblTotalCustomers.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTotalCustomers.ForeColor = System.Drawing.Color.White;
            this.lblTotalCustomers.Location = new System.Drawing.Point(0, 40);
            this.lblTotalCustomers.Name = "lblTotalCustomers";
            this.lblTotalCustomers.Size = new System.Drawing.Size(210, 40);
            this.lblTotalCustomers.TabIndex = 1;
            this.lblTotalCustomers.Text = "0";
            this.lblTotalCustomers.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label3
            // 
            this.label3.Dock = System.Windows.Forms.DockStyle.Top;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.label3.ForeColor = System.Drawing.Color.White;
            this.label3.Location = new System.Drawing.Point(0, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(210, 30);
            this.label3.TabIndex = 0;
            this.label3.Text = "إجمالي العملاء";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // panelKPI4
            // 
            this.panelKPI4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(126)))), ((int)(((byte)(34)))));
            this.panelKPI4.Controls.Add(this.lblTotalProducts);
            this.panelKPI4.Controls.Add(this.label4);
            this.panelKPI4.Location = new System.Drawing.Point(490, 25);
            this.panelKPI4.Name = "panelKPI4";
            this.panelKPI4.Size = new System.Drawing.Size(210, 80);
            this.panelKPI4.TabIndex = 3;
            // 
            // lblTotalProducts
            // 
            this.lblTotalProducts.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblTotalProducts.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTotalProducts.ForeColor = System.Drawing.Color.White;
            this.lblTotalProducts.Location = new System.Drawing.Point(0, 40);
            this.lblTotalProducts.Name = "lblTotalProducts";
            this.lblTotalProducts.Size = new System.Drawing.Size(210, 40);
            this.lblTotalProducts.TabIndex = 1;
            this.lblTotalProducts.Text = "0";
            this.lblTotalProducts.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label4
            // 
            this.label4.Dock = System.Windows.Forms.DockStyle.Top;
            this.label4.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.label4.ForeColor = System.Drawing.Color.White;
            this.label4.Location = new System.Drawing.Point(0, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(210, 30);
            this.label4.TabIndex = 0;
            this.label4.Text = "إجمالي المنتجات";
            this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // panelKPI5
            // 
            this.panelKPI5.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(196)))), ((int)(((byte)(15)))));
            this.panelKPI5.Controls.Add(this.lblAvgInvoice);
            this.panelKPI5.Controls.Add(this.label5);
            this.panelKPI5.Location = new System.Drawing.Point(270, 25);
            this.panelKPI5.Name = "panelKPI5";
            this.panelKPI5.Size = new System.Drawing.Size(210, 80);
            this.panelKPI5.TabIndex = 4;
            // 
            // lblAvgInvoice
            // 
            this.lblAvgInvoice.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblAvgInvoice.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblAvgInvoice.ForeColor = System.Drawing.Color.White;
            this.lblAvgInvoice.Location = new System.Drawing.Point(0, 40);
            this.lblAvgInvoice.Name = "lblAvgInvoice";
            this.lblAvgInvoice.Size = new System.Drawing.Size(210, 40);
            this.lblAvgInvoice.TabIndex = 1;
            this.lblAvgInvoice.Text = "0";
            this.lblAvgInvoice.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label5
            // 
            this.label5.Dock = System.Windows.Forms.DockStyle.Top;
            this.label5.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.label5.ForeColor = System.Drawing.Color.White;
            this.label5.Location = new System.Drawing.Point(0, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(210, 30);
            this.label5.TabIndex = 0;
            this.label5.Text = "متوسط الفاتورة";
            this.label5.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // panelKPI6
            // 
            this.panelKPI6.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(76)))), ((int)(((byte)(60)))));
            this.panelKPI6.Controls.Add(this.lblGrowthRate);
            this.panelKPI6.Controls.Add(this.label6);
            this.panelKPI6.Location = new System.Drawing.Point(50, 25);
            this.panelKPI6.Name = "panelKPI6";
            this.panelKPI6.Size = new System.Drawing.Size(210, 80);
            this.panelKPI6.TabIndex = 5;
            // 
            // lblGrowthRate
            // 
            this.lblGrowthRate.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblGrowthRate.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblGrowthRate.ForeColor = System.Drawing.Color.White;
            this.lblGrowthRate.Location = new System.Drawing.Point(0, 40);
            this.lblGrowthRate.Name = "lblGrowthRate";
            this.lblGrowthRate.Size = new System.Drawing.Size(210, 40);
            this.lblGrowthRate.TabIndex = 1;
            this.lblGrowthRate.Text = "0%";
            this.lblGrowthRate.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblGrowthRate.Click += new System.EventHandler(this.lblGrowthRate_Click);
            // 
            // label6
            // 
            this.label6.Dock = System.Windows.Forms.DockStyle.Top;
            this.label6.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.label6.ForeColor = System.Drawing.Color.White;
            this.label6.Location = new System.Drawing.Point(0, 0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(210, 30);
            this.label6.TabIndex = 0;
            this.label6.Text = "معدل النمو";
            this.label6.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // grpSalesChart
            // 
            this.grpSalesChart.Controls.Add(this.lstSalesChart);
            this.grpSalesChart.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.grpSalesChart.Location = new System.Drawing.Point(12, 190);
            this.grpSalesChart.Name = "grpSalesChart";
            this.grpSalesChart.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.grpSalesChart.Size = new System.Drawing.Size(680, 250);
            this.grpSalesChart.TabIndex = 2;
            this.grpSalesChart.TabStop = false;
            this.grpSalesChart.Text = "مخطط المبيعات (آخر 7 أيام)";
            // 
            // lstSalesChart
            // 
            this.lstSalesChart.Font = new System.Drawing.Font("Consolas", 9F);
            this.lstSalesChart.FormattingEnabled = true;
            this.lstSalesChart.ItemHeight = 14;
            this.lstSalesChart.Location = new System.Drawing.Point(20, 30);
            this.lstSalesChart.Name = "lstSalesChart";
            this.lstSalesChart.Size = new System.Drawing.Size(640, 200);
            this.lstSalesChart.TabIndex = 0;
            // 
            // grpTopProducts
            // 
            this.grpTopProducts.Controls.Add(this.lstTopProducts);
            this.grpTopProducts.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.grpTopProducts.Location = new System.Drawing.Point(708, 190);
            this.grpTopProducts.Name = "grpTopProducts";
            this.grpTopProducts.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.grpTopProducts.Size = new System.Drawing.Size(680, 250);
            this.grpTopProducts.TabIndex = 3;
            this.grpTopProducts.TabStop = false;
            this.grpTopProducts.Text = "أفضل 10 منتجات (آخر 30 يوم)";
            // 
            // lstTopProducts
            // 
            this.lstTopProducts.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lstTopProducts.FormattingEnabled = true;
            this.lstTopProducts.ItemHeight = 15;
            this.lstTopProducts.Location = new System.Drawing.Point(20, 30);
            this.lstTopProducts.Name = "lstTopProducts";
            this.lstTopProducts.Size = new System.Drawing.Size(640, 199);
            this.lstTopProducts.TabIndex = 0;
            // 
            // grpRecentActivity
            // 
            this.grpRecentActivity.Controls.Add(this.lstRecentActivity);
            this.grpRecentActivity.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.grpRecentActivity.Location = new System.Drawing.Point(12, 450);
            this.grpRecentActivity.Name = "grpRecentActivity";
            this.grpRecentActivity.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.grpRecentActivity.Size = new System.Drawing.Size(450, 250);
            this.grpRecentActivity.TabIndex = 4;
            this.grpRecentActivity.TabStop = false;
            this.grpRecentActivity.Text = "النشاط الأخير";
            // 
            // lstRecentActivity
            // 
            this.lstRecentActivity.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lstRecentActivity.FormattingEnabled = true;
            this.lstRecentActivity.ItemHeight = 15;
            this.lstRecentActivity.Location = new System.Drawing.Point(20, 30);
            this.lstRecentActivity.Name = "lstRecentActivity";
            this.lstRecentActivity.Size = new System.Drawing.Size(410, 199);
            this.lstRecentActivity.TabIndex = 0;
            // 
            // grpCategoryDist
            // 
            this.grpCategoryDist.Controls.Add(this.lstCategoryDist);
            this.grpCategoryDist.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.grpCategoryDist.Location = new System.Drawing.Point(472, 450);
            this.grpCategoryDist.Name = "grpCategoryDist";
            this.grpCategoryDist.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.grpCategoryDist.Size = new System.Drawing.Size(450, 250);
            this.grpCategoryDist.TabIndex = 5;
            this.grpCategoryDist.TabStop = false;
            this.grpCategoryDist.Text = "توزيع الفئات";
            // 
            // lstCategoryDist
            // 
            this.lstCategoryDist.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lstCategoryDist.FormattingEnabled = true;
            this.lstCategoryDist.ItemHeight = 15;
            this.lstCategoryDist.Location = new System.Drawing.Point(20, 30);
            this.lstCategoryDist.Name = "lstCategoryDist";
            this.lstCategoryDist.Size = new System.Drawing.Size(410, 199);
            this.lstCategoryDist.TabIndex = 0;
            // 
            // grpMonthlyComp
            // 
            this.grpMonthlyComp.Controls.Add(this.lstMonthlyComp);
            this.grpMonthlyComp.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.grpMonthlyComp.Location = new System.Drawing.Point(932, 450);
            this.grpMonthlyComp.Name = "grpMonthlyComp";
            this.grpMonthlyComp.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.grpMonthlyComp.Size = new System.Drawing.Size(456, 250);
            this.grpMonthlyComp.TabIndex = 6;
            this.grpMonthlyComp.TabStop = false;
            this.grpMonthlyComp.Text = "المقارنة الشهرية (آخر 6 أشهر)";
            // 
            // lstMonthlyComp
            // 
            this.lstMonthlyComp.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lstMonthlyComp.FormattingEnabled = true;
            this.lstMonthlyComp.ItemHeight = 15;
            this.lstMonthlyComp.Location = new System.Drawing.Point(20, 30);
            this.lstMonthlyComp.Name = "lstMonthlyComp";
            this.lstMonthlyComp.Size = new System.Drawing.Size(416, 199);
            this.lstMonthlyComp.TabIndex = 0;
            // 
            // btnRefresh
            // 
            this.btnRefresh.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(122)))), ((int)(((byte)(204)))));
            this.btnRefresh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRefresh.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnRefresh.ForeColor = System.Drawing.Color.White;
            this.btnRefresh.Location = new System.Drawing.Point(732, 710);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(320, 45);
            this.btnRefresh.TabIndex = 7;
            this.btnRefresh.Text = "تحديث (F5)";
            this.btnRefresh.UseVisualStyleBackColor = false;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            // 
            // btnClose
            // 
            this.btnClose.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(67)))), ((int)(((byte)(54)))));
            this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClose.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnClose.ForeColor = System.Drawing.Color.White;
            this.btnClose.Location = new System.Drawing.Point(372, 710);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(320, 45);
            this.btnClose.TabIndex = 8;
            this.btnClose.Text = "إغلاق (ESC)";
            this.btnClose.UseVisualStyleBackColor = false;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // lblLastUpdate
            // 
            this.lblLastUpdate.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblLastUpdate.Location = new System.Drawing.Point(12, 720);
            this.lblLastUpdate.Name = "lblLastUpdate";
            this.lblLastUpdate.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.lblLastUpdate.Size = new System.Drawing.Size(320, 25);
            this.lblLastUpdate.TabIndex = 9;
            this.lblLastUpdate.Text = "آخر تحديث: ...";
            this.lblLastUpdate.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(122)))), ((int)(((byte)(204)))));
            this.button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button1.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.button1.ForeColor = System.Drawing.Color.White;
            this.button1.Location = new System.Drawing.Point(1319, 5);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(34, 45);
            this.button1.TabIndex = 7;
            this.button1.Text = " ";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // AnalyticsDashboardForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.AutoScroll = true;
            this.ClientSize = new System.Drawing.Size(1400, 770);
            this.Controls.Add(this.lblLastUpdate);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.btnRefresh);
            this.Controls.Add(this.grpMonthlyComp);
            this.Controls.Add(this.grpCategoryDist);
            this.Controls.Add(this.grpRecentActivity);
            this.Controls.Add(this.grpTopProducts);
            this.Controls.Add(this.grpSalesChart);
            this.Controls.Add(this.grpKPIs);
            this.Controls.Add(this.lblTitle);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "AnalyticsDashboardForm";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.RightToLeftLayout = true;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "لوحة التحكم التحليلية - InventaPro";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.AnalyticsDashboardForm_Load);
            this.grpKPIs.ResumeLayout(false);
            this.panelKPI1.ResumeLayout(false);
            this.panelKPI2.ResumeLayout(false);
            this.panelKPI3.ResumeLayout(false);
            this.panelKPI4.ResumeLayout(false);
            this.panelKPI5.ResumeLayout(false);
            this.panelKPI6.ResumeLayout(false);
            this.grpSalesChart.ResumeLayout(false);
            this.grpTopProducts.ResumeLayout(false);
            this.grpRecentActivity.ResumeLayout(false);
            this.grpCategoryDist.ResumeLayout(false);
            this.grpMonthlyComp.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.GroupBox grpKPIs;
        private System.Windows.Forms.Panel panelKPI1;
        private System.Windows.Forms.Label lblTodaySales;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Panel panelKPI2;
        private System.Windows.Forms.Label lblMonthSales;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Panel panelKPI3;
        private System.Windows.Forms.Label lblTotalCustomers;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Panel panelKPI4;
        private System.Windows.Forms.Label lblTotalProducts;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Panel panelKPI5;
        private System.Windows.Forms.Label lblAvgInvoice;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Panel panelKPI6;
        private System.Windows.Forms.Label lblGrowthRate;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.GroupBox grpSalesChart;
        private System.Windows.Forms.ListBox lstSalesChart;
        private System.Windows.Forms.GroupBox grpTopProducts;
        private System.Windows.Forms.ListBox lstTopProducts;
        private System.Windows.Forms.GroupBox grpRecentActivity;
        private System.Windows.Forms.ListBox lstRecentActivity;
        private System.Windows.Forms.GroupBox grpCategoryDist;
        private System.Windows.Forms.ListBox lstCategoryDist;
        private System.Windows.Forms.GroupBox grpMonthlyComp;
        private System.Windows.Forms.ListBox lstMonthlyComp;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Label lblLastUpdate;
        private System.Windows.Forms.Button button1;
    }
}
