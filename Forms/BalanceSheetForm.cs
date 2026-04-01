using System;
using System.Data;
using FirebirdSql.Data.FirebirdClient;
using System.Windows.Forms;
using InventaPro.DAL;
using InventaPro.Helpers;

namespace InventaPro.Forms
{
    public partial class BalanceSheetForm : Form
    {
        private DataTable balanceSheetTable;

        public BalanceSheetForm()
        {
            InitializeComponent();
        }

        private void BalanceSheetForm_Load(object sender, EventArgs e)
        {
            dtpAsOfDate.Value = DateTime.Now;
            LoadBalanceSheet();
            FormSmartHelper.SetTabOrderRightToLeft(this);
            UpdateHotkeyLabels();
        }

        private void LoadBalanceSheet()
        {
            try
            {
                using (var conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    // أرصدة من القيود المرحّلة فقط (JOURNALENTRIES) حتى تاريخ «حتى» — لا من عمود BALANCE في دليل الحسابات
                    string balanceSubquery = @"
                        SELECT ca.ACCOUNTID, ca.ACCOUNTCODE, ca.ACCOUNTNAME, ca.ACCOUNTTYPE,
                            CASE WHEN ca.ACCOUNTTYPE IN ('أصول', 'مصروفات') 
                                THEN COALESCE(SUM(je.DEBITAMOUNT), 0) - COALESCE(SUM(je.CREDITAMOUNT), 0)
                                ELSE COALESCE(SUM(je.CREDITAMOUNT), 0) - COALESCE(SUM(je.DEBITAMOUNT), 0) END AS BALANCE
                        FROM JOURNALENTRIES je
                        INNER JOIN ACCOUNTINGTRANSACTIONS atxn ON je.TRANSACTIONID = atxn.TRANSACTIONID
                            AND (atxn.STATUS = 'Posted' OR atxn.STATUS = 'مكتمل')
                            AND CAST(atxn.TRANSACTIONDATE AS DATE) <= @AsOfDate
                        INNER JOIN CHARTOFACCOUNTS ca ON je.ACCOUNTID = ca.ACCOUNTID
                        GROUP BY ca.ACCOUNTID, ca.ACCOUNTCODE, ca.ACCOUNTNAME, ca.ACCOUNTTYPE";
                    string query = $@"
                        SELECT 'الأصول' AS CATEGORY, 'الأصول المتداولة' AS SUBCATEGORY, b.ACCOUNTNAME AS ITEM, COALESCE(b.BALANCE, 0) AS AMOUNT
                        FROM ({balanceSubquery}) b
                        WHERE b.ACCOUNTCODE LIKE '11%'
                        UNION ALL
                        SELECT 'الأصول', 'الأصول الثابتة', b.ACCOUNTNAME, COALESCE(b.BALANCE, 0)
                        FROM ({balanceSubquery}) b
                        WHERE b.ACCOUNTCODE LIKE '12%'
                        UNION ALL
                        SELECT 'الخصوم', 'الخصوم المتداولة', b.ACCOUNTNAME, COALESCE(b.BALANCE, 0)
                        FROM ({balanceSubquery}) b
                        WHERE b.ACCOUNTCODE LIKE '21%'
                        UNION ALL
                        SELECT 'الخصوم', 'الخصوم طويلة الأجل', b.ACCOUNTNAME, COALESCE(b.BALANCE, 0)
                        FROM ({balanceSubquery}) b
                        WHERE b.ACCOUNTCODE LIKE '22%'
                        UNION ALL
                        SELECT 'حقوق الملكية', 'رأس المال والمسحوبات', b.ACCOUNTNAME, COALESCE(b.BALANCE, 0)
                        FROM ({balanceSubquery}) b
                        WHERE b.ACCOUNTCODE LIKE '31%' OR b.ACCOUNTCODE = '3200'
                        UNION ALL
                        SELECT 'حقوق الملكية', 'الأرباح المحتجزة', b.ACCOUNTNAME, COALESCE(b.BALANCE, 0)
                        FROM ({balanceSubquery}) b
                        WHERE b.ACCOUNTCODE LIKE '33%'
                        ORDER BY 1, 2, 3";

                    var adapter = new FbDataAdapter(query, conn);
                    adapter.SelectCommand.Parameters.AddWithValue("@AsOfDate", dtpAsOfDate.Value.Date);
                    balanceSheetTable = new DataTable();
                    adapter.Fill(balanceSheetTable);
                    // حساب صافي الربح/الخسارة من قيود الإيرادات والمصروفات حتى تاريخ التقرير
                    decimal netIncome = CalculateNetIncome(conn, dtpAsOfDate.Value.Date);

                    // إضافة صافي الربح/الخسارة إلى حقوق الملكية
                    if (netIncome != 0)
                    {
                        DataRow netIncomeRow = balanceSheetTable.NewRow();
                        netIncomeRow["CATEGORY"] = "حقوق الملكية";
                        netIncomeRow["SUBCATEGORY"] = "الأرباح المحتجزة";
                        netIncomeRow["ITEM"] = netIncome > 0 ? "صافي الربح" : "صافي الخسارة";
                        netIncomeRow["AMOUNT"] = Math.Abs(netIncome);
                        balanceSheetTable.Rows.Add(netIncomeRow);
                    }

                    dgvBalanceSheet.DataSource = balanceSheetTable;

                    if (dgvBalanceSheet.Columns.Count > 0)
                    {
                        AccountingFormatHelper.ApplyAccountingGridStyle(dgvBalanceSheet, alternatingRows: true);
                        var colCat = dgvBalanceSheet.Columns["CATEGORY"] ?? dgvBalanceSheet.Columns["Category"];
                        var colSub = dgvBalanceSheet.Columns["SUBCATEGORY"] ?? dgvBalanceSheet.Columns["SubCategory"];
                        var colItem = dgvBalanceSheet.Columns["ITEM"] ?? dgvBalanceSheet.Columns["Item"];
                        var colAmount = dgvBalanceSheet.Columns["AMOUNT"] ?? dgvBalanceSheet.Columns["Amount"];
                        if (colCat != null) colCat.HeaderText = "الفئة";
                        if (colSub != null) colSub.HeaderText = "الفئة الفرعية";
                        if (colItem != null) colItem.HeaderText = "البند";
                        if (colAmount != null)
                            AccountingFormatHelper.ApplyAmountColumnStyle(colAmount, "المبلغ", 120);
                    }

                    CalculateTotals();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في تحميل الميزانية العمومية: {ex.Message}", "خطأ",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>حساب صافي الربح/الخسارة من قيود اليومية (JOURNALENTRIES) حتى التاريخ المحدد.</summary>
        private decimal CalculateNetIncome(FbConnection conn, DateTime asOfDate)
        {
            try
            {
                // الإيرادات (4 و 405): رصيد دائن - مدين
                string revenueQuery = @"
                    SELECT COALESCE(SUM(je.CREDITAMOUNT - je.DEBITAMOUNT), 0)
                    FROM JOURNALENTRIES je
                    INNER JOIN ACCOUNTINGTRANSACTIONS atxn ON je.TRANSACTIONID = atxn.TRANSACTIONID
                        AND (atxn.STATUS = 'Posted' OR atxn.STATUS = 'مكتمل')
                        AND CAST(atxn.TRANSACTIONDATE AS DATE) <= @AsOfDate
                    INNER JOIN CHARTOFACCOUNTS ca ON je.ACCOUNTID = ca.ACCOUNTID
                    WHERE (ca.ACCOUNTCODE LIKE '41%' OR ca.ACCOUNTCODE = '405') AND ca.ISACTIVE = 1";
                decimal totalRevenue;
                using (var revenueCmd = new FbCommand(revenueQuery, conn))
                {
                    revenueCmd.Parameters.AddWithValue("@AsOfDate", asOfDate);
                    object rev = revenueCmd.ExecuteScalar();
                    totalRevenue = rev != null && rev != DBNull.Value ? Convert.ToDecimal(rev) : 0;
                }

                // المصروفات (5): رصيد مدين - دائن
                string expenseQuery = @"
                    SELECT COALESCE(SUM(je.DEBITAMOUNT - je.CREDITAMOUNT), 0)
                    FROM JOURNALENTRIES je
                    INNER JOIN ACCOUNTINGTRANSACTIONS atxn ON je.TRANSACTIONID = atxn.TRANSACTIONID
                        AND (atxn.STATUS = 'Posted' OR atxn.STATUS = 'مكتمل')
                        AND CAST(atxn.TRANSACTIONDATE AS DATE) <= @AsOfDate
                    INNER JOIN CHARTOFACCOUNTS ca ON je.ACCOUNTID = ca.ACCOUNTID
                    WHERE ca.ACCOUNTCODE LIKE '5%' AND ca.ISACTIVE = 1";
                decimal totalExpense = 0;
                using (var expenseCmd = new FbCommand(expenseQuery, conn))
                {
                    expenseCmd.Parameters.AddWithValue("@AsOfDate", asOfDate);
                    object exp = expenseCmd.ExecuteScalar();
                    totalExpense = exp != null && exp != DBNull.Value ? Convert.ToDecimal(exp) : 0;
                }

                return totalRevenue - totalExpense;
            }
            catch
            {
                return 0;
            }
        }

        private void CalculateTotals()
        {
            if (balanceSheetTable == null || balanceSheetTable.Rows.Count == 0)
            {
                lblTotalAssets.Text = "إجمالي الأصول: 0.00";
                lblTotalLiabilities.Text = "إجمالي الخصوم: 0.00";
                lblTotalEquity.Text = "إجمالي حقوق الملكية: 0.00";
                lblDifference.Text = "الفرق: 0.00";
                lblDifference.ForeColor = System.Drawing.Color.Green;
                return;
            }

            decimal totalAssets = 0;
            decimal totalLiabilities = 0;
            decimal totalEquity = 0;

            foreach (DataRow row in balanceSheetTable.Rows)
            {
                string category = row["CATEGORY"].ToString();
                decimal amount = Convert.ToDecimal(row["AMOUNT"]);

                if (category == "الأصول")
                    totalAssets += amount;
                else if (category == "الخصوم")
                    totalLiabilities += amount;
                else if (category == "حقوق الملكية")
                    totalEquity += amount;
            }

            decimal difference = Math.Abs(totalAssets - (totalLiabilities + totalEquity));

            lblTotalAssets.Text = $"إجمالي الأصول: {totalAssets:N2}";
            lblTotalLiabilities.Text = $"إجمالي الخصوم: {totalLiabilities:N2}";
            lblTotalEquity.Text = $"إجمالي حقوق الملكية: {totalEquity:N2}";
            lblDifference.Text = $"الفرق: {difference:N2}";

            if (difference < 0.01m)
            {
                lblDifference.ForeColor = System.Drawing.Color.Green;
                lblDifference.Text += " ✓ (متوازنة)";
            }
            else
            {
                lblDifference.ForeColor = System.Drawing.Color.Red;
                lblDifference.Text += " ✗ (غير متوازنة)";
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

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadBalanceSheet();
        }

        private void btnExport_Click(object sender, EventArgs e)
        {
            try
            {
                if (balanceSheetTable == null || balanceSheetTable.Rows.Count == 0)
                {
                    MessageBox.Show("لا توجد بيانات للتصدير", "تنبيه",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                ExcelExporter.ExportDataGridViewWithDialog(dgvBalanceSheet,
                    $"الميزانية_العمومية_{dtpAsOfDate.Value:yyyyMMdd}");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في التصدير: {ex.Message}", "خطأ",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            try
            {
                if (balanceSheetTable == null || balanceSheetTable.Rows.Count == 0)
                {
                    MessageBox.Show("لا توجد بيانات للطباعة", "تنبيه",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                var pdfExporter = new PDFExporter();
                string title = "الميزانية العمومية";
                string subtitle = $"التاريخ: {dtpAsOfDate.Value:yyyy-MM-dd}";
                pdfExporter.ExportDataGridToPDF(dgvBalanceSheet, title, subtitle);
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
                    LoadBalanceSheet();
                    return true;
                case Keys.Escape:
                    this.Close();
                    return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }
    }
}
