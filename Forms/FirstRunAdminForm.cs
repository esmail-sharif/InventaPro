using System;
using System.Windows.Forms;
using InventaPro.BLL;

namespace InventaPro.Forms
{
    public partial class FirstRunAdminForm : Form
    {
        private UserBLL userBLL = new UserBLL();

        public FirstRunAdminForm()
        {
            InitializeComponent();
        }

        private void btnCreate_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtFullName.Text)) { MessageBox.Show("يرجى إدخال الاسم الكامل"); return; }
                if (string.IsNullOrWhiteSpace(txtUsername.Text)) { MessageBox.Show("يرجى إدخال اسم المستخدم"); return; }
                if (string.IsNullOrWhiteSpace(txtPassword.Text)) { MessageBox.Show("يرجى إدخال كلمة المرور"); return; }
                if (txtPassword.Text != txtConfirmPassword.Text) { MessageBox.Show("كلمات المرور غير متطابقة"); return; }

                userBLL.CreateFirstAdmin(txtFullName.Text.Trim(), txtUsername.Text.Trim(), txtPassword.Text);
                
                MessageBox.Show("✅ تم إنشاء حساب المسؤول الرئيسي بنجاح.\nيرجى استخدام هذه البيانات لتسجيل الدخول.", "تم بنجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("خطأ أثناء إنشاء الحساب: " + ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
