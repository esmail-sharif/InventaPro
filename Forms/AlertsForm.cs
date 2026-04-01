using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using InventaPro.Helpers;

namespace InventaPro.Forms
{
    public partial class AlertsForm : Form
    {
        private List<SmartAlerts.Alert> allAlerts;
        private string currentFilter = "الكل";

        public AlertsForm()
        {
            InitializeComponent();
        }

        private void AlertsForm_Load(object sender, EventArgs e)
        {
            LoadAlerts();
            UpdateSummary();
            FormSmartHelper.SetTabOrderRightToLeft(this);
            UpdateHotkeyLabels();
        }

        private void LoadAlerts()
        {
            try
            {
                Cursor = Cursors.WaitCursor;
                
                allAlerts = SmartAlerts.GetAllAlerts();
                ApplyFilter();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في تحميل التنبيهات: {ex.Message}", "خطأ",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                Cursor = Cursors.Default;
            }
        }

        private void ApplyFilter()
        {
            lstAlerts.Items.Clear();

            var filteredAlerts = allAlerts;

            // تصفية حسب النوع
            if (currentFilter != "الكل")
            {
                filteredAlerts = filteredAlerts.Where(a => GetAlertTypeArabic(a.Type) == currentFilter).ToList();
            }

            // تصفية حسب الخطورة
            if (chkHighSeverity.Checked || chkMediumSeverity.Checked || chkLowSeverity.Checked)
            {
                var severities = new List<string>();
                if (chkHighSeverity.Checked) severities.Add("عالي");
                if (chkMediumSeverity.Checked) severities.Add("متوسط");
                if (chkLowSeverity.Checked) severities.Add("منخفض");

                filteredAlerts = filteredAlerts.Where(a => severities.Contains(a.Severity)).ToList();
            }

            // ترتيب حسب الخطورة
            filteredAlerts = filteredAlerts
                .OrderBy(a => a.Severity == "عالي" ? 0 : a.Severity == "متوسط" ? 1 : 2)
                .ThenByDescending(a => a.CreatedAt)
                .ToList();

            // عرض التنبيهات
            foreach (var alert in filteredAlerts)
            {
                var item = new ListViewItem(GetSeverityIcon(alert.Severity));
                item.SubItems.Add(alert.Title);
                item.SubItems.Add(alert.Message);
                item.SubItems.Add(GetAlertTypeArabic(alert.Type));
                item.SubItems.Add(alert.CreatedAt.ToString("yyyy-MM-dd HH:mm"));
                item.Tag = alert;

                // تلوين حسب الخطورة
                if (alert.Severity == "عالي")
                {
                    item.BackColor = Color.FromArgb(255, 235, 238);
                    item.ForeColor = Color.FromArgb(198, 40, 40);
                }
                else if (alert.Severity == "متوسط")
                {
                    item.BackColor = Color.FromArgb(255, 243, 224);
                    item.ForeColor = Color.FromArgb(230, 81, 0);
                }
                else
                {
                    item.BackColor = Color.FromArgb(232, 245, 233);
                    item.ForeColor = Color.FromArgb(46, 125, 50);
                }

                lstAlerts.Items.Add(item);
            }

            lblCount.Text = $"عدد التنبيهات: {filteredAlerts.Count} من {allAlerts.Count}";
        }

        private string GetSeverityIcon(string severity)
        {
            switch (severity)
            {
                case "عالي": return "🔴";
                case "متوسط": return "🟡";
                case "منخفض": return "🟢";
                default: return "⚪";
            }
        }

        private string GetAlertTypeArabic(string type)
        {
            switch (type)
            {
                case "OutOfStock": return "نفذ من المخزون";
                case "LowStock": return "مخزون منخفض";
                case "OverdueSale": return "فاتورة متأخرة";
                case "ExpiringProduct": return "قارب الانتهاء";
                case "HighDebtCustomer": return "ديون عميل";
                case "HighDebtSupplier": return "مستحقات شركة";
                case "InactiveProduct": return "منتج راكد";
                default: return type;
            }
        }

        private void UpdateSummary()
        {
            if (allAlerts == null || allAlerts.Count == 0)
            {
                lblSummary.Text = "✅ لا توجد تنبيهات - كل شيء على ما يرام";
                lblSummary.ForeColor = Color.Green;
                return;
            }

            var counts = SmartAlerts.GetAlertCountsBySeverity();
            
            lblSummary.Text = $"⚠️ لديك {allAlerts.Count} تنبيه: " +
                             $"عالي ({counts["عالي"]}) | " +
                             $"متوسط ({counts["متوسط"]}) | " +
                             $"منخفض ({counts["منخفض"]})";
            
            if (counts["عالي"] > 0)
                lblSummary.ForeColor = Color.Red;
            else if (counts["متوسط"] > 0)
                lblSummary.ForeColor = Color.Orange;
            else
                lblSummary.ForeColor = Color.Green;
        }

        private void cmbFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            currentFilter = cmbFilter.Text;
            ApplyFilter();
        }

        private void chkSeverity_CheckedChanged(object sender, EventArgs e)
        {
            ApplyFilter();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadAlerts();
            UpdateSummary();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void lstAlerts_DoubleClick(object sender, EventArgs e)
        {
            if (lstAlerts.SelectedItems.Count > 0)
            {
                var alert = lstAlerts.SelectedItems[0].Tag as SmartAlerts.Alert;
                if (alert != null)
                {
                    ShowAlertDetails(alert);
                }
            }
        }

        private void ShowAlertDetails(SmartAlerts.Alert alert)
        {
            string details = $"نوع التنبيه: {alert.Title}\n\n" +
                           $"الخطورة: {alert.Severity}\n\n" +
                           $"الرسالة:\n{alert.Message}\n\n" +
                           $"الوقت: {alert.CreatedAt:yyyy-MM-dd HH:mm:ss}";

            MessageBox.Show(details, "تفاصيل التنبيه", 
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnExport_Click(object sender, EventArgs e)
        {
            try
            {
                SaveFileDialog saveDialog = new SaveFileDialog();
                saveDialog.Filter = "Text Files (*.txt)|*.txt|All Files (*.*)|*.*";
                saveDialog.FileName = $"Alerts_{DateTime.Now:yyyyMMdd_HHmmss}.txt";

                if (saveDialog.ShowDialog() == DialogResult.OK)
                {
                    using (System.IO.StreamWriter writer = new System.IO.StreamWriter(saveDialog.FileName))
                    {
                        writer.WriteLine("تقرير التنبيهات - InventaPro");
                        writer.WriteLine($"التاريخ: {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
                        writer.WriteLine(new string('=', 80));
                        writer.WriteLine();

                        foreach (var alert in allAlerts)
                        {
                            writer.WriteLine($"[{alert.Severity}] {alert.Title}");
                            writer.WriteLine($"النوع: {GetAlertTypeArabic(alert.Type)}");
                            writer.WriteLine($"الرسالة: {alert.Message}");
                            writer.WriteLine($"الوقت: {alert.CreatedAt:yyyy-MM-dd HH:mm:ss}");
                            writer.WriteLine(new string('-', 80));
                        }
                    }

                    MessageBox.Show("تم تصدير التنبيهات بنجاح", "نجح",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في التصدير: {ex.Message}", "خطأ",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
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
                case Keys.Control | Keys.E:
                    btnExport_Click(null, null);
                    return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        private void UpdateHotkeyLabels()
        {
            try
            {
                if (btnRefresh != null && btnRefresh.Text != null && !btnRefresh.Text.Contains("(F5)")) btnRefresh.Text += " (F5)";
                if (btnClose != null && btnClose.Text != null && !btnClose.Text.Contains("(Esc)")) btnClose.Text += " (Esc)";
            }
            catch { }
        }
    }
}
