using System;
using System.Drawing;
using System.Windows.Forms;
using InventaPro.BLL;
using InventaPro.DAL;
using InventaPro.Models;
using InventaPro.Helpers;

namespace InventaPro.Forms
{
    /// <summary>إدارة الفترات المحاسبية (قفل الفترات - Period Locking)</summary>
    public partial class AccountingPeriodsForm : Form
    {
        private AccountingPeriodDAL _dal = new AccountingPeriodDAL();
        
        public AccountingPeriodsForm()
        {
            InitializeComponent();
            this.KeyPreview = true;
            WireSelectAll(this);
            UpdateHotkeyLabels();
        }

        private void LoadPeriods()
        {
            var list = _dal.GetAll();
            dgvPeriods.DataSource = null;
            dgvPeriods.Columns.Clear();
            var dt = new System.Data.DataTable();
            dt.Columns.Add("PERIODID", typeof(int));
            dt.Columns.Add("PERIODNAME", typeof(string));
            dt.Columns.Add("STARTDATE", typeof(DateTime));
            dt.Columns.Add("ENDDATE", typeof(DateTime));
            dt.Columns.Add("STATUS", typeof(string));
            foreach (var p in list)
            {
                dt.Rows.Add(p.PeriodID, p.PeriodName ?? "", p.StartDate, p.EndDate, p.Status);
            }
            dgvPeriods.DataSource = dt;
            if (dgvPeriods.Columns.Count >= 5)
            {
                AccountingFormatHelper.ApplyAccountingGridStyle(dgvPeriods, alternatingRows: true);
                dgvPeriods.Columns["PERIODID"].Visible = false;
                dgvPeriods.Columns["PERIODNAME"].HeaderText = "اسم الفترة";
                AccountingFormatHelper.ApplyDateColumnStyle(dgvPeriods.Columns["STARTDATE"], "من تاريخ");
                AccountingFormatHelper.ApplyDateColumnStyle(dgvPeriods.Columns["ENDDATE"], "إلى تاريخ");
                dgvPeriods.Columns["STATUS"].HeaderText = "الحالة";
            }
        }

        private void AccountingPeriodsForm_Load(object sender, EventArgs e)
        {
            if (System.ComponentModel.LicenseManager.UsageMode == System.ComponentModel.LicenseUsageMode.Designtime)
                return;
            try
            {
                LoadPeriods();
                FormSmartHelper.SetTabOrderRightToLeft(this);
                UpdateHotkeyLabels();
            }
            catch { }
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            switch (keyData)
            {
                case Keys.F2:
                    if (btnCreate != null && btnCreate.Enabled) btnCreate.PerformClick();
                    return true;
                case Keys.F5:
                    if (btnRefresh != null && btnRefresh.Enabled) btnRefresh.PerformClick();
                    return true;
                case Keys.Escape:
                    if (btnClose != null && btnClose.Enabled) btnClose.PerformClick(); else this.Close();
                    return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        private void WireSelectAll(Control root)
        {
            foreach (Control c in root.Controls)
            {
                c.Enter -= SelectAllOnEnterLocal;
                c.Enter += SelectAllOnEnterLocal;
                if (c.HasChildren) WireSelectAll(c);
            }
        }

        private void SelectAllOnEnterLocal(object sender, EventArgs e)
        {
            if (sender is TextBoxBase tb) tb.SelectAll();
            else if (sender is ComboBox cb)
            {
                if (cb.DropDownStyle == ComboBoxStyle.DropDown) cb.SelectAll(); else cb.DroppedDown = true;
            }
            else if (sender is NumericUpDown nud) nud.Select(0, nud.Text.Length);
            else if (sender is MaskedTextBox mtb) mtb.SelectAll();
        }

        private void UpdateHotkeyLabels()
        {
            if (btnCreate != null && btnCreate.Text != null && !btnCreate.Text.Contains("(F2)")) btnCreate.Text += " (F2)";
            if (btnRefresh != null && btnRefresh.Text != null && !btnRefresh.Text.Contains("(F5)")) btnRefresh.Text += " (F5)";
            if (btnClose != null && btnClose.Text != null && !btnClose.Text.Contains("(Esc)")) btnClose.Text += " (Esc)";
        }

        private int? GetSelectedPeriodId()
        {
            if (dgvPeriods.SelectedRows.Count == 0) return null;
            var row = dgvPeriods.SelectedRows[0];
            if (row?.Cells["PERIODID"]?.Value == null) return null;
            return Convert.ToInt32(row.Cells["PERIODID"].Value);
        }

        private void BtnCreate_Click(object sender, EventArgs e)
        {
            int year = DateTime.Today.Year;
            txtPeriodName.Text = $"السنة المالية {year}";
            dtpStartDate.Value = new DateTime(year, 1, 1);
            dtpEndDate.Value = new DateTime(year, 12, 31);
            
            pnlCreate.Visible = true;
            dgvPeriods.Visible = false;
        }

        private void BtnSaveNew_Click(object sender, EventArgs e)
        {
            string name = txtPeriodName.Text.Trim();
            if (string.IsNullOrEmpty(name))
            { 
                MessageBox.Show("الرجاء إدخال اسم الفترة");
                return;
            }

            try
            {
                int periodId = _dal.Create(name, dtpStartDate.Value.Date, dtpEndDate.Value.Date);
                if (periodId > 0)
                {
                    pnlCreate.Visible = false;
                    dgvPeriods.Visible = true;
                    LoadPeriods();
                }
                else
                {
                    MessageBox.Show("فشل إنشاء الفترة. تأكد من عدم تداخل التواريخ مع فترة أخرى.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("خطأ أثناء إنشاء الفترة: " + ex.Message);
            }
        }

        private void BtnCancelNew_Click(object sender, EventArgs e)
        {
            pnlCreate.Visible = false;
            dgvPeriods.Visible = true;
        }

        private void BtnRefresh_Click(object sender, EventArgs e)
        {
            LoadPeriods();
        }

        private void BtnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void BtnClosePeriod_Click(object sender, EventArgs e)
        {
            var id = GetSelectedPeriodId();
            if (!id.HasValue) { MessageBox.Show("اختر فترة.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            var p = _dal.GetById(id.Value);
            if (p == null || p.Status != "Open")
            {
                MessageBox.Show("الفترة المختارة ليست مفتوحة.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (MessageBox.Show($"إغلاق الفترة «{p.PeriodName}»؟ بعد الإغلاق لا يمكن ترحيل قيود في هذه الفترة.", "تأكيد", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;
            try
            {
                int userId = SessionManager.CurrentUser?.UserID ?? 0;
                if (_dal.Close(id.Value, userId))
                {
                    AuditLogHelper.Log("قفل_فترة", "فترة_محاسبية", id.Value, p.PeriodName);
                    MessageBox.Show("تم إغلاق الفترة.", "تم", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadPeriods();
                }
                else
                    MessageBox.Show("لم يتم الإغلاق. تحقق من أن الحالة مفتوحة.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("خطأ: " + ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnReopen_Click(object sender, EventArgs e)
        {
            var id = GetSelectedPeriodId();
            if (!id.HasValue) { MessageBox.Show("اختر فترة.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            var p = _dal.GetById(id.Value);
            if (p == null || p.Status != "Closed")
            {
                MessageBox.Show("الفترة المختارة ليست مغلقة. إعادة الفتح للمغلق فقط.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (MessageBox.Show($"إعادة فتح الفترة «{p.PeriodName}»؟ (يُفضّل أن يكون المستخدم مديراً)", "تأكيد", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;
            try
            {
                if (_dal.Reopen(id.Value))
                {
                    MessageBox.Show("تم إعادة فتح الفترة.", "تم", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadPeriods();
                }
                else
                    MessageBox.Show("لم يتم إعادة الفتح.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("خطأ: " + ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnArchive_Click(object sender, EventArgs e)
        {
            var id = GetSelectedPeriodId();
            if (!id.HasValue) { MessageBox.Show("اختر فترة.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            var p = _dal.GetById(id.Value);
            if (p == null || (p.Status != "Open" && p.Status != "Closed"))
            {
                MessageBox.Show("يمكن أرشفة فترة مفتوحة أو مغلقة فقط. المؤرشفة مقفلة نهائياً.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (MessageBox.Show($"أرشفة الفترة «{p.PeriodName}»؟ الأرشفة قفل دائم.", "تأكيد", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                return;
            try
            {
                if (_dal.Archive(id.Value))
                {
                    AuditLogHelper.Log("أرشفة", "فترة_محاسبية", id.Value, p.PeriodName);
                    MessageBox.Show("تم أرشفة الفترة.", "تم", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadPeriods();
                }
                else
                    MessageBox.Show("لم يتم الأرشفة.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("خطأ: " + ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
