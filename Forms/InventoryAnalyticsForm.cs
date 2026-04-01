using System;
using System.Data;
using System.Windows.Forms;
using FirebirdSql.Data.FirebirdClient;
using InventaPro.DAL;
using InventaPro.Helpers;

namespace InventaPro.Forms
{
    public partial class InventoryAnalyticsForm : Form
    {
        public InventoryAnalyticsForm()
        {
            InitializeComponent();
        }

        private void InventoryAnalyticsForm_Load(object sender, EventArgs e)
        {
            LoadAnalytics();
            FormSmartHelper.SetTabOrderRightToLeft(this);
            UpdateHotkeyLabels();
        }

        private void BtnRefresh_Click(object sender, EventArgs e) => LoadAnalytics();

        private void LoadAnalytics()
        {
            try { LoadSlowMovingProducts(); }
            catch (Exception ex) { UIHelper.ShowError("المنتجات الراكدة: " + ex.Message); }

            try { LoadTopSellingProducts(); }
            catch (Exception ex) { UIHelper.ShowError("الأكثر مبيعاً: " + ex.Message); }

            try { LoadTurnoverAnalysis(); }
            catch (Exception ex) { UIHelper.ShowError("معدل الدوران: " + ex.Message); }

            try { LoadABCAnalysis(); }
            catch (Exception ex) { UIHelper.ShowError("تحليل ABC: " + ex.Message); }
        }

        // ── المنتجات الراكدة ──────────────────────────────────────────────────
        private void LoadSlowMovingProducts()
        {
            // نتجنب COALESCE بين DATE و TIMESTAMP بتحويل كل شيء لـ DATE صراحةً
            const string sql = @"
                SELECT FIRST 50
                    p.PRODUCTNAME                                                AS ""المنتج"",
                    COALESCE(s.SUPPLIERNAME, '')                                 AS ""الشركة"",
                    COALESCE(f.TOTALSTOCK, 0)                                   AS ""المخزون الحالي"",
                    CURRENT_DATE - IIF(MAX(si.INVOICEDATE) IS NULL,
                                       CAST(p.CREATEDAT AS DATE),
                                       CAST(MAX(si.INVOICEDATE) AS DATE))       AS ""أيام بدون بيع""
                FROM PRODUCTS p
                LEFT JOIN SUPPLIERS s ON p.SUPPLIERID = s.SUPPLIERID
                LEFT JOIN (
                    SELECT PRODUCTID, SUM(REMAININGQTY) AS TOTALSTOCK
                    FROM INVENTORYFIFOLAYERS
                    WHERE COALESCE(ISARCHIVED, 0) = 0
                    GROUP BY PRODUCTID
                ) f ON f.PRODUCTID = p.PRODUCTID
                LEFT JOIN SALEDETAILS sd ON sd.PRODUCTID = p.PRODUCTID
                LEFT JOIN SALEINVOICES si ON si.SALEID = sd.SALEID
                WHERE p.ISACTIVE = 1
                GROUP BY p.PRODUCTID, p.PRODUCTNAME, s.SUPPLIERNAME, f.TOTALSTOCK, p.CREATEDAT
                HAVING CURRENT_DATE - IIF(MAX(si.INVOICEDATE) IS NULL,
                                          CAST(p.CREATEDAT AS DATE),
                                          CAST(MAX(si.INVOICEDATE) AS DATE)) > 90
                ORDER BY 4 DESC";

            dgvSlowMoving.DataSource = Fill(sql);
            GridHelper.AutoFormat(dgvSlowMoving);
        }

        // ── الأكثر مبيعاً ─────────────────────────────────────────────────────
        private void LoadTopSellingProducts()
        {
            const string sql = @"
                SELECT FIRST 20
                    p.PRODUCTNAME               AS ""المنتج"",
                    COALESCE(s.SUPPLIERNAME,'') AS ""الشركة"",
                    SUM(sd.QUANTITY)            AS ""الكمية المباعة"",
                    SUM(sd.TOTALPRICE)          AS ""إجمالي الإيرادات"",
                    COUNT(DISTINCT sd.SALEID)   AS ""عدد الفواتير""
                FROM SALEDETAILS sd
                INNER JOIN PRODUCTS p ON sd.PRODUCTID = p.PRODUCTID
                INNER JOIN SALEINVOICES si ON si.SALEID = sd.SALEID
                LEFT  JOIN SUPPLIERS s ON p.SUPPLIERID = s.SUPPLIERID
                WHERE CAST(si.INVOICEDATE AS DATE) >= CURRENT_DATE - 90
                GROUP BY p.PRODUCTID, p.PRODUCTNAME, s.SUPPLIERNAME
                ORDER BY 3 DESC";

            dgvTopSelling.DataSource = Fill(sql);
            GridHelper.AutoFormat(dgvTopSelling);
        }

        // ── معدل الدوران ──────────────────────────────────────────────────────
        private void LoadTurnoverAnalysis()
        {
            const string sql = @"
                SELECT FIRST 50
                    p.PRODUCTNAME                                           AS ""المنتج"",
                    COALESCE(s.SUPPLIERNAME,'')                             AS ""الشركة"",
                    COALESCE(f.TOTALSTOCK, 0)                              AS ""المخزون الحالي"",
                    COALESCE(sold.SOLDQTY, 0)                              AS ""المبيعات (90 يوم)"",
                    IIF(COALESCE(f.TOTALSTOCK,0) > 0,
                        ROUND(COALESCE(sold.SOLDQTY,0) / f.TOTALSTOCK, 2),
                        0)                                                  AS ""معدل الدوران"",
                    IIF(COALESCE(sold.SOLDQTY,0) > 0 AND COALESCE(f.TOTALSTOCK,0) > 0,
                        CAST(ROUND(90.0 * f.TOTALSTOCK / sold.SOLDQTY, 0) AS INTEGER),
                        999)                                                AS ""أيام المخزون""
                FROM PRODUCTS p
                LEFT JOIN SUPPLIERS s ON p.SUPPLIERID = s.SUPPLIERID
                LEFT JOIN (
                    SELECT PRODUCTID, SUM(REMAININGQTY) AS TOTALSTOCK
                    FROM INVENTORYFIFOLAYERS
                    WHERE COALESCE(ISARCHIVED,0) = 0
                    GROUP BY PRODUCTID
                ) f ON f.PRODUCTID = p.PRODUCTID
                LEFT JOIN (
                    SELECT sd2.PRODUCTID, SUM(sd2.QUANTITY) AS SOLDQTY
                    FROM SALEDETAILS sd2
                    INNER JOIN SALEINVOICES si2 ON si2.SALEID = sd2.SALEID
                    WHERE CAST(si2.INVOICEDATE AS DATE) >= CURRENT_DATE - 90
                    GROUP BY sd2.PRODUCTID
                ) sold ON sold.PRODUCTID = p.PRODUCTID
                WHERE p.ISACTIVE = 1
                ORDER BY 5 DESC";

            dgvTurnover.DataSource = Fill(sql);
            GridHelper.AutoFormat(dgvTurnover);
        }

        // ── تحليل ABC ─────────────────────────────────────────────────────────
        private void LoadABCAnalysis()
        {
            const string sql = @"
                SELECT FIRST 50
                    p.PRODUCTNAME               AS ""المنتج"",
                    COALESCE(s.SUPPLIERNAME,'') AS ""الشركة"",
                    SUM(sd.TOTALPRICE)          AS ""الإيرادات (90 يوم)"",
                    IIF((SELECT SUM(TOTALAMOUNT) FROM SALEINVOICES
                         WHERE CAST(INVOICEDATE AS DATE) >= CURRENT_DATE - 90) > 0,
                        ROUND(100.0 * SUM(sd.TOTALPRICE) /
                              (SELECT SUM(TOTALAMOUNT) FROM SALEINVOICES
                               WHERE CAST(INVOICEDATE AS DATE) >= CURRENT_DATE - 90), 2),
                        0)                      AS ""نسبة الإيرادات %"",
                    'C'                         AS ""الفئة""
                FROM PRODUCTS p
                INNER JOIN SALEDETAILS sd ON sd.PRODUCTID = p.PRODUCTID
                INNER JOIN SALEINVOICES si ON si.SALEID = sd.SALEID
                LEFT  JOIN SUPPLIERS s ON p.SUPPLIERID = s.SUPPLIERID
                WHERE CAST(si.INVOICEDATE AS DATE) >= CURRENT_DATE - 90
                GROUP BY p.PRODUCTID, p.PRODUCTNAME, s.SUPPLIERNAME
                ORDER BY 3 DESC";

            dgvABC.DataSource = Fill(sql);
            GridHelper.AutoFormat(dgvABC);
        }

        private DataTable Fill(string sql)
        {
            using (var conn = DatabaseConnection.GetConnection())
            {
                conn.Open();
                var dt = new DataTable();
                new FbDataAdapter(new FbCommand(sql, conn)).Fill(dt);
                return dt;
            }
        }

        private void BtnExport_Click(object sender, EventArgs e)
        {
            DataGridView dgv = null;
            string name = "";
            switch (tabControl.SelectedIndex)
            {
                case 0: dgv = dgvTurnover;   name = "معدل_الدوران";     break;
                case 1: dgv = dgvSlowMoving; name = "المنتجات_الراكدة"; break;
                case 2: dgv = dgvTopSelling; name = "الأكثر_مبيعاً";    break;
                case 3: dgv = dgvABC;        name = "تحليل_ABC";         break;
            }
            if (dgv?.DataSource is DataTable dt && dt.Rows.Count > 0)
                ExcelExporter.ExportWithDialog(dt, name);
            else
                UIHelper.ShowWarning("لا توجد بيانات للتصدير");
        }

        private void UpdateHotkeyLabels()
        {
            if (btnRefresh != null && !btnRefresh.Text.Contains("F5"))   btnRefresh.Text += " (F5)";
            if (btnExport  != null && !btnExport.Text.Contains("Excel"))  btnExport.Text  += " (Excel)";
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.F5)     { LoadAnalytics(); return true; }
            if (keyData == Keys.Escape) { this.Close();    return true; }
            return base.ProcessCmdKey(ref msg, keyData);
        }
    }
}
