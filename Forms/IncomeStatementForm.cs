using System;
using System.Data;
using FirebirdSql.Data.FirebirdClient;
using System.Windows.Forms;
using InventaPro.DAL;
using InventaPro.Helpers;

namespace InventaPro.Forms
{
    public partial class IncomeStatementForm : Form
    {
        private DataTable incomeTable;

        public IncomeStatementForm()
        {
            InitializeComponent();
        }

        private void IncomeStatementForm_Load(object sender, EventArgs e)
        {
            dtpFromDate.Value = new DateTime(DateTime.Now.Year, 1, 1);
            dtpToDate.Value = DateTime.Now;
            LoadIncomeStatement();
            FormSmartHelper.SetTabOrderRightToLeft(this);
            UpdateHotkeyLabels();
        }

        private void LoadIncomeStatement()
        {
            try
            {
                using (var conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    // قائمة الدخل من قيود اليومية ضمن الفترة المحددة (لا من رصيد الحساب الثابت)
                    string query = @"
                        SELECT 
                            'الإيرادات' AS CATEGORY,
                            'إيرادات المبيعات' AS ITEM,
                            COALESCE(SUM(je.CREDITAMOUNT - je.DEBITAMOUNT), 0) AS AMOUNT
                        FROM JOURNALENTRIES je
                        INNER JOIN CHARTOFACCOUNTS ca ON je.ACCOUNTID = ca.ACCOUNTID
                        INNER JOIN ACCOUNTINGTRANSACTIONS atxn ON je.TRANSACTIONID = atxn.TRANSACTIONID
                        WHERE ca.ACCOUNTCODE LIKE '41%' AND ca.ISACTIVE = 1
                        AND CAST(atxn.TRANSACTIONDATE AS DATE) BETWEEN @FromDate AND @ToDate
                        AND (atxn.STATUS = 'Posted' OR atxn.STATUS = 'مكتمل')

                        UNION ALL

                        SELECT 
                            'الإيرادات',
                            'مردودات المبيعات',
                            COALESCE(SUM(je.DEBITAMOUNT - je.CREDITAMOUNT), 0)
                        FROM JOURNALENTRIES je
                        INNER JOIN CHARTOFACCOUNTS ca ON je.ACCOUNTID = ca.ACCOUNTID
                        INNER JOIN ACCOUNTINGTRANSACTIONS atxn ON je.TRANSACTIONID = atxn.TRANSACTIONID
                        WHERE ca.ACCOUNTCODE = '405' AND ca.ISACTIVE = 1
                        AND CAST(atxn.TRANSACTIONDATE AS DATE) BETWEEN @FromDate AND @ToDate
                        AND (atxn.STATUS = 'Posted' OR atxn.STATUS = 'مكتمل')

                        UNION ALL

                        SELECT 
                            'المصروفات',
                            'تكلفة البضاعة المباعة',
                            COALESCE(SUM(je.DEBITAMOUNT - je.CREDITAMOUNT), 0)
                        FROM JOURNALENTRIES je
                        INNER JOIN CHARTOFACCOUNTS ca ON je.ACCOUNTID = ca.ACCOUNTID
                        INNER JOIN ACCOUNTINGTRANSACTIONS atxn ON je.TRANSACTIONID = atxn.TRANSACTIONID
                        WHERE ca.ACCOUNTCODE LIKE '51%' AND ca.ISACTIVE = 1
                        AND CAST(atxn.TRANSACTIONDATE AS DATE) BETWEEN @FromDate AND @ToDate
                        AND (atxn.STATUS = 'Posted' OR atxn.STATUS = 'مكتمل')

                        UNION ALL

                        SELECT 
                            'المصروفات',
                            'المشتريات',
                            COALESCE(SUM(je.DEBITAMOUNT - je.CREDITAMOUNT), 0)
                        FROM JOURNALENTRIES je
                        INNER JOIN CHARTOFACCOUNTS ca ON je.ACCOUNTID = ca.ACCOUNTID
                        INNER JOIN ACCOUNTINGTRANSACTIONS atxn ON je.TRANSACTIONID = atxn.TRANSACTIONID
                        WHERE ca.ACCOUNTCODE LIKE '52%' AND ca.ISACTIVE = 1
                        AND CAST(atxn.TRANSACTIONDATE AS DATE) BETWEEN @FromDate AND @ToDate
                        AND (atxn.STATUS = 'Posted' OR atxn.STATUS = 'مكتمل')

                        UNION ALL

                        SELECT 
                            'المصروفات',
                            'مرتجعات المشتريات',
                            COALESCE(SUM(je.CREDITAMOUNT - je.DEBITAMOUNT), 0)
                        FROM JOURNALENTRIES je
                        INNER JOIN CHARTOFACCOUNTS ca ON je.ACCOUNTID = ca.ACCOUNTID
                        INNER JOIN ACCOUNTINGTRANSACTIONS atxn ON je.TRANSACTIONID = atxn.TRANSACTIONID
                        WHERE ca.ACCOUNTCODE LIKE '53%' AND ca.ISACTIVE = 1
                        AND CAST(atxn.TRANSACTIONDATE AS DATE) BETWEEN @FromDate AND @ToDate
                        AND (atxn.STATUS = 'Posted' OR atxn.STATUS = 'مكتمل')

                        ORDER BY 1 ASC, 2";

                    using (var cmd = new FbCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@FromDate", dtpFromDate.Value.Date);
                        cmd.Parameters.AddWithValue("@ToDate", dtpToDate.Value.Date);
                        var adapter = new FbDataAdapter(cmd);
                        incomeTable = new DataTable();
                        adapter.Fill(incomeTable);
                    }

                    dgvIncomeStatement.DataSource = incomeTable;

                    if (dgvIncomeStatement.Columns.Count > 0)
                    {
                        AccountingFormatHelper.ApplyAccountingGridStyle(dgvIncomeStatement, alternatingRows: true);
                        var colAmount = dgvIncomeStatement.Columns["AMOUNT"] ?? dgvIncomeStatement.Columns["Amount"];
                        if (colAmount != null)
                            AccountingFormatHelper.ApplyAmountColumnStyle(colAmount, "المبلغ", 120);
                        if (dgvIncomeStatement.Columns["CATEGORY"] != null) dgvIncomeStatement.Columns["CATEGORY"].HeaderText = "الفئة";
                        else if (dgvIncomeStatement.Columns["Category"] != null) dgvIncomeStatement.Columns["Category"].HeaderText = "الفئة";
                        if (dgvIncomeStatement.Columns["ITEM"] != null) dgvIncomeStatement.Columns["ITEM"].HeaderText = "البند";
                        else if (dgvIncomeStatement.Columns["Item"] != null) dgvIncomeStatement.Columns["Item"].HeaderText = "البند";
                    }

                    CalculateTotals();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في تحميل قائمة الدخل: {ex.Message}", "خطأ",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CalculateTotals()
        {
            if (incomeTable == null || incomeTable.Rows.Count == 0)
            {
                lblTotalRevenue.Text = "إجمالي الإيرادات: 0.00";
                lblTotalExpenses.Text = "إجمالي المصروفات: 0.00";
                lblNetProfit.Text = "صافي الربح: 0.00";
                lblNetProfit.ForeColor = System.Drawing.Color.Green;
                return;
            }

            decimal totalRevenue = 0;
            decimal totalExpenses = 0;

            foreach (DataRow row in incomeTable.Rows)
            {
                string category = (row["CATEGORY"] ?? row["Category"])?.ToString() ?? "";
                string item = (row["ITEM"] ?? row["Item"])?.ToString() ?? "";
                decimal amount = Convert.ToDecimal(row["AMOUNT"] ?? row["Amount"]);

                if (category == "الإيرادات")
                {
                    // مردودات المبيعات (405) خصم من الإيرادات حسب المعيار المحاسبي — لا تُضاف بل تُطرح
                    if (item == "مردودات المبيعات")
                        totalRevenue -= amount;
                    else
                        totalRevenue += amount;
                }
                else if (category == "المصروفات")
                    totalExpenses += amount;
            }

            decimal netProfit = totalRevenue - totalExpenses;

            lblTotalRevenue.Text = $"إجمالي الإيرادات: {totalRevenue:N2}";
            lblTotalExpenses.Text = $"إجمالي المصروفات: {totalExpenses:N2}";
            lblNetProfit.Text = $"صافي الربح: {netProfit:N2}";

            if (netProfit >= 0)
            {
                lblNetProfit.ForeColor = System.Drawing.Color.Green;
                lblNetProfit.Text = $"صافي الربح: {netProfit:N2} ✓";
            }
            else
            {
                lblNetProfit.ForeColor = System.Drawing.Color.Red;
                lblNetProfit.Text = $"صافي الخسارة: {Math.Abs(netProfit):N2} ✗";
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadIncomeStatement();
        }

        private void btnExport_Click(object sender, EventArgs e)
        {
            try
            {
                if (incomeTable == null || incomeTable.Rows.Count == 0)
                {
                    MessageBox.Show("لا توجد بيانات للتصدير", "تنبيه",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                ExcelExporter.ExportDataGridViewWithDialog(
                    dgvIncomeStatement,
                    $"قائمة_الدخل_{dtpFromDate.Value:yyyyMMdd}_{dtpToDate.Value:yyyyMMdd}"
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في التصدير: {ex.Message}", "خطأ",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void UpdateHotkeyLabels()
        {
            try
            {
                if (btnRefresh != null && btnRefresh.Text != null && !btnRefresh.Text.Contains("(F5)")) btnRefresh.Text += " (F5)";
                if (btnExport != null && btnExport.Text != null && !btnExport.Text.Contains("(Excel)")) btnExport.Text += " (Excel)";
                if (btnClose != null && btnClose.Text != null && !btnClose.Text.Contains("(Esc)")) btnClose.Text += " (Esc)";
            }
            catch { }
        }
        private void btnPrint_Click(object sender, EventArgs e)
        {
            try
            {
                if (incomeTable == null || incomeTable.Rows.Count == 0)
                {
                    MessageBox.Show("لا توجد بيانات للطباعة", "تنبيه",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                var pdfExporter = new PDFExporter();
                string title = "قائمة الدخل";
                string subtitle = $"من {dtpFromDate.Value:yyyy-MM-dd} إلى {dtpToDate.Value:yyyy-MM-dd}";
                pdfExporter.ExportDataGridToPDF(dgvIncomeStatement, title, subtitle);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في الطباعة: {ex.Message}", "خطأ",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            switch (keyData)
            {
                case Keys.F5:
                    LoadIncomeStatement();
                    return true;
                case Keys.Escape:
                    this.Close();
                    return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }
    }
}
