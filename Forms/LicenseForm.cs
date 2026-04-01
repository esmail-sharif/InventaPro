using System;
using System.Windows.Forms;
using InventaPro.Helpers;

namespace InventaPro.Forms
{
    public partial class LicenseForm : Form
    {
        public LicenseForm()
        {
            InitializeComponent();
            txtMachineId.Text = MachineIdHelper.GetMachineId();
        }

        private void btnCopy_Click(object sender, EventArgs e)
        {
            Clipboard.SetText(txtMachineId.Text);
            MessageBox.Show("تم نسخ Machine ID", "تم", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnActivate_Click(object sender, EventArgs e)
        {
            string code = txtLicense.Text.Trim();
            if (string.IsNullOrEmpty(code))
            {
                MessageBox.Show("الرجاء إدخال كود الترخيص.", "تنبيه",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtLicense.Focus();
                return;
            }

            LicenseManager.SaveLicense(code);

            if (LicenseManager.Validate() == LicenseManager.LicenseStatus.Valid)
            {
                MessageBox.Show("✅ تم تفعيل البرنامج بنجاح!", "تفعيل",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                MessageBox.Show("❌ كود الترخيص غير صحيح.\nتأكد من الكود أو تواصل مع المطوّر.",
                    "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtLicense.SelectAll();
                txtLicense.Focus();
            }
        }

        private void btnStartTrial_Click(object sender, EventArgs e)
        {
            if (LicenseManager.IsTrialActive())
            {
                int remaining = LicenseManager.GetRemainingTrialDays();
                if (remaining <= 0)
                {
                    MessageBox.Show("عذراً، لقد انتهت الفترة التجريبية للبرنامج.", "انتهت الفترة", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                this.DialogResult = DialogResult.OK;
                this.Close();
                return;
            }

            var res = MessageBox.Show("هل تريد بدء فترة تجريبية لمدة 10 أيام؟", "بدء الفترة التجريبية", 
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            
            if (res == DialogResult.Yes)
            {
                LicenseManager.StartTrial();
                MessageBox.Show("✅ تم تفعيل الفترة التجريبية لمدة 10 أيام.", "تم التفعيل", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.Escape) { btnClose_Click(null, null); return true; }
            if (keyData == Keys.Enter)  { btnActivate_Click(null, null); return true; }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        private void panelBody_Paint(object sender, PaintEventArgs e)
        {

        }

        private void lblLicenseLabel_Click(object sender, EventArgs e)
        {

        }
    }
}
