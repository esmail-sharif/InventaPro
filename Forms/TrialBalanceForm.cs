using System;
using System.Data;
using FirebirdSql.Data.FirebirdClient;
using System.Windows.Forms;
using InventaPro.DAL;
using InventaPro.Helpers;

namespace InventaPro.Forms
{
    public partial class TrialBalanceForm : Form
    {
        private DataTable balanceTable;
        private decimal _salesPaid, _salesRemaining, _salesTotal;

        public TrialBalanceForm()
        {
            InitializeComponent();
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            switch (keyData)
            {
                case Keys.P:
                    btnPrint.Focus();
                    return true;
              
                
                case Keys.F5:
                    LoadTrialBalance();
                    return true;

                case Keys.Escape:
                    this.Close();
                    return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }
        private void TrialBalanceForm_Load(object sender, EventArgs e)
        {
            dtpAsOfDate.Value = DateTime.Now;
            LoadTrialBalance();
            FormSmartHelper.SetTabOrderRightToLeft(this);
            UpdateHotkeyLabels();
        }

        private void LoadTrialBalance()
        {
            try
            {
                using (var conn = DatabaseConnection.GetConnection())
                {
                    string query = @"
                        SELECT 
                            ca.ACCOUNTCODE AS ACCOUNTCODE_AR,
                            ca.ACCOUNTNAME AS ACCOUNTNAME_AR,
                            ca.ACCOUNTTYPE AS ACCOUNTTYPE_AR,
                            COALESCE(SUM(je.DEBITAMOUNT), 0) AS DEBIT_AR,
                            COALESCE(SUM(je.CREDITAMOUNT), 0) AS CREDIT_AR,
                            CASE 
                                WHEN ca.NORMALBALANCE = 'D' 
                                    THEN COALESCE(SUM(je.DEBITAMOUNT), 0) - COALESCE(SUM(je.CREDITAMOUNT), 0)
                                ELSE COALESCE(SUM(je.CREDITAMOUNT), 0) - COALESCE(SUM(je.DEBITAMOUNT), 0)
                            END AS BALANCE_AR
                        FROM JOURNALENTRIES je
                        INNER JOIN ACCOUNTINGTRANSACTIONS atxn ON je.TRANSACTIONID = atxn.TRANSACTIONID
                            AND (atxn.STATUS = 'Posted' OR atxn.STATUS = 'مكتمل')
                            AND CAST(atxn.TRANSACTIONDATE AS DATE) <= @AsOfDate
                        INNER JOIN CHARTOFACCOUNTS ca ON je.ACCOUNTID = ca.ACCOUNTID
                        GROUP BY ca.ACCOUNTID, ca.ACCOUNTCODE, ca.ACCOUNTNAME, ca.ACCOUNTTYPE, ca.NORMALBALANCE
                        HAVING (COALESCE(SUM(je.DEBITAMOUNT), 0) > 0 OR COALESCE(SUM(je.CREDITAMOUNT), 0) > 0)
                        ORDER BY ca.ACCOUNTCODE";

                    conn.Open();
                    var adapter = new FbDataAdapter(query, conn);
                    adapter.SelectCommand.Parameters.AddWithValue("@AsOfDate", dtpAsOfDate.Value.Date);

                    balanceTable = new DataTable();
                    adapter.Fill(balanceTable);
                    if (!balanceTable.Columns.Contains("PAID_AR"))
                        balanceTable.Columns.Add("PAID_AR", typeof(decimal));
                    if (!balanceTable.Columns.Contains("REMAINING_AR"))
                        balanceTable.Columns.Add("REMAINING_AR", typeof(decimal));
                    foreach (DataRow r in balanceTable.Rows)
                    {
                        if (r["PAID_AR"] == DBNull.Value) r["PAID_AR"] = 0m;
                        if (r["REMAINING_AR"] == DBNull.Value) r["REMAINING_AR"] = 0m;
                    }
                    LoadSalesSummaryAndUpdateCustomersRow(conn);
                    dgvTrialBalance.DataSource = balanceTable;

                    if (dgvTrialBalance.Columns.Count > 0)
                    {
                        AccountingFormatHelper.ApplyAccountingGridStyle(dgvTrialBalance, alternatingRows: true);
                        // تعيين العناوين العربية وتنسيق محاسبي موحد
                        if (dgvTrialBalance.Columns["ACCOUNTCODE_AR"] != null)
                            dgvTrialBalance.Columns["ACCOUNTCODE_AR"].HeaderText = "كود الحساب";
                        if (dgvTrialBalance.Columns["ACCOUNTNAME_AR"] != null)
                            dgvTrialBalance.Columns["ACCOUNTNAME_AR"].HeaderText = "اسم الحساب";
                        if (dgvTrialBalance.Columns["ACCOUNTTYPE_AR"] != null)
                            dgvTrialBalance.Columns["ACCOUNTTYPE_AR"].HeaderText = "النوع";
                        AccountingFormatHelper.ApplyAmountColumnStyle(dgvTrialBalance.Columns["DEBIT_AR"], "مدين", 100);
                        AccountingFormatHelper.ApplyAmountColumnStyle(dgvTrialBalance.Columns["CREDIT_AR"], "دائن", 100);
                        if (dgvTrialBalance.Columns["BALANCE_AR"] != null)
                        {
                            AccountingFormatHelper.ApplyAmountColumnStyle(dgvTrialBalance.Columns["BALANCE_AR"], "الرصيد", 100);
                            dgvTrialBalance.Columns["BALANCE_AR"].Width = 120;
                        }
                        AccountingFormatHelper.ApplyAmountColumnStyle(dgvTrialBalance.Columns["PAID_AR"], "المدفوع", 100);
                        AccountingFormatHelper.ApplyAmountColumnStyle(dgvTrialBalance.Columns["REMAINING_AR"], "المتبقي", 100);
                    }

                    CalculateTotals();
                    UpdateSalesSummaryLabel();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في تحميل ميزان المراجعة: {ex.Message}", "خطأ",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>جلب ملخص المبيعات (مدفوع، متبقي، جملة) وتحديث صف حساب العملاء 1140</summary>
        private void LoadSalesSummaryAndUpdateCustomersRow(FbConnection conn)
        {
            DateTime asOf = dtpAsOfDate.Value.Date;
            _salesPaid = 0;
            _salesRemaining = 0;
            _salesTotal = 0;

            try
            {
                string qSales = @"
                    SELECT 
                        COALESCE(SUM(si.PAIDAMOUNT), 0) AS PAID,
                        COALESCE(SUM(si.TOTALAMOUNT - COALESCE(si.DISCOUNTAMOUNT, 0)), 0) AS TOTALNET,
                        COALESCE(SUM(si.TOTALAMOUNT - COALESCE(si.DISCOUNTAMOUNT, 0) - si.PAIDAMOUNT), 0) AS REMAINING
                    FROM SALEINVOICES si
                    WHERE si.ISACTIVE = 1 AND CAST(si.INVOICEDATE AS DATE) <= @AsOfDate";
                using (var cmd = new FbCommand(qSales, conn))
                {
                    cmd.Parameters.AddWithValue("@AsOfDate", asOf);
                    using (var r = cmd.ExecuteReader())
                    {
                        if (r.Read())
                        {
                            _salesPaid = r.GetDecimal(0);
                            _salesTotal = r.GetDecimal(1);
                            _salesRemaining = r.GetDecimal(2);
                        }
                    }
                }
            }
            catch { /* تجاهل خطأ الملخص */ }

            foreach (DataRow row in balanceTable.Rows)
            {
                row["PAID_AR"] = 0m;
                row["REMAINING_AR"] = 0m;
                if (row["ACCOUNTCODE_AR"]?.ToString().Trim() == "1140")
                {
                    row["PAID_AR"] = _salesPaid;
                    row["REMAINING_AR"] = _salesRemaining;
                }
            }
        }

        private void UpdateHotkeyLabels()
        {
            try
            {
                if (btnPrint != null && btnPrint.Text != null && !btnPrint.Text.Contains("(P)")) btnPrint.Text += " (P)";
                if (btnRefresh != null && btnRefresh.Text != null && !btnRefresh.Text.Contains("(F5)")) btnRefresh.Text += " (F5)";
                if (btnClose != null && btnClose.Text != null && !btnClose.Text.Contains("(Esc)")) btnClose.Text += " (Esc)";
            }
            catch { }
        }

        private void UpdateSalesSummaryLabel()
        {
            if (lblSalesSummary == null) return;
            lblSalesSummary.Text = $"حساب العملاء - المدفوع: {_salesPaid:N2} ريال | المتبقي: {_salesRemaining:N2} ريال  •  إيرادات المبيعات = إجمالي المبيعات (المحصل + الآجل): {_salesTotal:N2} ريال";
        }

        private void CalculateTotals()
        {
            if (balanceTable == null || balanceTable.Rows.Count == 0)
            {
                lblTotalDebit.Text = "إجمالي المدين: 0.00";
                lblTotalCredit.Text = "إجمالي الدائن: 0.00";
                lblDifference.Text = "الفرق: 0.00";
                lblDifference.ForeColor = System.Drawing.Color.Green;
                if (lblNetProfit != null) lblNetProfit.Visible = false;
                return;
            }

            decimal totalDebit = 0;
            decimal totalCredit = 0;

            foreach (DataRow row in balanceTable.Rows)
            {
                totalDebit += Convert.ToDecimal(row["DEBIT_AR"]);
                totalCredit += Convert.ToDecimal(row["CREDIT_AR"]);
            }

            decimal difference = Math.Abs(totalDebit - totalCredit);
            
            // حساب صافي الربح = (الإيرادات - المردودات) - (المصاريف - مردوداتها)
            decimal totalRevenues = 0;
            decimal totalExpenses = 0;
            
            foreach (DataRow row in balanceTable.Rows)
            {
                string code = row["ACCOUNTCODE_AR"]?.ToString().Trim();
                decimal bal = Convert.ToDecimal(row["BALANCE_AR"]);
                
                // حساب الإيرادات (تبدأ بـ 4)
                if (code.StartsWith("4"))
                {
                    if (code == "405" || code == "4110") // حسابات مدينة (مردودات/خصم مسموح به)
                        totalRevenues -= bal;
                    else
                        totalRevenues += bal;
                }
                // حساب المصاريف (تبدأ بـ 5)
                else if (code.StartsWith("5"))
                {
                    if (code == "5010" || code == "5110") // حسابات دائنة (مردودات مشتريات/خصم مكتسب)
                        totalExpenses -= bal;
                    else
                        totalExpenses += bal;
                }
            }
            
            decimal netProfit = totalRevenues - totalExpenses;
            
            if (lblNetProfit != null)
            {
                lblNetProfit.Text = $"صافي الربح (النشاط): {netProfit:N2}";
                lblNetProfit.Visible = true;
                lblNetProfit.ForeColor = netProfit >= 0 ? System.Drawing.Color.Blue : System.Drawing.Color.DarkRed;
            }

            lblTotalDebit.Text = $"إجمالي المدين: {totalDebit:N2}";
            lblTotalCredit.Text = $"إجمالي الدائن: {totalCredit:N2}";
            lblDifference.Text = $"الفرق: {difference:N2}";

            if (difference < 0.01m)
            {
                lblDifference.ForeColor = System.Drawing.Color.Green;
                lblDifference.Text += " ✓ (متوازن)";
            }
            else
            {
                lblDifference.ForeColor = System.Drawing.Color.Red;
                lblDifference.Text += " ✗ (غير متوازن)";
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadTrialBalance();
        }

        private void btnExport_Click(object sender, EventArgs e)
        {
            try
            {
                if (balanceTable == null || balanceTable.Rows.Count == 0)
                {
                    MessageBox.Show("لا توجد بيانات للتصدير", "تنبيه",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                ExcelExporter.ExportDataGridViewWithDialog(dgvTrialBalance,
                    $"ميزان_المراجعة_{dtpAsOfDate.Value:yyyyMMdd}");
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
                if (balanceTable == null || balanceTable.Rows.Count == 0)
                {
                    MessageBox.Show("لا توجد بيانات للطباعة", "تنبيه",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                var pdfExporter = new PDFExporter();
                string title = "ميزان المراجعة";
                string subtitle = $"حتى تاريخ: {dtpAsOfDate.Value:yyyy-MM-dd}";
                pdfExporter.ExportDataGridToPDF(dgvTrialBalance, title, subtitle);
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

       
    }
}
