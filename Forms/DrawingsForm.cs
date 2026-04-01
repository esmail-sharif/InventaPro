using System;
using System.Drawing;
using System.Windows.Forms;
using InventaPro.BLL;
using InventaPro.Helpers;

namespace InventaPro.Forms
{
    public partial class DrawingsForm : Form
    {

        public DrawingsForm()
        {
            InitializeComponent();
            Load += (s, e) => FormSmartHelper.SetTabOrderRightToLeft(this);
        }

        private void BtnPost_Click(object sender, EventArgs e)
        {
            try
            {
                if (nudAmount.Value <= 0)
                {
                    UIHelper.ShowWarning("يرجى إدخال المبلغ", "تنبيه");
                    nudAmount.Focus();
                    return;
                }
                var bll = new AccountingBLL();
                int txnId = bll.PostDrawingsTransaction(nudAmount.Value, dtpDate.Value, txtDescription.Text.Trim());
                UIHelper.ShowSuccess($"تم ترحيل قيد المسحوبات (TransactionID: {txnId})");
                Close();
            }
            catch (Exception ex)
            {
                UIHelper.ShowError($"خطأ: {ex.Message}");
            }
        }
    }
}
