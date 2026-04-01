using System;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using InventaPro.DAL;
using InventaPro.Helpers;

namespace InventaPro.Forms
{
    public partial class BatchManagementForm : Form
    {
        private DataTable _allData;
        private string    _currentView = "all"; // all | expiring | expired

        public BatchManagementForm()
        {
            InitializeComponent();
            FormSmartHelper.SetTabOrderRightToLeft(this);
            UpdateHotkeyLabels();
        }

        private void BatchManagementForm_Load(object sender, EventArgs e)
        {
            SetupGrid();
            LoadAll();
        }

        // ── إعداد الجدول ─────────────────────────────────────────────────────
        private void SetupGrid()
        {
            GridHelper.ApplyStyle(dgvBatches);
            dgvBatches.CellFormatting += DgvBatches_CellFormatting;
        }

        // ── تحميل الكل ───────────────────────────────────────────────────────
        private void LoadAll()
        {
            try
            {
                _currentView = "all";
                _allData = BatchDAL.GetAllBatches();
                BindGrid(_allData);
                lblTitle.Text = "إدارة دفعات المنتجات";
            }
            catch (Exception ex) { UIHelper.ShowError($"خطأ في تحميل الدفعات: {ex.Message}"); }
        }

        private void BindGrid(DataTable dt)
        {
            dgvBatches.DataSource = dt;
            if (dgvBatches.Columns.Count == 0) return;

            // إخفاء
            foreach (var h in new[] { "BATCHID","PRODUCTID","SUPPLIERID","PURCHASEID" })
                GridHelper.SetColumn(dgvBatches, h, "", visible: false);

            // تسمية
            GridHelper.SetColumn(dgvBatches, "PRODUCTNAME",     "المنتج",              200);
            GridHelper.SetColumn(dgvBatches, "SUPPLIERNAME",    "الشركة",              150);
            GridHelper.SetColumn(dgvBatches, "BATCHNUMBER",     "رقم الدفعة",          120);
            GridHelper.SetColumn(dgvBatches, "MANUFACTUREDATE", "تاريخ الإنتاج",       110, align: DataGridViewContentAlignment.MiddleCenter);
            GridHelper.SetColumn(dgvBatches, "EXPIRYDATE",      "تاريخ الانتهاء",      110, align: DataGridViewContentAlignment.MiddleCenter);
            GridHelper.SetColumn(dgvBatches, "QUANTITY",        "الكمية",               90, align: DataGridViewContentAlignment.MiddleCenter);
            GridHelper.SetColumn(dgvBatches, "DAYSUNTILEXPIRY", "أيام حتى الانتهاء",   120, align: DataGridViewContentAlignment.MiddleCenter);
            GridHelper.SetColumn(dgvBatches, "DAYSEXPIRED",     "أيام منذ الانتهاء",   120, align: DataGridViewContentAlignment.MiddleCenter);

            GridHelper.ApplySmartFormat(dgvBatches, "QUANTITY");
            GridHelper.ApplyDateFormat(dgvBatches, "MANUFACTUREDATE", "EXPIRYDATE");

            UpdateStats(dt);
        }

        // ── إحصائيات ─────────────────────────────────────────────────────────
        private void UpdateStats(DataTable dt)
        {
            if (dt == null) { lblStats.Text = ""; return; }

            int total    = dt.Rows.Count;
            int expiring = 0, expired = 0;

            string daysCol = dt.Columns.Contains("DAYSUNTILEXPIRY") ? "DAYSUNTILEXPIRY" : null;
            if (daysCol != null)
                foreach (DataRow row in dt.Rows)
                {
                    if (row[daysCol] == DBNull.Value) continue;
                    int d = Convert.ToInt32(row[daysCol]);
                    if (d < 0)      expired++;
                    else if (d <= 30) expiring++;
                }

            lblStats.Text = $"إجمالي الدفعات: {total}  |  القريبة من الانتهاء (30 يوم): {expiring}  |  المنتهية: {expired}";
            lblStats.ForeColor = expired > 0 ? Color.DarkRed : expiring > 0 ? Color.DarkOrange : Color.DarkGreen;
        }

        // ── تلوين الصفوف ─────────────────────────────────────────────────────
        private void DgvBatches_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var row = dgvBatches.Rows[e.RowIndex];

            // تلوين حسب أيام الانتهاء
            string col = dgvBatches.Columns.Contains("DAYSUNTILEXPIRY") ? "DAYSUNTILEXPIRY" : null;
            if (col == null) return;

            var cell = row.Cells[col];
            if (cell.Value == null || cell.Value == DBNull.Value) return;
            int days = Convert.ToInt32(cell.Value);

            Color back, fore;
            if (days < 0)
            { back = Color.FromArgb(255, 200, 200); fore = Color.DarkRed; }
            else if (days <= 7)
            { back = Color.FromArgb(255, 165, 0);   fore = Color.White; }
            else if (days <= 30)
            { back = Color.FromArgb(255, 255, 180); fore = Color.DarkOrange; }
            else
            { back = Color.White; fore = Color.Black; }

            row.DefaultCellStyle.BackColor = back;
            row.DefaultCellStyle.ForeColor = fore;

            // عرض "منتهية" بدلاً من رقم سالب
            if (dgvBatches.Columns[e.ColumnIndex].Name == col && days == 999999)
                e.Value = "—";
            else if (dgvBatches.Columns[e.ColumnIndex].Name == col && days < 0)
                e.Value = $"منتهية ({Math.Abs(days)} يوم)";
        }

        // ── بحث ──────────────────────────────────────────────────────────────
        private void TxtSearch_TextChanged(object sender, EventArgs e)
        {
            if (_allData == null) return;
            string f = txtSearch.Text.Trim();
            _allData.DefaultView.RowFilter = string.IsNullOrEmpty(f)
                ? ""
                : $"PRODUCTNAME LIKE '%{f}%' OR BATCHNUMBER LIKE '%{f}%' OR SUPPLIERNAME LIKE '%{f}%'";
        }

        // ── أزرار ─────────────────────────────────────────────────────────────
        private void BtnExpiring_Click(object sender, EventArgs e)
        {
            try
            {
                _currentView = "expiring";
                var dt = BatchDAL.GetExpiringBatches(30);
                BindGrid(dt);
                lblTitle.Text = "⚠ الدفعات القريبة من الانتهاء (30 يوم)";
            }
            catch (Exception ex) { UIHelper.ShowError($"خطأ: {ex.Message}"); }
        }

        private void BtnExpired_Click(object sender, EventArgs e)
        {
            try
            {
                _currentView = "expired";
                var dt = BatchDAL.GetExpiredBatches();
                BindGrid(dt);
                lblTitle.Text = "❌ الدفعات المنتهية";
            }
            catch (Exception ex) { UIHelper.ShowError($"خطأ: {ex.Message}"); }
        }

        private void BtnRefresh_Click(object sender, EventArgs e) => LoadAll();

        private void BtnExport_Click(object sender, EventArgs e)
        {
            var dt = dgvBatches.DataSource as DataTable;
            if (dt != null && dt.Rows.Count > 0)
                ExcelExporter.ExportWithDialog(dt, "تقرير_الدفعات");
            else
                UIHelper.ShowWarning("لا توجد بيانات للتصدير");
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.F5)     { LoadAll(); return true; }
            if (keyData == Keys.Escape) { this.Close(); return true; }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        private void UpdateHotkeyLabels()
        {
            if (btnRefresh != null && !btnRefresh.Text.Contains("F5"))    btnRefresh.Text += " (F5)";
            if (btnExport  != null && !btnExport.Text.Contains("Excel"))  btnExport.Text  += " (Excel)";
        }
    }
}
