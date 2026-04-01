using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using InventaPro.BLL;
using InventaPro.Models;
using InventaPro.Helpers;

namespace InventaPro.Forms
{
    public partial class SupplierRebateForm : Form
    {
        private BatchCostAdjustmentBLL bll = new BatchCostAdjustmentBLL();
        private List<ProductUnitPriceInfo> _currentPrices = new List<ProductUnitPriceInfo>();

        public SupplierRebateForm()
        {
            InitializeComponent();
            Load += SupplierRebateForm_Load;

            cmbProduct.SelectedIndexChanged += (s, e) =>
            {
                LoadLayers(GetSelectedProductId());
                LoadProductPrices(GetSelectedProductId());
            };

            cmbLayers.SelectedIndexChanged += (s, e) =>
            {
                var layer = GetSelectedLayer();
                if (layer != null)
                    lblInfo.Text = $"منتج: {layer.ProductName} | المتبقي: {layer.RemainingQty} | تكلفة حالية: {layer.UnitCost:N4} | الشركة: {layer.SupplierName ?? "-"}";
            };

            SetupPricesGrid();
        }

        private void SetupPricesGrid()
        {
            dgvPrices.Columns.Clear();
            dgvPrices.AutoGenerateColumns = false;
            dgvPrices.RowHeadersVisible = false;
            dgvPrices.AllowUserToResizeRows = false;
            dgvPrices.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10f, FontStyle.Bold);
            dgvPrices.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(52, 73, 94);
            dgvPrices.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvPrices.EnableHeadersVisualStyles = false;
            dgvPrices.RowTemplate.Height = 32;
            dgvPrices.DefaultCellStyle.Font = new Font("Segoe UI", 10f);

            // عمود الوحدة
            dgvPrices.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colUnit",
                HeaderText = "الوحدة",
                DataPropertyName = "UnitName",
                Width = 120,
                ReadOnly = true
            });

            // عمود فئة السعر
            dgvPrices.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colCategory",
                HeaderText = "فئة السعر",
                DataPropertyName = "CategoryNameArabic",
                Width = 140,
                ReadOnly = true
            });

            // عمود السعر القديم
            var colOld = new DataGridViewTextBoxColumn
            {
                Name = "colOldPrice",
                HeaderText = "السعر الحالي",
                DataPropertyName = "SalePrice",
                Width = 140,
                ReadOnly = true,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Format = "N4",
                    BackColor = Color.FromArgb(236, 240, 241),
                    ForeColor = Color.FromArgb(44, 62, 80)
                }
            };
            dgvPrices.Columns.Add(colOld);

            // عمود السعر الجديد (قابل للتعديل)
            var colNew = new DataGridViewTextBoxColumn
            {
                Name = "colNewPrice",
                HeaderText = "السعر الجديد (0 = بدون تغيير)",
                DataPropertyName = "NewSalePrice",
                Width = 200,
                ReadOnly = false,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Format = "N4",
                    BackColor = Color.FromArgb(255, 255, 220),
                    ForeColor = Color.FromArgb(44, 62, 80)
                }
            };
            dgvPrices.Columns.Add(colNew);
        }

        private void SupplierRebateForm_Load(object sender, EventArgs e)
        {
            LoadProducts();
            LoadLayers(GetSelectedProductId());
            LoadProductPrices(GetSelectedProductId());
            LoadPending();
            LoadApproved();
            FormSmartHelper.SetTabOrderRightToLeft(this);
            cmbScope.SelectedIndex = 0;
        }

        private void LoadProducts()
        {
            var list = bll.GetProductsInStock();
            var items = new List<ProductItem>();
            foreach (var p in list)
                items.Add(new ProductItem { ProductID = p.ProductID, ProductName = p.ProductName });
            cmbProduct.DataSource = items;
            cmbProduct.DisplayMember = "ProductName";
            cmbProduct.ValueMember = "ProductID";
            if (cmbProduct.Items.Count > 0) cmbProduct.SelectedIndex = 0;
        }

        private void LoadProductPrices(int? productId)
        {
            dgvPrices.Rows.Clear();
            _currentPrices.Clear();

            if (!productId.HasValue || productId.Value <= 0) return;

            try
            {
                _currentPrices = bll.GetProductPrices(productId.Value);
                foreach (var p in _currentPrices)
                {
                    int rowIdx = dgvPrices.Rows.Add();
                    var row = dgvPrices.Rows[rowIdx];
                    row.Cells["colUnit"].Value = p.UnitName;
                    row.Cells["colCategory"].Value = p.CategoryNameArabic;
                    row.Cells["colOldPrice"].Value = p.SalePrice;
                    row.Cells["colNewPrice"].Value = 0m;
                    // تخزين المرجع للقراءة لاحقاً
                    row.Tag = p;
                }
            }
            catch (Exception ex)
            {
                UIHelper.ShowError($"خطأ في تحميل أسعار المنتج: {ex.Message}");
            }
        }

        private int? GetSelectedProductId()
        {
            if (cmbProduct?.SelectedItem is ProductItem item)
                return item.ProductID;
            return null;
        }

        private void LoadLayers(int? productId)
        {
            var list = productId.HasValue ? bll.GetEditableLayers(productId) : new List<FifoLayerInfo>();
            var items = new List<LayerItem>();
            foreach (var l in list)
                items.Add(new LayerItem { Layer = l, Display = $"طبقة #{l.LayerID} | متبقي: {l.RemainingQty} | تكلفة: {l.UnitCost:N2} | الشركة: {l.SupplierName ?? "-"}" });
            cmbLayers.DataSource = items;
            cmbLayers.DisplayMember = "Display";
            cmbLayers.ValueMember = "Layer";
            if (cmbLayers.Items.Count > 0) cmbLayers.SelectedIndex = 0;
        }

        private FifoLayerInfo GetSelectedLayer()
        {
            if (cmbLayers?.SelectedItem is LayerItem item)
                return item.Layer;
            return null;
        }

        private void BtnSaveDraft_Click(object sender, EventArgs e)
        {
            var layer = GetSelectedLayer();
            if (layer == null) { UIHelper.ShowWarning("اختر طبقة."); return; }

            decimal rebate = nudRebatePerUnit.Value;
            decimal newCost = Math.Max(0, layer.UnitCost - rebate);
            int? userId = SessionManager.CurrentUser?.UserID;
            string scope = (cmbScope != null && cmbScope.SelectedIndex == 1) ? "All" : "BatchOnly";

            // قراءة الأسعار الجديدة من الجدول
            decimal? newRPrice = null, newWPrice = null, newWWPrice = null, newSalePrice = null;
            decimal oldSalePrice = 0;

            for (int i = 0; i < dgvPrices.Rows.Count; i++)
            {
                var row = dgvPrices.Rows[i];
                if (row.Tag is ProductUnitPriceInfo info)
                {
                    decimal newVal = 0;
                    try { newVal = Convert.ToDecimal(row.Cells["colNewPrice"].Value ?? 0); } catch { }

                    if (newVal <= 0) continue; // تجاهل الصفر

                    string cat = info.CategoryNameArabic ?? "";
                    if (oldSalePrice == 0) oldSalePrice = info.SalePrice;

                    if (cat.Contains("تجزئة") || cat == "")
                        newRPrice = newVal;
                    else if (cat.Contains("جملة الجملة") || cat.Contains("جملة جملة"))
                        newWWPrice = newVal;
                    else if (cat.Contains("جملة"))
                        newWPrice = newVal;
                    else
                        newSalePrice = newVal; // أي فئة أخرى تُعامَل كسعر عام
                }
            }

            // إذا لم يُدخَل أي سعر جديد ولا بونصة
            bool hasCostChange = rebate > 0;
            bool hasPriceChange = newRPrice.HasValue || newWPrice.HasValue || newWWPrice.HasValue || newSalePrice.HasValue;
            if (!hasCostChange && !hasPriceChange)
            {
                UIHelper.ShowWarning("أدخل قيمة بونصة أو سعر بيع جديد لوحدة واحدة على الأقل.");
                return;
            }

            try
            {
                int id = bll.CreateDraft(layer.LayerID, newCost, userId, newSalePrice, scope,
                    newWWPrice, newWPrice, newRPrice, oldSalePrice);
                UIHelper.ShowSuccess($"تم حفظ مسودة بونصة. رقم التعديل: {id}");
                LoadPending();
            }
            catch (Exception ex)
            {
                UIHelper.ShowError(ex.Message);
            }
        }

        private void BtnSubmitApproval_Click(object sender, EventArgs e)
        {
            int? id = GetSelectedAdjustmentId(dgvPending);
            if (!id.HasValue) { UIHelper.ShowWarning("اختر تعديلاً بحالة مسودة."); return; }
            try
            {
                bll.SubmitForApproval(id.Value);
                UIHelper.ShowSuccess("تم الإرسال للموافقة.");
                LoadPending();
                LoadApproved();
            }
            catch (Exception ex) { UIHelper.ShowError(ex.Message); }
        }

        private void BtnApprove_Click(object sender, EventArgs e)
        {
            int? id = GetSelectedAdjustmentId(dgvPending);
            if (!id.HasValue) { UIHelper.ShowWarning("اختر تعديلاً."); return; }
            var adj = bll.GetById(id.Value);
            if (adj?.Status != "PendingApproval") { UIHelper.ShowWarning("اختر تعديلاً بحالة PendingApproval."); return; }
            try
            {
                int? userId = SessionManager.CurrentUser?.UserID;
                bll.Approve(id.Value, userId);
                UIHelper.ShowSuccess("تمت الموافقة.");
                LoadPending();
                LoadApproved();
            }
            catch (Exception ex) { UIHelper.ShowError(ex.Message); }
        }

        private void BtnPost_Click(object sender, EventArgs e)
        {
            int? id = GetSelectedAdjustmentId(dgvApproved);
            if (!id.HasValue) { UIHelper.ShowWarning("اختر تعديلاً موافقاً عليه."); return; }
            try
            {
                bll.Post(id.Value);
                UIHelper.ShowSuccess("تم الترحيل.");
                LoadApproved();
            }
            catch (Exception ex) { UIHelper.ShowError(ex.Message); }
        }

        private int? GetSelectedAdjustmentId(DataGridView dgv)
        {
            if (dgv.SelectedRows.Count == 0) return null;
            var row = dgv.SelectedRows[0];
            var cell = row.Cells["ADJUSTMENTID"];
            if (cell?.Value == null) return null;
            return Convert.ToInt32(cell.Value);
        }

        private void LoadPending()
        {
            var list = bll.GetByStatus("PendingApproval");
            list.AddRange(bll.GetByStatus("Draft"));
            var dt = new System.Data.DataTable();
            dt.Columns.Add("ADJUSTMENTID", typeof(int));
            dt.Columns.Add("LAYERID", typeof(int));
            dt.Columns.Add("OLDCOST", typeof(decimal));
            dt.Columns.Add("NEWCOST", typeof(decimal));
            dt.Columns.Add("INVENTORYIMPACT", typeof(decimal));
            dt.Columns.Add("COGSIMPACT", typeof(decimal));
            dt.Columns.Add("STATUS", typeof(string));
            dt.Columns.Add("CREATEDAT", typeof(DateTime));
            foreach (var a in list)
                dt.Rows.Add(a.AdjustmentID, a.LayerID, a.OldCost, a.NewCost, a.InventoryImpact, a.CogsImpact, a.Status, a.CreatedAt);
            dgvPending.DataSource = dt;
        }

        private void LoadApproved()
        {
            var list = bll.GetByStatus("Approved");
            var dt = new System.Data.DataTable();
            dt.Columns.Add("ADJUSTMENTID", typeof(int));
            dt.Columns.Add("LAYERID", typeof(int));
            dt.Columns.Add("OLDCOST", typeof(decimal));
            dt.Columns.Add("NEWCOST", typeof(decimal));
            dt.Columns.Add("INVENTORYIMPACT", typeof(decimal));
            dt.Columns.Add("COGSIMPACT", typeof(decimal));
            dt.Columns.Add("CREATEDAT", typeof(DateTime));
            foreach (var a in list)
                dt.Rows.Add(a.AdjustmentID, a.LayerID, a.OldCost, a.NewCost, a.InventoryImpact, a.CogsImpact, a.CreatedAt);
            dgvApproved.DataSource = dt;
        }

        private class ProductItem
        {
            public int ProductID { get; set; }
            public string ProductName { get; set; }
            public override string ToString() => ProductName;
        }
        private class LayerItem
        {
            public FifoLayerInfo Layer { get; set; }
            public string Display { get; set; }
            public override string ToString() => Display;
        }

        private void btnClose_Click(object sender, EventArgs e) => this.Close();
    }
}
