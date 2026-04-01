using System;
using System.Collections.Generic;
using System.Windows.Forms;
using FirebirdSql.Data.FirebirdClient;
using InventaPro.BLL;

namespace InventaPro.Forms
{
    public partial class InventoryDebugForm : Form
    {
        public InventoryDebugForm()
        {
            InitializeComponent();
            this.Text = "فحص بيانات المخزون - Inventory Debug";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.RightToLeft = RightToLeft.Yes;
            this.RightToLeftLayout = true;
            this.Size = new System.Drawing.Size(1200, 700);
            InventaPro.Helpers.FormSmartHelper.SetTabOrderRightToLeft(this);
            UpdateHotkeyLabels();
        }

        private void InventoryDebugForm_Load(object sender, EventArgs e)
        {
            LoadDebugData();
        }

        private void LoadDebugData()
        {
            try
            {
                dgvDebug.Rows.Clear();
                dgvDebug.Columns.Clear();

                // إعداد الأعمدة
                dgvDebug.Columns.Add("ProductID", "ID");
                dgvDebug.Columns.Add("ProductName", "اسم المنتج");
                dgvDebug.Columns.Add("TotalStock", "المخزون الكلي (وحدة أساسية)");
                dgvDebug.Columns.Add("UnitsCount", "عدد الوحدات");
                dgvDebug.Columns.Add("Unit1", "الوحدة 1");
                dgvDebug.Columns.Add("Factor1", "معامل 1");
                dgvDebug.Columns.Add("Unit2", "الوحدة 2");
                dgvDebug.Columns.Add("Factor2", "معامل 2");
                dgvDebug.Columns.Add("Unit3", "الوحدة 3");
                dgvDebug.Columns.Add("Factor3", "معامل 3");
                dgvDebug.Columns.Add("Calculation", "الحساب");

                string query = @"
                    SELECT 
                        p.PRODUCTID,
                        p.PRODUCTNAME,
                        COALESCE(SUM(st.QUANTITY), 0) AS TOTALSTOCK
                    FROM PRODUCTS p
                    LEFT JOIN STOCKTRANSACTIONS st ON p.PRODUCTID = st.PRODUCTID
                    WHERE p.ISACTIVE = 1
                    GROUP BY p.PRODUCTID, p.PRODUCTNAME
                    ORDER BY p.PRODUCTID";

                using (FbConnection conn = new FbConnection(FirebirdConnection.GetConnectionString()))
                {
                    conn.Open();
                    using (FbCommand cmd = new FbCommand(query, conn))
                    using (FbDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            int productId = Convert.ToInt32(reader["PRODUCTID"]);
                            string productName = reader["PRODUCTNAME"].ToString();
                            decimal totalStock = Convert.ToDecimal(reader["TOTALSTOCK"]);

                            // جلب الوحدات
                            var units = GetProductUnits(productId, conn);

                            string unit1 = "", unit2 = "", unit3 = "";
                            string factor1 = "", factor2 = "", factor3 = "";
                            string calculation = "";

                            if (units.Count > 0)
                            {
                                unit1 = units[0].UnitName;
                                factor1 = units[0].Factor.ToString("N2");
                            }
                            if (units.Count > 1)
                            {
                                unit2 = units[1].UnitName;
                                factor2 = units[1].Factor.ToString("N2");
                            }
                            if (units.Count > 2)
                            {
                                unit3 = units[2].UnitName;
                                factor3 = units[2].Factor.ToString("N2");
                            }

                            // حساب التقسيم
                            calculation = CalculateBreakdown(totalStock, units);

                            dgvDebug.Rows.Add(
                                productId,
                                productName,
                                totalStock.ToString("N2"),
                                units.Count,
                                unit1,
                                factor1,
                                unit2,
                                factor2,
                                unit3,
                                factor3,
                                calculation
                            );
                        }
                    }
                }

                dgvDebug.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                dgvDebug.Columns["Calculation"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في تحميل البيانات: {ex.Message}\n\n{ex.StackTrace}", 
                    "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private List<(string UnitName, decimal Factor)> GetProductUnits(int productId, FbConnection conn)
        {
            var units = new List<(string, decimal)>();

            string query = @"
                SELECT UNITNAME, CONVERSIONFACTOR
                FROM PRODUCTUNITS
                WHERE PRODUCTID = @ProductID AND ISACTIVE = 1
                ORDER BY CONVERSIONFACTOR DESC";

            using (FbCommand cmd = new FbCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@ProductID", productId);
                using (FbDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        units.Add((
                            reader["UNITNAME"].ToString(),
                            Convert.ToDecimal(reader["CONVERSIONFACTOR"])
                        ));
                    }
                }
            }

            return units;
        }

        private string CalculateBreakdown(decimal totalStock, List<(string UnitName, decimal Factor)> units)
        {
            if (units.Count == 0)
                return $"{totalStock:N0} (لا توجد وحدات)";

            if (units.Count == 1)
            {
                decimal stockInUnit = units[0].Factor > 0 ? totalStock / units[0].Factor : totalStock;
                return $"{stockInUnit:N2} {units[0].UnitName}";
            }

            List<string> parts = new List<string>();
            decimal remaining = totalStock;

            // المستوى الأول
            if (units[0].Factor > 1)
            {
                int level1 = (int)(remaining / units[0].Factor);
                remaining = remaining % units[0].Factor;
                if (level1 > 0)
                    parts.Add($"{level1} {units[0].UnitName}");
            }

            // المستوى الثاني
            if (units.Count >= 2 && remaining > 0)
            {
                if (units[1].Factor > 1)
                {
                    int level2 = (int)(remaining / units[1].Factor);
                    remaining = remaining % units[1].Factor;
                    if (level2 > 0)
                        parts.Add($"{level2} {units[1].UnitName}");
                }
                else
                {
                    int level2 = (int)remaining;
                    if (level2 > 0)
                        parts.Add($"{level2} {units[1].UnitName}");
                    remaining = 0;
                }
            }

            // المستوى الثالث
            if (units.Count >= 3 && remaining > 0)
            {
                int level3 = (int)remaining;
                if (level3 > 0)
                    parts.Add($"{level3} {units[2].UnitName}");
            }

            return parts.Count > 0 ? string.Join(" + ", parts) : "0";
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadDebugData();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void UpdateHotkeyLabels()
        {
            try
            {
                if (btnRefresh != null && btnRefresh.Text != null && !btnRefresh.Text.Contains("(F5)")) btnRefresh.Text += " (F5)";
                if (btnClose != null && btnClose.Text != null && !btnClose.Text.Contains("(Esc)")) btnClose.Text += " (Esc)";
            }
            catch { }
        }
    }
}
