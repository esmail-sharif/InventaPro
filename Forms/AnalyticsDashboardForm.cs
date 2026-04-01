using System;
using System.Data;
using FirebirdSql.Data.FirebirdClient;
using System.Drawing;
using System.Windows.Forms;
using InventaPro.DAL;

namespace InventaPro.Forms
{
    public partial class AnalyticsDashboardForm : Form
    {
        private System.Windows.Forms.Timer refreshTimer;

        public AnalyticsDashboardForm()
        {
            InitializeComponent();
            ConfigureDashboardUi();
            
            // إعداد مؤقت التحديث التلقائي (كل 5 دقائق)
            refreshTimer = new System.Windows.Forms.Timer();
            refreshTimer.Interval = 300000; // 5 دقائق
            refreshTimer.Tick += RefreshTimer_Tick;
            refreshTimer.Start();
            this.Resize += (s, e) => LayoutDashboard();
        }

        private void AnalyticsDashboardForm_Load(object sender, EventArgs e)
        {
            LayoutDashboard();
            LoadAllAnalytics();
            InventaPro.Helpers.FormSmartHelper.SetTabOrderRightToLeft(this);
        }

        private void ConfigureDashboardUi()
        {
            // جعل الشاشة قابلة للتمدد لتفادي قصّ العناصر على الدقات المختلفة
            this.FormBorderStyle = FormBorderStyle.Sizable;
            this.MaximizeBox = true;
            this.MinimizeBox = true;
            this.MinimumSize = new Size(1200, 760);
            this.WindowState = FormWindowState.Maximized;

            lstSalesChart.HorizontalScrollbar = true;
            lstTopProducts.HorizontalScrollbar = true;
            lstRecentActivity.HorizontalScrollbar = true;
            lstCategoryDist.HorizontalScrollbar = true;
            lstMonthlyComp.HorizontalScrollbar = true;
        }

        private void LayoutDashboard()
        {
            int margin = 12;
            int width = Math.Max(this.ClientSize.Width, 1200);
            int y = lblTitle.Bottom + margin;
            int contentWidth = width - (margin * 2);

            grpKPIs.SetBounds(margin, y, contentWidth, 120);
            y = grpKPIs.Bottom + margin;

            int gap = 12;
            int halfWidth = (contentWidth - gap) / 2;
            grpSalesChart.SetBounds(margin, y, halfWidth, 250);
            grpTopProducts.SetBounds(margin + halfWidth + gap, y, halfWidth, 250);
            y = grpSalesChart.Bottom + margin;

            int thirdGap = 10;
            int thirdWidth = (contentWidth - (thirdGap * 2)) / 3;
            grpRecentActivity.SetBounds(margin, y, thirdWidth, 250);
            grpCategoryDist.SetBounds(margin + thirdWidth + thirdGap, y, thirdWidth, 250);
            grpMonthlyComp.SetBounds(margin + (thirdWidth * 2) + (thirdGap * 2), y, thirdWidth, 250);
            y = grpRecentActivity.Bottom + margin;

            int btnWidth = Math.Max(180, (contentWidth - gap) / 2);
            btnRefresh.SetBounds(margin, y, btnWidth, 45);
            btnClose.SetBounds(margin + btnWidth + gap, y, btnWidth, 45);
            y = btnRefresh.Bottom + 6;

            lblLastUpdate.SetBounds(margin, y, contentWidth, 25);
        }

        private void RefreshTimer_Tick(object sender, EventArgs e)
        {
            LoadAllAnalytics();
        }

        private void LoadAllAnalytics()
        {
            refreshTimer?.Stop();
            try
            {
                Cursor = Cursors.WaitCursor;
                lblLastUpdate.Text = "جاري التحديث...";
                Application.DoEvents();

                LoadKPIs();
                LoadSalesChart();
                LoadTopProducts();
                LoadRecentActivity();
                LoadCategoryDistribution();
                LoadMonthlyComparison();

                lblLastUpdate.Text = $"آخر تحديث: {DateTime.Now:yyyy-MM-dd HH:mm:ss}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في تحميل البيانات: {ex.Message}", "خطأ",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                lblLastUpdate.Text = "فشل التحديث";
            }
            finally
            {
                Cursor = Cursors.Default;
                refreshTimer?.Start();
            }
        }

        private void LoadKPIs()
        {
            try
            {
                using (var conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    
                    // مبيعات اليوم (صافي بعد الخصم والمرتجع) للفواتير المسددة بالكامل فقط
                    string todaySalesQuery = @"
                        SELECT COALESCE(SUM(
                            COALESCE(S.TOTALAMOUNT, 0)
                            - COALESCE(S.DISCOUNTAMOUNT, 0)
                            - COALESCE((SELECT SUM(R.TOTALAMOUNT) FROM SALERETURNS R WHERE R.SALEID = S.SALEID), 0)
                        ), 0) AS TodaySales
                        FROM SALEINVOICES S
                        WHERE CAST(S.INVOICEDATE AS DATE) = CURRENT_DATE
                          AND COALESCE(S.PAIDAMOUNT, 0) >= (
                            COALESCE(S.TOTALAMOUNT, 0)
                            - COALESCE(S.DISCOUNTAMOUNT, 0)
                            - COALESCE((SELECT SUM(R.TOTALAMOUNT) FROM SALERETURNS R WHERE R.SALEID = S.SALEID), 0)
                          )";
                    
                    var cmd = new FbCommand(todaySalesQuery, conn);
                    decimal todaySales = Convert.ToDecimal(cmd.ExecuteScalar());
                    lblTodaySales.Text = $"{todaySales:N0} ريال";

                    // مبيعات الشهر (صافي ومسددة بالكامل)
                    string monthSalesQuery = @"
                        SELECT COALESCE(SUM(
                            COALESCE(S.TOTALAMOUNT, 0)
                            - COALESCE(S.DISCOUNTAMOUNT, 0)
                            - COALESCE((SELECT SUM(R.TOTALAMOUNT) FROM SALERETURNS R WHERE R.SALEID = S.SALEID), 0)
                        ), 0) AS MonthSales
                        FROM SALEINVOICES S
                        WHERE EXTRACT(YEAR FROM S.INVOICEDATE) = EXTRACT(YEAR FROM CURRENT_TIMESTAMP)
                          AND EXTRACT(MONTH FROM S.INVOICEDATE) = EXTRACT(MONTH FROM CURRENT_TIMESTAMP)
                          AND COALESCE(S.PAIDAMOUNT, 0) >= (
                            COALESCE(S.TOTALAMOUNT, 0)
                            - COALESCE(S.DISCOUNTAMOUNT, 0)
                            - COALESCE((SELECT SUM(R.TOTALAMOUNT) FROM SALERETURNS R WHERE R.SALEID = S.SALEID), 0)
                          )";

                    cmd = new FbCommand(monthSalesQuery, conn);
                    decimal monthSales = Convert.ToDecimal(cmd.ExecuteScalar());
                    lblMonthSales.Text = $"{monthSales:N0} ريال";
                    
                    // عدد العملاء
                    string customersQuery = "SELECT COUNT(*) FROM CUSTOMERS WHERE ISACTIVE = 1";
                    cmd = new FbCommand(customersQuery, conn);
                    int customers = Convert.ToInt32(cmd.ExecuteScalar());
                    lblTotalCustomers.Text = customers.ToString();
                    
                    // عدد المنتجات
                    string productsQuery = "SELECT COUNT(*) FROM PRODUCTS WHERE ISACTIVE = 1";
                    cmd = new FbCommand(productsQuery, conn);
                    int products = Convert.ToInt32(cmd.ExecuteScalar());
                    lblTotalProducts.Text = products.ToString();
                    
                    // متوسط صافي الفاتورة المسددة بالكامل
                    string avgInvoiceQuery = @"
                        SELECT COALESCE(AVG(
                            COALESCE(S.TOTALAMOUNT, 0)
                            - COALESCE(S.DISCOUNTAMOUNT, 0)
                            - COALESCE((SELECT SUM(R.TOTALAMOUNT) FROM SALERETURNS R WHERE R.SALEID = S.SALEID), 0)
                        ), 0)
                        FROM SALEINVOICES S
                        WHERE EXTRACT(YEAR FROM S.INVOICEDATE) = EXTRACT(YEAR FROM CURRENT_TIMESTAMP)
                          AND EXTRACT(MONTH FROM S.INVOICEDATE) = EXTRACT(MONTH FROM CURRENT_TIMESTAMP)
                          AND COALESCE(S.PAIDAMOUNT, 0) >= (
                            COALESCE(S.TOTALAMOUNT, 0)
                            - COALESCE(S.DISCOUNTAMOUNT, 0)
                            - COALESCE((SELECT SUM(R.TOTALAMOUNT) FROM SALERETURNS R WHERE R.SALEID = S.SALEID), 0)
                          )";
                    
                    cmd = new FbCommand(avgInvoiceQuery, conn);
                    decimal avgInvoice = Convert.ToDecimal(cmd.ExecuteScalar());
                    lblAvgInvoice.Text = $"{avgInvoice:N0} ريال";
                    
                    // معدل النمو (مقارنة بالشهر الماضي)
                    string currentMonthQuery = @"
                        SELECT COALESCE(SUM(
                            COALESCE(S.TOTALAMOUNT, 0)
                            - COALESCE(S.DISCOUNTAMOUNT, 0)
                            - COALESCE((SELECT SUM(R.TOTALAMOUNT) FROM SALERETURNS R WHERE R.SALEID = S.SALEID), 0)
                        ), 0)
                        FROM SALEINVOICES S
                        WHERE EXTRACT(YEAR FROM S.INVOICEDATE) = EXTRACT(YEAR FROM CURRENT_TIMESTAMP)
                          AND EXTRACT(MONTH FROM S.INVOICEDATE) = EXTRACT(MONTH FROM CURRENT_TIMESTAMP)
                          AND COALESCE(S.PAIDAMOUNT, 0) >= (
                            COALESCE(S.TOTALAMOUNT, 0)
                            - COALESCE(S.DISCOUNTAMOUNT, 0)
                            - COALESCE((SELECT SUM(R.TOTALAMOUNT) FROM SALERETURNS R WHERE R.SALEID = S.SALEID), 0)
                          )";
                    cmd = new FbCommand(currentMonthQuery, conn);
                    decimal currentMonthNet = Convert.ToDecimal(cmd.ExecuteScalar());

                    string prevMonthQuery = @"
                        SELECT COALESCE(SUM(
                            COALESCE(S.TOTALAMOUNT, 0)
                            - COALESCE(S.DISCOUNTAMOUNT, 0)
                            - COALESCE((SELECT SUM(R.TOTALAMOUNT) FROM SALERETURNS R WHERE R.SALEID = S.SALEID), 0)
                        ), 0)
                        FROM SALEINVOICES S
                        WHERE EXTRACT(YEAR FROM S.INVOICEDATE) = EXTRACT(YEAR FROM DATEADD(MONTH, -1, CURRENT_TIMESTAMP))
                          AND EXTRACT(MONTH FROM S.INVOICEDATE) = EXTRACT(MONTH FROM DATEADD(MONTH, -1, CURRENT_TIMESTAMP))
                          AND COALESCE(S.PAIDAMOUNT, 0) >= (
                            COALESCE(S.TOTALAMOUNT, 0)
                            - COALESCE(S.DISCOUNTAMOUNT, 0)
                            - COALESCE((SELECT SUM(R.TOTALAMOUNT) FROM SALERETURNS R WHERE R.SALEID = S.SALEID), 0)
                          )";
                    cmd = new FbCommand(prevMonthQuery, conn);
                    decimal prevMonthNet = Convert.ToDecimal(cmd.ExecuteScalar());
                    decimal growthRate = prevMonthNet > 0 ? ((currentMonthNet - prevMonthNet) / prevMonthNet) * 100m : 0m;
                    lblGrowthRate.Text = $"{growthRate:N1}%";
                    lblGrowthRate.ForeColor = growthRate >= 0 ? Color.Green : Color.Red;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في تحميل المؤشرات: {ex.Message}", "خطأ",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadSalesChart()
        {
            try
            {
                lstSalesChart.Items.Clear();
                
                using (var conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    string query = @"
                        SELECT 
                            CAST(INVOICEDATE AS DATE) AS SaleDate,
                            SUM(
                                COALESCE(S.TOTALAMOUNT, 0)
                                - COALESCE(S.DISCOUNTAMOUNT, 0)
                                - COALESCE((SELECT SUM(R.TOTALAMOUNT) FROM SALERETURNS R WHERE R.SALEID = S.SALEID), 0)
                            ) AS DailySales
                        FROM SALEINVOICES S
                        WHERE CAST(INVOICEDATE AS DATE) >= (CURRENT_DATE - 7)
                          AND COALESCE(S.PAIDAMOUNT, 0) >= (
                            COALESCE(S.TOTALAMOUNT, 0)
                            - COALESCE(S.DISCOUNTAMOUNT, 0)
                            - COALESCE((SELECT SUM(R.TOTALAMOUNT) FROM SALERETURNS R WHERE R.SALEID = S.SALEID), 0)
                          )
                        GROUP BY CAST(INVOICEDATE AS DATE)
                        ORDER BY 1";
                    
                    var cmd = new FbCommand(query, conn);
                    using (var reader = cmd.ExecuteReader())
                    {
                        decimal maxSales = 0;
                        var salesData = new System.Collections.Generic.List<Tuple<DateTime, decimal>>();
                        
                        while (reader.Read())
                        {
                            DateTime date = Convert.ToDateTime(reader["SaleDate"]);
                            decimal sales = Convert.ToDecimal(reader["DailySales"]);
                            salesData.Add(new Tuple<DateTime, decimal>(date, sales));
                            if (sales > maxSales) maxSales = sales;
                        }
                        
                        // رسم المخطط البسيط
                        foreach (var data in salesData)
                        {
                            int barLength = maxSales > 0 ? (int)((data.Item2 / maxSales) * 30) : 0;
                            string bar = new string('█', barLength);
                            string item = $"{data.Item1:yyyy-MM-dd}  {bar}  {data.Item2:N0} ريال";
                            lstSalesChart.Items.Add(item);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في تحميل مخطط المبيعات: {ex.Message}", "خطأ",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadTopProducts()
        {
            try
            {
                lstTopProducts.Items.Clear();
                
                using (var conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    string query = @"
                        SELECT FIRST 10
                            P.PRODUCTNAME,
                            SUM(SD.QUANTITY) AS TotalQuantity,
                            SUM(SD.TOTALPRICE) AS TotalSales
                        FROM SALEDETAILS SD
                        INNER JOIN SALEINVOICES S ON SD.SALEID = S.SALEID
                        INNER JOIN PRODUCTS P ON SD.PRODUCTID = P.PRODUCTID
                        WHERE CAST(S.INVOICEDATE AS DATE) >= (CURRENT_DATE - 30)
                        GROUP BY P.PRODUCTNAME
                        ORDER BY TotalSales DESC";
                    
                    var cmd = new FbCommand(query, conn);
                    using (var reader = cmd.ExecuteReader())
                    {
                        int rank = 1;
                        while (reader.Read())
                        {
                            string productName = reader["PRODUCTNAME"]?.ToString() ?? "";
                            decimal totalSales = Convert.ToDecimal(reader["TotalSales"]);
                            string item = $"{rank}. {productName} - {totalSales:N0} ريال";
                            lstTopProducts.Items.Add(item);
                            rank++;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في تحميل أفضل المنتجات: {ex.Message}", "خطأ",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadRecentActivity()
        {
            try
            {
                lstRecentActivity.Items.Clear();
                
                using (var conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    string query = @"
                        SELECT FIRST 10
                            S.INVOICENUMBER,
                            COALESCE(C.CUSTOMERNAME, 'نقدي') AS CUSTOMERNAME,
                            (COALESCE(S.TOTALAMOUNT, 0)
                             - COALESCE(S.DISCOUNTAMOUNT, 0)
                             - COALESCE((SELECT SUM(R.TOTALAMOUNT) FROM SALERETURNS R WHERE R.SALEID = S.SALEID), 0)
                            ) AS NETAMOUNT,
                            S.INVOICEDATE
                        FROM SALEINVOICES S
                        LEFT JOIN CUSTOMERS C ON S.CUSTOMERID = C.CUSTOMERID
                        WHERE COALESCE(S.PAIDAMOUNT, 0) >= (
                            COALESCE(S.TOTALAMOUNT, 0)
                            - COALESCE(S.DISCOUNTAMOUNT, 0)
                            - COALESCE((SELECT SUM(R.TOTALAMOUNT) FROM SALERETURNS R WHERE R.SALEID = S.SALEID), 0)
                        )
                        ORDER BY S.INVOICEDATE DESC";
                    
                    var cmd = new FbCommand(query, conn);
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            string invoice = reader["INVOICENUMBER"].ToString();
                            string customer = reader["CUSTOMERNAME"].ToString();
                            decimal amount = Convert.ToDecimal(reader["NETAMOUNT"]);
                            DateTime date = Convert.ToDateTime(reader["INVOICEDATE"]);
                            
                            string item = $"{date:HH:mm} - فاتورة {invoice} - {customer} - صافي {amount:N0} ريال";
                            lstRecentActivity.Items.Add(item);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في تحميل النشاط الأخير: {ex.Message}", "خطأ",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadCategoryDistribution()
        {
            try
            {
                lstCategoryDist.Items.Clear();
                
                using (var conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    string query = @"
                        SELECT 
                            COALESCE(C.CATEGORYNAME, 'غير مصنف') AS CATEGORYNAME,
                            SUM(SD.TOTALPRICE) AS TotalSales,
                            COUNT(DISTINCT SD.PRODUCTID) AS ProductCount
                        FROM SALEDETAILS SD
                        INNER JOIN SALEINVOICES S ON SD.SALEID = S.SALEID
                        INNER JOIN PRODUCTS P ON SD.PRODUCTID = P.PRODUCTID
                        LEFT JOIN CATEGORIES C ON P.CATEGORYID = C.CATEGORYID
                        WHERE CAST(S.INVOICEDATE AS DATE) >= (CURRENT_DATE - 30)
                        GROUP BY C.CATEGORYNAME
                        ORDER BY TotalSales DESC";
                    
                    var cmd = new FbCommand(query, conn);
                    using (var reader = cmd.ExecuteReader())
                    {
                        decimal totalSales = 0;
                        var categories = new System.Collections.Generic.List<Tuple<string, decimal, int>>();
                        
                        while (reader.Read())
                        {
                            string category = reader["CATEGORYNAME"]?.ToString() ?? "";
                            decimal sales = Convert.ToDecimal(reader["TotalSales"]);
                            int count = Convert.ToInt32(reader["ProductCount"]);
                            categories.Add(new Tuple<string, decimal, int>(category, sales, count));
                            totalSales += sales;
                        }
                        
                        foreach (var cat in categories)
                        {
                            decimal percentage = totalSales > 0 ? (cat.Item2 / totalSales) * 100 : 0;
                            string item = $"{cat.Item1} - {percentage:N1}% ({cat.Item2:N0} ريال)";
                            lstCategoryDist.Items.Add(item);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في تحميل توزيع الفئات: {ex.Message}", "خطأ",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadMonthlyComparison()
        {
            try
            {
                lstMonthlyComp.Items.Clear();
                
                using (var conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    string query = @"
                        SELECT 
                            EXTRACT(YEAR FROM INVOICEDATE) AS Year,
                            EXTRACT(MONTH FROM INVOICEDATE) AS Month,
                            CAST(EXTRACT(YEAR FROM INVOICEDATE) AS VARCHAR(4)) || '-' || LPAD(CAST(EXTRACT(MONTH FROM INVOICEDATE) AS VARCHAR(2)), 2, '0') AS MonthName,
                            SUM(
                                COALESCE(S.TOTALAMOUNT, 0)
                                - COALESCE(S.DISCOUNTAMOUNT, 0)
                                - COALESCE((SELECT SUM(R.TOTALAMOUNT) FROM SALERETURNS R WHERE R.SALEID = S.SALEID), 0)
                            ) AS TotalSales,
                            COUNT(*) AS InvoiceCount
                        FROM SALEINVOICES S
                        WHERE CAST(INVOICEDATE AS DATE) >= (CURRENT_DATE - 180)
                          AND COALESCE(S.PAIDAMOUNT, 0) >= (
                            COALESCE(S.TOTALAMOUNT, 0)
                            - COALESCE(S.DISCOUNTAMOUNT, 0)
                            - COALESCE((SELECT SUM(R.TOTALAMOUNT) FROM SALERETURNS R WHERE R.SALEID = S.SALEID), 0)
                          )
                        GROUP BY EXTRACT(YEAR FROM INVOICEDATE), EXTRACT(MONTH FROM INVOICEDATE)
                        ORDER BY EXTRACT(YEAR FROM INVOICEDATE) DESC, EXTRACT(MONTH FROM INVOICEDATE) DESC";
                    
                    var cmd = new FbCommand(query, conn);
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            string monthName = reader["MonthName"].ToString();
                            int year = Convert.ToInt32(reader["Year"]);
                            decimal sales = Convert.ToDecimal(reader["TotalSales"]);
                            int invoices = Convert.ToInt32(reader["InvoiceCount"]);
                            
                            string item = $"{monthName} {year} - {sales:N0} ريال ({invoices} فاتورة)";
                            lstMonthlyComp.Items.Add(item);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في تحميل المقارنة الشهرية: {ex.Message}", "خطأ",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadAllAnalytics();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            refreshTimer.Stop();
            this.Close();
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            switch (keyData)
            {
                case Keys.F5:
                    btnRefresh_Click(null, null);
                    return true;
                case Keys.Escape:
                    this.Close();
                    return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        private void lblGrowthRate_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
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
            menu.Show(button1, new Point(0, button1.Height));
        }
    }
}
