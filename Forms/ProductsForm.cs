using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using FirebirdSql.Data.FirebirdClient;
using InventaPro.DAL;
using InventaPro.BLL;
using InventaPro.Models;
using InventaPro.Helpers;

namespace InventaPro.Forms
{
    public partial class ProductsForm : Form
    {
        private ProductBLL productBLL = new ProductBLL();
        private int selectedProductId = 0;
        private int selectedAdjCount  = 0;
        private int selectedCategoryId = 0;
        private int selectedSupplierId = 0;
        private List<Product> allProducts = new List<Product>();

        // ── Inline Batches Panel ─────────────────────────────────────────────
        private Panel        _batchPanel;
        private DataGridView _dgvBatches;
        private Label        _lblBatchHeader;
        private int          _expandedProductId = -1;

        public ProductsForm()
        {
            InitializeComponent();
            this.KeyPreview = true;
            WireSelectAll(this);
            UpdateHotkeyLabels();
            BuildBatchPanel();
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            switch (keyData)
            {
                case Keys.F1:
                    btnAdd.PerformClick();
                    return true;
                case Keys.F2:
                    btnUpdate.PerformClick();
                    return true;
                case Keys.Delete:
                    if (dgvProducts.Focused)
                    {
                        btnClear.PerformClick();
                        return true;
                    }
                    break;
                case Keys.F3:
                    txtSearch.Focus();
                    return true;
                case Keys.F5:
                    LoadProducts();
                    return true;
                case Keys.Enter:
                    if (selectedProductId > 0 && dgvProducts.Focused)
                    {
                        ShowProductDetails(selectedProductId);
                        return true;
                    }
                    break;
                case Keys.Escape:
                    this.Close();
                    return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        private void ProductsForm_Load(object sender, EventArgs e)
        {
            // ToolTips للأزرار
            ToolTip tt = new ToolTip();
            tt.SetToolTip(btnAdd, "إضافة منتج جديد");
            tt.SetToolTip(btnUpdate, "تعديل المنتج المحدد");
            tt.SetToolTip(btnClear, "مسح الاختيار");
            tt.SetToolTip(btnAddCategory, "إضافة فئة منتجات جديدة");

            LoadCategories();
            LoadCategoryList();
            LoadSupplierFilter();
            LoadProducts();
            ClearForm();

            InventaPro.Helpers.FormSmartHelper.SetTabOrderRightToLeft(this);
        }

        private void WireSelectAll(Control root)
        {
            foreach (Control c in root.Controls)
            {
                c.Enter -= SelectAllOnEnterLocal;
                c.Enter += SelectAllOnEnterLocal;
                if (c.HasChildren) WireSelectAll(c);
            }
        }

        private void SelectAllOnEnterLocal(object sender, EventArgs e)
        {
            if (sender is TextBoxBase tb) tb.SelectAll();
            else if (sender is ComboBox cb)
            {
                if (cb.DropDownStyle == ComboBoxStyle.DropDown) cb.SelectAll(); else cb.DroppedDown = true;
            }
            else if (sender is NumericUpDown nud) nud.Select(0, nud.Text.Length);
            else if (sender is MaskedTextBox mtb) mtb.SelectAll();
        }

        private void UpdateHotkeyLabels()
        {
            if (btnAdd != null && btnAdd.Text != null && !btnAdd.Text.Contains("(F2)")) btnAdd.Text += " (F2)";
            if (btnUpdate != null && btnUpdate.Text != null && !btnUpdate.Text.Contains("(F3)")) btnUpdate.Text += " (F3)";
            if (btnClear != null && btnClear.Text != null && !btnClear.Text.Contains("(F6)")) btnClear.Text += " (F6)";
        }

        private void LoadCategoryList()
        {
            try
            {
                lstCategories.Items.Clear();
                
                // إضافة خيار "الكل"
                lstCategories.Items.Add(new CategoryItem { CategoryID = 0, CategoryName = "الكل" });
                
                var categories = productBLL.GetAllCategories();
                foreach (var category in categories)
                {
                    lstCategories.Items.Add(new CategoryItem 
                    { 
                        CategoryID = category.CategoryID, 
                        CategoryName = category.CategoryName 
                    });
                }
                
                lstCategories.DisplayMember = "CategoryName";
                lstCategories.ValueMember = "CategoryID";
                
                if (lstCategories.Items.Count > 0)
                    lstCategories.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في تحميل قائمة الفئات: {ex.Message}", "خطأ", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadCategories()
        {
            try
            {
                // تم إزالة حقول التحرير من النموذج
                // الفئات تُعرض فقط في قائمة الفئات الجانبية
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في تحميل الفئات: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadProducts()
        {
            try
            {
                 productBLL.ClearProductsCache();
                // إظهار مؤشر التحميل
                dgvProducts.DataSource = null;
                lblTotalProducts.Text = "جاري التحميل...";
                Application.DoEvents();
                
                // جلب البيانات
                if (selectedCategoryId == 0)
                {
                    allProducts = productBLL.GetAllProductsWithStock();
                }
                else
                {
                    allProducts = productBLL.GetProductsByCategory(selectedCategoryId);
                }

                // تحديث الشبكة
                ApplyFiltersAndUpdateGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في تحميل المنتجات: {ex.Message}", "خطأ",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                
                lblTotalProducts.Text = "خطأ في التحميل";
                allProducts = new List<Product>();
            }
        }

        private void LoadSupplierFilter()
        {
            try
            {
                if (cmbSupplierFilter == null) return;
                var suppliers = new SupplierDAL().GetAllSuppliers() ?? new List<Supplier>();
                var items = new List<SupplierFilterItem>
                {
                    new SupplierFilterItem { SupplierID = 0, SupplierName = "كل الشركات" }
                };
                items.AddRange(suppliers.Select(s => new SupplierFilterItem
                {
                    SupplierID = s.SupplierID,
                    SupplierName = s.SupplierName
                }));

                cmbSupplierFilter.DataSource = items;
                cmbSupplierFilter.DisplayMember = "SupplierName";
                cmbSupplierFilter.ValueMember = "SupplierID";
                cmbSupplierFilter.SelectedIndexChanged -= cmbSupplierFilter_SelectedIndexChanged;
                cmbSupplierFilter.SelectedIndexChanged += cmbSupplierFilter_SelectedIndexChanged;
                cmbSupplierFilter.SelectedValue = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في تحميل الشركات: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void cmbSupplierFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (cmbSupplierFilter?.SelectedValue == null)
                {
                    selectedSupplierId = 0;
                }
                else
                {
                    selectedSupplierId = Convert.ToInt32(cmbSupplierFilter.SelectedValue);
                }
                ApplyFiltersAndUpdateGrid();
            }
            catch
            {
                selectedSupplierId = 0;
                ApplyFiltersAndUpdateGrid();
            }
        }

        private void ApplyFiltersAndUpdateGrid()
        {
            var filtered = allProducts ?? new List<Product>();
            if (selectedSupplierId > 0)
            {
                filtered = filtered.Where(p => p.SupplierID == selectedSupplierId).ToList();
            }
            UpdateProductsGrid(filtered);
        }

        private void UpdateProductsGrid(List<Product> products)
        {
            if (products == null) 
            {
                products = new List<Product>();
            }

            // إنشاء DataTable من قائمة المنتجات
            DataTable dt = new DataTable();
            dt.Columns.Add("ProductID", typeof(int));
            dt.Columns.Add("InternalCode", typeof(string));
            dt.Columns.Add("ProductName", typeof(string));
            dt.Columns.Add("CategoryID", typeof(int));
            dt.Columns.Add("CategoryName", typeof(string));
            dt.Columns.Add("SupplierName", typeof(string));
            dt.Columns.Add("CurrentStock", typeof(decimal));
            dt.Columns.Add("MinimumStock", typeof(decimal));
            dt.Columns.Add("StockType", typeof(string));
            dt.Columns.Add("ExpiryDate", typeof(string));
            dt.Columns.Add("UnitsCount", typeof(int));
            dt.Columns.Add("PricesCount", typeof(int));
            dt.Columns.Add("IsComplete", typeof(bool));
            dt.Columns.Add("IsActive", typeof(bool));
            dt.Columns.Add("Barcode", typeof(string));
            dt.Columns.Add("AdjCount", typeof(int));

            foreach (var product in products)
            {
                // تحديد نوع المنتج
                string stockType;
                if (!product.HasSupplierDiscount)
                    stockType = "عادي";
                else if (product.AdjCount == 1)
                    stockType = "مخفض";
                else
                    stockType = $"مخفض {product.AdjCount - 1}";

                DataRow row = dt.NewRow();
                row["ProductID"]    = product.ProductID;
                row["InternalCode"] = product.InternalCode ?? "";
                row["ProductName"]  = product.ProductName ?? "";
                row["CategoryID"]   = product.CategoryID ?? 0;
                row["CategoryName"] = product.CategoryName ?? "";
                row["SupplierName"] = product.SupplierName ?? "";
                row["CurrentStock"] = product.CurrentStock;
                row["MinimumStock"] = product.MinimumStock;
                row["StockType"]    = stockType;
                row["ExpiryDate"]   = product.ExpiryDate.HasValue ? product.ExpiryDate.Value.ToString("yyyy-MM-dd") : "";
                row["UnitsCount"]   = product.UnitsCount;
                row["PricesCount"]  = product.PricesCount;
                row["IsComplete"]   = product.IsComplete;
                row["IsActive"]     = product.IsActive;
                row["Barcode"]      = product.Barcode ?? "";
                row["AdjCount"]     = product.AdjCount;
                dt.Rows.Add(row);
            }

            dgvProducts.DataSource = dt;

            // إعداد الأعمدة
            ConfigureGridColumns();

            // تلوين الصفوف
            ColorizeGridRows();

            // تحديث العداد
            string categoryText = selectedCategoryId == 0 ? "جميع الفئات" :
                (lstCategories.SelectedItem as CategoryItem)?.CategoryName ?? "";
            lblTotalProducts.Text = $"إجمالي المنتجات ({categoryText}): {products.Count}";
        }

        // ── Batch Panel ──────────────────────────────────────────────────────

        private void BuildBatchPanel()
        {
            (_batchPanel, _dgvBatches, _lblBatchHeader) =
                GridHelper.BuildDetailsPanel(this, null, CollapseBatches);
        }

        private void AttachExpandToProducts()
        {
            GridHelper.AddExpandButton(dgvProducts);
            dgvProducts.CellClick -= ProductsDgv_CellClick;
            dgvProducts.CellClick += ProductsDgv_CellClick;
        }

        private void ProductsDgv_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;
            if (dgvProducts.Columns[e.ColumnIndex].Name != "colExpand") return;

            int productId = Convert.ToInt32(dgvProducts.Rows[e.RowIndex].Cells["ProductID"].Value);
            string name   = dgvProducts.Rows[e.RowIndex].Cells["ProductName"].Value?.ToString() ?? "";
            int adjCount  = dgvProducts.Columns.Contains("AdjCount")
                ? Convert.ToInt32(dgvProducts.Rows[e.RowIndex].Cells["AdjCount"].Value)
                : -1;

            int uniqueKey = productId * 100 + adjCount;
            if (_expandedProductId == uniqueKey && _batchPanel.Visible)
            { CollapseBatches(); return; }

            _expandedProductId = uniqueKey;
            string typeLabel = adjCount == 0 ? "عادي" : adjCount == 1 ? "مخفض" : adjCount > 1 ? $"مخفض {adjCount - 1}" : "";
            _lblBatchHeader.Text = $"  دفعات المنتج: {name}  [{typeLabel}]";
            _dgvBatches.DataSource = GridHelper.LoadProductBatches(productId, adjCount);
            GridHelper.FormatDetailsGrid(_dgvBatches);
            GridHelper.UpdateExpandIcons(dgvProducts, e.RowIndex);
            _batchPanel.Visible = true;
            _batchPanel.BringToFront();
        }

        private void CollapseBatches()
        {
            _batchPanel.Visible    = false;
            _expandedProductId     = -1;
            GridHelper.ResetExpandIcons(dgvProducts);
        }

        private void ConfigureGridColumns()
        {
            // إخفاء الأعمدة غير المطلوبة
            if (dgvProducts.Columns.Contains("ProductID"))
                dgvProducts.Columns["ProductID"].Visible = false;
            if (dgvProducts.Columns.Contains("CategoryID"))
                dgvProducts.Columns["CategoryID"].Visible = false;
            if (dgvProducts.Columns.Contains("AdjCount"))
                dgvProducts.Columns["AdjCount"].Visible = false;

            // تحديث عناوين الأعمدة
            if (dgvProducts.Columns.Contains("InternalCode"))
                dgvProducts.Columns["InternalCode"].HeaderText = "الكود";
            if (dgvProducts.Columns.Contains("Barcode"))
                dgvProducts.Columns["Barcode"].HeaderText = "الباركود";
            if (dgvProducts.Columns.Contains("ProductName"))
                dgvProducts.Columns["ProductName"].HeaderText = "اسم المنتج";
            if (dgvProducts.Columns.Contains("CategoryName"))
                dgvProducts.Columns["CategoryName"].HeaderText = "الفئة";
            if (dgvProducts.Columns.Contains("SupplierName"))
                dgvProducts.Columns["SupplierName"].HeaderText = "الشركة";
            if (dgvProducts.Columns.Contains("CurrentStock"))
                dgvProducts.Columns["CurrentStock"].HeaderText = "المخزون";
            if (dgvProducts.Columns.Contains("MinimumStock"))
                dgvProducts.Columns["MinimumStock"].HeaderText = "الحد الأدنى";
            if (dgvProducts.Columns.Contains("UnitsCount"))
                dgvProducts.Columns["UnitsCount"].HeaderText = "الوحدات";
            if (dgvProducts.Columns.Contains("PricesCount"))
                dgvProducts.Columns["PricesCount"].HeaderText = "الأسعار";
            if (dgvProducts.Columns.Contains("IsComplete"))
                dgvProducts.Columns["IsComplete"].HeaderText = "مكتمل";
            if (dgvProducts.Columns.Contains("IsActive"))
                dgvProducts.Columns["IsActive"].HeaderText = "نشط";
            if (dgvProducts.Columns.Contains("StockType"))
                dgvProducts.Columns["StockType"].HeaderText = "النوع";
            if (dgvProducts.Columns.Contains("ExpiryDate"))
                dgvProducts.Columns["ExpiryDate"].HeaderText = "تاريخ الانتهاء";

            // تنسيق الأعمدة الرقمية
            if (dgvProducts.Columns.Contains("CurrentStock"))
            {
                dgvProducts.Columns["CurrentStock"].HeaderText = "المخزون الحالي";
                dgvProducts.Columns["CurrentStock"].DefaultCellStyle.Format = AccountingFormatHelper.SmartFormat;
                dgvProducts.Columns["CurrentStock"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            }
            if (dgvProducts.Columns.Contains("MinimumStock"))
            {
                dgvProducts.Columns["MinimumStock"].HeaderText = "حد الطلب";
                dgvProducts.Columns["MinimumStock"].DefaultCellStyle.Format = AccountingFormatHelper.SmartFormat;
                dgvProducts.Columns["MinimumStock"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            }

            // تنسيق أعمدة العدد
            if (dgvProducts.Columns.Contains("UnitsCount"))
            {
                dgvProducts.Columns["UnitsCount"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                dgvProducts.Columns["UnitsCount"].Width = 80;
            }
            if (dgvProducts.Columns.Contains("PricesCount"))
            {
                dgvProducts.Columns["PricesCount"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                dgvProducts.Columns["PricesCount"].Width = 80;
            }

            // تنسيق الأعمدة المنطقية
            if (dgvProducts.Columns.Contains("IsComplete"))
            {
                dgvProducts.Columns["IsComplete"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                dgvProducts.Columns["IsComplete"].Width = 80;
            }
            if (dgvProducts.Columns.Contains("IsActive"))
            {
                dgvProducts.Columns["IsActive"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                dgvProducts.Columns["IsActive"].Width = 80;
            }

            // تحديد عرض أعمدة النص
            if (dgvProducts.Columns.Contains("InternalCode"))
                dgvProducts.Columns["InternalCode"].Width = 120;
            if (dgvProducts.Columns.Contains("ProductName"))
                dgvProducts.Columns["ProductName"].Width = 250;
            if (dgvProducts.Columns.Contains("CategoryName"))
                dgvProducts.Columns["CategoryName"].Width = 150;
            if (dgvProducts.Columns.Contains("SupplierName"))
                dgvProducts.Columns["SupplierName"].Width = 150;
            if (dgvProducts.Columns.Contains("StockType"))
            {
                dgvProducts.Columns["StockType"].Width = 90;
                dgvProducts.Columns["StockType"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            }
            if (dgvProducts.Columns.Contains("ExpiryDate"))
            {
                dgvProducts.Columns["ExpiryDate"].Width = 110;
                dgvProducts.Columns["ExpiryDate"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            }
            GridHelper.ApplyStyle(dgvProducts);
            AttachExpandToProducts();
            dgvProducts.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void ColorizeGridRows()
        {
            foreach (DataGridViewRow row in dgvProducts.Rows)
            {
                if (row.Cells["IsComplete"] != null && row.Cells["IsComplete"].Value != null)
                {
                    bool isComplete = Convert.ToBoolean(row.Cells["IsComplete"].Value);
                    if (!isComplete)
                    {
                        row.DefaultCellStyle.BackColor = Color.FromArgb(255, 235, 235); // أحمر فاتح
                        row.DefaultCellStyle.ForeColor = Color.DarkRed;
                        continue; // لا نطبق ألوان أخرى على المنتجات غير المكتملة
                    }
                }

                // تلوين المنتجات منخفضة المخزون
                if (row.Cells["CurrentStock"] != null && row.Cells["MinimumStock"] != null)
                {
                    decimal currentStock = Convert.ToDecimal(row.Cells["CurrentStock"].Value);
                    decimal minimumStock = Convert.ToDecimal(row.Cells["MinimumStock"].Value);
                    
                    if (currentStock <= minimumStock)
                    {
                        row.DefaultCellStyle.BackColor = Color.FromArgb(255, 243, 205); // أصفر فاتح
                        row.DefaultCellStyle.ForeColor = Color.DarkOrange;
                    }
                }

                // تلوين المنتجات غير النشطة
                if (row.Cells["IsActive"] != null && row.Cells["IsActive"].Value != null)
                {
                    bool isActive = Convert.ToBoolean(row.Cells["IsActive"].Value);
                    if (!isActive)
                    {
                        row.DefaultCellStyle.BackColor = Color.FromArgb(240, 240, 240); // رمادي فاتح
                        row.DefaultCellStyle.ForeColor = Color.Gray;
                    }
                }
            }
        }

        private void lstCategories_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lstCategories.SelectedItem != null)
            {
                var selectedItem = lstCategories.SelectedItem as CategoryItem;
                selectedCategoryId = selectedItem.CategoryID;
                LoadProducts();
            }
        }

        private void btnAddCategory_Click(object sender, EventArgs e)
        {
            using (var addForm = new AddCategoryForm())
            {
                if (addForm.ShowDialog() == DialogResult.OK)
                {
                    string categoryName = addForm.CategoryName;
                    
                    try
                    {
                        using (var conn = DatabaseConnection.GetConnection())
                        {
                            conn.Open();
                            string query = @"INSERT INTO CATEGORIES (CATEGORYNAME, DESCRIPTION, ISACTIVE, CREATEDAT) 
                                            VALUES (@CategoryName, @Description, 1, CURRENT_TIMESTAMP)";
                            var cmd = new FbCommand(query, conn);
                            cmd.Parameters.AddWithValue("@CategoryName", categoryName.Trim());
                            cmd.Parameters.AddWithValue("@Description", "");
                            
                            cmd.ExecuteNonQuery();
                        }
                        
                        MessageBox.Show("تم إضافة الفئة بنجاح", "نجح", 
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                        
                        LoadCategories();
                        LoadCategoryList();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"خطأ في إضافة الفئة: {ex.Message}", "خطأ", 
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                // فتح النموذج المبسط لإضافة منتج جديد
                SimpleProductForm addForm = new SimpleProductForm();
                if (addForm.ShowDialog() == DialogResult.OK)
                {
                    LoadProducts();
                    ClearForm();
                }
                selectedCategoryId = 0;
                LoadProducts();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                if (selectedProductId == 0)
                {
                    MessageBox.Show("الرجاء اختيار منتج للتعديل", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // فتح النموذج المبسط لتعديل المنتج
                SimpleProductForm editForm = new SimpleProductForm(selectedProductId, selectedAdjCount);
                if (editForm.ShowDialog() == DialogResult.OK)
                {
                    LoadProducts();
                    ClearForm();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        private void dgvProducts_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvProducts.Rows[e.RowIndex];
                
                selectedProductId = Convert.ToInt32(row.Cells["ProductID"].Value);
                selectedAdjCount  = dgvProducts.Columns.Contains("AdjCount")
                    ? Convert.ToInt32(row.Cells["AdjCount"].Value) : 0;
                
                btnAdd.Enabled = false;
                btnUpdate.Enabled = true;
            }
        }

        private void dgvProducts_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvProducts.Rows[e.RowIndex];
                int productId = Convert.ToInt32(row.Cells["ProductID"].Value);
                
                ShowProductDetails(productId);
            }
        }

        private void ShowProductDetails(int productId)
        {
            try
            {
                var details = productBLL.GetProductDetails(productId, selectedAdjCount);
                using (var detailsForm = new ProductDetailsForm(details.Product, details.Units, details.Prices))
                    detailsForm.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في عرض تفاصيل المنتج: {ex.Message}", "خطأ",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private Timer searchTimer;
        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            if (searchTimer == null)
            {
                searchTimer = new Timer { Interval = 300 }; // 300ms تأخير
                searchTimer.Tick += (s, ev) =>
                {
                    searchTimer.Stop();
                    PerformSearch();
                };
            }
            searchTimer.Stop();
            searchTimer.Start();
        }

        private void PerformSearch()
        {
            try
            {
                string searchText = txtSearch.Text.Trim().ToLower();
                
                if (string.IsNullOrWhiteSpace(searchText))
                {
                    ApplyFiltersAndUpdateGrid();
                    return;
                }

                IEnumerable<Product> baseFiltered = allProducts;
                if (selectedSupplierId > 0)
                    baseFiltered = baseFiltered.Where(p => p.SupplierID == selectedSupplierId);

                var filtered = baseFiltered.Where(p =>
                    (p.InternalCode != null && p.InternalCode.ToLower().Contains(searchText)) ||
                    (p.ProductName != null && p.ProductName.ToLower().Contains(searchText)) ||
                    (p.CategoryName != null && p.CategoryName.ToLower().Contains(searchText)) ||
                    (p.SupplierName != null && p.SupplierName.ToLower().Contains(searchText)) ||
                    (p.Barcode != null && p.Barcode.ToLower().Contains(searchText))
                ).ToList();
                
                UpdateProductsGrid(filtered);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في البحث: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ClearForm()
        {
            selectedProductId = 0;
            selectedAdjCount  = 0;
            txtSearch.Clear();
            
            btnAdd.Enabled = true;
            btnUpdate.Enabled = false;
        }

        

        

        private void dgvProducts_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }

    // كلاس مساعد لفئات المنتجات
    public class CategoryItem
    {
        public int CategoryID { get; set; }
        public string CategoryName { get; set; }

        public override string ToString()
        {
            return CategoryName;
        }
    }

    public class SupplierFilterItem
    {
        public int SupplierID { get; set; }
        public string SupplierName { get; set; }
        public override string ToString() => SupplierName;
    }
}
