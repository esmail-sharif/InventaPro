using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using InventaPro.BLL;
using InventaPro.Helpers;
using InventaPro.Models;

namespace InventaPro.Forms
{
    /// <summary>
    /// شاشة تعديل تكلفة الدفعات: ترحيل مباشر (خصم الشركة).
    /// </summary>
    public partial class BatchCostAdjustmentForm : Form
    {
        private BatchCostAdjustmentBLL bll = new BatchCostAdjustmentBLL();
        private bool _isUpdating = false;
        private BindingSource layersBindingSource = new BindingSource();

        // وحدات المنتج المحدد مرتبة تنازلياً (أكبر ConversionFactor أولاً)
        private List<(int UnitID, string UnitName, decimal Factor)> _productUnits
            = new List<(int, string, decimal)>();
        private decimal _largestUnitFactor = 1m;  // معامل أكبر وحدة
        private string _largestUnitName = "";
        private bool _isPropagating = false;      // منع التكرار عند الحساب التلقائي

        public BatchCostAdjustmentForm()
        {
            InitializeComponent();
            this.KeyPreview = true;
            WireSelectAll(this);
            UpdateHotkeyLabels();
            dgvLayers.DataSource = layersBindingSource;

            // معالجة عرض DateTime? بشكل صحيح في الـ grid
            dgvLayers.CellFormatting += (s, ev) =>
            {
                if (ev.ColumnIndex < 0 || ev.RowIndex < 0 || ev.Value == null || ev.Value == DBNull.Value) return;
                var col = dgvLayers.Columns[ev.ColumnIndex];
                if ((col.Name == "ExpiryDate" || col.Name == "LayerDate") && ev.Value is DateTime dt)
                {
                    ev.Value = dt.ToString("yyyy-MM-dd");
                    ev.FormattingApplied = true;
                }
            };

            SetupEvents();
        }

        private void SetupEvents()
        {
            cmbSupplier.SelectedIndexChanged += (s, e) =>
            {
                if (_isUpdating) return;
                RefreshDependentCombos(true);
            };
            cmbProduct.SelectedIndexChanged += (s, e) =>
            {
                if (_isUpdating) return;
                RefreshDependentCombos(false);
            };
            dgvLayers.SelectionChanged += (s, e) =>
            {
                if (_isUpdating) return;
                UpdateLayerDetails();
            };
            nudNewCost.ValueChanged += (s, e) => RefreshImpactLabels();

            nudWholesaleOfWholesale.ValueChanged += (s, e) => PropagateSalePrice(nudWholesaleOfWholesale);
            nudWholesale.ValueChanged            += (s, e) => PropagateSalePrice(nudWholesale);
            nudRetail.ValueChanged               += (s, e) => PropagateSalePrice(nudRetail);

            // تحديد القيمة عند الدخول + SmartFormat للحقول الرقمية
            WireNumericFields(this);

            if (btnSaveDraft != null) { btnSaveDraft.Click -= BtnSaveDraft_Click; btnSaveDraft.Click += BtnSaveDraft_Click; }
            if (btnPost      != null) { btnPost.Click      -= BtnPost_Click;      btnPost.Click      += BtnPost_Click; }
        }

        private void WireNumericFields(Control root)
        {
            foreach (Control c in root.Controls)
            {
                if (c is NumericUpDown nud)
                {
                    nud.Enter += (s, e) => ((NumericUpDown)s).Select(0, ((NumericUpDown)s).Text.Length);
                    nud.DecimalPlaces = 4;
                    nud.ThousandsSeparator = true;
                }
                if (c.HasChildren) WireNumericFields(c);
            }
        }

        private void RefreshDependentCombos(bool supplierChanged)
        {
            _isUpdating = true;
            try
            {
                int? supplierId = GetSelectedSupplierId();
                if (supplierChanged)
                {
                    LoadProductsInStock(supplierId);
                }
                int? productId = GetSelectedProductId();
                LoadEditableLayers(productId, supplierId);
            }
            finally
            {
                _isUpdating = false;
                UpdateLayerDetails();
            }
        }

        private void UpdateLayerDetails()
        {
            try
            {
                var layer = GetSelectedLayer();
                if (layer != null)
                {
                    // جلب وحدات المنتج لتحديد أكبر وحدة
                    LoadProductUnits(layer.ProductID);

                    decimal remQty = layer.RemainingQty;
                    if (nudRemainingQty != null)
                    {
                        nudRemainingQty.DecimalPlaces = 2;
                        if (nudRemainingQty.Maximum < remQty) nudRemainingQty.Maximum = remQty + 1000000;
                        nudRemainingQty.Value = remQty;
                    }

                    // عرض التكلفة لأكبر وحدة دائماً
                    decimal displayCost = Math.Round(layer.UnitCost * _largestUnitFactor, 4);
                    
                    if (nudOldCost != null)
                    {
                        nudOldCost.DecimalPlaces = 4;
                        if (nudOldCost.Maximum < displayCost) nudOldCost.Maximum = displayCost + 1000000;
                        nudOldCost.Value = displayCost;
                    }
                    if (nudNewCost != null)
                    {
                        nudNewCost.DecimalPlaces = 4;
                        if (nudNewCost.Maximum < displayCost) nudNewCost.Maximum = displayCost + 1000000;
                        nudNewCost.Value = displayCost;
                    }

                    string purchaseUnitName = _largestUnitName;
                    string costUnitLabel = (_productUnits != null && _productUnits.Count > 1) ? $" ({purchaseUnitName})" : "";
                    
                    lblLayerInfo.ForeColor = Color.DarkGreen;
                    lblLayerInfo.Text = $"منتج: {layer.ProductName} | المتبقي: {BuildSmartQtyDisplay(layer.RemainingQty, _productUnits)} | تكلفة حالية{costUnitLabel}: {displayCost:N4}";

                    // تحميل أسعار البيع الحالية لأكبر وحدة
                    var prices = bll.GetProductPrices(layer.ProductID);

                    if (nudOldWholesaleOfWholesale != null) nudOldWholesaleOfWholesale.Value = 0;
                    if (nudOldWholesale != null) nudOldWholesale.Value = 0;
                    if (nudOldRetail != null) nudOldRetail.Value = 0;
                    if (nudWholesaleOfWholesale != null) nudWholesaleOfWholesale.Value = 0;
                    if (nudWholesale != null) nudWholesale.Value = 0;
                    if (nudRetail != null) nudRetail.Value = 0;

                    // نجلب أسعار أكبر وحدة تحديداً
                    int largestUnitId = (_productUnits != null && _productUnits.Count > 0) ? _productUnits[0].UnitID : 0;

                    foreach (var p in prices)
                    {
                        // إذا لم تكن هذه هي الوحدة الأكبر، نقوم بتحويل السعر إلى الوحدة الأكبر للعرض
                        decimal convertedPrice = p.SalePrice;
                        if (p.UnitID != largestUnitId && _largestUnitFactor > 0)
                        {
                            // نحتاج لمعامل تحويل هذه الوحدة
                            var currentUnit = _productUnits.Find(u => u.UnitID == p.UnitID);
                            if (currentUnit.Factor > 0)
                            {
                                // السعر للوحدة الأكبر = (السعر للوحدة الحالية / معاملها) * معامل الوحدة الأكبر
                                convertedPrice = Math.Round((p.SalePrice / currentUnit.Factor) * _largestUnitFactor, 4);
                            }
                        }

                        // إذا كان السعر المحول صفر وهناك قيمة سابقة مخزنة، لا نستبدلها بالصفر
                        if (convertedPrice <= 0) continue;

                        string cat = (p.CategoryNameArabic ?? "").Trim();
                        if (cat == "جملة الجملة")
                        {
                            if (nudOldWholesaleOfWholesale.Maximum < convertedPrice) nudOldWholesaleOfWholesale.Maximum = convertedPrice + 1000000;
                            if (nudWholesaleOfWholesale.Maximum < convertedPrice) nudWholesaleOfWholesale.Maximum = convertedPrice + 1000000;
                            nudOldWholesaleOfWholesale.Value = convertedPrice;
                            nudWholesaleOfWholesale.Value = convertedPrice;
                        }
                        else if (cat == "جملة")
                        {
                            if (nudOldWholesale.Maximum < convertedPrice) nudOldWholesale.Maximum = convertedPrice + 1000000;
                            if (nudWholesale.Maximum < convertedPrice) nudWholesale.Maximum = convertedPrice + 1000000;
                            nudOldWholesale.Value = convertedPrice;
                            nudWholesale.Value = convertedPrice;
                        }
                        else if (cat == "تجزئة" || string.IsNullOrEmpty(cat))
                        {
                            if (nudOldRetail.Maximum < convertedPrice) nudOldRetail.Maximum = convertedPrice + 1000000;
                            if (nudRetail.Maximum < convertedPrice) nudRetail.Maximum = convertedPrice + 1000000;
                            nudOldRetail.Value = convertedPrice;
                            nudRetail.Value = convertedPrice;
                        }
                    }

                    // تطبيق أسعار التجاوز (Overrides) إذا وجدت في الطبقة
                    if (layer.RPriceOverride > 0)
                    {
                        decimal rForLargest = Math.Round(layer.RPriceOverride * _largestUnitFactor, 4);
                        if (nudOldRetail.Maximum < rForLargest) nudOldRetail.Maximum = rForLargest + 1000000;
                        if (nudRetail.Maximum < rForLargest) nudRetail.Maximum = rForLargest + 1000000;
                        nudOldRetail.Value = rForLargest;
                        nudRetail.Value = rForLargest;
                    }
                    else if (layer.SalePriceOverride > 0)
                    {
                        decimal sForLargest = Math.Round(layer.SalePriceOverride * _largestUnitFactor, 4);
                        if (nudOldRetail.Maximum < sForLargest) nudOldRetail.Maximum = sForLargest + 1000000;
                        if (nudRetail.Maximum < sForLargest) nudRetail.Maximum = sForLargest + 1000000;
                        nudOldRetail.Value = sForLargest;
                        nudRetail.Value = sForLargest;
                    }

                    if (layer.WPriceOverride > 0)
                    {
                        decimal wForLargest = Math.Round(layer.WPriceOverride * _largestUnitFactor, 4);
                        if (nudOldWholesale.Maximum < wForLargest) nudOldWholesale.Maximum = wForLargest + 1000000;
                        if (nudWholesale.Maximum < wForLargest) nudWholesale.Maximum = wForLargest + 1000000;
                        nudOldWholesale.Value = wForLargest;
                        nudWholesale.Value = wForLargest;
                    }
                    if (layer.WWPriceOverride > 0)
                    {
                        decimal wwForLargest = Math.Round(layer.WWPriceOverride * _largestUnitFactor, 4);
                        if (nudOldWholesaleOfWholesale.Maximum < wwForLargest) nudOldWholesaleOfWholesale.Maximum = wwForLargest + 1000000;
                        if (nudWholesaleOfWholesale.Maximum < wwForLargest) nudWholesaleOfWholesale.Maximum = wwForLargest + 1000000;
                        nudOldWholesaleOfWholesale.Value = wwForLargest;
                        nudWholesaleOfWholesale.Value = wwForLargest;
                    }

                    if (_productUnits != null && _productUnits.Count > 1)
                    {
                        lblWholesaleOfWholesale.Text = $"جملة الجملة ({_largestUnitName}):";
                        lblWholesale.Text = $"جملة ({_largestUnitName}):";
                        lblRetail.Text = $"تجزئة ({_largestUnitName}):";
                    }
                    else
                    {
                        lblWholesaleOfWholesale.Text = "جملة الجملة:";
                        lblWholesale.Text = "جملة:";
                        lblRetail.Text = "تجزئة:";
                    }

                    if (lblNewCost != null) lblNewCost.Text = $"سعر الشراء الجديد ({purchaseUnitName}):";
                    if (lblOldCost != null) lblOldCost.Text = $"سعر الشراء الحالي ({purchaseUnitName}):";
                }
                else
                {
                    if (nudRemainingQty != null) nudRemainingQty.Value = 0;
                    if (nudOldCost != null) nudOldCost.Value = 0;
                    if (nudNewCost != null) nudNewCost.Value = 0;
                    lblLayerInfo.ForeColor = Color.Gray;
                    lblLayerInfo.Text = "اختر طبقة من الجدول لعرض التفاصيل";
                }
            }
            catch (Exception ex)
            {
                lblLayerInfo.ForeColor = Color.Red;
                lblLayerInfo.Text = "خطأ في تحميل تفاصيل الطبقة: " + ex.Message;
            }
            RefreshImpactLabels();
        }

        private void LoadProductUnits(int productId)
        {
            try
            {
                _productUnits = bll.GetProductUnits(productId);
                if (_productUnits != null && _productUnits.Count > 0)
                {
                    var largest = _productUnits[0];
                    _largestUnitFactor = largest.Factor;
                    _largestUnitName = largest.UnitName;
                }
                else
                {
                    _productUnits = new List<(int, string, decimal)>();
                    _largestUnitFactor = 1m;
                    _largestUnitName = "قطعة";
                }
            }
            catch
            {
                _productUnits = new List<(int, string, decimal)>();
                _largestUnitFactor = 1m;
                _largestUnitName = "قطعة";
            }
        }

        /// <summary>
        /// عند تغيير سعر بيع فئة معينة على أكبر وحدة، يُعرض ملخص الأسعار لجميع الوحدات.
        /// السعر المُدخل = سعر أكبر وحدة → يُحسب سعر كل وحدة = (سعر / معامل أكبر وحدة) × معامل الوحدة
        /// </summary>
        private void PropagateSalePrice(NumericUpDown sourceControl)
        {
            if (_isPropagating || _productUnits.Count <= 1 || _largestUnitFactor <= 0) return;
            _isPropagating = true;
            try
            {
                decimal largestPrice = sourceControl.Value;
                if (largestPrice <= 0) return;

                // سعر الوحدة الأساسية
                decimal pricePerBase = largestPrice / _largestUnitFactor;

                // بناء نص ملخص الأسعار لجميع الوحدات
                string catName = sourceControl == nudWholesaleOfWholesale ? "جملة الجملة"
                               : sourceControl == nudWholesale            ? "جملة"
                               :                                            "تجزئة";

                var sb = new System.Text.StringBuilder();
                sb.AppendLine($"أسعار {catName} بالوحدات:");
                foreach (var u in _productUnits)
                {
                    decimal unitPrice = Math.Round(pricePerBase * u.Factor, 4);
                    sb.AppendLine($"  {u.UnitName}: {unitPrice:N4}");
                }
                lblLayerInfo.Text = sb.ToString().TrimEnd();
                lblLayerInfo.ForeColor = Color.DarkBlue;
            }
            finally
            {
                _isPropagating = false;
            }
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            switch (keyData)
            {
                case Keys.Enter:
                    if (!(ActiveControl is DataGridView))
                    {
                        if (ActiveControl is NumericUpDown nud) nud.Select(0, nud.Text.Length);
                        SelectNextControl(ActiveControl, true, true, true, true);
                        return true;
                    }
                    break;
                case Keys.F9:
                    if (btnSaveDraft != null && btnSaveDraft.Enabled) btnSaveDraft.PerformClick();
                    return true;
                case Keys.F8:
                    if (btnApprove != null && btnApprove.Enabled) btnApprove.PerformClick();
                    return true;
                case Keys.F10:
                    if (btnPost != null && btnPost.Enabled) btnPost.PerformClick();
                    return true;
                case Keys.Escape:
                    if (btnClose != null && btnClose.Enabled) btnClose.PerformClick(); else this.Close();
                    return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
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
            if (btnSaveDraft != null && !btnSaveDraft.Text.Contains("(F9)")) btnSaveDraft.Text = "ترحيل (F9)";
            if (btnClose    != null && !btnClose.Text.Contains("(Esc)"))    btnClose.Text    += " (Esc)";
        }

        private void btnClose_Click(object sender, EventArgs e) => this.Close();

        private void BatchCostAdjustmentForm_Load(object sender, EventArgs e)
        {
            if (System.ComponentModel.LicenseManager.UsageMode == System.ComponentModel.LicenseUsageMode.Designtime)
                return;

            // إخفاء تبويب الموافقات (الترحيل سيكون تلقائي بعد الموافقة التلقائية)
            if (tabApproval != null) tabApproval.Parent = null;
            // تبويب الترحيل يبقى ظاهراً لمراجعة ما تم ترحيله أو ترحيل الموافقات المعلقة
            if (tabPost != null && tabPost.Parent == null) tabControl.TabPages.Add(tabPost);

            _isUpdating = true;
            try
            {
                FormSmartHelper.SetTabOrderRightToLeft(this);
                LoadSuppliers();
                LoadProductsInStock(null);
                LoadEditableLayers(null, null);
                LoadPosted();
            }
            finally
            {
                _isUpdating = false;
                UpdateLayerDetails();
            }
        }

        private void LoadSuppliers()
        {
            try
            {
                var list = bll.GetSuppliersWithStock();
                var items = new List<SupplierComboItem>();
                items.Add(new SupplierComboItem { SupplierID = null, SupplierName = "-- اختر الشركة --" });
                var autoSrc = new AutoCompleteStringCollection();
                if (list != null)
                    foreach (var s in list)
                    {
                        items.Add(new SupplierComboItem { SupplierID = s.SupplierID, SupplierName = s.SupplierName });
                        autoSrc.Add(s.SupplierName);
                    }
                cmbSupplier.DisplayMember = "SupplierName";
                cmbSupplier.ValueMember   = "SupplierID";
                cmbSupplier.DataSource    = items;
                if (cmbSupplier.Items.Count > 0) cmbSupplier.SelectedIndex = 0;
                // AutoComplete
                cmbSupplier.DropDownStyle = ComboBoxStyle.DropDown;
                cmbSupplier.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
                cmbSupplier.AutoCompleteSource = AutoCompleteSource.CustomSource;
                cmbSupplier.AutoCompleteCustomSource = autoSrc;
            }
            catch (Exception ex)
            {
                MessageBox.Show("خطأ في تحميل الشركات: " + ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadProductsInStock(int? supplierId = null)
        {
            try
            {
                var list = bll.GetProductsInStock(supplierId);
                var items = new List<ProductComboItem>();
                items.Add(new ProductComboItem { ProductID = null, ProductName = "-- اختر المنتج --" });
                var autoSrc = new AutoCompleteStringCollection();
                foreach (var p in list)
                {
                    items.Add(new ProductComboItem { ProductID = p.ProductID, ProductName = p.ProductName });
                    autoSrc.Add(p.ProductName);
                }
                int? currentId = GetSelectedProductId();
                cmbProduct.DisplayMember = "ProductName";
                cmbProduct.ValueMember   = "ProductID";
                cmbProduct.DataSource    = items;
                if (currentId.HasValue)
                    for (int i = 0; i < items.Count; i++)
                        if (items[i].ProductID == currentId.Value) { cmbProduct.SelectedIndex = i; break; }
                if (cmbProduct.SelectedIndex < 0 && cmbProduct.Items.Count > 0)
                    cmbProduct.SelectedIndex = 0;
                // AutoComplete
                cmbProduct.DropDownStyle = ComboBoxStyle.DropDown;
                cmbProduct.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
                cmbProduct.AutoCompleteSource = AutoCompleteSource.CustomSource;
                cmbProduct.AutoCompleteCustomSource = autoSrc;
            }
            catch (Exception ex)
            {
                MessageBox.Show("خطأ في تحميل المنتجات: " + ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private int? GetSelectedSupplierId()
        {
            if (cmbSupplier.SelectedItem is SupplierComboItem item)
                return item.SupplierID;
            return null;
        }

        private int? GetSelectedProductId()
        {
            if (cmbProduct.SelectedItem is ProductComboItem item)
                return item.ProductID;
            return null;
        }

        private string BuildSmartQtyDisplay(decimal qtyInBase, List<(int UnitID, string UnitName, decimal Factor)> units)
        { 
            if (qtyInBase <= 0) return "0";
            if (units == null || units.Count == 0) return $"{qtyInBase:N0}";
            var parts = new List<string>();
            decimal remaining = qtyInBase;
            foreach (var u in units)
            {
                if (u.Factor <= 0 || remaining < u.Factor) continue;
                int count = (int)(remaining / u.Factor);
                if (count > 0)
                {
                    parts.Add($"{count} {u.UnitName}");
                    remaining -= count * u.Factor;
                }
            }
            if (remaining > 0.001m) parts.Add($"{remaining:N2}");
            return parts.Count > 0 ? string.Join(" + ", parts) : $"{qtyInBase:N2}";
        }

        private void LoadEditableLayers(int? productId, int? supplierId = null)
        {
            try
            {
                layersBindingSource.DataSource = null;
                if (!productId.HasValue || !supplierId.HasValue)
                {
                    lblLayerInfo.ForeColor = Color.Gray;
                    lblLayerInfo.Text = "يرجى تحديد الشركة والمنتج معاً لعرض الطبقات المتاحة.";
                    return;
                }

                var list = bll.GetEditableLayers(productId, supplierId);
                if (list != null && list.Count > 0)
                {
                    var units = bll.GetProductUnits(productId.Value);
                    var dt = new DataTable();
                    dt.Columns.Add("LAYERID", typeof(int));
                    dt.Columns.Add("BATCHNUMBER", typeof(string));
                    dt.Columns.Add("STOCK_DISPLAY", typeof(string));
                    dt.Columns.Add("COST_DISPLAY", typeof(string));
                    dt.Columns.Add("LAYERDATE", typeof(DateTime));
                    dt.Columns.Add("EXPIRYDATE", typeof(DateTime));
                    dt.Columns.Add("ADJ_COUNT", typeof(int));
                    dt.Columns.Add("RAW_DATA", typeof(object));

                    foreach (var L in list)
                    {
                        var row = dt.NewRow();
                        row["LAYERID"] = L.LayerID;
                        row["BATCHNUMBER"] = L.BatchNumber;
                        row["STOCK_DISPLAY"] = BuildSmartQtyDisplay(L.RemainingQty, units);
                        decimal factor = (units != null && units.Count > 0) ? units[0].Factor : 1m;
                        row["COST_DISPLAY"] = (L.UnitCost * factor).ToString("N2");
                        row["LAYERDATE"] = L.LayerDate ?? (object)DBNull.Value;
                        row["EXPIRYDATE"] = L.ExpiryDate ?? (object)DBNull.Value;
                        row["ADJ_COUNT"] = L.AdjustmentCount;
                        row["RAW_DATA"] = L;
                        dt.Rows.Add(row);
                    }
                    dgvLayers.DataSource = dt;
                    if (dgvLayers.Columns["LAYERID"] != null) dgvLayers.Columns["LAYERID"].Visible = false;
                    if (dgvLayers.Columns["RAW_DATA"] != null) dgvLayers.Columns["RAW_DATA"].Visible = false;
                    dgvLayers.Columns["BATCHNUMBER"].HeaderText = "رقم الدفعة";
                    dgvLayers.Columns["STOCK_DISPLAY"].HeaderText = "المخزون";
                    dgvLayers.Columns["COST_DISPLAY"].HeaderText = "التكلفة (أكبر وحدة)";
                    dgvLayers.Columns["LAYERDATE"].HeaderText = "تاريخ الشراء";
                    dgvLayers.Columns["EXPIRYDATE"].HeaderText = "تاريخ الانتهاء";
                    dgvLayers.Columns["ADJ_COUNT"].HeaderText = "عدد التخفيضات";

                    lblLayerInfo.ForeColor = Color.DarkGreen;
                    lblLayerInfo.Text = $"تم العثور على {list.Count} طبقة قابلة للتعديل.";

                    if (dgvLayers.Rows.Count > 0)
                    {
                        _isUpdating = true;
                        dgvLayers.CurrentCell = dgvLayers.Rows[0].Cells.Cast<DataGridViewCell>().FirstOrDefault(c => c.Visible);
                        _isUpdating = false;
                        UpdateLayerDetails();
                    }
                }
                else
                {
                    lblLayerInfo.ForeColor = Color.Red;
                    lblLayerInfo.Text = "لا توجد طبقات قابلة للتعديل لهذه التصفية.";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("خطأ في تحميل الطبقات: " + ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private FifoLayerInfo GetSelectedLayer()
        {
            if (dgvLayers.CurrentRow != null && dgvLayers.CurrentRow.DataBoundItem is DataRowView drv)
            {
                return drv["RAW_DATA"] as FifoLayerInfo;
            }
            return null;
        }

        private void RefreshImpactLabels()
        {
            var layer = GetSelectedLayer();
            if (layer == null) { lblImpactInv.Text = "0.00"; lblImpactCogs.Text = "0.00"; return; }
            decimal factor = _largestUnitFactor > 0 ? _largestUnitFactor : 1m;
            decimal newCostBase = nudNewCost.Value > 0 ? Math.Round(nudNewCost.Value / factor, 4) : 0m;
            decimal diff = newCostBase - layer.UnitCost;
            decimal soldQty    = layer.Quantity - layer.RemainingQty;
            decimal invImpact  = Math.Round(layer.RemainingQty * diff, 4);
            decimal cogsImpact = Math.Round(soldQty            * diff, 4);
            lblImpactInv.Text  = invImpact.ToString("N4");
            lblImpactCogs.Text = cogsImpact.ToString("N4");
        }

        private void chkUpdateAllPrices_CheckedChanged(object sender, EventArgs e)
        {
            bool updateAll = chkUpdateAllPrices.Checked;
            if (pnlAllPrices != null) pnlAllPrices.Visible = updateAll;

            // تعطيل حقل سعر البيع الجديد عند تفعيل تعديل جميع الفئات
            
            
            // إخفاء حقل نطاق التطبيق نهائياً بناءً على الطلب الجديد (التعديل للدفعة فقط)
            if (cmbSalePriceScope != null) cmbSalePriceScope.Visible = false;
        }

        private void BtnSaveDraft_Click(object sender, EventArgs e)
        {
            if (_isUpdating) return;
            var layer = GetSelectedLayer();
            if (layer == null) { MessageBox.Show("اختر طبقة أولاً.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }

            _isUpdating = true;
            btnSaveDraft.Enabled = false;
            try
            {
                decimal factor = _largestUnitFactor > 0 ? _largestUnitFactor : 1m;
                decimal newCost = nudNewCost.Value > 0 ? Math.Round(nudNewCost.Value / factor, 4) : 0m;
                if (newCost < 0) { MessageBox.Show("التكلفة الجديدة غير صالحة.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }

                int? userId = SessionManager.CurrentUser?.UserID;
                decimal? newSalePrice = null, newWWPrice = null, newWPrice = null, newRPrice = null;
                string applyScope = "BatchOnly";
                if (chkUpdateAllPrices != null && chkUpdateAllPrices.Checked)
                {
                    if (nudWholesaleOfWholesale.Value > 0) newWWPrice = Math.Round(nudWholesaleOfWholesale.Value / factor, 4);
                    if (nudWholesale.Value > 0)            newWPrice  = Math.Round(nudWholesale.Value            / factor, 4);
                    if (nudRetail.Value > 0)               newRPrice  = Math.Round(nudRetail.Value               / factor, 4);
                    newSalePrice = newRPrice;
                    applyScope   = "All";
                }
                decimal oldSalePrice = nudOldRetail.Value > 0 ? Math.Round(nudOldRetail.Value / factor, 4) : 0;

                // 1. إنشاء المسودة مع تمرير رقم السند اليدوي
                int id = bll.CreateDraft(layer.LayerID, newCost, userId, newSalePrice, applyScope,
                                         newWWPrice, newWPrice, newRPrice, oldSalePrice, txtVoucherNumber.Text);

                // 2. الموافقة التلقائية مباشرة
                bll.Approve(id, userId);

                MessageBox.Show($"✅ تم حفظ التعديل بنجاح. رقم التعديل: {id}\nيرجى التوجه لتبويب 'الترحيل' لإتمام العملية.", "تم الحفظ", MessageBoxButtons.OK, MessageBoxIcon.Information);
                
                if (tabPost != null && tabPost.Parent == null) tabControl.TabPages.Add(tabPost);
                tabControl.SelectedTab = tabPost;
                
                LoadEditableLayers(GetSelectedProductId(), GetSelectedSupplierId());
                LoadApproved();
                LoadPosted();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                _isUpdating = false;
                btnSaveDraft.Enabled = true;
            }
        }

        private void BtnSubmitApproval_Click(object sender, EventArgs e)
        {
            int? adjId = GetSelectedAdjustmentIdFromGrid(dgvPending);
            if (!adjId.HasValue) { MessageBox.Show("اختر تعديلاً من القائمة (مسودة).", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            var adj = bll.GetById(adjId.Value);
            if (adj == null || adj.Status != "Draft") { MessageBox.Show("يُرسل للموافقة المسودات فقط. اختر صفاً بحالة مسودة.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            try
            {
                bll.SubmitForApproval(adjId.Value);
                MessageBox.Show("تم إرسال التعديل للموافقة.", "تم", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadPending();
                LoadApproved();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnApprove_Click(object sender, EventArgs e)
        {
            int? adjId = GetSelectedAdjustmentIdFromGrid(dgvPending);
            if (!adjId.HasValue) { MessageBox.Show("اختر تعديلاً من القائمة.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            var adj = bll.GetById(adjId.Value);
            if (adj?.Status != "PendingApproval") { MessageBox.Show("يُسمح بالموافقة فقط للتعديلات المعلقة (PendingApproval).", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            try
            {
                int? userId = SessionManager.CurrentUser?.UserID;
                bll.Approve(adjId.Value, userId);
                MessageBox.Show("تمت الموافقة على التعديل.", "تم", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadPending();
                LoadApproved();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnReject_Click(object sender, EventArgs e)
        {
            int? adjId = GetSelectedAdjustmentIdFromGrid(dgvPending);
            if (!adjId.HasValue) { MessageBox.Show("اختر تعديلاً من القائمة.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            var adj = bll.GetById(adjId.Value);
            if (adj?.Status != "PendingApproval") { MessageBox.Show("يُسمح بالرفض فقط للتعديلات المعلقة (PendingApproval).", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            if (MessageBox.Show("هل تريد رفض هذا التعديل؟", "تأكيد", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;
            try
            {
                bll.Reject(adjId.Value);
                MessageBox.Show("تم رفض التعديل.", "تم", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadPending();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnPost_Click(object sender, EventArgs e)
        {
            int? adjId = GetSelectedAdjustmentIdFromGrid(dgvApproved);
            if (!adjId.HasValue) { MessageBox.Show("اختر تعديلاً موافقاً عليه من القائمة.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            try
            {
                bll.Post(adjId.Value);
                MessageBox.Show("تم ترحيل التعديل بنجاح.", "تم", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadApproved();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private int? GetSelectedAdjustmentIdFromGrid(DataGridView dgv)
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
            {
                dt.Rows.Add(a.AdjustmentID, a.LayerID, a.OldCost, a.NewCost, a.InventoryImpact, a.CogsImpact, a.Status, a.CreatedAt);
            }
            dgvPending.DataSource = dt;
            if (dgvPending.Columns.Count >= 8)
            {
                dgvPending.Columns["ADJUSTMENTID"].HeaderText = "رقم التعديل";
                dgvPending.Columns["LAYERID"].HeaderText = "الطبقة";
                dgvPending.Columns["OLDCOST"].HeaderText = "تكلفة قديمة";
                dgvPending.Columns["NEWCOST"].HeaderText = "تكلفة جديدة";
                dgvPending.Columns["INVENTORYIMPACT"].HeaderText = "تأثير المخزون";
                dgvPending.Columns["COGSIMPACT"].HeaderText = "تأثير تكلفة المبيعات";
                dgvPending.Columns["STATUS"].HeaderText = "الحالة";
                dgvPending.Columns["CREATEDAT"].HeaderText = "تاريخ الإنشاء";
                AccountingFormatHelper.ApplyAccountingGridStyle(dgvPending, true);
            }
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
            {
                dt.Rows.Add(a.AdjustmentID, a.LayerID, a.OldCost, a.NewCost, a.InventoryImpact, a.CogsImpact, a.CreatedAt);
            }
            dgvApproved.DataSource = dt;
            if (dgvApproved.Columns.Count >= 7)
            {
                dgvApproved.Columns["ADJUSTMENTID"].HeaderText = "رقم التعديل";
                dgvApproved.Columns["LAYERID"].HeaderText = "الطبقة";
                dgvApproved.Columns["OLDCOST"].HeaderText = "تكلفة قديمة";
                dgvApproved.Columns["NEWCOST"].HeaderText = "تكلفة جديدة";
                dgvApproved.Columns["INVENTORYIMPACT"].HeaderText = "تأثير المخزون";
                dgvApproved.Columns["COGSIMPACT"].HeaderText = "تأثير تكلفة المبيعات";
                dgvApproved.Columns["CREATEDAT"].HeaderText = "تاريخ الإنشاء";
                AccountingFormatHelper.ApplyAccountingGridStyle(dgvApproved, true);
            }
        }

        private void LoadPosted()
        {
            var list = bll.GetByStatus("Posted");
            var dt = new System.Data.DataTable();
            dt.Columns.Add("ADJUSTMENTID", typeof(int));
            dt.Columns.Add("LAYERID", typeof(int));
            dt.Columns.Add("OLDCOST", typeof(decimal));
            dt.Columns.Add("NEWCOST", typeof(decimal));
            dt.Columns.Add("INVENTORYIMPACT", typeof(decimal));
            dt.Columns.Add("COGSIMPACT", typeof(decimal));
            dt.Columns.Add("TRANSACTIONID", typeof(int));
            dt.Columns.Add("CREATEDAT", typeof(DateTime));
            foreach (var a in list)
            {
                dt.Rows.Add(a.AdjustmentID, a.LayerID, a.OldCost, a.NewCost, a.InventoryImpact, a.CogsImpact, a.TransactionID ?? 0, a.CreatedAt);
            }
            dgvPosted.DataSource = dt;
            if (dgvPosted.Columns.Count >= 8)
            {
                dgvPosted.Columns["ADJUSTMENTID"].HeaderText = "رقم التعديل";
                dgvPosted.Columns["LAYERID"].HeaderText = "الطبقة";
                dgvPosted.Columns["OLDCOST"].HeaderText = "تكلفة قديمة";
                dgvPosted.Columns["NEWCOST"].HeaderText = "تكلفة جديدة";
                dgvPosted.Columns["INVENTORYIMPACT"].HeaderText = "تأثير المخزون";
                dgvPosted.Columns["COGSIMPACT"].HeaderText = "تأثير تكلفة المبيعات";
                dgvPosted.Columns["TRANSACTIONID"].HeaderText = "رقم القيد";
                dgvPosted.Columns["CREATEDAT"].HeaderText = "تاريخ الإنشاء";
                AccountingFormatHelper.ApplyAccountingGridStyle(dgvPosted, true);
            }
        }

        private void BtnReverse_Click(object sender, EventArgs e)
        {
            int? adjId = GetSelectedAdjustmentIdFromGrid(dgvPosted);
            if (!adjId.HasValue) { MessageBox.Show("اختر تعديلاً مُرحّلاً من القائمة.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            try
            {
                bll.Reverse(adjId.Value);
                MessageBox.Show("تم عكس التعديل بنجاح.", "تم", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadPosted();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private class SupplierComboItem
        {
            public int? SupplierID { get; set; }
            public string SupplierName { get; set; }
            public override string ToString() => SupplierName;
        }

        private class ProductComboItem
        {
            public int? ProductID { get; set; }
            public string ProductName { get; set; }
            public override string ToString() => ProductName;
        }

        private class ComboItem
        {
            public int Value { get; set; }
            public string Text { get; set; }
        }
    }
}
