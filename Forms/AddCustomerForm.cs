using System;
using System.Drawing;
using System.Windows.Forms;

namespace InventaPro.Forms
{
    public partial class AddCustomerForm : Form
    {
        public string CustomerName { get { return txtName.Text.Trim(); } }
        public string Phone { get { return txtPhone.Text.Trim(); } }
        public string Address { get { return txtAddress.Text.Trim(); } }

        public AddCustomerForm(string prefilledName = "")
        {
            InitializeComponent();
            txtName.Text = prefilledName;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("الرجاء إدخال اسم العميل", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}
