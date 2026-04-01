using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using FirebirdSql.Data.FirebirdClient;
using InventaPro.Helpers;
using InventaPro.DAL;
using InventaPro.BLL;

namespace InventaPro.Forms
{
    public partial class PricingHistoryForm : Form
    {
        public PricingHistoryForm()
        {
            InitializeComponent();
            Load += PricingHistoryForm_Load;
            cmbProduct.SelectedIndexChanged += CmbProduct_SelectedIndexChanged;
        }

        private void PricingHistoryForm_Load(object sender, EventArgs e)
        {
            LoadProducts();
            LoadCategories();
            FormSmartHelper.SetTabOrderRightToLeft(this);
            UpdateHotkeyLabels();
        }

        private void LoadProducts()
        {
            try
            {
                using (var conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    var cmd = new FbCommand("SELECT PRODUCTID, PRODUCTNAME FROM PRODUCTS WHERE ISACTIVE = 1 ORDER BY PRODUCTNAME", conn);
                    var rdr = cmd.ExecuteReader();
                    var dt = new DataTable();
                    dt.Load(rdr);
                    cmbProduct.DataSource = dt;
                    cmbProduct.DisplayMember = "PRODUCTNAME";
                    cmbProduct.ValueMember = "PRODUCTID";
                    cmbProduct.SelectedIndex = dt.Rows.Count > 0 ? 0 : -1;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadUnits(int productId)
        {
            try
            {
                using (var conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    var cmd = new FbCommand("SELECT UNITID, UNITNAME FROM PRODUCTUNITS WHERE PRODUCTID = @PID AND ISACTIVE = 1 ORDER BY DISPLAYORDER", conn);
                    cmd.Parameters.AddWithValue("@PID", productId);
                    var rdr = cmd.ExecuteReader();
                    var dt = new DataTable();
                    dt.Load(rdr);
                    cmbUnit.DataSource = dt;
                    cmbUnit.DisplayMember = "UNITNAME";
                    cmbUnit.ValueMember = "UNITID";
                    cmbUnit.SelectedIndex = dt.Rows.Count > 0 ? 0 : -1;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadCategories()
        {
            try
            {
                using (var conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    var cmd = new FbCommand("SELECT CATEGORYID, COALESCE(CATEGORYNAMEARABIC, CATEGORYNAME) AS NAME FROM PRICECATEGORIES WHERE ISACTIVE = 1 ORDER BY DISPLAYORDER", conn);
                    var rdr = cmd.ExecuteReader();
                    var dt = new DataTable();
                    dt.Load(rdr);
                    cmbCategory.DataSource = dt;
                    cmbCategory.DisplayMember = "NAME";
                    cmbCategory.ValueMember = "CATEGORYID";
                    cmbCategory.SelectedIndex = dt.Rows.Count > 0 ? 0 : -1;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CmbProduct_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbProduct.SelectedValue == null || cmbProduct.SelectedValue is System.Data.DataRowView) return;
            int pid = Convert.ToInt32(cmbProduct.SelectedValue);
            LoadUnits(pid);
        }

        private void BtnLoad_Click(object sender, EventArgs e)
        {
            try
            {
                int? pid = (cmbProduct.SelectedValue != null && !(cmbProduct.SelectedValue is System.Data.DataRowView))
                    ? (int?)Convert.ToInt32(cmbProduct.SelectedValue) : null;
                var dt = ReportHelper.GetPricingHistoryReport(dtpFrom.Value, dtpTo.Value, pid);
                dgv.DataSource = dt;
                UIHelper.ApplyAlternatingColors(dgv);
                lblTitle.Text = $"سجل الأسعار — {dt?.Rows.Count ?? 0} سجل";
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                if (cmbProduct.SelectedValue == null || cmbProduct.SelectedValue is System.Data.DataRowView ||
                    cmbUnit.SelectedValue == null || cmbUnit.SelectedValue is System.Data.DataRowView ||
                    cmbCategory.SelectedValue == null || cmbCategory.SelectedValue is System.Data.DataRowView)
                {
                    MessageBox.Show("يرجى اختيار المنتج والوحدة وفئة السعر", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                int pid = Convert.ToInt32(cmbProduct.SelectedValue);
                int unitId = Convert.ToInt32(cmbUnit.SelectedValue);
                int catId = Convert.ToInt32(cmbCategory.SelectedValue);
                decimal price = nudSalePrice.Value;
                using (var conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    using (var tran = conn.BeginTransaction())
                    {
                        var cmd = new FbCommand(@"INSERT INTO PRODUCTPRICINGHISTORY (PRODUCTID, UNITID, PRICECATEGORYID, SALEPRICE, EFFECTIVEDATE, ISACTIVE, CREATEDBY, CREATEDAT)
                                                   VALUES (@P, @U, @C, @Price, @Eff, 1, @User, CURRENT_TIMESTAMP)", conn, tran);
                        cmd.Parameters.AddWithValue("@P", pid);
                        cmd.Parameters.AddWithValue("@U", unitId);
                        cmd.Parameters.AddWithValue("@C", catId);
                        cmd.Parameters.AddWithValue("@Price", price);
                        cmd.Parameters.AddWithValue("@Eff", dtpEffective.Value.Date);
                        cmd.Parameters.AddWithValue("@User", SessionManager.CurrentUser != null ? (object)SessionManager.CurrentUser.UserID : DBNull.Value);
                        cmd.ExecuteNonQuery();
                        tran.Commit();
                    }
                }
                BtnLoad_Click(null, null);
                MessageBox.Show("تمت إضافة السجل", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnActivate_Click(object sender, EventArgs e)
        {
            try
            {
                if (cmbProduct.SelectedValue == null || cmbProduct.SelectedValue is System.Data.DataRowView ||
                    cmbUnit.SelectedValue == null || cmbUnit.SelectedValue is System.Data.DataRowView ||
                    cmbCategory.SelectedValue == null || cmbCategory.SelectedValue is System.Data.DataRowView)
                {
                    MessageBox.Show("يرجى اختيار المنتج والوحدة وفئة السعر", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                int pid = Convert.ToInt32(cmbProduct.SelectedValue);
                int unitId = Convert.ToInt32(cmbUnit.SelectedValue);
                int catId = Convert.ToInt32(cmbCategory.SelectedValue);
                decimal price = nudSalePrice.Value;
                using (var conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    using (var tran = conn.BeginTransaction())
                    {
                        var cmd = new FbCommand(@"UPDATE PRODUCTUNITPRICES 
                                                   SET SALEPRICE = @Price, MINSALEPRICE = @Min 
                                                   WHERE PRODUCTID = @P AND UNITID = @U AND PRICECATEGORYID = @C AND ISACTIVE = 1", conn, tran);
                        cmd.Parameters.AddWithValue("@Price", price);
                        cmd.Parameters.AddWithValue("@Min", Math.Round(price * 0.9m, 3));
                        cmd.Parameters.AddWithValue("@P", pid);
                        cmd.Parameters.AddWithValue("@U", unitId);
                        cmd.Parameters.AddWithValue("@C", catId);
                        cmd.ExecuteNonQuery();
                        tran.Commit();
                    }
                }
                BtnAdd_Click(null, null);
                MessageBox.Show("تم تفعيل السعر وتحديث أسعار البيع الحالية", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void UpdateHotkeyLabels()
        {
            try
            {
                if (btnLoad != null && btnLoad.Text != null && !btnLoad.Text.Contains("(F5)")) btnLoad.Text += " (F5)";
                if (btnAdd != null && btnAdd.Text != null && !btnAdd.Text.Contains("(Ctrl+N)")) btnAdd.Text += " (Ctrl+N)";
                if (btnActivate != null && btnActivate.Text != null && !btnActivate.Text.Contains("(Ctrl+S)")) btnActivate.Text += " (Ctrl+S)";
            }
            catch { }
        }
    }
}
