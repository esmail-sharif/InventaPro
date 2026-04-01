using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using FirebirdSql.Data.FirebirdClient;
using InventaPro.BLL;
using InventaPro.DAL;
using InventaPro.Models;
using InventaPro.Helpers;

namespace InventaPro.Forms
{
    public partial class MarketDiscountForm : Form
    {
        private MarketDiscountBLL bll = new MarketDiscountBLL();
        private decimal maxInvoiceQty = 0m;
        private int? _selectedUnitId;
        private string _selectedUnitName;
        private decimal? _mirrorNewRetail, _mirrorNewWholesale, _mirrorNewWW;
        private decimal _baseOldSalePrice, _baseOldPurPrice, _baseNewSalePrice, _baseNewPurPrice;
        private List<UnitInfo> _currentProductUnits = new List<UnitInfo>();
        private bool _isUpdating = false;

        public MarketDiscountForm()
        {
            InitializeComponent();
            SetupEvents();
            UpdateHotkeyLabels();
        }

        private void SetupEvents()
        {
            cmbSupplier.SelectedIndexChanged += cmbSupplier_SelectedIndexChanged;
            
            nudQty.ValueChanged          += RecalcDiffs_Handler;
            nudNewSalePrice.ValueChanged += RecalcDiffs_Handler;
            nudNewPurPrice.ValueChanged  += RecalcDiffs_Handler;
            
            dgvInvoiceItems.CellClick += dgvInvoiceItems_CellClick;
            
            // تحديد القيمة عند الدخول للحقول الرقمية
            foreach (Control c in this.Controls)
                WireNumericSelectAll(c);

            WireSelectAll(this);
        }

        private void WireNumericSelectAll(Control root)
        {
            foreach (Control c in root.Controls)
            {
                if (c is NumericUpDown nud)
                {
                    nud.Enter += (s, e) => ((NumericUpDown)s).Select(0, ((NumericUpDown)s).Text.Length);
                    // SmartFormat: إخفاء الأصفار العشرية الزائدة
                    nud.DecimalPlaces = 4;
                    nud.ThousandsSeparator = true;
                }
                if (c.HasChildren) WireNumericSelectAll(c);
            }
        }

        private void cmbCustomer_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_isUpdating) return;
            LoadInvoicesForCustomer();
        }

        private void cmbInvoice_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_isUpdating) return;
            LoadInvoiceItems();
        }

        private void MarketDiscountForm_Load(object sender, EventArgs e)
        {
            LoadCustomers();
            LoadSuppliers();
        }

        private string BuildSmartQtyDisplay(decimal qtyInBase, List<UnitInfo> units)
        {
            if (qtyInBase <= 0) return "0";
            if (units == null || units.Count == 0) return AccountingFormatHelper.FormatAmount(qtyInBase);
            var parts = new List<string>();
            decimal remaining = qtyInBase;
            foreach (var u in units.OrderByDescending(x => x.Factor))
            {
                if (u.Factor <= 0 || remaining < u.Factor) continue;
                int count = (int)(remaining / u.Factor);
                if (count > 0) { parts.Add($"{count} {u.UnitName}"); remaining -= count * u.Factor; }
            }
            if (remaining > 0.001m) parts.Add(AccountingFormatHelper.FormatAmount(remaining));
            return parts.Count > 0 ? string.Join(" + ", parts) : AccountingFormatHelper.FormatAmount(qtyInBase);
        }

        private void LoadInvoiceItems()
        {
            try
            {
                dgvInvoiceItems.DataSource = null;
                var saleId = ParseSelectedSaleId();
                if (!saleId.HasValue) return;

                using (var conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    var allUnits = new Dictionary<int, List<UnitInfo>>();
                    using (var cmdU = new FbCommand("SELECT PRODUCTID, UNITID, UNITNAME, COALESCE(CONVERSIONFACTOR,1) FROM PRODUCTUNITS WHERE ISACTIVE=1", conn))
                    using (var rU = cmdU.ExecuteReader())
                    {
                        while (rU.Read())
                        {
                            int pid = rU.GetInt32(0);
                            if (!allUnits.ContainsKey(pid)) allUnits[pid] = new List<UnitInfo>();
                            allUnits[pid].Add(new UnitInfo { UnitID = rU.GetInt32(1), UnitName = rU.GetString(2), Factor = rU.GetDecimal(3) });
                        }
                    }

                    string sql = @"
                        SELECT 
                            sd.SALEDETAILID, sd.SALEID, sd.PRODUCTID, p.PRODUCTNAME AS PROD_NAME, pu.UNITNAME AS UNIT_NAME, sd.UNITID,
                            sd.QUANTITY AS ORIG_QTY, 
                            (SELECT COALESCE(SUM(ri.RETURNQUANTITY * COALESCE(pu_ret.CONVERSIONFACTOR, 1)), 0) / COALESCE(pu.CONVERSIONFACTOR, 1)
                             FROM SALERETURNITEMS ri 
                             LEFT JOIN PRODUCTUNITS pu_ret ON ri.UNITID = pu_ret.UNITID
                             WHERE ri.SALEDETAILID = sd.SALEDETAILID) AS RET_QTY,
                            0.0 AS PREV_DISC_QTY,
                            (sd.QUANTITY - (SELECT COALESCE(SUM(ri.RETURNQUANTITY * COALESCE(pu_ret.CONVERSIONFACTOR, 1)), 0) / COALESCE(pu.CONVERSIONFACTOR, 1)
                                            FROM SALERETURNITEMS ri 
                                            LEFT JOIN PRODUCTUNITS pu_ret ON ri.UNITID = pu_ret.UNITID
                                            WHERE ri.SALEDETAILID = sd.SALEDETAILID)) AS AVAIL_QTY,
                            sd.UNITPRICE AS ORIG_SALE, sd.UNITCOST AS ORIG_COST, 
                            CASE WHEN sd.MARKETDISCOUNTID IS NOT NULL THEN 1 ELSE 0 END AS IS_DISCOUNTED,
                            COALESCE(sd.ADJ_COUNT, 0) AS ADJ_COUNT, sd.BATCHNUMBER, sd.EXPIRYDATE, sd.LAYERID,
                            sd.PRICECATEGORYID, COALESCE(sd.MARKETDISCOUNTID, 0) AS MD_ID
                        FROM SALEDETAILS sd
                        INNER JOIN PRODUCTS p ON sd.PRODUCTID = p.PRODUCTID
                        INNER JOIN PRODUCTUNITS pu ON sd.UNITID = pu.UNITID
                        WHERE sd.SALEID = @SaleID
                          AND sd.QUANTITY > 0";

                    var cmd = new FbCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@SaleID", saleId.Value);
                    var dt = new DataTable();
                    new FbDataAdapter(cmd).Fill(dt);

                    dt.Columns.Add("QTY_STR", typeof(string));
                    dt.Columns.Add("RET_STR", typeof(string));
                    dt.Columns.Add("AVAIL_STR", typeof(string));
                    dt.Columns.Add("TYPE_DESC", typeof(string));

                    foreach (DataRow row in dt.Rows)
                    {
                        int pid = Convert.ToInt32(row["PRODUCTID"]);
                        var units = allUnits.ContainsKey(pid) ? allUnits[pid] : new List<UnitInfo>();
                        int uid = Convert.ToInt32(row["UNITID"]);
                        decimal factor = units.FirstOrDefault(u => u.UnitID == uid)?.Factor ?? 1;

                        row["QTY_STR"] = BuildSmartQtyDisplay(Convert.ToDecimal(row["ORIG_QTY"]) * factor, units);
                        row["RET_STR"] = BuildSmartQtyDisplay(Convert.ToDecimal(row["RET_QTY"]) * factor, units);
                        row["AVAIL_STR"] = BuildSmartQtyDisplay(Convert.ToDecimal(row["AVAIL_QTY"]) * factor, units);
                        
                        int adj = Convert.ToInt32(row["ADJ_COUNT"]);
                        bool isDiscounted = Convert.ToInt32(row["IS_DISCOUNTED"]) == 1;

                        // إذا كان السطر قادم من MARKETDISCOUNTS، فإن ADJ_COUNT يمثل الحالة الجديدة التي وصل إليها
                        // أما إذا كان من SALEDETAILS، فهو يمثل الحالة الأصلية للفاتورة
                        if (isDiscounted)
                        {
                            // هنا adj يمثل المرحلة التي وصل إليها (مثلاً 7)
                            // النوع يجب أن يصف الحالة السابقة (مخفض 6)
                            row["TYPE_DESC"] = adj <= 1 ? "مخفض" : $"مخفض {adj - 1}";
                            row["TYPE_DESC"] += " (سوق)";
                        }
                        else
                        {
                            row["TYPE_DESC"] = adj <= 0 ? "عادي" : (adj == 1 ? "مخفض" : $"مخفض {adj - 1}");
                        }
                    }

                    dgvInvoiceItems.DataSource = dt;
                    if (dgvInvoiceItems.Columns.Count > 0)
                    {
                        foreach (DataGridViewColumn col in dgvInvoiceItems.Columns) col.Visible = false;
                        dgvInvoiceItems.Columns["PROD_NAME"].Visible = true; dgvInvoiceItems.Columns["PROD_NAME"].HeaderText = "المنتج";
                        dgvInvoiceItems.Columns["TYPE_DESC"].Visible = true; dgvInvoiceItems.Columns["TYPE_DESC"].HeaderText = "النوع";
                        // دمج الكمية والوحدة
                        dgvInvoiceItems.Columns["UNIT_NAME"].Visible = false;
                        dgvInvoiceItems.Columns["QTY_STR"].Visible = true;
                        dgvInvoiceItems.Columns["QTY_STR"].HeaderText = "الكمية";
                        dgvInvoiceItems.Columns["QTY_STR"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                        dgvInvoiceItems.Columns["RET_STR"].Visible = true; dgvInvoiceItems.Columns["RET_STR"].HeaderText = "المرتجع";
                        dgvInvoiceItems.Columns["AVAIL_STR"].Visible = true; dgvInvoiceItems.Columns["AVAIL_STR"].HeaderText = "المتاح للخصم";
                        dgvInvoiceItems.Columns["BATCHNUMBER"].Visible = true; dgvInvoiceItems.Columns["BATCHNUMBER"].HeaderText = "رقم الدفعة";
                        dgvInvoiceItems.Columns["EXPIRYDATE"].Visible = true; dgvInvoiceItems.Columns["EXPIRYDATE"].HeaderText = "تاريخ الانتهاء";
                        dgvInvoiceItems.Columns["ADJ_COUNT"].Visible = true; dgvInvoiceItems.Columns["ADJ_COUNT"].HeaderText = "مرات التخفيض";
                        dgvInvoiceItems.Columns["ORIG_SALE"].Visible = true; dgvInvoiceItems.Columns["ORIG_SALE"].HeaderText = "سعر البيع الحالي";
                    }
                }
            }
            catch (Exception ex) { MessageBox.Show("خطأ في تحميل البنود: " + ex.Message); }
        }

        private void dgvInvoiceItems_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            try
            {
                var row = dgvInvoiceItems.Rows[e.RowIndex];
                int pid = Convert.ToInt32(row.Cells["PRODUCTID"].Value);
                int uid = row.Cells["UNITID"].Value != null ? Convert.ToInt32(row.Cells["UNITID"].Value) : 0;
                string batchNo = row.Cells["BATCHNUMBER"].Value?.ToString() ?? "";

                // جلب معامل تحويل الوحدة المسجلة في السطر المختار من الشبكة
                decimal rowFactor = 1;
                using (var conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    using (var cmd = new FbCommand("SELECT COALESCE(CONVERSIONFACTOR,1) FROM PRODUCTUNITS WHERE UNITID=@U", conn))
                    {
                        cmd.Parameters.AddWithValue("@U", uid);
                        object o = cmd.ExecuteScalar();
                        if (o != null && o != DBNull.Value) rowFactor = Convert.ToDecimal(o);
                    }
                }

                // تخزين الكمية المتاحة بالوحدة الأساسية (Base Unit)
                maxInvoiceQty = Convert.ToDecimal(row.Cells["AVAIL_QTY"].Value) * rowFactor;

                // تخزين الأسعار الأساسية (Base Prices)
                decimal rowSale = Convert.ToDecimal(row.Cells["ORIG_SALE"].Value);
                // ملاحظة: التكلفة (ORIG_COST) في SALEDETAILS تكون غالباً بالوحدة الأساسية (Base Unit Cost)
                decimal rowCost = (row.Cells["ORIG_COST"].Value != DBNull.Value ? Convert.ToDecimal(row.Cells["ORIG_COST"].Value) : 0);

                // سعر البيع (ORIG_SALE) في الفاتورة يكون عادةً لوحدة السطر المختارة
                _baseOldSalePrice = rowSale / (rowFactor > 0 ? rowFactor : 1);
                
                // التكلفة (ORIG_COST) تكون بالفعل بالوحدة الأساسية (Base) في SALEDETAILS
                _baseOldPurPrice = rowCost;
                
                // مبدئياً الأسعار الجديدة تساوي القديمة
                _baseNewSalePrice = _baseOldSalePrice;
                _baseNewPurPrice = _baseOldPurPrice;

                // تحميل الوحدات (سيقوم تلقائياً باستدعاء cmbUnit_SelectedIndexChanged)
                LoadUnitsForProduct(pid, uid);
                
                int sid = (cmbSupplier.SelectedItem as ComboItem)?.Value ?? 0;
                int layerId = row.Cells["LAYERID"].Value != DBNull.Value ? Convert.ToInt32(row.Cells["LAYERID"].Value) : 0;
                int currentAdj = row.Cells["ADJ_COUNT"].Value != DBNull.Value ? Convert.ToInt32(row.Cells["ADJ_COUNT"].Value) : 0;

                // جلب التعديل التسلسلي التالي من المخزن (BCA History)
                ApplySupplierDiscountPricingMirror(pid, sid, layerId, currentAdj + 1);
                
                // تحديث الواجهة يدوياً للتأكد من تطبيق الأسعار والكميات المحسوبة
                if (cmbUnit.SelectedItem is UnitInfo u2)
                {
                    UpdateUIForSelectedUnit(u2);
                }

                RecalcDiffs();
            }
            catch (Exception ex) { MessageBox.Show("خطأ في اختيار البند: " + ex.Message); }
        }

        private void LoadUnitsForProduct(int productId, int defaultUnitId)
        {
            try
            {
                cmbUnit.Items.Clear();
                _currentProductUnits.Clear();
                using (var conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    var cmd = new FbCommand("SELECT UNITID, UNITNAME, COALESCE(CONVERSIONFACTOR,1) FROM PRODUCTUNITS WHERE PRODUCTID=@P AND ISACTIVE=1 ORDER BY DISPLAYORDER", conn);
                    cmd.Parameters.AddWithValue("@P", productId);
                    using (var r = cmd.ExecuteReader())
                        while (r.Read())
                        {
                            var u = new UnitInfo { UnitID = r.GetInt32(0), UnitName = r.GetString(1), Factor = r.GetDecimal(2) };
                            cmbUnit.Items.Add(u);
                            _currentProductUnits.Add(u);
                            if (u.UnitID == defaultUnitId) cmbUnit.SelectedItem = u;
                        }
                }
                if (cmbUnit.SelectedIndex < 0 && cmbUnit.Items.Count > 0) cmbUnit.SelectedIndex = 0;
            }
            catch { }
        }

        private void UpdateUIForSelectedUnit(UnitInfo u)
        {
            _isUpdating = true;
            try
            {
                // تحديث تسمية الوحدة وعدد التخفيضات
                int rowAdjCount = 0;
                if (dgvInvoiceItems.CurrentRow != null && dgvInvoiceItems.CurrentRow.Cells["ADJ_COUNT"].Value != DBNull.Value)
                    rowAdjCount = Convert.ToInt32(dgvInvoiceItems.CurrentRow.Cells["ADJ_COUNT"].Value);

                lblSelectedUnit.Text = $"الوحدة: {u.UnitName} | مرات التخفيض: {rowAdjCount}";
                
                // تحديث الكمية المتاحة نصياً بالوحدة المختارة
                decimal scaledMax = maxInvoiceQty / (u.Factor > 0 ? u.Factor : 1);
                lblAvailQtyInfo.Text = $"المتاح: {Math.Round(scaledMax, 2)} {u.UnitName} ({BuildSmartQtyDisplay(maxInvoiceQty, _currentProductUnits)})";

                // تحديث الحد الأقصى للكمية المسموح بها في الحقل
                nudQty.Maximum = Math.Max(0, Math.Round(scaledMax, 4));

                // لا نغير الكمية المدخلة إذا كانت أكبر من الصفر (للسماح للمستخدم بإكمال الإدخال)
                // فقط نقترح الكمية الكاملة إذا كان الحقل صفراً
                if (nudQty.Value == 0)
                {
                    nudQty.Value = Math.Max(0, Math.Min(nudQty.Maximum, Math.Round(scaledMax, 2)));
                }

                // تحديث الأسعار في الحقول حسب معامل تحويل الوحدة المختارة
                nudOldSalePrice.Value = Math.Round(_baseOldSalePrice * u.Factor, 4);
                nudNewSalePrice.Value = Math.Round(_baseNewSalePrice * u.Factor, 4);
                nudOldPurPrice.Value = Math.Round(_baseOldPurPrice * u.Factor, 4);
                nudNewPurPrice.Value = Math.Round(_baseNewPurPrice * u.Factor, 4);
            }
            finally
            {
                _isUpdating = false;
            }
        }

        private void cmbUnit_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_isUpdating) return;
            if (cmbUnit.SelectedItem is UnitInfo u)
            {
                _selectedUnitId = u.UnitID;
                _selectedUnitName = u.UnitName;
                UpdateUIForSelectedUnit(u);
                RecalcDiffs();
            }
        }

        private void ApplySupplierDiscountPricingMirror(int productId, int supplierId, int layerId, int targetAdjustmentNumber)
        {
            _mirrorNewRetail = _mirrorNewWholesale = _mirrorNewWW = null;
            if (productId <= 0 || layerId <= 0) return;
            try
            {
                using (var conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    // البحث في سجل تعديلات تكلفة الدفعات عن التعديل الذي يطابق المرحلة التالية
                    string sql = @"
                        SELECT FIRST 1 
                            NEWCOST, NEW_SALE_PRICE, NEW_R_PRICE, NEW_W_PRICE, NEW_WW_PRICE,
                            ADJUSTMENT_NUMBER
                        FROM BATCHCOSTADJUSTMENTS 
                        WHERE LAYERID = @L AND ADJUSTMENT_NUMBER = @Adj AND STATUS = 'Posted'
                        ORDER BY ADJUSTMENTID DESC";

                    using (var cmd = new FbCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@L", layerId);
                        cmd.Parameters.AddWithValue("@Adj", targetAdjustmentNumber);

                        using (var r = cmd.ExecuteReader())
                        {
                            if (r.Read())
                            {
                                // الأسعار في سجلات التعديل دائماً بالوحدة الأساسية
                                _baseNewPurPrice = r.GetDecimal(0);
                                
                                decimal newSale = r.IsDBNull(1) ? 0 : r.GetDecimal(1);
                                if (newSale > 0) _baseNewSalePrice = newSale;

                                _mirrorNewRetail = r.IsDBNull(2) ? (decimal?)null : r.GetDecimal(2);
                                _mirrorNewWholesale = r.IsDBNull(3) ? (decimal?)null : r.GetDecimal(3);
                                _mirrorNewWW = r.IsDBNull(4) ? (decimal?)null : r.GetDecimal(4);

                                // تحديث الحقول للوحدة الحالية
                                decimal factor = (cmbUnit.SelectedItem as UnitInfo)?.Factor ?? 1;
                                nudNewPurPrice.Value = Math.Round(_baseNewPurPrice * factor, 4);
                                nudNewSalePrice.Value = Math.Round(_baseNewSalePrice * factor, 4);
                            }
                            else
                            {
                                // إذا لم يجد السجل المطلوب، نظهر تحذيراً ونبقي الأسعار كما هي
                                MessageBox.Show($"⚠️ تنبيه: لم يتم العثور على سجل تخفيض في المخزن لهذه الدفعة يطابق المرحلة رقم ({targetAdjustmentNumber}).\nيرجى التأكد من ترحيل تخفيض الدفعات أولاً.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            }
                        }
                    }
                }
            }
            catch { }
        }

        private void RecalcDiffs()
        {
            decimal qty = nudQty.Value;
            decimal suppDiff = (nudOldPurPrice.Value - nudNewPurPrice.Value) * qty;
            decimal custDiff = (nudOldSalePrice.Value - nudNewSalePrice.Value) * qty;
            lblSuppDiff.Text = AccountingFormatHelper.FormatAmount(suppDiff);
            lblCustDiff.Text = AccountingFormatHelper.FormatAmount(custDiff);
            nudAmount.Value = Math.Max(0, suppDiff);
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (dgvInvoiceItems.CurrentRow == null) { MessageBox.Show("اختر بنداً من الفاتورة أولاً."); return; }
            if (nudQty.Value <= 0) { MessageBox.Show("أدخل كمية صحيحة."); return; }
            if (cmbUnit.SelectedItem == null) { MessageBox.Show("اختر الوحدة."); return; }

            try
            {
                var row = dgvInvoiceItems.CurrentRow;
                var u = (UnitInfo)cmbUnit.SelectedItem;
                decimal factor = u.Factor > 0 ? u.Factor : 1;

                // تحويل كافة القيم إلى الوحدة الأساسية (Base Units) قبل الحفظ
                decimal baseQty = nudQty.Value * factor;

                // فحص الكمية المتاحة (بالوحدة الأساسية)
                if (baseQty > maxInvoiceQty + 0.0001m)
                {
                    string availStr = BuildSmartQtyDisplay(maxInvoiceQty, _currentProductUnits);
                    MessageBox.Show($"عذراً، الكمية المطلوبة للخصم ({nudQty.Value} {u.UnitName}) أكبر من الكمية المتاحة حالياً ({availStr}) بعد احتساب المرتجعات.", "خطأ في الكمية", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                decimal baseOldPur = nudOldPurPrice.Value / factor;
                decimal baseNewPur = nudNewPurPrice.Value / factor;
                decimal baseOldSale = nudOldSalePrice.Value / factor;
                decimal baseNewSale = nudNewSalePrice.Value / factor;
                decimal baseAmount = nudAmount.Value;

                // جلب معرف الوحدة الأساسية (Base Unit ID)
                int baseUnitId = u.UnitID;
                using (var conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    using (var cmdBase = new FbCommand("SELECT FIRST 1 UNITID FROM PRODUCTUNITS WHERE PRODUCTID=@P AND COALESCE(CONVERSIONFACTOR,1)=1", conn))
                    {
                        cmdBase.Parameters.AddWithValue("@P", Convert.ToInt32(row.Cells["PRODUCTID"].Value));
                        object o = cmdBase.ExecuteScalar();
                        if (o != null && o != DBNull.Value) baseUnitId = Convert.ToInt32(o);
                    }
                }

                // حساب رقم التخفيض الجديد ونوعه
                int currentAdjCount = Convert.ToInt32(row.Cells["ADJ_COUNT"].Value);
                int nextAdjNumber = currentAdjCount + 1;
                string newStockType = nextAdjNumber == 1 ? "عادي" : $"مخفض {nextAdjNumber - 1}";
                
                int existingMdId = row.Cells["MD_ID"].Value != DBNull.Value ? Convert.ToInt32(row.Cells["MD_ID"].Value) : 0;

                var md = new MarketDiscount
                {
                    MarketDiscountID = existingMdId,
                    CustomerID = (cmbCustomer.SelectedItem as ComboItem)?.Value ?? 0,
                    SupplierID = (cmbSupplier.SelectedItem as ComboItem)?.Value ?? 0,
                    ProductID = Convert.ToInt32(row.Cells["PRODUCTID"].Value),
                    Quantity = baseQty,
                    UnitID = baseUnitId, // الحفظ بالوحدة الأساسية كما هو مطلوب
                    SaleID = Convert.ToInt32(row.Cells["SALEID"].Value),
                    // Step 4 — ربط بـ SaleDetailID لدقة COGS
                    SaleDetailID = row.Cells["SALEDETAILID"] != null && row.Cells["SALEDETAILID"].Value != null && row.Cells["SALEDETAILID"].Value != DBNull.Value
                        ? (int?)Convert.ToInt32(row.Cells["SALEDETAILID"].Value) : null,
                    LayerID = row.Cells["LAYERID"].Value != DBNull.Value ? Convert.ToInt32(row.Cells["LAYERID"].Value) : 0,
                    PriceCategoryID = row.Cells["PRICECATEGORYID"].Value != DBNull.Value ? (int?)Convert.ToInt32(row.Cells["PRICECATEGORYID"].Value) : null,
                    
                    OldPurchasePrice = baseOldPur,
                    NewPurchasePrice = baseNewPur,
                    OldSalePrice = baseOldSale,
                    NewSalePrice = baseNewSale,
                    
                    CustomerDiscountAmount = (baseOldSale - baseNewSale) * baseQty,
                    SupplierDiscountAmount = (baseOldPur - baseNewPur) * baseQty,
                    Amount = baseAmount,
                    
                    NewWWPrice = _mirrorNewWW,
                    NewWPrice = _mirrorNewWholesale,
                    NewRPrice = _mirrorNewRetail,
                    CreatedBy = SessionManager.CurrentUser?.UserID,
                    Notes = txtNotes.Text,
                    
                    BatchNumber = row.Cells["BATCHNUMBER"].Value?.ToString(),
                    ExpiryDate = row.Cells["EXPIRYDATE"].Value != DBNull.Value ? (DateTime?)Convert.ToDateTime(row.Cells["EXPIRYDATE"].Value) : null,
                    StockType = newStockType,
                    AdjustmentNumber = nextAdjNumber
                };

                int id = bll.SaveMarketDiscount(md);

                MessageBox.Show($"✅ تم حفظ سند الخصم بنجاح.");
                LoadInvoiceItems();
                ClearDiscountInputs();
            }
            catch (Exception ex) { MessageBox.Show("خطأ أثناء الحفظ: " + ex.Message); }
        }

        private void ClearDiscountInputs() { nudQty.Value = 0; nudOldSalePrice.Value = 0; nudNewSalePrice.Value = 0; nudOldPurPrice.Value = 0; nudNewPurPrice.Value = 0; nudAmount.Value = 0; txtNotes.Clear(); }

        private void cmbSupplier_SelectedIndexChanged(object sender, EventArgs e) { LoadProducts(); LoadInvoicesForCustomer(); }
        private void RecalcDiffs_Handler(object sender, EventArgs e) => RecalcDiffs();
        private void btnClose_Click(object sender, EventArgs e) => this.Close();

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.Enter && !(ActiveControl is DataGridView))
            {
                // عند الوصول لـ NumericUpDown حدد القيمة
                if (ActiveControl is NumericUpDown nud) nud.Select(0, nud.Text.Length);
                SelectNextControl(ActiveControl, true, true, true, true);
                return true;
            }
            if (keyData == Keys.F9) { BtnSave_Click(null, null); return true; }
            if (keyData == Keys.Escape) { this.Close(); return true; }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        private void WireSelectAll(Control root)
        {
            foreach (Control c in root.Controls) { c.Enter += (s, e) => { if (s is TextBoxBase tb) tb.SelectAll(); else if (s is NumericUpDown nud) nud.Select(0, nud.Text.Length); }; if (c.HasChildren) WireSelectAll(c); }
        }

        private void UpdateHotkeyLabels()
        {
            if (btnSave != null && !btnSave.Text.Contains("(F9)")) btnSave.Text += " (F9)";
            if (btnClose != null && !btnClose.Text.Contains("(Esc)")) btnClose.Text += " (Esc)";
        }

        private void LoadCustomers()
        {
            cmbCustomer.Items.Clear();
            cmbCustomer.Items.Add(new ComboItem { Value = 0, Text = "-- اختر العميل --" });
            var autoSrc = new AutoCompleteStringCollection();
            using (var conn = DatabaseConnection.GetConnection())
            {
                conn.Open();
                var cmd = new FbCommand("SELECT CUSTOMERID, CUSTOMERNAME FROM CUSTOMERS WHERE ISACTIVE=1 ORDER BY CUSTOMERNAME", conn);
                using (var r = cmd.ExecuteReader())
                    while (r.Read())
                    {
                        var text = r.GetString(1);
                        cmbCustomer.Items.Add(new ComboItem { Value = r.GetInt32(0), Text = text });
                        autoSrc.Add(text);
                    }
            }
            cmbCustomer.SelectedIndex = 0;
            cmbCustomer.DropDownStyle = ComboBoxStyle.DropDown;
            cmbCustomer.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            cmbCustomer.AutoCompleteSource = AutoCompleteSource.CustomSource;
            cmbCustomer.AutoCompleteCustomSource = autoSrc;
        }

        private void LoadSuppliers()
        {
            cmbSupplier.Items.Clear();
            cmbSupplier.Items.Add(new ComboItem { Value = 0, Text = "-- اختر الشركة --" });
            var autoSrc = new AutoCompleteStringCollection();
            using (var conn = DatabaseConnection.GetConnection())
            {
                conn.Open();
                var cmd = new FbCommand("SELECT SUPPLIERID, SUPPLIERNAME FROM SUPPLIERS WHERE ISACTIVE=1 ORDER BY SUPPLIERNAME", conn);
                using (var r = cmd.ExecuteReader())
                    while (r.Read())
                    {
                        var text = r.GetString(1);
                        cmbSupplier.Items.Add(new ComboItem { Value = r.GetInt32(0), Text = text });
                        autoSrc.Add(text);
                    }
            }
            cmbSupplier.SelectedIndex = 0;
            cmbSupplier.DropDownStyle = ComboBoxStyle.DropDown;
            cmbSupplier.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            cmbSupplier.AutoCompleteSource = AutoCompleteSource.CustomSource;
            cmbSupplier.AutoCompleteCustomSource = autoSrc;
        }

        private void LoadProducts()
        {
            cmbProduct.Items.Clear();
            cmbProduct.Items.Add(new ComboItem { Value = 0, Text = "-- اختر المنتج --" });
            int sid = (cmbSupplier.SelectedItem as ComboItem)?.Value ?? 0;
            var autoSrc = new AutoCompleteStringCollection();
            using (var conn = DatabaseConnection.GetConnection())
            {
                conn.Open();
                string sql = "SELECT PRODUCTID, PRODUCTNAME FROM PRODUCTS WHERE ISACTIVE=1" + (sid > 0 ? " AND SUPPLIERID=@S" : "") + " ORDER BY PRODUCTNAME";
                var cmd = new FbCommand(sql, conn);
                if (sid > 0) cmd.Parameters.AddWithValue("@S", sid);
                using (var r = cmd.ExecuteReader())
                    while (r.Read())
                    {
                        var text = r.GetString(1);
                        cmbProduct.Items.Add(new ComboItem { Value = r.GetInt32(0), Text = text });
                        autoSrc.Add(text);
                    }
            }
            cmbProduct.SelectedIndex = 0;
            cmbProduct.DropDownStyle = ComboBoxStyle.DropDown;
            cmbProduct.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            cmbProduct.AutoCompleteSource = AutoCompleteSource.CustomSource;
            cmbProduct.AutoCompleteCustomSource = autoSrc;
        }

        private void LoadInvoicesForCustomer()
        {
            cmbInvoice.Items.Clear(); cmbInvoice.Items.Add("-- اختر الفاتورة --");
            if (!(cmbCustomer.SelectedItem is ComboItem itC) || itC.Value <= 0) { cmbInvoice.SelectedIndex = 0; cmbInvoice.Enabled = false; return; }
            int sid = (cmbSupplier.SelectedItem is ComboItem itS) ? itS.Value : 0;
            if (sid <= 0) { cmbInvoice.SelectedIndex = 0; cmbInvoice.Enabled = false; return; }
            cmbInvoice.Enabled = true;
            using (var conn = DatabaseConnection.GetConnection()) { conn.Open(); string sql = "SELECT SALEID, INVOICENUMBER FROM SALEINVOICES WHERE COALESCE(ISACTIVE,1)=1 AND CUSTOMERID=@C" + (sid > 0 ? " AND SUPPLIERID=@S" : "") + " ORDER BY INVOICEDATE DESC"; var cmd = new FbCommand(sql, conn); cmd.Parameters.AddWithValue("@C", itC.Value); if (sid > 0) cmd.Parameters.AddWithValue("@S", sid); using (var r = cmd.ExecuteReader()) while (r.Read()) cmbInvoice.Items.Add(r.GetInt32(0) + " - " + r.GetString(1)); }
            cmbInvoice.SelectedIndex = 0;
        }

        private int? ParseSelectedSaleId() { if (cmbInvoice.SelectedIndex <= 0) return null; string s = cmbInvoice.SelectedItem.ToString(); int idx = s.IndexOf(" - "); return (idx > 0 && int.TryParse(s.Substring(0, idx), out int id)) ? id : (int?)null; }

        private void DgvInvoiceItems_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || dgvInvoiceItems.Columns[e.ColumnIndex].Name != "TYPE_DESC") return;
            var row = dgvInvoiceItems.Rows[e.RowIndex];
            if (Convert.ToInt32(row.Cells["IS_DISCOUNTED"].Value) == 1) { e.CellStyle.BackColor = Color.LightBlue; e.CellStyle.ForeColor = Color.DarkBlue; }
        }

        private class UnitInfo { public int UnitID { get; set; } public string UnitName { get; set; } public decimal Factor { get; set; } public override string ToString() => UnitName; }
        private class ComboItem { public int Value { get; set; } public string Text { get; set; } public override string ToString() => Text; }
    }
}
