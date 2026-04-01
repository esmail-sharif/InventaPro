using System;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using FirebirdSql.Data.FirebirdClient;
using InventaPro.BLL;
using InventaPro.DAL;
using InventaPro.Helpers;

namespace InventaPro.Forms
{
    /// <summary>
    /// التقارير المالية الشاملة:
    /// 1. تقرير ربح المبيعات
    /// 2. تقرير العمولات
    /// 3. تقرير خصومات الموردين
    /// 4. تقرير الربح الكلي (محاسبي + نقدي)
    /// 5. تقرير التدفق النقدي
    /// 6. تقرير أعمار الديون - العملاء
    /// 7. تقرير أعمار الديون - الموردين
    /// </summary>
    public partial class ProfitReportForm : Form
    {
        private readonly AccountingBLL _accountingBLL = new AccountingBLL();
        private DataTable _currentData;

        public ProfitReportForm()
        {
            InitializeComponent();
        }

        private void ProfitReportForm_Load(object sender, EventArgs e)
        {
            dtpStartDate.Value = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
            dtpEndDate.Value   = DateTime.Now;
            cmbReportType.SelectedIndex = 0;
            FormSmartHelper.SetTabOrderRightToLeft(this);
        }

        private void btnGenerate_Click(object sender, EventArgs e)
        {
            try
            {
                Cursor = Cursors.WaitCursor;
                var from = dtpStartDate.Value.Date;
                var to   = dtpEndDate.Value.Date.AddDays(1).AddSeconds(-1);

                switch (cmbReportType.SelectedIndex)
                {
                    case 0: GenerateSalesProfitReport(from, to);       break;
                    case 1: GenerateCommissionReport(from, to);        break;
                    case 2: GenerateSupplierDiscountReport(from, to);  break;
                    case 3: GenerateTotalProfitReport(from, to);       break;
                    case 4: GenerateCashFlowReport(from, to);          break;
                    case 5: GenerateCustomerAgingReport();             break;
                    case 6: GenerateSupplierAgingReport();             break;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في إنشاء التقرير: {ex.Message}", "خطأ",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally { Cursor = Cursors.Default; }
        }

        // ── 1. تقرير ربح المبيعات ─────────────────────────────────────────────
        private void GenerateSalesProfitReport(DateTime from, DateTime to)
        {
            const string sql = @"
                SELECT
                    p.PRODUCTNAME                                    AS ""المنتج"",
                    COALESCE(s.SUPPLIERNAME,'')                      AS ""الشركة"",
                    SUM(sd.QUANTITY)                                 AS ""الكمية المباعة"",
                    SUM(sd.TOTALPRICE)                               AS ""إجمالي المبيعات"",
                    SUM(COALESCE(sd.UNITCOST,0) * sd.QUANTITY)      AS ""تكلفة المبيعات"",
                    SUM(sd.TOTALPRICE) - SUM(COALESCE(sd.UNITCOST,0)*sd.QUANTITY) AS ""ربح المبيعات"",
                    CASE WHEN SUM(sd.TOTALPRICE) > 0
                         THEN ROUND(100.0*(SUM(sd.TOTALPRICE)-SUM(COALESCE(sd.UNITCOST,0)*sd.QUANTITY))/SUM(sd.TOTALPRICE),2)
                         ELSE 0 END                                  AS ""هامش الربح %""
                FROM SALEDETAILS sd
                INNER JOIN SALEINVOICES si ON si.SALEID = sd.SALEID
                INNER JOIN PRODUCTS p ON sd.PRODUCTID = p.PRODUCTID
                LEFT  JOIN SUPPLIERS s ON p.SUPPLIERID = s.SUPPLIERID
                WHERE CAST(si.INVOICEDATE AS DATE) BETWEEN @F AND @T
                  AND si.ISACTIVE = 1
                GROUP BY p.PRODUCTID, p.PRODUCTNAME, s.SUPPLIERNAME
                ORDER BY 6 DESC";

            _currentData = Fill(sql, from, to);
            BindReport(_currentData, "📊 تقرير ربح المبيعات");
            ShowSalesProfitSummary();
        }

        private void ShowSalesProfitSummary()
        {
            if (_currentData == null || _currentData.Rows.Count == 0) return;
            decimal sales  = _currentData.AsEnumerable().Sum(r => r.Field<decimal>("إجمالي المبيعات"));
            decimal cogs   = _currentData.AsEnumerable().Sum(r => r.Field<decimal>("تكلفة المبيعات"));
            decimal profit = _currentData.AsEnumerable().Sum(r => r.Field<decimal>("ربح المبيعات"));
            decimal margin = sales > 0 ? Math.Round(profit / sales * 100, 2) : 0;
            UpdateSummaryLabels(sales, cogs, profit, margin, _currentData.Rows.Count);
        }

        // ── 2. تقرير العمولات ─────────────────────────────────────────────────
        private void GenerateCommissionReport(DateTime from, DateTime to)
        {
            const string sql = @"
                SELECT
                    COALESCE(CAST(CAST(pv.VOUCHERDATE AS DATE) AS VARCHAR(12)),'') AS ""التاريخ"",
                    s.SUPPLIERNAME                                   AS ""الشركة"",
                    pv.VOUCHERNUMBER                                 AS ""رقم السند"",
                    pv.TOTALAMOUNT                                   AS ""مبلغ السداد"",
                    spp.PROFITPERCENTAGE                             AS ""نسبة العمولة %"",
                    spp.PROFITAMOUNT                                 AS ""مبلغ العمولة"",
                    COALESCE(pv.PAYMENTMETHOD,'')                   AS ""طريقة الدفع""
                FROM SUPPLIERPAYMENTPROFIT spp
                INNER JOIN PAYMENTVOUCHERS pv ON pv.SUPPLIERID = spp.SUPPLIERID
                    AND CAST(pv.VOUCHERDATE AS DATE) = CAST(spp.PAYMENTDATE AS DATE)
                INNER JOIN SUPPLIERS s ON spp.SUPPLIERID = s.SUPPLIERID
                WHERE CAST(spp.PAYMENTDATE AS DATE) BETWEEN @F AND @T
                ORDER BY spp.PAYMENTDATE DESC";

            _currentData = Fill(sql, from, to);
            BindReport(_currentData, "💰 تقرير العمولات");

            if (_currentData != null && _currentData.Rows.Count > 0)
            {
                decimal total = _currentData.AsEnumerable().Sum(r => r.Field<decimal>("مبلغ العمولة"));
                lblTotalSales.Text   = $"عدد السندات: {_currentData.Rows.Count}";
                lblTotalProfit.Text  = $"إجمالي العمولات: {AccountingFormatHelper.FormatAmount(total)}";
                lblProfitMargin.Text = "";
                lblTotalCost.Text    = "";
                lblTotalInvoices.Text= "";
                lblAvgInvoice.Text   = "";
            }
        }

        // ── 3. تقرير خصومات الموردين ──────────────────────────────────────────
        private void GenerateSupplierDiscountReport(DateTime from, DateTime to)
        {
            const string sql = @"
                SELECT
                    COALESCE(CAST(CAST(md.CREATEDAT AS DATE) AS VARCHAR(12)),'') AS ""التاريخ"",
                    s.SUPPLIERNAME                                   AS ""الشركة"",
                    COALESCE(p.PRODUCTNAME,'')                       AS ""المنتج"",
                    COALESCE(md.VOUCHERNUMBER,'')                    AS ""رقم السند"",
                    md.AMOUNT                                        AS ""مبلغ الخصم"",
                    COALESCE(md.CUSTOMER_DISCOUNT,0)                AS ""خصم العميل"",
                    COALESCE(md.SUPPLIER_DISCOUNT,0)                AS ""خصم المورد"",
                    COALESCE(md.QTY,0)                              AS ""الكمية"",
                    COALESCE(md.NOTES,'')                           AS ""ملاحظات""
                FROM MARKETDISCOUNTS md
                INNER JOIN SUPPLIERS s ON md.SUPPLIERID = s.SUPPLIERID
                LEFT  JOIN PRODUCTS p ON md.PRODUCTID = p.PRODUCTID
                WHERE CAST(md.CREATEDAT AS DATE) BETWEEN @F AND @T
                ORDER BY md.CREATEDAT DESC";

            _currentData = Fill(sql, from, to);
            BindReport(_currentData, "🏷 تقرير خصومات الموردين");

            if (_currentData != null && _currentData.Rows.Count > 0)
            {
                decimal total = _currentData.AsEnumerable().Sum(r => r.Field<decimal>("مبلغ الخصم"));
                lblTotalSales.Text   = $"عدد السندات: {_currentData.Rows.Count}";
                lblTotalProfit.Text  = $"إجمالي الخصومات: {AccountingFormatHelper.FormatAmount(total)}";
                lblProfitMargin.Text = lblTotalCost.Text = lblTotalInvoices.Text = lblAvgInvoice.Text = "";
            }
        }

        // ── 4. تقرير الربح الكلي ─────────────────────────────────────────────
        private void GenerateTotalProfitReport(DateTime from, DateTime to)
        {
            var s = _accountingBLL.GetProfitFromAccounts(from, to);

            decimal netSales    = s.Revenue - s.SalesReturns;
            decimal salesProfit = netSales - s.COGS;
            decimal totalProfit = salesProfit + s.CommissionRevenue + s.SupplierDiscounts;
            decimal cashProfit  = s.CashReceipts - s.CashPayments + s.CommissionRevenue;

            var dt = new DataTable();
            dt.Columns.Add("البند",   typeof(string));
            dt.Columns.Add("المبلغ",  typeof(decimal));
            dt.Columns.Add("ملاحظة", typeof(string));

            void R(string item, decimal amount, string note = "")
                => dt.Rows.Add(item, amount, note);

            R("═══ 1. ربح المبيعات ═══",         0m,                  "Sales − COGS − Returns");
            R("إجمالي المبيعات",                  s.Revenue,           "Cr 4100");
            R("مردودات المبيعات",                 -s.SalesReturns,     "Dr 405");
            R("صافي المبيعات",                    netSales,            "");
            R("تكلفة المبيعات (COGS)",            -s.COGS,             "Dr 5100");
            R("ربح المبيعات",                     salesProfit,         "✓ Sales Profit");
            R("═══ 2. إضافات الربح ═══",          0m,                  "");
            R("خصومات الموردين (بونصة)",          s.SupplierDiscounts, "Cr 5120");
            R("عمولة التسديد (4%)",               s.CommissionRevenue, "Cr 4200");
            R("═══ 3. الربح الكلي ═══",           0m,                  "Sales Profit + Commission + Discounts");
            R("الربح الكلي",                      totalProfit,         "✓ Total Profit");
            R("═══ 4. الربح النقدي ═══",          0m,                  "Cash Profit (اختياري)");
            R("تحصيل من العملاء",                 s.CashReceipts,      "Cash In");
            R("دفع للموردين",                     -s.CashPayments,     "Cash Out");
            R("عمولة التسديد",                    s.CommissionRevenue, "");
            R("الربح النقدي",                     cashProfit,          "✓ Cash Profit");

            _currentData = dt;
            BindReport(dt, "📈 تقرير الربح الكلي");

            lblTotalSales.Text    = $"إجمالي المبيعات: {AccountingFormatHelper.FormatAmount(s.Revenue)}";
            lblTotalCost.Text     = $"تكلفة المبيعات: {AccountingFormatHelper.FormatAmount(s.COGS)}";
            lblTotalProfit.Text   = $"الربح الكلي: {AccountingFormatHelper.FormatAmount(totalProfit)}";
            lblProfitMargin.Text  = $"الربح النقدي: {AccountingFormatHelper.FormatAmount(cashProfit)}";
            lblTotalInvoices.Text = $"خصومات الموردين: {AccountingFormatHelper.FormatAmount(s.SupplierDiscounts)}";
            lblAvgInvoice.Text    = $"عمولة التسديد: {AccountingFormatHelper.FormatAmount(s.CommissionRevenue)}";

            foreach (DataGridViewRow row in dgvReport.Rows)
            {
                if (!dgvReport.Columns.Contains("البند")) break;
                string item = row.Cells["البند"].Value?.ToString() ?? "";
                if (item.StartsWith("═══"))
                {
                    row.DefaultCellStyle.BackColor = Color.FromArgb(44, 62, 80);
                    row.DefaultCellStyle.ForeColor = Color.White;
                    row.DefaultCellStyle.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
                }
                else if (item == "ربح المبيعات" || item == "الربح الكلي" || item == "الربح النقدي")
                {
                    row.DefaultCellStyle.BackColor = Color.FromArgb(220, 255, 220);
                    row.DefaultCellStyle.ForeColor = Color.DarkGreen;
                    row.DefaultCellStyle.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
                }
                else if (item.Contains("تكلفة") || item.Contains("مردودات") || item.Contains("دفع"))
                    row.DefaultCellStyle.ForeColor = Color.DarkRed;
            }
        }

        // ── 5. تقرير التدفق النقدي ────────────────────────────────────────────
        private void GenerateCashFlowReport(DateTime from, DateTime to)
        {
            const string sql = @"
                SELECT
                    COALESCE(CAST(CAST(txn.TRANSACTIONDATE AS DATE) AS VARCHAR(12)),'') AS ""التاريخ"",
                    txn.TRANSACTIONTYPE                              AS ""نوع العملية"",
                    txn.TRANSACTIONNUMBER                            AS ""رقم المعاملة"",
                    COALESCE(SUM(CASE WHEN coa.ACCOUNTCODE IN ('1110','1120')
                                      THEN je.CREDITAMOUNT - je.DEBITAMOUNT ELSE 0 END), 0) AS ""تدفق داخل"",
                    COALESCE(SUM(CASE WHEN coa.ACCOUNTCODE IN ('1110','1120')
                                      THEN je.DEBITAMOUNT - je.CREDITAMOUNT ELSE 0 END), 0) AS ""تدفق خارج"",
                    COALESCE(txn.DESCRIPTION,'')                    AS ""البيان""
                FROM ACCOUNTINGTRANSACTIONS txn
                INNER JOIN JOURNALENTRIES je ON je.TRANSACTIONID = txn.TRANSACTIONID
                INNER JOIN CHARTOFACCOUNTS coa ON coa.ACCOUNTID = je.ACCOUNTID
                WHERE coa.ACCOUNTCODE IN ('1110','1120')
                  AND CAST(txn.TRANSACTIONDATE AS DATE) BETWEEN @F AND @T
                  AND txn.STATUS IN ('Posted','مكتمل')
                GROUP BY txn.TRANSACTIONID, txn.TRANSACTIONDATE, txn.TRANSACTIONTYPE,
                         txn.TRANSACTIONNUMBER, txn.DESCRIPTION
                HAVING SUM(je.DEBITAMOUNT + je.CREDITAMOUNT) > 0
                ORDER BY txn.TRANSACTIONDATE DESC";

            _currentData = Fill(sql, from, to);
            BindReport(_currentData, "💵 تقرير التدفق النقدي");

            if (_currentData != null && _currentData.Rows.Count > 0)
            {
                decimal inflow  = _currentData.AsEnumerable().Sum(r => r.Field<decimal>("تدفق داخل"));
                decimal outflow = _currentData.AsEnumerable().Sum(r => r.Field<decimal>("تدفق خارج"));
                lblTotalSales.Text   = $"إجمالي الداخل: {AccountingFormatHelper.FormatAmount(inflow)}";
                lblTotalCost.Text    = $"إجمالي الخارج: {AccountingFormatHelper.FormatAmount(outflow)}";
                lblTotalProfit.Text  = $"صافي التدفق: {AccountingFormatHelper.FormatAmount(inflow - outflow)}";
                lblProfitMargin.Text = lblTotalInvoices.Text = lblAvgInvoice.Text = "";
            }
        }

        // ── 6. تقرير أعمار ديون العملاء ──────────────────────────────────────
        private void GenerateCustomerAgingReport()
        {
            const string sql = @"
                SELECT
                    c.CUSTOMERNAME                                   AS ""العميل"",
                    si.INVOICENUMBER                                 AS ""رقم الفاتورة"",
                    COALESCE(CAST(CAST(si.INVOICEDATE AS DATE) AS VARCHAR(12)),'') AS ""تاريخ الفاتورة"",
                    (si.TOTALAMOUNT - COALESCE(si.DISCOUNTAMOUNT,0)
                     - COALESCE((SELECT SUM(r.TOTALAMOUNT) FROM SALERETURNS r WHERE r.SALEID=si.SALEID),0)
                     - COALESCE(si.PAIDAMOUNT,0))                   AS ""المتبقي"",
                    CURRENT_DATE - CAST(si.INVOICEDATE AS DATE)     AS ""عمر الدين (يوم)"",
                    CASE
                        WHEN CURRENT_DATE - CAST(si.INVOICEDATE AS DATE) <= 30  THEN '0-30 يوم'
                        WHEN CURRENT_DATE - CAST(si.INVOICEDATE AS DATE) <= 60  THEN '31-60 يوم'
                        WHEN CURRENT_DATE - CAST(si.INVOICEDATE AS DATE) <= 90  THEN '61-90 يوم'
                        ELSE 'أكثر من 90 يوم'
                    END                                              AS ""الفئة""
                FROM SALEINVOICES si
                INNER JOIN CUSTOMERS c ON si.CUSTOMERID = c.CUSTOMERID
                WHERE si.ISACTIVE = 1
                  AND (si.TOTALAMOUNT - COALESCE(si.DISCOUNTAMOUNT,0)
                       - COALESCE((SELECT SUM(r.TOTALAMOUNT) FROM SALERETURNS r WHERE r.SALEID=si.SALEID),0)
                       - COALESCE(si.PAIDAMOUNT,0)) > 0
                ORDER BY 5 DESC";

            using (var conn = DatabaseConnection.GetConnection())
            {
                conn.Open();
                _currentData = new DataTable();
                new FbDataAdapter(new FbCommand(sql, conn)).Fill(_currentData);
            }
            BindReport(_currentData, "👥 تقرير أعمار ديون العملاء");

            if (_currentData != null && _currentData.Rows.Count > 0)
            {
                decimal total = _currentData.AsEnumerable().Sum(r => r.Field<decimal>("المتبقي"));
                lblTotalSales.Text   = $"عدد الفواتير المعلقة: {_currentData.Rows.Count}";
                lblTotalProfit.Text  = $"إجمالي الديون: {AccountingFormatHelper.FormatAmount(total)}";
                lblProfitMargin.Text = lblTotalCost.Text = lblTotalInvoices.Text = lblAvgInvoice.Text = "";

                // تلوين حسب الفئة
                foreach (DataGridViewRow row in dgvReport.Rows)
                {
                    if (!dgvReport.Columns.Contains("الفئة")) break;
                    string cat = row.Cells["الفئة"].Value?.ToString() ?? "";
                    if (cat.Contains("90"))      row.DefaultCellStyle.BackColor = Color.FromArgb(255, 200, 200);
                    else if (cat.Contains("61")) row.DefaultCellStyle.BackColor = Color.FromArgb(255, 230, 180);
                    else if (cat.Contains("31")) row.DefaultCellStyle.BackColor = Color.FromArgb(255, 255, 200);
                }
            }
        }

        // ── 7. تقرير أعمار ديون الموردين ─────────────────────────────────────
        private void GenerateSupplierAgingReport()
        {
            const string sql = @"
                SELECT
                    s.SUPPLIERNAME                                   AS ""الشركة"",
                    pi.INVOICENUMBER                                 AS ""رقم الفاتورة"",
                    COALESCE(CAST(CAST(pi.INVOICEDATE AS DATE) AS VARCHAR(12)),'') AS ""تاريخ الفاتورة"",
                    (pi.TOTALAMOUNT - COALESCE(pi.PAIDAMOUNT,0))    AS ""المتبقي"",
                    CURRENT_DATE - CAST(pi.INVOICEDATE AS DATE)     AS ""عمر الدين (يوم)"",
                    CASE
                        WHEN CURRENT_DATE - CAST(pi.INVOICEDATE AS DATE) <= 30  THEN '0-30 يوم'
                        WHEN CURRENT_DATE - CAST(pi.INVOICEDATE AS DATE) <= 60  THEN '31-60 يوم'
                        WHEN CURRENT_DATE - CAST(pi.INVOICEDATE AS DATE) <= 90  THEN '61-90 يوم'
                        ELSE 'أكثر من 90 يوم'
                    END                                              AS ""الفئة""
                FROM PURCHASEINVOICES pi
                INNER JOIN SUPPLIERS s ON pi.SUPPLIERID = s.SUPPLIERID
                WHERE pi.ISACTIVE = 1
                  AND (pi.TOTALAMOUNT - COALESCE(pi.PAIDAMOUNT,0)) > 0
                ORDER BY 5 DESC";

            using (var conn = DatabaseConnection.GetConnection())
            {
                conn.Open();
                _currentData = new DataTable();
                new FbDataAdapter(new FbCommand(sql, conn)).Fill(_currentData);
            }
            BindReport(_currentData, "🏭 تقرير أعمار ديون الموردين");

            if (_currentData != null && _currentData.Rows.Count > 0)
            {
                decimal total = _currentData.AsEnumerable().Sum(r => r.Field<decimal>("المتبقي"));
                lblTotalSales.Text   = $"عدد الفواتير المعلقة: {_currentData.Rows.Count}";
                lblTotalProfit.Text  = $"إجمالي الديون: {AccountingFormatHelper.FormatAmount(total)}";
                lblProfitMargin.Text = lblTotalCost.Text = lblTotalInvoices.Text = lblAvgInvoice.Text = "";

                foreach (DataGridViewRow row in dgvReport.Rows)
                {
                    if (!dgvReport.Columns.Contains("الفئة")) break;
                    string cat = row.Cells["الفئة"].Value?.ToString() ?? "";
                    if (cat.Contains("90"))      row.DefaultCellStyle.BackColor = Color.FromArgb(255, 200, 200);
                    else if (cat.Contains("61")) row.DefaultCellStyle.BackColor = Color.FromArgb(255, 230, 180);
                    else if (cat.Contains("31")) row.DefaultCellStyle.BackColor = Color.FromArgb(255, 255, 200);
                }
            }
        }

        // ── مساعدات ───────────────────────────────────────────────────────────

        private DataTable Fill(string sql, DateTime from, DateTime to)
        {
            using (var conn = DatabaseConnection.GetConnection())
            {
                conn.Open();
                var cmd = new FbCommand(sql, conn);
                cmd.Parameters.AddWithValue("@F", from.Date);
                cmd.Parameters.AddWithValue("@T", to.Date);
                var dt = new DataTable();
                new FbDataAdapter(cmd).Fill(dt);
                return dt;
            }
        }

        private void BindReport(DataTable dt, string title)
        {
            dgvReport.DataSource = null;
            dgvReport.DataSource = dt;
            GridHelper.FullFormat(dgvReport);
            grpReport.Text = title;
            lblTotalInvoices.Text = $"عدد السجلات: {dt?.Rows.Count ?? 0}";
        }

        private void UpdateSummaryLabels(decimal sales, decimal cogs, decimal profit, decimal margin, int count)
        {
            lblTotalSales.Text    = $"إجمالي المبيعات: {AccountingFormatHelper.FormatAmount(sales)}";
            lblTotalCost.Text     = $"تكلفة المبيعات: {AccountingFormatHelper.FormatAmount(cogs)}";
            lblTotalProfit.Text   = $"ربح المبيعات: {AccountingFormatHelper.FormatAmount(profit)}";
            lblProfitMargin.Text  = $"هامش الربح: {margin:N1}%";
            lblTotalInvoices.Text = $"عدد المنتجات: {count}";
            lblAvgInvoice.Text    = "";
        }

        private void btnExport_Click(object sender, EventArgs e)
        {
            if (_currentData == null || _currentData.Rows.Count == 0)
            { UIHelper.ShowWarning("لا توجد بيانات للتصدير"); return; }
            ExcelExporter.ExportWithDialog(_currentData, grpReport.Text.Replace(" ", "_"));
        }

        private void btnExportPDF_Click(object sender, EventArgs e)
        {
            if (_currentData == null || _currentData.Rows.Count == 0)
            { UIHelper.ShowWarning("لا توجد بيانات"); return; }

            try
            {
                string file = System.IO.Path.Combine(
                    System.IO.Path.GetTempPath(),
                    $"Report_{DateTime.Now:yyyyMMddHHmmss}.html");

                var sb = new System.Text.StringBuilder();
                sb.AppendLine("<!DOCTYPE html><html dir='rtl'><head><meta charset='utf-8'>");
                sb.AppendLine("<style>body{font-family:Tahoma;font-size:11px;direction:rtl;}");
                sb.AppendLine("h2{text-align:center;color:#2c3e50;}");
                sb.AppendLine("table{width:100%;border-collapse:collapse;}");
                sb.AppendLine("th{background:#2c3e50;color:white;padding:6px;border:1px solid #ccc;text-align:center;}");
                sb.AppendLine("td{padding:5px;border:1px solid #ddd;text-align:center;}");
                sb.AppendLine("tr:nth-child(even){background:#f5f5f5;}");
                sb.AppendLine("@media print{@page{margin:1cm;size:A4 landscape;}}</style></head><body>");
                sb.AppendLine($"<h2>{grpReport.Text}</h2>");
                sb.AppendLine($"<p style='text-align:center;color:#666'>من {dtpStartDate.Value:yyyy/MM/dd} إلى {dtpEndDate.Value:yyyy/MM/dd}</p>");
                sb.AppendLine("<table><thead><tr>");
                foreach (DataColumn col in _currentData.Columns)
                    sb.AppendLine($"<th>{col.ColumnName}</th>");
                sb.AppendLine("</tr></thead><tbody>");
                foreach (DataRow row in _currentData.Rows)
                {
                    sb.AppendLine("<tr>");
                    foreach (DataColumn col in _currentData.Columns)
                    {
                        object v = row[col];
                        string d = v == DBNull.Value ? "" :
                            v is decimal dec ? AccountingFormatHelper.FormatAmount(dec) :
                            v.ToString();
                        sb.AppendLine($"<td>{d}</td>");
                    }
                    sb.AppendLine("</tr>");
                }
                sb.AppendLine("</tbody></table>");
                sb.AppendLine("<script>window.onload=function(){window.print();}</script></body></html>");
                System.IO.File.WriteAllText(file, sb.ToString(), System.Text.Encoding.UTF8);
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(file) { UseShellExecute = true });
            }
            catch (Exception ex) { UIHelper.ShowError($"خطأ: {ex.Message}"); }
        }

        private void btnClose_Click(object sender, EventArgs e) => this.Close();

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.F5)     { btnGenerate_Click(null, null); return true; }
            if (keyData == Keys.Escape) { this.Close(); return true; }
            return base.ProcessCmdKey(ref msg, keyData);
        }
    }
}
