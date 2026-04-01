using System;
using System.Drawing;
using System.Windows.Forms;

namespace InventaPro.Forms
{
    public partial class AddCategoryForm : Form
    {
        public string CategoryName { get { return txtCategoryName.Text.Trim(); } }

        public AddCategoryForm()
        {
            InitializeComponent();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCategoryName.Text))
            {
                MessageBox.Show("الرجاء إدخال اسم الفئة", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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
