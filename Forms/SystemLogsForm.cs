using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using FirebirdSql.Data.FirebirdClient;
using InventaPro.Helpers;
using InventaPro.DAL;

namespace InventaPro.Forms
{
    public partial class SystemLogsForm : Form
    {

        public SystemLogsForm()
        {
            InitializeComponent();
            dtpFrom.Value = DateTime.Now.AddDays(-7);
            dtpTo.Value = DateTime.Now;
            cmbType.SelectedIndex = 0;
            this.KeyPreview = true;
        }

        private void SystemLogsForm_Load(object sender, EventArgs e)
        {
            if (System.ComponentModel.LicenseManager.UsageMode == System.ComponentModel.LicenseUsageMode.Designtime)
                return;

            LoadData();
            FormSmartHelper.SetTabOrderRightToLeft(this);
            UpdateHotkeyLabels();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadData();
        }

        private void btnExport_Click(object sender, EventArgs e)
        {
            var dt = this.dgv.DataSource as System.Data.DataTable;
            if (dt == null || dt.Rows.Count == 0)
            {
                UIHelper.ShowWarning("لا توجد بيانات للتصدير");
                return;
            }
            ReportHelper.ExportReport(dt, "SystemLogs");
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
                    btnRefresh_Click(null, null);
                    return true;
                case Keys.Escape:
                    this.Close();
                    return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        private void LoadData()
        {
            try
            {
                using (var conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    string filterType = cmbType?.SelectedIndex > 0 ? "AND LOGTYPE = @Type" : "";
                    string filterMsg = !string.IsNullOrWhiteSpace(txtSearch?.Text) ? "AND COALESCE(MESSAGE,'') LIKE @Search" : "";
                    string query = $@"
                        SELECT 
                            LOGID AS LOGID_AR,
                            LOGTYPE AS LOGTYPE_AR,
                            MESSAGE AS MESSAGE_AR,
                            STACKTRACE AS STACKTRACE_AR,
                            USERID AS USERID_AR,
                            CREATEDAT AS CREATEDAT_AR
                        FROM SYSTEMLOGS
                        WHERE CAST(CREATEDAT AS DATE) BETWEEN @From AND @To
                        {filterType}
                        {filterMsg}
                        ORDER BY CREATEDAT DESC, LOGID DESC";
                    using (var cmd = new FbCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@From", dtpFrom.Value.Date);
                        cmd.Parameters.AddWithValue("@To", dtpTo.Value.Date);
                        if (filterType.Length > 0) cmd.Parameters.AddWithValue("@Type", cmbType.SelectedItem.ToString());
                        if (filterMsg.Length > 0) cmd.Parameters.AddWithValue("@Search", "%" + txtSearch.Text + "%");
                        using (var adapter = new FbDataAdapter(cmd))
                        {
                            var dt = new DataTable();
                            adapter.Fill(dt);
                            dgv.DataSource = dt;
                            ApplyHeaders();
                            UIHelper.ApplyAlternatingColors(dgv);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                UIHelper.ShowError($"خطأ: {ex.Message}");
            }
        }

        private void ApplyHeaders()
        {
            if (dgv.Columns.Contains("LOGID_AR")) dgv.Columns["LOGID_AR"].HeaderText = "رقم السجل";
            if (dgv.Columns.Contains("LOGTYPE_AR")) dgv.Columns["LOGTYPE_AR"].HeaderText = "النوع";
            if (dgv.Columns.Contains("MESSAGE_AR")) dgv.Columns["MESSAGE_AR"].HeaderText = "الرسالة";
            if (dgv.Columns.Contains("STACKTRACE_AR")) dgv.Columns["STACKTRACE_AR"].HeaderText = "التتبع";
            if (dgv.Columns.Contains("USERID_AR")) dgv.Columns["USERID_AR"].HeaderText = "المستخدم";
            if (dgv.Columns.Contains("CREATEDAT_AR"))
            {
                dgv.Columns["CREATEDAT_AR"].HeaderText = "التاريخ";
                dgv.Columns["CREATEDAT_AR"].DefaultCellStyle.Format = "yyyy-MM-dd HH:mm:ss";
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
    }
}
