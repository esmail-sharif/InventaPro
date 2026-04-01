using System;
using System.Drawing;
using System.Windows.Forms;

namespace InventaPro.Forms
{
    public partial class AddSupplierForm : Form
    {
        public string SupplierName { get { return txtName.Text.Trim(); } }
        public string Phone { get { return txtPhone.Text.Trim(); } }
        public string Address { get { return txtAddress.Text.Trim(); } }

        public AddSupplierForm(string prefilledName = "")
        {
            InitializeComponent();
            txtName.Text = prefilledName;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("الرجاء إدخال اسم الشركة", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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
