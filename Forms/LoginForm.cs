using System;
using System.Windows.Forms;
using InventaPro.BLL;
using InventaPro.Models;
using InventaPro.Helpers;

namespace InventaPro.Forms
{
    public partial class LoginForm : Form
    {
        private UserBLL userBLL = new UserBLL();

        public LoginForm()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            
            // التأكد من تطبيق RTL
            RTLHelper.ApplyRTL(this);
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            try
            {
                string username = txtUsername.Text.Trim();
                string password = txtPassword.Text;

                if (string.IsNullOrWhiteSpace(username))
                {
                    MessageBox.Show("الرجاء إدخال اسم المستخدم", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtUsername.Focus();
                    return;
                }

                if (string.IsNullOrWhiteSpace(password))
                {
                    MessageBox.Show("الرجاء إدخال كلمة المرور", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtPassword.Focus();
                    return;
                }

                User user = userBLL.AuthenticateUser(username, password);

                if (user != null)
                {
                    SessionManager.Login(user);
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                else
                {
                    MessageBox.Show("اسم المستخدم أو كلمة المرور غير صحيحة", "خطأ في تسجيل الدخول", 
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtPassword.Clear();
                    txtUsername.Focus();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"حدث خطأ: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {
            txtUsername.Focus();
            
            // إضافة اختصار لوحة المفاتيح لفتح أداة التشخيص
            this.KeyPreview = true;
            this.KeyDown += LoginForm_KeyDown;
            FormSmartHelper.SetTabOrderRightToLeft(this);
        }

        private void LoginForm_KeyDown(object sender, KeyEventArgs e)
        {
            // Ctrl + Shift + D لفتح أداة التشخيص
            if (e.Control && e.Shift && e.KeyCode == Keys.D)
            {
                DiagnosticForm diagnostic = new DiagnosticForm();
                diagnostic.ShowDialog();
            }
            
            // Ctrl + Shift + M - تم إزالة أداة الترحيل
            // استخدم DiagnosticForm بدلاً من ذلك
            
            // Ctrl + Shift + T لفتح أداة تصحيح الوحدات
            
        }
    }
}
