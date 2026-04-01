using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using FirebirdSql.Data.FirebirdClient;
using InventaPro.DAL;
using InventaPro.Helpers;

namespace InventaPro.Forms
{
    public partial class DiscountedBatchesForm : Form
    {

        public DiscountedBatchesForm()
        {
            InitializeComponent();
        }

        private void DiscountedBatchesForm_Load(object sender, EventArgs e)
        {
            LoadData();
            InventaPro.Helpers.FormSmartHelper.SetTabOrderRightToLeft(this);
            UpdateHotkeyLabels();
        }

        private void BtnRefresh_Click(object sender, EventArgs e)
        {
            LoadData();
        }

        private void BtnExport_Click(object sender, EventArgs e)
        {
            var dt = this.dgv.DataSource as System.Data.DataTable;
            if (dt == null || dt.Rows.Count == 0)
            {
                InventaPro.Helpers.UIHelper.ShowWarning("لا توجد بيانات للتصدير");
                return;
            }
            InventaPro.Helpers.ReportHelper.ExportReport(dt, "الدفعات المخفضة");
        }

        private void LoadData()
        {
            try
            {
                using (var conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    string baseFilter = "WHERE (COALESCE(f.SALEPRICE_OVERRIDE, 0) > 0 OR COALESCE(p.HASSUPPLIERDISCOUNT, 0) = 1)";
                    if (chkOnlyActive.Checked && !chkOnlyArchived.Checked)
                        baseFilter += " AND COALESCE(f.ISARCHIVED, 0) = 0";
                    else if (!chkOnlyActive.Checked && chkOnlyArchived.Checked)
                        baseFilter += " AND COALESCE(f.ISARCHIVED, 0) = 1";
                    string query = $@"
                        SELECT 
                            f.LAYERID AS LAYERID_AR,
                            COALESCE(p.PRODUCTNAME, '') AS PRODUCTNAME_AR,
                            f.LAYERDATE AS LAYERDATE_AR,
                            f.QUANTITY AS QUANTITY_AR,
                            f.REMAININGQTY AS REMAININGQTY_AR,
                            f.UNITCOST AS UNITCOST_AR,
                            COALESCE(f.SALEPRICE_OVERRIDE, 0) AS SALEPRICE_OVERRIDE_AR,
                            COALESCE(f.ISARCHIVED, 0) AS ISARCHIVED_AR,
                            CASE
                                WHEN COALESCE(f.R_PRICE_OVERRIDE, 0) > 0 THEN 'مرتجع مبيعات'
                                WHEN COALESCE(p.HASSUPPLIERDISCOUNT, 0) = 1 AND COALESCE(f.SALEPRICE_OVERRIDE, 0) > 0 THEN 'تخفيض شركة'
                                WHEN COALESCE(f.SALEPRICE_OVERRIDE, 0) > 0 THEN 'تخفيض عميل (سوق)'
                                ELSE 'تخفيض شركة'
                            END AS DISCOUNTTYPE_AR,
                            COALESCE((
                                SELECT COALESCE(md.VOUCHERNUMBER, CAST(md.MARKETDISCOUNTID AS VARCHAR(50)))
                                FROM MARKETDISCOUNTS md
                                WHERE md.PRODUCTID = f.PRODUCTID
                                  AND COALESCE(md.CUSTOMER_DISCOUNT, 0) > 0
                                ORDER BY md.CREATEDAT DESC
                                ROWS 1
                            ), '') AS VOUCHERNUMBER_AR
                        FROM INVENTORYFIFOLAYERS f
                        LEFT JOIN PRODUCTS p ON p.PRODUCTID = f.PRODUCTID
                        {baseFilter}
                        ORDER BY p.PRODUCTNAME, f.LAYERDATE DESC, f.LAYERID DESC";
                    using (var cmd = new FbCommand(query, conn))
                    using (var adapter = new FbDataAdapter(cmd))
                    {
                        var dt = new DataTable();
                        adapter.Fill(dt);
                        dgv.DataSource = dt;
                        ApplyHeaders();
                        UIHelper.ApplyAlternatingColors(dgv);
                    }
                }
            }
            catch (Exception ex)
            {
                UIHelper.ShowError($"خطأ: {ex.Message}");
            }
        }

        private void ApplyHeaders()
        {
            if (dgv.Columns.Contains("LAYERID_AR")) dgv.Columns["LAYERID_AR"].HeaderText = "رقم الطبقة";
            if (dgv.Columns.Contains("PRODUCTNAME_AR")) dgv.Columns["PRODUCTNAME_AR"].HeaderText = "المنتج";
            if (dgv.Columns.Contains("LAYERDATE_AR"))
            {
                dgv.Columns["LAYERDATE_AR"].HeaderText = "تاريخ الدفعة";
                dgv.Columns["LAYERDATE_AR"].DefaultCellStyle.Format = "yyyy-MM-dd";
            }
            if (dgv.Columns.Contains("QUANTITY_AR")) dgv.Columns["QUANTITY_AR"].HeaderText = "الكمية الأصلية";
            if (dgv.Columns.Contains("REMAININGQTY_AR")) dgv.Columns["REMAININGQTY_AR"].HeaderText = "المتبقي";
            if (dgv.Columns.Contains("UNITCOST_AR")) dgv.Columns["UNITCOST_AR"].HeaderText = "تكلفة الوحدة";
            if (dgv.Columns.Contains("SALEPRICE_OVERRIDE_AR")) dgv.Columns["SALEPRICE_OVERRIDE_AR"].HeaderText = "سعر بيع مخصص";
            if (dgv.Columns.Contains("ISARCHIVED_AR")) dgv.Columns["ISARCHIVED_AR"].HeaderText = "مؤرشف";
            if (dgv.Columns.Contains("DISCOUNTTYPE_AR")) dgv.Columns["DISCOUNTTYPE_AR"].HeaderText = "نوع التخفيض";
            if (dgv.Columns.Contains("VOUCHERNUMBER_AR")) dgv.Columns["VOUCHERNUMBER_AR"].HeaderText = "رقم سند التخفيض";
        }

        private void UpdateHotkeyLabels()
        {
            try
            {
                if (btnRefresh != null && btnRefresh.Text != null && !btnRefresh.Text.Contains("(F5)")) btnRefresh.Text += " (F5)";
                if (btnExport != null && btnExport.Text != null && !btnExport.Text.Contains("(Excel)")) btnExport.Text += " (Excel)";
            }
            catch { }
        }
    }
}
