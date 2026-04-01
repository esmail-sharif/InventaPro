using System;
using System.Drawing;
using System.Windows.Forms;
using InventaPro.Helpers;

namespace InventaPro.Forms
{
    public partial class SettingsForm : Form
    {
        public SettingsForm()
        {
            InitializeComponent();
            this.Text = "الإعدادات";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.RightToLeft = RightToLeft.Yes;
            this.RightToLeftLayout = true;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
        }

        private void SettingsForm_Load(object sender, EventArgs e)
        {
            LoadSettings();
            BuildLicenseTab();
            ThemeManager.ApplyTheme(this);
            FormSmartHelper.SetTabOrderRightToLeft(this);
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            switch (keyData)
            {
                case Keys.F9:
                    btnSave_Click(null, null);
                    return true;
                case Keys.Escape:
                    this.Close();
                    return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        private void LoadSettings()
        {
            try
            {
                txtCompanyName.Text    = "شركة التوزيع";
                txtCompanyAddress.Text = "";
                txtCompanyPhone.Text   = "";
                txtCompanyEmail.Text   = "";
                nudLowStockAlert.Value    = 10;
                nudExpiryAlertDays.Value  = 30;
                ThemeManager.LoadThemePreference();
                chkDarkMode.Checked = ThemeManager.IsDarkMode;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في تحميل الإعدادات: {ex.Message}", "خطأ",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ── تبويب الترخيص والمطور ────────────────────────────────────────────
        private void BuildLicenseTab()
        {
            tabLicense.Controls.Clear();
            tabLicense.Padding = new Padding(16);

            var panel = new Panel { Dock = DockStyle.Fill, AutoScroll = true };
            tabLicense.Controls.Add(panel);

            int y = 20;

            // ── معلومات المطور ────────────────────────────────────────────────
            AddSectionHeader(panel, "معلومات المطور", ref y);
            AddInfoRow(panel, "اسم المطور:",    "Esmail Sharif",          ref y);
            AddInfoRow(panel, "البريد الإلكتروني:", "esmail@inventapro.com", ref y);
            AddInfoRow(panel, "الهاتف:",        "+967 780 036 970",       ref y);
            AddInfoRow(panel, "الإصدار:",       "InventaPro v1.0",        ref y);

            y += 16;

            // ── معلومات الترخيص ───────────────────────────────────────────────
            AddSectionHeader(panel, "معلومات الترخيص", ref y);

            var status = LicenseManager.Validate();
            string machineId = MachineIdHelper.GetMachineId();

            AddInfoRow(panel, "معرف الجهاز:", machineId, ref y);

            string statusText;
            Color  statusColor;
            switch (status)
            {
                case LicenseManager.LicenseStatus.Valid:
                    statusText  = "✅ مرخّص";
                    statusColor = Color.DarkGreen;
                    break;
                case LicenseManager.LicenseStatus.Trial:
                    int remaining = LicenseManager.GetRemainingTrialDays();
                    statusText  = $"⏳ فترة تجريبية — متبقي {remaining} يوم";
                    statusColor = Color.DarkOrange;
                    break;
                case LicenseManager.LicenseStatus.Expired:
                    statusText  = "❌ انتهت الفترة التجريبية";
                    statusColor = Color.DarkRed;
                    break;
                default:
                    statusText  = "❌ غير مرخّص";
                    statusColor = Color.DarkRed;
                    break;
            }

            var lblStatus = AddInfoRow(panel, "حالة الترخيص:", statusText, ref y);
            if (lblStatus != null) lblStatus.ForeColor = statusColor;

            // زر التفعيل — يظهر فقط إذا لم يكن مرخّصاً بالكامل
            if (status != LicenseManager.LicenseStatus.Valid)
            {
                y += 12;
                var btnActivate = new Button
                {
                    Text      = "🔑 تفعيل الترخيص",
                    Location  = new Point(panel.Width / 2 - 100, y),
                    Size      = new Size(200, 36),
                    BackColor = Color.FromArgb(46, 204, 113),
                    ForeColor = Color.White,
                    FlatStyle = FlatStyle.Flat,
                    Font      = new Font("Tahoma", 10f, FontStyle.Bold),
                    Anchor    = AnchorStyles.Top
                };
                btnActivate.FlatAppearance.BorderSize = 0;
                btnActivate.Click += (s, e) =>
                {
                    using (var licForm = new LicenseForm())
                    {
                        if (licForm.ShowDialog() == DialogResult.OK)
                            BuildLicenseTab(); // إعادة بناء التبويب بعد التفعيل
                    }
                };
                panel.Controls.Add(btnActivate);
                y += 50;
            }

            // زر نسخ معرف الجهاز
            y += 4;
            var btnCopyId = new Button
            {
                Text      = "📋 نسخ معرف الجهاز",
                Location  = new Point(panel.Width / 2 - 100, y),
                Size      = new Size(200, 30),
                BackColor = Color.FromArgb(52, 152, 219),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font      = new Font("Tahoma", 9f),
                Anchor    = AnchorStyles.Top
            };
            btnCopyId.FlatAppearance.BorderSize = 0;
            btnCopyId.Click += (s, e) =>
            {
                Clipboard.SetText(machineId);
                MessageBox.Show("تم نسخ معرف الجهاز إلى الحافظة.", "تم", MessageBoxButtons.OK, MessageBoxIcon.Information);
            };
            panel.Controls.Add(btnCopyId);
        }

        private void AddSectionHeader(Panel panel, string text, ref int y)
        {
            var lbl = new Label
            {
                Text      = text,
                Location  = new Point(10, y),
                Size      = new Size(520, 26),
                Font      = new Font("Tahoma", 11f, FontStyle.Bold),
                ForeColor = Color.FromArgb(44, 62, 80),
                TextAlign = ContentAlignment.MiddleRight
            };
            panel.Controls.Add(lbl);
            y += 30;

            var sep = new Panel
            {
                Location  = new Point(10, y),
                Size      = new Size(520, 2),
                BackColor = Color.FromArgb(189, 195, 199)
            };
            panel.Controls.Add(sep);
            y += 10;
        }

        private Label AddInfoRow(Panel panel, string labelText, string valueText, ref int y)
        {
            var lbl = new Label
            {
                Text      = labelText,
                Location  = new Point(300, y),
                Size      = new Size(140, 24),
                Font      = new Font("Tahoma", 9f, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleRight
            };
            var val = new Label
            {
                Text      = valueText,
                Location  = new Point(10, y),
                Size      = new Size(280, 24),
                Font      = new Font("Tahoma", 9f),
                TextAlign = ContentAlignment.MiddleRight,
                ForeColor = Color.FromArgb(52, 73, 94)
            };
            panel.Controls.Add(lbl);
            panel.Controls.Add(val);
            y += 30;
            return val;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                MessageBox.Show("تم حفظ الإعدادات بنجاح!", "نجح",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في حفظ الإعدادات: {ex.Message}", "خطأ",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void chkDarkMode_CheckedChanged(object sender, EventArgs e)
        {
            ThemeManager.IsDarkMode = chkDarkMode.Checked;
            ThemeManager.ApplyTheme(this);
            MessageBox.Show(chkDarkMode.Checked
                ? "تم تفعيل الوضع المظلم!\nسيتم تطبيق التغييرات على النوافذ الجديدة."
                : "تم تعطيل الوضع المظلم!\nسيتم تطبيق التغييرات على النوافذ الجديدة.",
                "تم التغيير", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
