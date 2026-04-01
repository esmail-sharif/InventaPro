using System;
using System.Data;
using FirebirdSql.Data.FirebirdClient;
using System.Windows.Forms;
using InventaPro.DAL;
using InventaPro.BLL;
using InventaPro.Helpers;

namespace InventaPro.Forms
{
    public partial class AccountingTransactionsForm : Form
    {
        private DataTable transactionsTable;

        public AccountingTransactionsForm()
        {
            InitializeComponent();
        }

        private void AccountingTransactionsForm_Load(object sender, EventArgs e)
        {
            dtpFrom.Value = DateTime.Now.AddMonths(-1);
            dtpTo.Value = DateTime.Now;
            LoadTransactions();
            FormSmartHelper.SetTabOrderRightToLeft(this);
            UpdateHotkeyLabels();
        }

        private void LoadTransactions()
        {
            try
            {
                using (var conn = DatabaseConnection.GetConnection())
                {
                    string query = @"
                        SELECT 
                            atxn.TRANSACTIONID,
                            atxn.TRANSACTIONNUMBER AS TRANSACTIONNUMBER_AR,
                            CAST(atxn.TRANSACTIONDATE AS DATE) AS TRANSACTIONDATE_AR,
                            atxn.TRANSACTIONTYPE AS TRANSACTIONTYPE_AR,
                            atxn.REFERENCETYPE AS REFERENCETYPE_AR,
                            atxn.REFERENCEID AS REFERENCEID_AR,
                            atxn.DESCRIPTION AS DESCRIPTION_AR,
                            (SELECT COALESCE(SUM(je.DEBITAMOUNT), 0) FROM JOURNALENTRIES je WHERE je.TRANSACTIONID = atxn.TRANSACTIONID) AS TOTALAMOUNT_AR,
                            atxn.STATUS AS STATUS_AR
                        FROM ACCOUNTINGTRANSACTIONS atxn
                        WHERE CAST(atxn.TRANSACTIONDATE AS DATE) BETWEEN @FromDate AND @ToDate
                        ORDER BY atxn.TRANSACTIONDATE DESC, atxn.TRANSACTIONID DESC";

                    var adapter = new FbDataAdapter(query, conn);
                    adapter.SelectCommand.Parameters.AddWithValue("@FromDate", dtpFrom.Value.Date);
                    adapter.SelectCommand.Parameters.AddWithValue("@ToDate", dtpTo.Value.Date);

                    transactionsTable = new DataTable();
                    adapter.Fill(transactionsTable);
                    dgvTransactions.DataSource = transactionsTable;

                    if (dgvTransactions.Columns.Count > 0)
                    {
                        AccountingFormatHelper.ApplyAccountingGridStyle(dgvTransactions, alternatingRows: true);
                        if (dgvTransactions.Columns["TRANSACTIONID"] != null)
                            dgvTransactions.Columns["TRANSACTIONID"].Visible = false;
                        if (dgvTransactions.Columns["TRANSACTIONNUMBER_AR"] != null)
                            dgvTransactions.Columns["TRANSACTIONNUMBER_AR"].HeaderText = "رقم القيد";
                        AccountingFormatHelper.ApplyDateColumnStyle(dgvTransactions.Columns["TRANSACTIONDATE_AR"], "التاريخ");
                        if (dgvTransactions.Columns["TRANSACTIONTYPE_AR"] != null)
                            dgvTransactions.Columns["TRANSACTIONTYPE_AR"].HeaderText = "النوع";
                        if (dgvTransactions.Columns["REFERENCETYPE_AR"] != null)
                            dgvTransactions.Columns["REFERENCETYPE_AR"].HeaderText = "نوع المستند";
                        if (dgvTransactions.Columns["REFERENCEID_AR"] != null)
                            dgvTransactions.Columns["REFERENCEID_AR"].HeaderText = "رقم المستند";
                        if (dgvTransactions.Columns["DESCRIPTION_AR"] != null)
                            dgvTransactions.Columns["DESCRIPTION_AR"].HeaderText = "الوصف";
                        AccountingFormatHelper.ApplyAmountColumnStyle(dgvTransactions.Columns["TOTALAMOUNT_AR"], "المبلغ", 100);
                        if (dgvTransactions.Columns["STATUS_AR"] != null)
                            dgvTransactions.Columns["STATUS_AR"].HeaderText = "الحالة";
                    }

                    lblTotal.Text = $"إجمالي القيود: {transactionsTable.Rows.Count}";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في تحميل القيود: {ex.Message}", "خطأ",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvTransactions_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                int transactionID = Convert.ToInt32(dgvTransactions.Rows[e.RowIndex].Cells["TRANSACTIONID"].Value);
                ShowTransactionDetails(transactionID);
            }
        }

        private void ShowTransactionDetails(int transactionID)
        {
            try
            {
                using (var conn = DatabaseConnection.GetConnection())
                {
                    // الحصول على تفاصيل القيد
                    string query = @"
                        SELECT 
                            ca.ACCOUNTCODE AS ACCOUNTCODE_AR,
                            ca.ACCOUNTNAME AS ACCOUNTNAME_AR,
                            je.DEBITAMOUNT AS DEBIT_AR,
                            je.CREDITAMOUNT AS CREDIT_AR,
                            je.DESCRIPTION AS DESCRIPTION_AR
                        FROM JOURNALENTRIES je
                        INNER JOIN CHARTOFACCOUNTS ca ON je.ACCOUNTID = ca.ACCOUNTID
                        WHERE je.TRANSACTIONID = @TransactionID
                        ORDER BY je.ENTRYID";

                    var adapter = new FbDataAdapter(query, conn);
                    adapter.SelectCommand.Parameters.AddWithValue("@TransactionID", transactionID);

                    DataTable detailsTable = new DataTable();
                    adapter.Fill(detailsTable);

                    // عرض التفاصيل في نافذة منفصلة
                    Form detailsForm = new Form
                    {
                        Text = "تفاصيل القيد",
                        Width = 800,
                        Height = 400,
                        StartPosition = FormStartPosition.CenterParent,
                        RightToLeft = RightToLeft.Yes,
                        RightToLeftLayout = true
                    };

                    DataGridView dgvDetails = new DataGridView
                    {
                        Dock = DockStyle.Fill,
                        DataSource = detailsTable,
                        ReadOnly = true,
                        AllowUserToAddRows = false,
                        AllowUserToDeleteRows = false,
                        SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                        AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                        RightToLeft = RightToLeft.Yes
                    };

                    if (dgvDetails.Columns.Count > 0)
                    {
                        AccountingFormatHelper.ApplyAccountingGridStyle(dgvDetails, alternatingRows: true);
                        AccountingFormatHelper.ApplyAmountColumnStyle(dgvDetails.Columns["DEBIT_AR"], "مدين", 90);
                        AccountingFormatHelper.ApplyAmountColumnStyle(dgvDetails.Columns["CREDIT_AR"], "دائن", 90);
                        // إظهار المبلغ في المدين أو الدائن فقط — الصفر يظهر كفارغ حتى لا يظهر الرقم في العمودين معاً
                        dgvDetails.CellFormatting += (s, ev) =>
                        {
                            if (ev.ColumnIndex < 0 || ev.Value == null) return;
                            string colName = dgvDetails.Columns[ev.ColumnIndex].DataPropertyName;
                            if (colName == "DEBIT_AR" || colName == "CREDIT_AR")
                            {
                                decimal val;
                                if (decimal.TryParse(ev.Value.ToString(), out val) && val == 0)
                                    ev.Value = "";
                                else if (ev.Value != null && ev.Value != DBNull.Value)
                                    ev.Value = Convert.ToDecimal(ev.Value).ToString("N2");
                            }
                        };
                    }

                    // حساب الإجماليات
                    decimal totalDebit = 0;
                    decimal totalCredit = 0;
                    foreach (DataRow row in detailsTable.Rows)
                    {
                        totalDebit += Convert.ToDecimal(row["DEBIT_AR"]);
                        totalCredit += Convert.ToDecimal(row["CREDIT_AR"]);
                    }

                    Label lblTotals = new Label
                    {
                        Text = $"إجمالي المدين: {totalDebit:N2}  |  إجمالي الدائن: {totalCredit:N2}  |  الفرق: {Math.Abs(totalDebit - totalCredit):N2}",
                        Dock = DockStyle.Bottom,
                        Height = 30,
                        TextAlign = System.Drawing.ContentAlignment.MiddleCenter,
                        Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold),
                        BackColor = totalDebit == totalCredit ? System.Drawing.Color.LightGreen : System.Drawing.Color.LightCoral
                    };

                    detailsForm.Controls.Add(dgvDetails);
                    detailsForm.Controls.Add(lblTotals);
                    detailsForm.ShowDialog();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في عرض التفاصيل: {ex.Message}", "خطأ",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            LoadTransactions();
        }

        private void btnExport_Click(object sender, EventArgs e)
        {
            try
            {
                if (transactionsTable == null || transactionsTable.Rows.Count == 0)
                {
                    MessageBox.Show("لا توجد بيانات للتصدير", "تنبيه",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                ExcelExporter.ExportDataGridViewWithDialog(dgvTransactions, $"القيود_المحاسبية_{DateTime.Now:yyyyMMdd}");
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
                if (btnSearch != null && btnSearch.Text != null && !btnSearch.Text.Contains("(F5)")) btnSearch.Text += " (F5)";
                if (btnExport != null && btnExport.Text != null && !btnExport.Text.Contains("(Excel)")) btnExport.Text += " (Excel)";
                if (btnClose != null && btnClose.Text != null && !btnClose.Text.Contains("(Esc)")) btnClose.Text += " (Esc)";
            }
            catch { }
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
                    LoadTransactions();
                    return true;
                case Keys.Escape:
                    this.Close();
                    return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }
    }
}
