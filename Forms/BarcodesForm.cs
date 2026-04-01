using System;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using FirebirdSql.Data.FirebirdClient;
using System.Windows.Forms;
using InventaPro.DAL;

namespace InventaPro.Forms
{
    public partial class BarcodesForm : Form
    {
        private int selectedProductID = 0;
        private DataGridView dgvBarcodes;
        private Panel panelBarcodes;
        private Label lblBarcodes;

        public BarcodesForm()
        {
            InitializeComponent();
            InitializeBarcodesPanel();
        }

        private void InitializeBarcodesPanel()
        {
            // إنشاء بانل لعرض باركودات المنتج المختار
            panelBarcodes = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 250,
                BackColor = System.Drawing.Color.WhiteSmoke,
                Padding = new System.Windows.Forms.Padding(10)
            };

            lblBarcodes = new Label
            {
                Text = "باركودات المنتج المختار",
                Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold),
                Dock = DockStyle.Top,
                Height = 35,
                TextAlign = System.Drawing.ContentAlignment.MiddleRight,
                Padding = new System.Windows.Forms.Padding(0, 5, 0, 0)
            };

            dgvBarcodes = new DataGridView
            {
                Dock = DockStyle.Fill,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = System.Drawing.Color.White
            };

            panelBarcodes.Controls.Add(dgvBarcodes);
            panelBarcodes.Controls.Add(lblBarcodes);
            this.Controls.Add(panelBarcodes);
            panelBarcodes.BringToFront();
        }

        private void BarcodesForm_Load(object sender, EventArgs e)
        {
            LoadProducts();
            InventaPro.Helpers.FormSmartHelper.SetTabOrderRightToLeft(this);
        }

        

        private void btnAddBarcode_Click(object sender, EventArgs e)
        {
            if (dgvProducts.SelectedRows.Count == 0)
            {
                MessageBox.Show("الرجاء اختيار منتج أولاً", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            int productID = Convert.ToInt32(dgvProducts.SelectedRows[0].Cells["PRODUCTID"].Value);
            try
            {
                using (var conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    string unitsQuery = "SELECT UNITID, UNITNAME FROM PRODUCTUNITS WHERE PRODUCTID = @ProductID AND ISACTIVE = 1 ORDER BY DISPLAYORDER";
                    var cmd = new FbCommand(unitsQuery, conn);
                    cmd.Parameters.AddWithValue("@ProductID", productID);
                    var units = new System.Collections.Generic.List<(int UnitID, string UnitName)>();
                    using (var r = cmd.ExecuteReader())
                    {
                        while (r.Read())
                            units.Add((r.GetInt32(0), r.GetString(1)));
                    }
                    if (units.Count == 0)
                    {
                        MessageBox.Show("لا توجد وحدات لهذا المنتج. أضف الوحدات من إدارة المنتجات أولاً.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    string unitNames = string.Join(" | ", units.ConvertAll(u => $"{u.UnitName} (ID:{u.UnitID})"));
                    string barcode = ShowBarcodeInputDialog($"أدخل الباركود (الوحدة: اختر من القائمة عند الحفظ).\nالوحدات: {unitNames}", "");
                    if (string.IsNullOrWhiteSpace(barcode)) return;
                    int unitID = units[0].UnitID;
                    if (units.Count > 1)
                    {
                        string choice = ShowBarcodeInputDialog("أدخل رقم الوحدة (من القائمة أعلاه) أو اترك 1 للأولى:", "1");
                        if (!string.IsNullOrWhiteSpace(choice) && int.TryParse(choice, out int idx) && idx >= 1 && idx <= units.Count)
                            unitID = units[idx - 1].UnitID;
                    }
                    string checkQuery = "SELECT COUNT(*) FROM PRODUCTBARCODES WHERE BARCODE = @Barcode AND ISACTIVE = 1";
                    var checkCmd = new FbCommand(checkQuery, conn);
                    checkCmd.Parameters.AddWithValue("@Barcode", barcode.Trim());
                    if (Convert.ToInt32(checkCmd.ExecuteScalar()) > 0)
                    {
                        MessageBox.Show("هذا الباركود مستخدم بالفعل لمنتج/وحدة أخرى.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    string checkUnitQuery = "SELECT COUNT(*) FROM PRODUCTBARCODES WHERE PRODUCTID = @ProductID AND UNITID = @UnitID AND ISACTIVE = 1";
                    var checkUnitCmd = new FbCommand(checkUnitQuery, conn);
                    checkUnitCmd.Parameters.AddWithValue("@ProductID", productID);
                    checkUnitCmd.Parameters.AddWithValue("@UnitID", unitID);
                    if (Convert.ToInt32(checkUnitCmd.ExecuteScalar()) > 0)
                    {
                        MessageBox.Show("هذه الوحدة لها باركود مسبقاً. استخدم تعديل لتغييره.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    string insertQuery = "INSERT INTO PRODUCTBARCODES (PRODUCTID, UNITID, BARCODE, ISACTIVE, CREATEDAT) VALUES (@ProductID, @UnitID, @Barcode, 1, CURRENT_TIMESTAMP)";
                    var insertCmd = new FbCommand(insertQuery, conn);
                    insertCmd.Parameters.AddWithValue("@ProductID", productID);
                    insertCmd.Parameters.AddWithValue("@UnitID", unitID);
                    insertCmd.Parameters.AddWithValue("@Barcode", barcode.Trim());
                    insertCmd.ExecuteNonQuery();
                    MessageBox.Show("تم إضافة الباركود بنجاح.", "نجح", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadProducts();
                    LoadProductBarcodes(productID);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في إضافة الباركود: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadProducts()
        {
            try
            {
                    string query = @"
                    SELECT 
                        p.PRODUCTID,
                        p.PRODUCTNAME AS PRODUCTNAME_AR,
                        c.CATEGORYNAME AS CATEGORYNAME_AR,
                        (SELECT CAST(LIST(pu.UNITNAME, ', ') AS VARCHAR(500)) 
                         FROM PRODUCTUNITS pu 
                         WHERE pu.PRODUCTID = p.PRODUCTID AND pu.ISACTIVE = 1) AS UNITS_AR,
                        (SELECT COUNT(*) 
                         FROM PRODUCTBARCODES pb 
                         WHERE pb.PRODUCTID = p.PRODUCTID AND pb.ISACTIVE = 1) AS BARCODE_COUNT
                    FROM PRODUCTS p
                    LEFT JOIN CATEGORIES c ON p.CATEGORYID = c.CATEGORYID
                    WHERE p.ISACTIVE = 1
                    ORDER BY p.PRODUCTNAME";

                using (var conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    var adapter = new FbDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dgvProducts.DataSource = dt;

                    if (dgvProducts.Columns["PRODUCTID"] != null)
                        dgvProducts.Columns["PRODUCTID"].Visible = false;
                        
                    // تنسيق عرض الأعمدة
                    if (dgvProducts.Columns["PRODUCTNAME_AR"] != null)
                    {
                        dgvProducts.Columns["PRODUCTNAME_AR"].HeaderText = "اسم المنتج";
                        dgvProducts.Columns["PRODUCTNAME_AR"].Width = 300;
                    }
                    if (dgvProducts.Columns["CATEGORYNAME_AR"] != null)
                    {
                        dgvProducts.Columns["CATEGORYNAME_AR"].HeaderText = "الفئة";
                        dgvProducts.Columns["CATEGORYNAME_AR"].Width = 150;
                    }
                    if (dgvProducts.Columns["UNITS_AR"] != null)
                    {
                        dgvProducts.Columns["UNITS_AR"].HeaderText = "الوحدات";
                        dgvProducts.Columns["UNITS_AR"].Width = 200;
                    }
                    if (dgvProducts.Columns["BARCODE_COUNT"] != null)
                    {
                        dgvProducts.Columns["BARCODE_COUNT"].HeaderText = "عدد الباركودات";
                        dgvProducts.Columns["BARCODE_COUNT"].Width = 120;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في تحميل المنتجات: {ex.Message}", "خطأ",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvProducts_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvProducts.SelectedRows.Count > 0 && dgvProducts.SelectedRows[0].Cells["PRODUCTID"].Value != null)
            {
                selectedProductID = Convert.ToInt32(dgvProducts.SelectedRows[0].Cells["PRODUCTID"].Value);
                LoadProductBarcodes(selectedProductID);
            }
            else
            {
                selectedProductID = 0;
                dgvBarcodes.DataSource = null;
                dgvBarcodes.Rows.Clear();
            }
        }

        private void LoadProductBarcodes(int productID)
        {
            try
            {
                string query = @"
                    SELECT 
                        pb.BARCODEID,
                        pu.UNITNAME AS UNITNAME_AR,
                        pb.BARCODE AS BARCODE_AR,
                        pb.CREATEDAT AS CREATEDAT_AR
                    FROM PRODUCTBARCODES pb
                    INNER JOIN PRODUCTUNITS pu ON pb.UNITID = pu.UNITID
                    WHERE pb.PRODUCTID = @ProductID AND pb.ISACTIVE = 1
                    ORDER BY pu.DISPLAYORDER";

                using (var conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    var cmd = new FbCommand(query, conn);
                    cmd.Parameters.AddWithValue("@ProductID", productID);
                    
                    var adapter = new FbDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dgvBarcodes.DataSource = dt;

                    if (dgvBarcodes.Columns["BARCODEID"] != null)
                        dgvBarcodes.Columns["BARCODEID"].Visible = false;
                        
                    // تعيين العناوين العربية
                    if (dgvBarcodes.Columns["UNITNAME_AR"] != null)
                        dgvBarcodes.Columns["UNITNAME_AR"].HeaderText = "الوحدة";
                    if (dgvBarcodes.Columns["BARCODE_AR"] != null)
                        dgvBarcodes.Columns["BARCODE_AR"].HeaderText = "الباركود";
                    if (dgvBarcodes.Columns["CREATEDAT_AR"] != null)
                        dgvBarcodes.Columns["CREATEDAT_AR"].HeaderText = "تاريخ الإنشاء";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في تحميل الباركودات: {ex.Message}", "خطأ",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            SearchProducts();
        }

        private void txtSearch_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                SearchProducts();
                e.Handled = true;
            }
        }

        private void txtBarcodeRead_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Enter) return;
            e.Handled = true;
            e.SuppressKeyPress = true;
            string barcode = txtBarcodeRead.Text.Trim();
            if (string.IsNullOrEmpty(barcode)) return;

            try
            {
                using (var conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    string findQuery = "SELECT PRODUCTID, UNITID FROM PRODUCTBARCODES WHERE BARCODE = @Barcode AND ISACTIVE = 1";
                    var cmd = new FbCommand(findQuery, conn);
                    cmd.Parameters.AddWithValue("@Barcode", barcode);
                    using (var r = cmd.ExecuteReader())
                    {
                        if (r.Read())
                        {
                            int productID = r.GetInt32(0);
                            selectedProductID = productID;
                            LoadProducts();
                            foreach (DataGridViewRow row in dgvProducts.Rows)
                            {
                                if (row.Cells["PRODUCTID"].Value != null && Convert.ToInt32(row.Cells["PRODUCTID"].Value) == productID)
                                {
                                    row.Selected = true;
                                    dgvProducts.FirstDisplayedScrollingRowIndex = row.Index;
                                    break;
                                }
                            }
                            LoadProductBarcodes(productID);
                            txtBarcodeRead.Clear();
                            string productName = dgvProducts.SelectedRows.Count > 0 ? (dgvProducts.SelectedRows[0].Cells["PRODUCTNAME_AR"].Value ?? "").ToString() : "";
                            MessageBox.Show("تم العثور على الباركود: " + productName, "قراءة الباركود", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            return;
                        }
                    }

                    // الباركود غير مسجل — إضافته للمنتج المختار إن وُجد
                    if (selectedProductID <= 0 || dgvProducts.SelectedRows.Count == 0)
                    {
                        MessageBox.Show("الباركود غير مسجل. اختر منتجاً من القائمة ثم امسح أو اكتب الباركود مرة أخرى لإضافته.", "قراءة الباركود", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        txtBarcodeRead.SelectAll();
                        return;
                    }

                    int addProductID = Convert.ToInt32(dgvProducts.SelectedRows[0].Cells["PRODUCTID"].Value);
                    string unitsQuery = "SELECT UNITID, UNITNAME FROM PRODUCTUNITS WHERE PRODUCTID = @ProductID AND ISACTIVE = 1 ORDER BY DISPLAYORDER";
                    var cmdUnits = new FbCommand(unitsQuery, conn);
                    cmdUnits.Parameters.AddWithValue("@ProductID", addProductID);
                    var units = new System.Collections.Generic.List<(int UnitID, string UnitName)>();
                    using (var r = cmdUnits.ExecuteReader())
                    {
                        while (r.Read()) units.Add((r.GetInt32(0), r.GetString(1)));
                    }
                    if (units.Count == 0)
                    {
                        MessageBox.Show("لا توجد وحدات لهذا المنتج.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    int unitID = units[0].UnitID;
                    if (units.Count > 1)
                    {
                        string choice = ShowBarcodeInputDialog("الباركود غير مسجل. أدخل رقم الوحدة (1 إلى " + units.Count + ") لإضافة الباركود للمنتج المختار:", "1");
                        if (string.IsNullOrWhiteSpace(choice)) { txtBarcodeRead.SelectAll(); return; }
                        if (int.TryParse(choice, out int idx) && idx >= 1 && idx <= units.Count)
                            unitID = units[idx - 1].UnitID;
                    }
                    string checkQuery = "SELECT COUNT(*) FROM PRODUCTBARCODES WHERE BARCODE = @Barcode";
                    var checkCmd = new FbCommand(checkQuery, conn);
                    checkCmd.Parameters.AddWithValue("@Barcode", barcode);
                    if (Convert.ToInt32(checkCmd.ExecuteScalar()) > 0)
                    {
                        MessageBox.Show("هذا الباركود مستخدم لمنتج آخر.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        txtBarcodeRead.SelectAll();
                        return;
                    }
                    string unitCheckQuery = "SELECT COUNT(*) FROM PRODUCTBARCODES WHERE PRODUCTID = @ProductID AND UNITID = @UnitID AND ISACTIVE = 1";
                    var unitCheckCmd = new FbCommand(unitCheckQuery, conn);
                    unitCheckCmd.Parameters.AddWithValue("@ProductID", addProductID);
                    unitCheckCmd.Parameters.AddWithValue("@UnitID", unitID);
                    if (Convert.ToInt32(unitCheckCmd.ExecuteScalar()) > 0)
                    {
                        MessageBox.Show("هذه الوحدة لها باركود بالفعل. يمكنك تعديله من القائمة السفلية.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        txtBarcodeRead.SelectAll();
                        return;
                    }
                    string insertQuery = "INSERT INTO PRODUCTBARCODES (PRODUCTID, UNITID, BARCODE, ISACTIVE, CREATEDAT, UPDATEDAT) VALUES (@ProductID, @UnitID, @Barcode, 1, CURRENT_TIMESTAMP, CURRENT_TIMESTAMP)";
                    var insertCmd = new FbCommand(insertQuery, conn);
                    insertCmd.Parameters.AddWithValue("@ProductID", addProductID);
                    insertCmd.Parameters.AddWithValue("@UnitID", unitID);
                    insertCmd.Parameters.AddWithValue("@Barcode", barcode);
                    insertCmd.ExecuteNonQuery();
                    LoadProducts();
                    LoadProductBarcodes(addProductID);
                    txtBarcodeRead.Clear();
                    MessageBox.Show("تم تخزين الباركود للمنتج المختار.", "نجح", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("خطأ في قراءة/تخزين الباركود: " + ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SearchProducts()
        {
            try
            {
                string searchText = txtSearch.Text.Trim();
                
                    string query = @"
                    SELECT 
                        p.PRODUCTID,
                        p.PRODUCTNAME AS PRODUCTNAME_AR,
                        c.CATEGORYNAME AS CATEGORYNAME_AR,
                        (SELECT CAST(LIST(pu.UNITNAME, ', ') AS VARCHAR(500)) 
                         FROM PRODUCTUNITS pu 
                         WHERE pu.PRODUCTID = p.PRODUCTID AND pu.ISACTIVE = 1) AS UNITS_AR,
                        (SELECT COUNT(*) 
                         FROM PRODUCTBARCODES pb 
                         WHERE pb.PRODUCTID = p.PRODUCTID AND pb.ISACTIVE = 1) AS BARCODE_COUNT
                    FROM PRODUCTS p
                    LEFT JOIN CATEGORIES c ON p.CATEGORYID = c.CATEGORYID
                    WHERE p.ISACTIVE = 1 
                      AND (p.PRODUCTNAME CONTAINING @Search OR p.INTERNALCODE CONTAINING @Search
                           OR EXISTS (SELECT 1 FROM PRODUCTBARCODES pb WHERE pb.PRODUCTID = p.PRODUCTID AND pb.ISACTIVE = 1 AND pb.BARCODE CONTAINING @Search))
                    ORDER BY p.PRODUCTNAME";

                using (var conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    var cmd = new FbCommand(query, conn);
                    cmd.Parameters.AddWithValue("@Search", searchText);
                    
                    var adapter = new FbDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dgvProducts.DataSource = dt;

                    if (dgvProducts.Columns["PRODUCTID"] != null)
                        dgvProducts.Columns["PRODUCTID"].Visible = false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في البحث: {ex.Message}", "خطأ",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnGenerate_Click(object sender, EventArgs e)
        {
            if (dgvProducts.SelectedRows.Count == 0)
            {
                MessageBox.Show("الرجاء اختيار منتج", "تنبيه",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int productID = Convert.ToInt32(dgvProducts.SelectedRows[0].Cells["PRODUCTID"].Value);
            string productName = (dgvProducts.SelectedRows[0].Cells["PRODUCTNAME_AR"].Value ?? "").ToString();

            var result = MessageBox.Show(
                $"سيتم توليد باركودات تلقائية لجميع وحدات المنتج '{productName}'.\n\nهل تريد المتابعة؟",
                "تأكيد",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                GenerateBarcodesForAllUnits(productID);
            }
        }

        private void GenerateBarcodesForAllUnits(int productID)
        {
            try
            {
                using (var conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    using (var transaction = conn.BeginTransaction())
                    {
                        try
                        {
                            // جلب جميع وحدات المنتج
                            string unitsQuery = @"
                                SELECT UNITID, UNITNAME 
                                FROM PRODUCTUNITS 
                                WHERE PRODUCTID = @ProductID AND ISACTIVE = 1
                                ORDER BY DISPLAYORDER";
                            
                            var unitsCmd = new FbCommand(unitsQuery, conn, transaction);
                            unitsCmd.Parameters.AddWithValue("@ProductID", productID);
                            
                            var unitsReader = unitsCmd.ExecuteReader();
                            var units = new System.Collections.Generic.List<(int UnitID, string UnitName)>();
                            
                            while (unitsReader.Read())
                            {
                                units.Add((unitsReader.GetInt32(0), unitsReader.GetString(1)));
                            }
                            unitsReader.Close();

                            int generatedCount = 0;
                            foreach (var unit in units)
                            {
                                // التحقق من وجود باركود للوحدة
                                string checkQuery = @"
                                    SELECT COUNT(*) 
                                    FROM PRODUCTBARCODES 
                                    WHERE PRODUCTID = @ProductID AND UNITID = @UnitID AND ISACTIVE = 1";
                                
                                var checkCmd = new FbCommand(checkQuery, conn, transaction);
                                checkCmd.Parameters.AddWithValue("@ProductID", productID);
                                checkCmd.Parameters.AddWithValue("@UnitID", unit.UnitID);
                                int count = Convert.ToInt32(checkCmd.ExecuteScalar());

                                if (count == 0)
                                {
                                    // توليد باركود جديد
                                    string newBarcode = GenerateUniqueBarcode(productID, unit.UnitID, conn, transaction);
                                    
                                    // إضافة الباركود
                                    string insertQuery = @"
                                        INSERT INTO PRODUCTBARCODES (PRODUCTID, UNITID, BARCODE, ISACTIVE, CREATEDAT)
                                        VALUES (@ProductID, @UnitID, @Barcode, 1, CURRENT_TIMESTAMP)";
                                    
                                    var insertCmd = new FbCommand(insertQuery, conn, transaction);
                                    insertCmd.Parameters.AddWithValue("@ProductID", productID);
                                    insertCmd.Parameters.AddWithValue("@UnitID", unit.UnitID);
                                    insertCmd.Parameters.AddWithValue("@Barcode", newBarcode);
                                    insertCmd.ExecuteNonQuery();
                                    
                                    generatedCount++;
                                }
                            }

                            transaction.Commit();
                            
                            MessageBox.Show($"تم توليد {generatedCount} باركود بنجاح", "نجح",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                            
                            LoadProducts();
                            LoadProductBarcodes(productID);
                        }
                        catch
                        {
                            transaction.Rollback();
                            throw;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في توليد الباركودات: {ex.Message}", "خطأ",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private string GenerateUniqueBarcode(int productID, int unitID, FbConnection conn, FbTransaction transaction)
        {
            string barcode;
            int attempts = 0;
            
            do
            {
                // توليد باركود بصيغة EAN-13
                string prefix = "978";
                string productCode = productID.ToString("D4");
                string unitCode = unitID.ToString("D2");
                Random random = new Random(DateTime.Now.Millisecond + attempts);
                string randomDigits = random.Next(0, 1000).ToString("D3");
                
                string barcodeWithoutCheck = prefix + productCode + unitCode + randomDigits;
                int checkDigit = CalculateEAN13CheckDigit(barcodeWithoutCheck);
                
                barcode = barcodeWithoutCheck + checkDigit.ToString();
                
                // التحقق من عدم تكرار الباركود
                string checkQuery = "SELECT COUNT(*) FROM PRODUCTBARCODES WHERE BARCODE = @Barcode";
                var checkCmd = new FbCommand(checkQuery, conn, transaction);
                checkCmd.Parameters.AddWithValue("@Barcode", barcode);
                int count = Convert.ToInt32(checkCmd.ExecuteScalar());
                
                if (count == 0)
                    break;
                    
                attempts++;
                System.Threading.Thread.Sleep(10);
                
            } while (attempts < 100);
            
            return barcode;
        }

        private int CalculateEAN13CheckDigit(string barcode)
        {
            int sum = 0;
            for (int i = 0; i < barcode.Length; i++)
            {
                int digit = int.Parse(barcode[i].ToString());
                sum += (i % 2 == 0) ? digit : digit * 3;
            }
            int checkDigit = (10 - (sum % 10)) % 10;
            return checkDigit;
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dgvBarcodes.SelectedRows.Count == 0)
            {
                MessageBox.Show("الرجاء اختيار باركود من القائمة السفلية", "تنبيه",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int barcodeID = Convert.ToInt32(dgvBarcodes.SelectedRows[0].Cells["BARCODEID"].Value);
            string unitName = (dgvBarcodes.SelectedRows[0].Cells["UNITNAME_AR"].Value ?? "").ToString();
            string currentBarcode = (dgvBarcodes.SelectedRows[0].Cells["BARCODE_AR"].Value ?? "").ToString();

            string newBarcode = ShowBarcodeInputDialog($"أدخل الباركود الجديد للوحدة '{unitName}':", currentBarcode);
            if (!string.IsNullOrWhiteSpace(newBarcode) && newBarcode != currentBarcode)
            {
                UpdateBarcode(barcodeID, newBarcode.Trim());
            }
        }

        private static string ShowBarcodeInputDialog(string prompt, string defaultValue = "")
        {
            using (var form = new Form())
            {
                form.Text = "تعديل الباركود";
                form.FormBorderStyle = FormBorderStyle.FixedDialog;
                form.StartPosition = FormStartPosition.CenterParent;
                form.Width = 400;
                form.Height = 150;
                form.RightToLeft = RightToLeft.Yes;
                form.RightToLeftLayout = true;
                var lbl = new Label { Text = prompt, Dock = DockStyle.Top, Height = 40, TextAlign = System.Drawing.ContentAlignment.MiddleRight, RightToLeft = RightToLeft.Yes };
                var txt = new TextBox { Text = defaultValue, Dock = DockStyle.Top, Font = new System.Drawing.Font("Tahoma", 11F), RightToLeft = RightToLeft.No };
                var btnOk = new Button { Text = "موافق", DialogResult = DialogResult.OK, Width = 80 };
                var btnCancel = new Button { Text = "إلغاء", DialogResult = DialogResult.Cancel, Width = 80 };
                var flow = new FlowLayoutPanel { Dock = DockStyle.Bottom, FlowDirection = FlowDirection.RightToLeft, Padding = new System.Windows.Forms.Padding(10) };
                flow.Controls.Add(btnOk);
                flow.Controls.Add(btnCancel);
                form.Controls.Add(lbl);
                form.Controls.Add(txt);
                form.Controls.Add(flow);
                form.AcceptButton = btnOk;
                form.CancelButton = btnCancel;
                form.ShowInTaskbar = false;
                return form.ShowDialog() == DialogResult.OK ? txt.Text.Trim() : "";
            }
        }

        private void UpdateBarcode(int barcodeID, string barcode)
        {
            try
            {
                using (var conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    
                    // التحقق من عدم تكرار الباركود
                    string checkQuery = "SELECT COUNT(*) FROM PRODUCTBARCODES WHERE BARCODE = @Barcode AND BARCODEID != @BarcodeID";
                    var checkCmd = new FbCommand(checkQuery, conn);
                    checkCmd.Parameters.AddWithValue("@Barcode", barcode);
                    checkCmd.Parameters.AddWithValue("@BarcodeID", barcodeID);
                    int count = Convert.ToInt32(checkCmd.ExecuteScalar());

                    if (count > 0)
                    {
                        MessageBox.Show("هذا الباركود مستخدم بالفعل", "تنبيه",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    // تحديث الباركود
                    string updateQuery = "UPDATE PRODUCTBARCODES SET BARCODE = @Barcode, UPDATEDAT = CURRENT_TIMESTAMP WHERE BARCODEID = @BarcodeID";
                    var updateCmd = new FbCommand(updateQuery, conn);
                    updateCmd.Parameters.AddWithValue("@Barcode", barcode);
                    updateCmd.Parameters.AddWithValue("@BarcodeID", barcodeID);
                    updateCmd.ExecuteNonQuery();

                    MessageBox.Show("تم تحديث الباركود بنجاح", "نجح",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);

                    LoadProducts();
                    LoadProductBarcodes(selectedProductID);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في تحديث الباركود: {ex.Message}", "خطأ",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvBarcodes.SelectedRows.Count == 0)
            {
                MessageBox.Show("الرجاء اختيار باركود من القائمة السفلية", "تنبيه",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int barcodeID = Convert.ToInt32(dgvBarcodes.SelectedRows[0].Cells["BARCODEID"].Value);
            string unitName = (dgvBarcodes.SelectedRows[0].Cells["UNITNAME_AR"].Value ?? "").ToString();
            string barcode = (dgvBarcodes.SelectedRows[0].Cells["BARCODE_AR"].Value ?? "").ToString();

            var result = MessageBox.Show(
                $"هل تريد حذف الباركود '{barcode}' للوحدة '{unitName}'؟",
                "تأكيد الحذف",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                DeleteBarcode(barcodeID);
            }
        }

        private void DeleteBarcode(int barcodeID)
        {
            try
            {
                using (var conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    
                    string deleteQuery = "UPDATE PRODUCTBARCODES SET ISACTIVE = 0 WHERE BARCODEID = @BarcodeID";
                    var deleteCmd = new FbCommand(deleteQuery, conn);
                    deleteCmd.Parameters.AddWithValue("@BarcodeID", barcodeID);
                    deleteCmd.ExecuteNonQuery();

                    MessageBox.Show("تم حذف الباركود بنجاح", "نجح",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);

                    LoadProducts();
                    LoadProductBarcodes(selectedProductID);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في حذف الباركود: {ex.Message}", "خطأ",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // بيانات الباركود المراد طباعته
        private string printProductName = "";
        private string printUnitName = "";
        private string printBarcode = "";

        private void btnPrint_Click(object sender, EventArgs e)
        {
            if (dgvBarcodes.SelectedRows.Count == 0)
            {
                MessageBox.Show("الرجاء اختيار باركود من القائمة السفلية", "تنبيه",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var row = dgvBarcodes.SelectedRows[0];
            printBarcode = (row.Cells["BARCODE_AR"].Value ?? "").ToString().Trim();
            printUnitName = (row.Cells["UNITNAME_AR"].Value ?? "").ToString();
            if (dgvProducts.SelectedRows.Count > 0)
                printProductName = (dgvProducts.SelectedRows[0].Cells["PRODUCTNAME_AR"].Value ?? "").ToString();
            else
                printProductName = "";

            if (string.IsNullOrEmpty(printBarcode))
            {
                MessageBox.Show("قيمة الباركود فارغة", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (var printDoc = new PrintDocument())
                {
                    printDoc.PrintPage += PrintDocument_PrintPage;
                    using (var ppd = new PrintPreviewDialog())
                    {
                        ppd.Document = printDoc;
                        ppd.Width = 500;
                        ppd.Height = 600;
                        ppd.ShowDialog();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("خطأ في معاينة الطباعة: " + ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void PrintDocument_PrintPage(object sender, PrintPageEventArgs e)
        {
            float x = e.MarginBounds.Left;
            float y = e.MarginBounds.Top;
            float width = e.MarginBounds.Width;
            using (var fontTitle = new Font("Tahoma", 12, FontStyle.Bold))
            using (var fontNormal = new Font("Tahoma", 10))
            {
                e.Graphics.DrawString(printProductName, fontTitle, Brushes.Black, x, y);
                y += fontTitle.Height + 4;
                e.Graphics.DrawString(printUnitName, fontNormal, Brushes.Black, x, y);
                y += fontNormal.Height + 8;
            }

            float barHeight = 50;
            float moduleWidth = Math.Max(1.2f, (width - 40) / 95f);
            float left = x + (width - 95 * moduleWidth) / 2f;

            bool[] modules = GetEAN13Modules(printBarcode);
            if (modules != null)
            {
                for (int i = 0; i < modules.Length; i++)
                {
                    if (modules[i])
                        e.Graphics.FillRectangle(Brushes.Black, left + i * moduleWidth, y, moduleWidth + 0.5f, barHeight);
                }
            }
            y += barHeight + 4;
            using (var fontBarcode = new Font("Tahoma", 9))
            {
                var textWidth = e.Graphics.MeasureString(printBarcode, fontBarcode).Width;
                e.Graphics.DrawString(printBarcode, fontBarcode, Brushes.Black, left + (95 * moduleWidth - textWidth) / 2f, y);
            }
        }

        /// <summary>يحول باركود EAN-13 (13 رقم) إلى مصفوفة 95 وحدة (true = خط أسود).</summary>
        private static bool[] GetEAN13Modules(string barcode)
        {
            if (string.IsNullOrEmpty(barcode) || barcode.Length < 13) return null;
            barcode = barcode.Trim();
            if (barcode.Length > 13) barcode = barcode.Substring(0, 13);
            while (barcode.Length < 13) barcode = "0" + barcode;

            // L codes (7 modules each) for digits 0-9
            string[] L = { "0001101", "0011001", "0010011", "0111101", "0100011", "0110001", "0101111", "0111011", "0110111", "0001011" };
            string[] R = { "1110010", "1100110", "1101100", "1000010", "1011100", "1001110", "1010000", "1000100", "1001000", "1110100" };
            string[] G = { "0100111", "0110011", "0011011", "0100001", "0011101", "0111001", "0000101", "0010001", "0001001", "0010111" };

            var list = new System.Collections.Generic.List<bool>();
            list.AddRange(ToModules("101"));
            int firstDigit = int.Parse(barcode.Substring(0, 1));
            for (int i = 1; i <= 6; i++)
            {
                int d = int.Parse(barcode.Substring(i, 1));
                string pattern = (firstDigit <= 4) ? L[d] : (i <= 3 ? L[d] : G[d]);
                list.AddRange(ToModules(pattern));
            }
            list.AddRange(ToModules("01010"));
            for (int i = 7; i <= 12; i++)
            {
                int d = int.Parse(barcode.Substring(i, 1));
                list.AddRange(ToModules(R[d]));
            }
            list.AddRange(ToModules("101"));
            return list.ToArray();
        }

        private static bool[] ToModules(string s)
        {
            var arr = new bool[s.Length];
            for (int i = 0; i < s.Length; i++) arr[i] = s[i] == '1';
            return arr;
        }

        private void btnExport_Click(object sender, EventArgs e)
        {
            try
            {
                SaveFileDialog saveDialog = new SaveFileDialog();
                saveDialog.Filter = "CSV Files (*.csv)|*.csv";
                saveDialog.FileName = $"Barcodes_{DateTime.Now:yyyyMMdd}.csv";

                if (saveDialog.ShowDialog() == DialogResult.OK)
                {
                    using (System.IO.StreamWriter writer = new System.IO.StreamWriter(saveDialog.FileName, false, System.Text.Encoding.UTF8))
                    {
                        // كتابة العناوين
                        writer.WriteLine("اسم المنتج,الفئة,الوحدة,الباركود");

                        // جلب جميع الباركودات
                        string query = @"
                            SELECT 
                                p.PRODUCTNAME,
                                c.CATEGORYNAME,
                                pu.UNITNAME,
                                pb.BARCODE
                            FROM PRODUCTBARCODES pb
                            INNER JOIN PRODUCTS p ON pb.PRODUCTID = p.PRODUCTID
                            INNER JOIN PRODUCTUNITS pu ON pb.UNITID = pu.UNITID
                            LEFT JOIN CATEGORIES c ON p.CATEGORYID = c.CATEGORYID
                            WHERE pb.ISACTIVE = 1 AND p.ISACTIVE = 1
                            ORDER BY p.PRODUCTNAME, pu.DISPLAYORDER";

                        using (var conn = DatabaseConnection.GetConnection())
                        {
                            conn.Open();
                            var cmd = new FbCommand(query, conn);
                            var reader = cmd.ExecuteReader();

                            while (reader.Read())
                            {
                                string productName = reader.GetString(0);
                                string categoryName = reader.IsDBNull(1) ? "" : reader.GetString(1);
                                string unitName = reader.GetString(2);
                                string barcode = reader.GetString(3);

                                writer.WriteLine($"{productName},{categoryName},{unitName},{barcode}");
                            }
                        }
                    }

                    MessageBox.Show("تم تصدير البيانات بنجاح", "نجح",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في التصدير: {ex.Message}", "خطأ",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.Escape)
            {
                this.Close();
                return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }
    }
}
