using System;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using InventaPro.BLL;
using InventaPro.DAL;
using InventaPro.Helpers;
using InventaPro.Models;

namespace InventaPro.Forms
{
    public partial class InventoryForm : Form
    {
        private ProductBLL productBLL = new ProductBLL();
        private System.Collections.Generic.List<InventaPro.Models.Product> _allProducts;
        private System.Collections.Generic.List<InventaPro.Models.Product> _productsNormal;
        private System.Collections.Generic.List<InventaPro.Models.Product> _productsWithDiscount;
        private int selectedSupplierId = 0;

        // ── Inline Batches Panel ─────────────────────────────────────────────
        private Panel        _batchPanel;
        private DataGridView _dgvBatches;
        private Label        _lblBatchHeader;
        private int          _expandedProductId = -1;

        public InventoryForm()
        {
            InitializeComponent();
            BuildBatchPanel();
        }

        private void InventoryForm_Load(object sender, EventArgs e)
        {
            LoadSupplierFilter();
            LoadInventory();
            if (tabInventory != null)
                tabInventory.SelectedIndexChanged += TabInventory_SelectedIndexChanged;
            UpdateHotkeyLabels();
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            switch (keyData)
            {
                case Keys.F5:
                    btnRefresh.PerformClick();
                    return true;
                case Keys.F3:
                    txtSearch.Focus();
                    return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        private void TabInventory_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (tabInventory == null || _productsNormal == null) return;
            ApplyInventoryFilters();
        }

        private void LoadInventory()
        {
            try
            {
                productBLL.ClearProductsCache();
                _allProducts = productBLL.GetAllProductsWithStock() ?? new System.Collections.Generic.List<InventaPro.Models.Product>();
                _productsNormal = _allProducts.Where(p => !p.HasSupplierDiscount).ToList();
                _productsWithDiscount = _allProducts.Where(p => p.HasSupplierDiscount).ToList();
                ApplyInventoryFilters();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في تحميل المخزون: {ex.Message}\n\n{ex.StackTrace}", "خطأ", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            ApplyInventoryFilters();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadInventory();
            txtSearch.Clear();
            if (cmbSupplierFilter != null)
                cmbSupplierFilter.SelectedValue = 0;
        }

        private void btnExport_Click(object sender, EventArgs e)
        {
            try
            {
                SaveFileDialog saveDialog = new SaveFileDialog();
                saveDialog.Filter = "CSV files (*.csv)|*.csv";
                saveDialog.FileName = $"المخزون_{DateTime.Now:yyyyMMdd}.csv";
                
                if (saveDialog.ShowDialog() == DialogResult.OK)
                {
                    System.Text.StringBuilder sb = new System.Text.StringBuilder();
                    
                    // Headers
                    for (int i = 0; i < dgvInventory.Columns.Count; i++)
                    {
                        if (dgvInventory.Columns[i].Visible)
                        {
                            sb.Append(dgvInventory.Columns[i].HeaderText);
                            if (i < dgvInventory.Columns.Count - 1)
                                sb.Append(",");
                        }
                    }
                    sb.AppendLine();
                    
                    // Rows
                    foreach (DataGridViewRow row in dgvInventory.Rows)
                    {
                        if (row.Visible)
                        {
                            for (int i = 0; i < dgvInventory.Columns.Count; i++)
                            {
                                if (dgvInventory.Columns[i].Visible)
                                {
                                    sb.Append(row.Cells[i].Value?.ToString() ?? "");
                                    if (i < dgvInventory.Columns.Count - 1)
                                        sb.Append(",");
                                }
                            }
                            sb.AppendLine();
                        }
                    }
                    
                    System.IO.File.WriteAllText(saveDialog.FileName, sb.ToString(), 
                        System.Text.Encoding.UTF8);
                    
                    MessageBox.Show("تم تصدير المخزون بنجاح!", "نجح", 
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في التصدير: {ex.Message}", "خطأ", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void UpdateHotkeyLabels()
        {
            try
            {
                if (btnRefresh != null && btnRefresh.Text != null && !btnRefresh.Text.Contains("(F5)")) btnRefresh.Text += " (F5)";
            }
            catch { }
        }
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnAnalytics_Click(object sender, EventArgs e)
        {
            new InventoryAnalyticsForm().ShowDialog();
        }

        private void dgvInventory_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void BindGrid(System.Collections.Generic.List<InventaPro.Models.Product> products)
        {
            if (products == null) return;
            CollapseBatches();
            dgvInventory.DataSource = products;
            if (dgvInventory.Columns.Count == 0) return;
            GridHelper.ApplyStyle(dgvInventory);
            AttachExpandToInventory(dgvInventory);
            dgvInventory.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            if (dgvInventory.Columns.Contains("ProductID")) dgvInventory.Columns["ProductID"].Visible = false;
            if (dgvInventory.Columns.Contains("CategoryID")) dgvInventory.Columns["CategoryID"].Visible = false;
            if (dgvInventory.Columns.Contains("SupplierID")) dgvInventory.Columns["SupplierID"].Visible = false;
            if (dgvInventory.Columns.Contains("IsActive")) dgvInventory.Columns["IsActive"].Visible = false;
            if (dgvInventory.Columns.Contains("CreatedAt")) dgvInventory.Columns["CreatedAt"].Visible = false;
            if (dgvInventory.Columns.Contains("ProfitMargin")) dgvInventory.Columns["ProfitMargin"].Visible = false;
            if (dgvInventory.Columns.Contains("SupplierCode")) dgvInventory.Columns["SupplierCode"].Visible = false;
            if (dgvInventory.Columns.Contains("Barcode")) dgvInventory.Columns["Barcode"].Visible = false;
            if (dgvInventory.Columns.Contains("GenericName")) dgvInventory.Columns["GenericName"].Visible = false;
            if (dgvInventory.Columns.Contains("UnitOfMeasure")) dgvInventory.Columns["UnitOfMeasure"].Visible = false;
            if (dgvInventory.Columns.Contains("CreatedBy")) dgvInventory.Columns["CreatedBy"].Visible = false;
            if (dgvInventory.Columns.Contains("UnitsCount")) dgvInventory.Columns["UnitsCount"].Visible = false;
            if (dgvInventory.Columns.Contains("PricesCount")) dgvInventory.Columns["PricesCount"].Visible = false;
            if (dgvInventory.Columns.Contains("IsComplete")) dgvInventory.Columns["IsComplete"].Visible = false;
            if (dgvInventory.Columns.Contains("Unit1Name")) dgvInventory.Columns["Unit1Name"].Visible = false;
            if (dgvInventory.Columns.Contains("Unit2Name")) dgvInventory.Columns["Unit2Name"].Visible = false;
            if (dgvInventory.Columns.Contains("Unit3Name")) dgvInventory.Columns["Unit3Name"].Visible = false;
            if (dgvInventory.Columns.Contains("Pieces")) dgvInventory.Columns["Pieces"].Visible = false;
            if (dgvInventory.Columns.Contains("Cartons")) dgvInventory.Columns["Cartons"].Visible = false;
            if (dgvInventory.Columns.Contains("Packs")) dgvInventory.Columns["Packs"].Visible = false;
            if (dgvInventory.Columns.Contains("HasSupplierDiscount")) dgvInventory.Columns["HasSupplierDiscount"].Visible = false;
            if (dgvInventory.Columns.Contains("UniqueKey")) dgvInventory.Columns["UniqueKey"].Visible = false;
            if (dgvInventory.Columns.Contains("InternalCode")) { dgvInventory.Columns["InternalCode"].HeaderText = "الكود"; dgvInventory.Columns["InternalCode"].Width = 100; }
            if (dgvInventory.Columns.Contains("ProductName")) { dgvInventory.Columns["ProductName"].HeaderText = "اسم المنتج"; dgvInventory.Columns["ProductName"].Width = 250; }
            if (dgvInventory.Columns.Contains("CategoryName")) { dgvInventory.Columns["CategoryName"].HeaderText = "الفئة"; dgvInventory.Columns["CategoryName"].Width = 120; }
            if (dgvInventory.Columns.Contains("SupplierName")) { dgvInventory.Columns["SupplierName"].HeaderText = "الشركة"; dgvInventory.Columns["SupplierName"].Width = 150; }
            if (dgvInventory.Columns.Contains("StockDisplay")) { dgvInventory.Columns["StockDisplay"].HeaderText = "المخزون المتوفر"; dgvInventory.Columns["StockDisplay"].Width = 200; dgvInventory.Columns["StockDisplay"].DefaultCellStyle.Font = new System.Drawing.Font("Arial", 10, System.Drawing.FontStyle.Bold); }
            if (dgvInventory.Columns.Contains("CurrentStock")) { dgvInventory.Columns["CurrentStock"].HeaderText = "الإجمالي (وحدة أساسية)"; dgvInventory.Columns["CurrentStock"].Width = 120; dgvInventory.Columns["CurrentStock"].DefaultCellStyle.Format = AccountingFormatHelper.SmartFormat; }
            if (dgvInventory.Columns.Contains("MinimumStock")) { dgvInventory.Columns["MinimumStock"].HeaderText = "الحد الأدنى"; dgvInventory.Columns["MinimumStock"].Width = 100; dgvInventory.Columns["MinimumStock"].DefaultCellStyle.Format = AccountingFormatHelper.SmartFormat; }
            int di = 0;
            if (dgvInventory.Columns.Contains("InternalCode")) dgvInventory.Columns["InternalCode"].DisplayIndex = di++;
            if (dgvInventory.Columns.Contains("ProductName")) dgvInventory.Columns["ProductName"].DisplayIndex = di++;
            if (dgvInventory.Columns.Contains("CategoryName")) dgvInventory.Columns["CategoryName"].DisplayIndex = di++;
            if (dgvInventory.Columns.Contains("SupplierName")) dgvInventory.Columns["SupplierName"].DisplayIndex = di++;
            if (dgvInventory.Columns.Contains("StockDisplay")) dgvInventory.Columns["StockDisplay"].DisplayIndex = di++;
            if (dgvInventory.Columns.Contains("CurrentStock")) dgvInventory.Columns["CurrentStock"].DisplayIndex = di++;
            if (dgvInventory.Columns.Contains("MinimumStock")) dgvInventory.Columns["MinimumStock"].DisplayIndex = di++;
            foreach (DataGridViewRow row in dgvInventory.Rows)
            {
                if (row.Cells["CurrentStock"].Value != null && row.Cells["MinimumStock"].Value != null)
                {
                    decimal stock = Convert.ToDecimal(row.Cells["CurrentStock"].Value);
                    decimal minStock = Convert.ToDecimal(row.Cells["MinimumStock"].Value);
                    if (stock == 0) { row.DefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(255, 200, 200); row.DefaultCellStyle.ForeColor = System.Drawing.Color.DarkRed; }
                    else if (stock <= minStock) { row.DefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(255, 255, 200); row.DefaultCellStyle.ForeColor = System.Drawing.Color.DarkOrange; }
                    else if (stock <= minStock * 1.5m) { row.DefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(220, 255, 220); }
                }
            }
        }

        // ── Batch Panel ──────────────────────────────────────────────────────

        private void BuildBatchPanel()
        {
            (_batchPanel, _dgvBatches, _lblBatchHeader) =
                GridHelper.BuildDetailsPanel(this, null, CollapseBatches);
        }

        private void AttachExpandToInventory(DataGridView dgv)
        {
            GridHelper.AddExpandButton(dgv);
            dgv.CellClick -= InventoryDgv_CellClick;
            dgv.CellClick += InventoryDgv_CellClick;
        }

        private void InventoryDgv_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;
            var dgv = (DataGridView)sender;
            if (dgv.Columns[e.ColumnIndex].Name != "colExpand") return;

            int productId;
            string name;
            int adjCount = -1;

            if (dgv.Rows[e.RowIndex].DataBoundItem is InventaPro.Models.Product p)
            {
                productId = p.ProductID;
                name      = p.ProductName ?? "";
                adjCount  = p.AdjCount;
            }
            else if (dgv.Columns.Contains("ProductID"))
            {
                productId = Convert.ToInt32(dgv.Rows[e.RowIndex].Cells["ProductID"].Value);
                name      = dgv.Columns.Contains("ProductName")
                    ? dgv.Rows[e.RowIndex].Cells["ProductName"].Value?.ToString() ?? "" : "";
            }
            else return;

            // نستخدم ProductID + adjCount كمفتاح فريد للتمييز بين العادي والمخفض
            int uniqueKey = productId * 100 + adjCount;
            if (_expandedProductId == uniqueKey && _batchPanel.Visible)
            { CollapseBatches(); return; }

            _expandedProductId = uniqueKey;
            string typeLabel = adjCount == 0 ? "عادي" : adjCount == 1 ? "مخفض" : $"مخفض {adjCount - 1}";
            _lblBatchHeader.Text = $"  دفعات المنتج: {name}  [{typeLabel}]";
            _dgvBatches.DataSource = GridHelper.LoadProductBatches(productId, adjCount);
            GridHelper.FormatDetailsGrid(_dgvBatches);
            GridHelper.UpdateExpandIcons(dgv, e.RowIndex);
            _batchPanel.Visible = true;
            _batchPanel.BringToFront();
        }

        private void CollapseBatches()
        {
            _batchPanel.Visible    = false;
            _expandedProductId     = -1;
            GridHelper.ResetExpandIcons(dgvInventory);
        }

        private void LoadSupplierFilter()        {
            try
            {
                if (cmbSupplierFilter == null) return;
                var suppliers = new SupplierDAL().GetAllSuppliers() ?? new System.Collections.Generic.List<Supplier>();
                var items = new System.Collections.Generic.List<SupplierFilterItem>
                {
                    new SupplierFilterItem { SupplierID = 0, SupplierName = "كل الشركات" }
                };
                items.AddRange(suppliers.Select(s => new SupplierFilterItem { SupplierID = s.SupplierID, SupplierName = s.SupplierName }));

                cmbSupplierFilter.DataSource = items;
                cmbSupplierFilter.DisplayMember = "SupplierName";
                cmbSupplierFilter.ValueMember = "SupplierID";
                cmbSupplierFilter.SelectedIndexChanged -= CmbSupplierFilter_SelectedIndexChanged;
                cmbSupplierFilter.SelectedIndexChanged += CmbSupplierFilter_SelectedIndexChanged;
                cmbSupplierFilter.SelectedValue = 0;
            }
            catch
            {
                // تجاهل أي خطأ في فلتر الشركات حتى لا يتعطل تحميل الشاشة.
            }
        }

        private void CmbSupplierFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                selectedSupplierId = cmbSupplierFilter?.SelectedValue != null ? Convert.ToInt32(cmbSupplierFilter.SelectedValue) : 0;
            }
            catch
            {
                selectedSupplierId = 0;
            }
            ApplyInventoryFilters();
        }

        private void ApplyInventoryFilters()
        {
            var source = _allProducts ?? new System.Collections.Generic.List<Product>();
            if (tabInventory != null)
                source = tabInventory.SelectedIndex == 1 ? (_productsWithDiscount ?? source) : (_productsNormal ?? source);

            if (selectedSupplierId > 0)
                source = source.Where(p => p.SupplierID == selectedSupplierId).ToList();

            string searchText = txtSearch?.Text?.Trim().ToLower() ?? "";
            if (!string.IsNullOrWhiteSpace(searchText))
            {
                source = source.Where(p =>
                    (p.InternalCode ?? "").ToLower().Contains(searchText) ||
                    (p.ProductName ?? "").ToLower().Contains(searchText) ||
                    (p.CategoryName ?? "").ToLower().Contains(searchText) ||
                    (p.SupplierName ?? "").ToLower().Contains(searchText) ||
                    (p.StockDisplay ?? "").ToLower().Contains(searchText)
                ).ToList();
            }

            var list = source.ToList();
            BindGrid(list);

            // تحديث الإحصائيات بناءً على الفلترة الحالية
            int totalProducts = list.Count;
            int lowStock = list.Count(p => p.CurrentStock > 0 && p.CurrentStock <= p.MinimumStock);
            int outOfStock = list.Count(p => p.CurrentStock == 0);
            decimal totalStockValue = list.Sum(p => p.CurrentStock);

            if (lblTotalProducts != null) lblTotalProducts.Text = $"إجمالي الأصناف: {totalProducts}";
            if (lblLowStock != null) lblLowStock.Text = $"منخفض المخزون: {lowStock}";
            if (lblOutOfStock != null) lblOutOfStock.Text = $"نفذ من المخزون: {outOfStock}";
            if (lblTotalValue != null) lblTotalValue.Text = $"إجمالي الكميات: {totalStockValue:N0} وحدة";
        }

        private class SupplierFilterItem
        {
            public int SupplierID { get; set; }
            public string SupplierName { get; set; }
        }
    }
}
