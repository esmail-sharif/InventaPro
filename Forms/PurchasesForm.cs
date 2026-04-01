using System;
using System.Linq;
using System.Drawing;
using System.Collections.Generic;
using System.Data;
using FirebirdSql.Data.FirebirdClient;
using System.Windows.Forms;
using InventaPro.BLL;
using InventaPro.DAL;
using InventaPro.Models;
using InventaPro.Helpers;

namespace InventaPro.Forms
{
    public partial class PurchasesForm : Form
    {
        private PurchaseBLL purchaseBLL = new PurchaseBLL();
        private ProductBLL productBLL = new ProductBLL();
        private List<PurchaseDetail> purchaseItems = new List<PurchaseDetail>();
        private int lastPurchaseID = 0;

        public PurchasesForm()
        {
            InitializeComponent();
            this.KeyPreview = true;
            
            // إخفاء زر إضافة شركة (سيتم إضافة الشركة عند الضغط على Enter)
            
            
            // إضافة event handlers
            cmbSupplier.KeyDown += cmbSupplier_KeyDown;
            cmbProduct.TextChanged += cmbProduct_TextChanged;
            cmbUnit.SelectedIndexChanged += cmbUnit_SelectedIndexChanged;

            // إخفاء حقل رقم الدفعة كما طلب المستخدم (تلقائي وغير مرئي)
            if (txtBatchNumber != null) txtBatchNumber.Visible = false;
            if (label9 != null) label9.Visible = false;
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            switch (keyData)
            {
                case Keys.F9:
                    btnSave.PerformClick();
                    return true;
                case Keys.F2:
                    btnNew.PerformClick();
                    return true;
                case Keys.F3:
                    btnAddItem.PerformClick();
                    return true;
                case Keys.Delete:
                    if (dgvItems.Focused && dgvItems.CurrentRow != null)
                    {
                        btnRemoveItem.PerformClick();
                        return true;
                    }
                    break;
                case Keys.F1:
                    if (cmbProduct.Enabled) cmbProduct.Focus();
                    return true;
                case Keys.F5:
                    UpdateTotals();
                    return true;
                case Keys.F12:
                    if (lastPurchaseID > 0) PrintInvoice();
                    return true;
                case Keys.Escape:
                    this.Close();
                    return true;
                case Keys.F10:
                    dtpProductionDate.Checked = false;
                    dtpExpiryDate.Checked = false;
                    return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        private void PurchasesForm_Load(object sender, EventArgs e)
        {
            // ToolTips للأزرار
            ToolTip tt = new ToolTip();
            tt.SetToolTip(btnSave, "حفظ فاتورة الشراء (F9)");
            tt.SetToolTip(btnNew, "فاتورة جديدة (F2)");
            tt.SetToolTip(btnAddItem, "إضافة الصنف للقائمة (F3)");
            tt.SetToolTip(btnRemoveItem, "حذف الصنف المحدد (Del)");

            LoadSuppliers();
            LoadProducts();  // سيُعطّل cmbProduct لأنه لا توجد شركة محددة بعد
            LoadUnits();
            txtInvoiceNumber.Text = purchaseBLL.GenerateInvoiceNumber();
            dtpInvoiceDate.Value = DateTime.Now;

            // فواتير التوريد دائماً آجل — تثبيت نوع الدفع وإخفاء حقل المدفوع
            cmbPaymentType.SelectedItem = "آجل";
            cmbPaymentType.Enabled = false;
            nudPaid.Value = 0;
            nudPaid.Enabled = false;
            nudPaid.Visible = false;
            // إخفاء تسمية "المدفوع" إن وُجدت
            var paidLabel = label11;
            if (paidLabel != null) paidLabel.Visible = false;

            UpdateTotals();

            // ── التنقل بـ Enter: الشركة → رقم فاتورة الشركة → التاريخ → المنتج → الوحدة → الكمية → تاريخ الإنتاج → تاريخ الانتهاء → إضافة → المنتج
            cmbSupplier.KeyDown += (s, ev) =>
            {
                if (ev.KeyCode == Keys.Enter)
                { ev.SuppressKeyPress = true; txtSupplierInvoiceNumber.Focus(); txtSupplierInvoiceNumber.SelectAll(); }
            };
            txtSupplierInvoiceNumber.KeyDown += (s, ev) =>
            {
                if (ev.KeyCode == Keys.Enter)
                { ev.SuppressKeyPress = true; dtpInvoiceDate.Focus(); }
            };
            dtpInvoiceDate.KeyDown += (s, ev) =>
            {
                if (ev.KeyCode == Keys.Enter)
                { ev.SuppressKeyPress = true; if (cmbProduct.Enabled) cmbProduct.Focus(); }
            };
            cmbProduct.KeyDown += (s, ev) =>
            {
                if (ev.KeyCode == Keys.Enter)
                { ev.SuppressKeyPress = true; cmbUnit.Focus(); }
            };
            cmbUnit.KeyDown += (s, ev) =>
            {
                if (ev.KeyCode == Keys.Enter)
                { ev.SuppressKeyPress = true; nudQuantity.Focus(); nudQuantity.Select(0, nudQuantity.Text.Length); }
            };
            nudQuantity.KeyDown += (s, ev) =>
            {
                if (ev.KeyCode == Keys.Enter)
                { ev.SuppressKeyPress = true; dtpProductionDate.Focus(); }
            };
            // تحديد القيمة عند الدخول لحقل الكمية
            nudQuantity.Enter += (s, ev) => nudQuantity.Select(0, nudQuantity.Text.Length);
            nudUnitPrice.Enter += (s, ev) => nudUnitPrice.Select(0, nudUnitPrice.Text.Length);

            dtpProductionDate.KeyDown += (s, ev) =>
            {
                if (ev.KeyCode == Keys.Enter)
                { ev.SuppressKeyPress = true; dtpExpiryDate.Focus(); }
            };
            dtpExpiryDate.KeyDown += (s, ev) =>
            {
                if (ev.KeyCode == Keys.Enter)
                {
                    ev.SuppressKeyPress = true;
                    if (nudUnitPrice.Value == 0) { nudUnitPrice.Focus(); nudUnitPrice.Select(0, nudUnitPrice.Text.Length); }
                    else { btnAddItem.PerformClick(); }
                }
            };
            nudUnitPrice.KeyDown += (s, ev) =>
            {
                if (ev.KeyCode == Keys.Enter)
                { ev.SuppressKeyPress = true; btnAddItem.PerformClick(); }
            };

            // ── تنسيق NumericUpDown: أرقام إنجليزية بدون منازل عشرية إلا عند الحاجة ──
            ApplyNumericFormatting();
            dtpExpiryDate.KeyDown += (s, ev) => { if (ev.KeyCode == Keys.Enter) { ev.SuppressKeyPress = true; if (nudUnitPrice.Value == 0) nudUnitPrice.Focus(); else btnAddItem.PerformClick(); cmbProduct.Focus(); } };
            nudUnitPrice.KeyDown += (s, ev) => { if (ev.KeyCode == Keys.Enter) { ev.SuppressKeyPress = true; btnAddItem.PerformClick(); } };

            FormSmartHelper.SetTabOrderRightToLeft(this);
            UpdateHotkeyLabels();
        }

        private void UpdateHotkeyLabels()
        {
            try
            {
                if (btnSave != null && btnSave.Text != null && !btnSave.Text.Contains("(F9)")) btnSave.Text += " (F9)";
                if (btnNew != null && btnNew.Text != null && !btnNew.Text.Contains("(F2)")) btnNew.Text += " (F2)";
                if (btnAddItem != null && btnAddItem.Text != null && !btnAddItem.Text.Contains("(F3)")) btnAddItem.Text += " (F3)";
                if (btnRemoveItem != null && btnRemoveItem.Text != null && !btnRemoveItem.Text.Contains("(Del)")) btnRemoveItem.Text += " (Del)";
            }
            catch { }
        }

        private void LoadUnits()
        {
            // سيتم تحميل الوحدات عند اختيار المنتج
            cmbUnit.DataSource = null;
            cmbUnit.Items.Clear();
            cmbUnit.SelectedIndex = -1;
        }

        private void LoadUnitsForProduct(int productID)
        {
            try
            {
                using (var conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    // تحميل الوحدات الموحدة لجميع المنتجات: كرتون وباكت
                    string query = @"SELECT UnitID, UnitName 
                                    FROM ProductUnits 
                                    WHERE ProductID = @ProductID AND IsActive = 1 
                                    ORDER BY DisplayOrder, UnitName";
                    var cmd = new FbCommand(query, conn);
                    cmd.Parameters.AddWithValue("@ProductID", productID);

                    var adapter = new FbDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    cmbUnit.DataSource = dt;
                    cmbUnit.DisplayMember = "UnitName";
                    cmbUnit.ValueMember = "UnitID";
                    cmbUnit.SelectedIndex = -1;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في تحميل الوحدات: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadSuppliers()
        {
            try
            {
                productBLL.ClearProductsCache();
                var suppliers = purchaseBLL.GetAllSuppliers();
                cmbSupplier.DataSource    = suppliers;
                cmbSupplier.DisplayMember = "SupplierName";
                cmbSupplier.ValueMember   = "SupplierID";
                cmbSupplier.SelectedIndex = -1;

                // AutoComplete
                cmbSupplier.AutoCompleteMode   = AutoCompleteMode.None;
                cmbSupplier.DropDownStyle       = ComboBoxStyle.DropDown;
                cmbSupplier.AutoCompleteMode   = AutoCompleteMode.SuggestAppend;
                cmbSupplier.AutoCompleteSource = AutoCompleteSource.ListItems;

                // ربط حدث التغيير لإعادة تحميل المنتجات
                cmbSupplier.SelectedIndexChanged -= cmbSupplier_SelectedIndexChanged;
                cmbSupplier.SelectedIndexChanged += cmbSupplier_SelectedIndexChanged;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في تحميل الشركات: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadProducts()
        {
            try
            {
                productBLL.ClearProductsCache();
                var allProducts = productBLL.GetAllProductsWithStock();

                // قراءة supplierId من SelectedItem مباشرة (أكثر موثوقية مع DropDown)
                int supplierId = 0;
                if (cmbSupplier.SelectedItem is Supplier selectedSupplier)
                    supplierId = selectedSupplier.SupplierID;
                else if (cmbSupplier.SelectedValue != null)
                    int.TryParse(cmbSupplier.SelectedValue.ToString(), out supplierId);

                bool hasSupplier = supplierId > 0;

                var products = hasSupplier
                    ? allProducts.Where(p => p.SupplierID == supplierId).ToList()
                    : new List<Product>();

                cmbProduct.DataSource    = hasSupplier ? (object)products : null;
                cmbProduct.DisplayMember = "ProductName";
                cmbProduct.ValueMember   = "ProductID";
                cmbProduct.SelectedIndex = -1;
                cmbProduct.Enabled       = hasSupplier;
                cmbProduct.BackColor     = hasSupplier
                    ? System.Drawing.SystemColors.Window
                    : System.Drawing.Color.FromArgb(240, 240, 240);

                if (!hasSupplier)
                {
                    cmbProduct.Text = "اختر الشركة أولاً";
                    return;
                }

                cmbProduct.AutoCompleteMode   = AutoCompleteMode.None;
                cmbProduct.DropDownStyle       = ComboBoxStyle.DropDown;
                cmbProduct.AutoCompleteMode   = AutoCompleteMode.SuggestAppend;
                cmbProduct.AutoCompleteSource = AutoCompleteSource.ListItems;
                cmbProduct.Text = "";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في تحميل المنتجات: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void cmbProduct_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbProduct.SelectedIndex >= 0 && cmbProduct.SelectedValue != null)
            {
                try
                {
                    int productID = Convert.ToInt32(cmbProduct.SelectedValue);
                    
                    // عرض رصيد المخزون اللحظي
                    var products = cmbProduct.DataSource as List<Product>;
                    var product = products?.FirstOrDefault(p => p.ProductID == productID);
                    if (product != null && lblStock != null)
                    {
                        lblStock.Text = $"المخزون: {product.CurrentStock:N2}";
                        lblStock.ForeColor = product.CurrentStock <= product.MinimumStock ? Color.Red : Color.DarkGreen;
                    }

                    // تحميل الوحدات الخاصة بهذا المنتج
                    LoadUnitsForProduct(productID);
                    
                    // عرض آخر سعر شراء للمنتج
                    ShowLastPurchasePrice(productID);
                }
                catch { }
            }
        }
        
        private void ShowLastPurchasePrice(int productId)
        {
            try
            {
                decimal lastPrice = GetLastPurchasePrice(productId);
                if (lastPrice > 0)
                {
                    lblLastPrice.Text = $"آخر سعر شراء: {lastPrice:N2}";
                    lblLastPrice.ForeColor = System.Drawing.Color.Green;
                    lblLastPrice.Visible = true;
                    
                    // اقتراح السعر السابق
                    nudUnitPrice.Value = lastPrice;
                }
                else
                {
                    lblLastPrice.Text = "لا يوجد سعر شراء سابق";
                    lblLastPrice.ForeColor = System.Drawing.Color.Gray;
                    lblLastPrice.Visible = true;
                }
            }
            catch (Exception ex)
            {
                lblLastPrice.Text = $"خطأ: {ex.Message}";
                lblLastPrice.ForeColor = System.Drawing.Color.Red;
                lblLastPrice.Visible = true;
            }
        }
        
        private decimal GetLastPurchasePrice(int productId)
        {
            try
            {
                using (var conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    string query = @"
                        SELECT PD.UnitPrice
                        FROM PurchaseDetails PD
                        INNER JOIN Purchases P ON PD.PurchaseID = P.PurchaseID
                        WHERE PD.ProductID = @ProductID
                        ORDER BY P.InvoiceDate DESC, P.PurchaseID DESC
                        FIRST 1";
                    
                    var cmd = new FbCommand(query, conn);
                    cmd.Parameters.AddWithValue("@ProductID", productId);
                    
                    object result = cmd.ExecuteScalar();
                    if (result != null && result != DBNull.Value)
                    {
                        return Convert.ToDecimal(result);
                    }
                }
            }
            catch
            {
                // في حالة الخطأ، نرجع 0
            }
            
            return 0;
        }

        private void cmbUnit_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbUnit.SelectedIndex >= 0 && cmbProduct.SelectedIndex >= 0 
                && cmbUnit.SelectedValue != null && cmbProduct.SelectedValue != null)
            {
                try
                {
                    int productID = Convert.ToInt32(cmbProduct.SelectedValue);
                    int unitID = Convert.ToInt32(cmbUnit.SelectedValue);
                    
                    // جلب سعر الشراء من جدول PRODUCTUNITPRICES
                    decimal purchasePrice = GetUnitPurchasePrice(productID, unitID);
                    
                    if (purchasePrice > 0)
                    {
                        nudUnitPrice.Value = purchasePrice;
                        lblLastPrice.Text = $"سعر الشراء: {purchasePrice:N2}";
                        lblLastPrice.ForeColor = System.Drawing.Color.Green;
                        lblLastPrice.Visible = true;
                    }
                    else
                    {
                        // إذا لم يكن هناك سعر محدد، جلب آخر سعر شراء
                        decimal lastPrice = GetLastPurchasePriceForUnit(productID, unitID);
                        if (lastPrice > 0)
                        {
                            nudUnitPrice.Value = lastPrice;
                            lblLastPrice.Text = $"آخر سعر شراء: {lastPrice:N2}";
                            lblLastPrice.ForeColor = System.Drawing.Color.Blue;
                            lblLastPrice.Visible = true;
                        }
                        else
                        {
                            // لا يوجد سعر، نترك الحقل فارغاً
                            nudUnitPrice.Value = 0;
                            lblLastPrice.Text = "لا يوجد سعر شراء محدد";
                            lblLastPrice.ForeColor = System.Drawing.Color.Gray;
                            lblLastPrice.Visible = true;
                        }
                    }
                }
                catch (Exception ex)
                {
                    lblLastPrice.Text = $"خطأ: {ex.Message}";
                    lblLastPrice.ForeColor = System.Drawing.Color.Red;
                    lblLastPrice.Visible = true;
                }
            }
        }
        
        private decimal GetUnitPurchasePrice(int productID, int unitID)
        {
            try
            {
                using (var conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    // جلب سعر الشراء من أي فئة سعر (نأخذ أول واحد)
                    string query = @"
                        SELECT FIRST 1 PURCHASEPRICE
                        FROM PRODUCTUNITPRICES
                        WHERE PRODUCTID = @ProductID 
                          AND UNITID = @UnitID 
                          AND ISACTIVE = 1
                        ORDER BY PRICECATEGORYID";
                    
                    var cmd = new FbCommand(query, conn);
                    cmd.Parameters.AddWithValue("@ProductID", productID);
                    cmd.Parameters.AddWithValue("@UnitID", unitID);
                    
                    var result = cmd.ExecuteScalar();
                    if (result != null && result != DBNull.Value)
                    {
                        return Convert.ToDecimal(result);
                    }
                }
            }
            catch (Exception ex)
            {
                // عرض الخطأ للمساعدة في التشخيص
                lblLastPrice.Text = $"خطأ في جلب السعر: {ex.Message}";
                lblLastPrice.ForeColor = System.Drawing.Color.Red;
                lblLastPrice.Visible = true;
            }
            
            return 0;
        }
        
        private decimal GetLastPurchasePriceForUnit(int productID, int unitID)
        {
            try
            {
                using (var conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    string query = @"
                        SELECT PD.UNITPRICE
                        FROM PURCHASEDETAILS PD
                        INNER JOIN PURCHASES P ON PD.PURCHASEID = P.PURCHASEID
                        WHERE PD.PRODUCTID = @ProductID 
                          AND PD.UNITID = @UnitID
                        ORDER BY P.INVOICEDATE DESC, P.PURCHASEID DESC
                        FIRST 1";
                    
                    var cmd = new FbCommand(query, conn);
                    cmd.Parameters.AddWithValue("@ProductID", productID);
                    cmd.Parameters.AddWithValue("@UnitID", unitID);
                    
                    var result = cmd.ExecuteScalar();
                    if (result != null && result != DBNull.Value)
                    {
                        return Convert.ToDecimal(result);
                    }
                }
            }
            catch { }
            
            return 0;
        }

        private void btnAddItem_Click(object sender, EventArgs e)
        {
            try
            {
                if (cmbProduct.SelectedIndex < 0)
                {
                    MessageBox.Show("الرجاء اختيار منتج", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (cmbUnit.SelectedIndex < 0)
                {
                    MessageBox.Show("الرجاء اختيار الوحدة", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (nudQuantity.Value <= 0)
                {
                    MessageBox.Show("الرجاء إدخال الكمية", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (nudUnitPrice.Value <= 0)
                {
                    MessageBox.Show("الرجاء إدخال سعر الوحدة", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                Product product = (Product)cmbProduct.SelectedItem;
                string unitName = cmbUnit.Text;

                var existingItem = purchaseItems.Find(x => x.ProductID == product.ProductID && x.UnitID == Convert.ToInt32(cmbUnit.SelectedValue));
                if (existingItem != null)
                {
                    existingItem.Quantity += nudQuantity.Value;
                    existingItem.TotalPrice = existingItem.Quantity * existingItem.UnitPrice;
                }
                else
                {
                    PurchaseDetail item = new PurchaseDetail
                    {
                        ProductID = product.ProductID,
                        ProductName = $"{product.ProductName} ({unitName})",
                        Quantity = nudQuantity.Value,
                        UnitPrice = nudUnitPrice.Value,
                        TotalPrice = nudQuantity.Value * nudUnitPrice.Value,
                        ProductionDate = dtpProductionDate.Checked ? dtpProductionDate.Value : (DateTime?)null,
                        ExpiryDate = dtpExpiryDate.Checked ? dtpExpiryDate.Value : (DateTime?)null,
                        BatchNumber = txtBatchNumber.Text.Trim(),
                        UnitID = Convert.ToInt32(cmbUnit.SelectedValue)
                    };
                    purchaseItems.Add(item);
                }

                RefreshGrid();
                UpdateTotals();
                ClearItemForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnRemoveItem_Click(object sender, EventArgs e)
        {
            if (dgvItems.SelectedRows.Count > 0)
            {
                int index = dgvItems.SelectedRows[0].Index;
                purchaseItems.RemoveAt(index);
                RefreshGrid();
                UpdateTotals();
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (cmbSupplier.SelectedIndex < 0)
                {
                    MessageBox.Show("الرجاء اختيار الشركة", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (purchaseItems.Count == 0)
                {
                    MessageBox.Show("الرجاء إضافة منتجات للفاتورة", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                PurchaseInvoice purchase = new PurchaseInvoice
                {
                    SupplierID = Convert.ToInt32(cmbSupplier.SelectedValue),
                    InvoiceNumber = txtInvoiceNumber.Text,
                    SupplierInvoiceNumber = txtSupplierInvoiceNumber.Text.Trim(),
                    InvoiceDate = dtpInvoiceDate.Value,
                    TotalAmount = nudTotal.Value,
                    PaidAmount = 0,          // دائماً آجل — لا دفع فوري
                    PaymentType = "آجل",     // دائماً آجل
                    Notes = txtNotes.Text.Trim(),
                    CreatedBy = SessionManager.CurrentUser.UserID
                };

                int purchaseId = purchaseBLL.CreatePurchase(purchase, purchaseItems);
                lastPurchaseID = purchaseId;

                        // إنشاء قيد محاسبي للشراء (آجل دائماً)
                        try
                        {
                            AccountingBLL accountingBLL = new AccountingBLL();
                            accountingBLL.PostPurchaseTransaction(
                                purchaseId,
                                txtInvoiceNumber.Text,
                                nudTotal.Value,
                                0,
                                "آجل",
                                purchase.SupplierID,
                                transactionDate: dtpInvoiceDate.Value
                            );
                        }
                        catch (Exception accEx)
                        {
                            System.Diagnostics.Debug.WriteLine($"فشل إنشاء القيد المحاسبي: {accEx.Message}");
                        }

                        UIHelper.ShowToast(this, $"تم حفظ فاتورة الشراء بنجاح رقم: {txtInvoiceNumber.Text} ✅");

                        // عرض خيار الطباعة
                        DialogResult printResult = MessageBox.Show("هل تريد طباعة الفاتورة؟", "طباعة", 
                            MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                        if (printResult == DialogResult.Yes)
                        {
                            PrintInvoice();
                        }

                        // عرض خيار طباعة سند الصرف إذا تم إنشاؤه
                       

                        ClearAll();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"خطأ: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }


        private void btnNew_Click(object sender, EventArgs e)
        {
            ClearAll();
        }

        private void RefreshGrid()
        {
            dgvItems.DataSource = null;
            dgvItems.DataSource = purchaseItems;
            
            if (dgvItems.Columns.Count > 0)
            {
                GridHelper.ApplyStyle(dgvItems);
                GridHelper.SetColumn(dgvItems, "PurchaseDetailID", "", visible: false);
                GridHelper.SetColumn(dgvItems, "PurchaseID",       "", visible: false);
                GridHelper.SetColumn(dgvItems, "ProductID",        "", visible: false);
                GridHelper.SetColumn(dgvItems, "ProductionDate",   "", visible: false);
                GridHelper.SetColumn(dgvItems, "ExpiryDate",       "", visible: false);
                GridHelper.SetColumn(dgvItems, "BatchNumber",      "", visible: false);
                GridHelper.SetColumn(dgvItems, "ProductName", "المنتج",   200);
                GridHelper.SetColumn(dgvItems, "Quantity",    "الكمية",    90, align: DataGridViewContentAlignment.MiddleCenter);
                GridHelper.SetColumn(dgvItems, "UnitPrice",   "السعر",    110);
                GridHelper.SetColumn(dgvItems, "TotalPrice",  "الإجمالي", 120);
                GridHelper.ApplySmartFormat(dgvItems, "Quantity", "UnitPrice", "TotalPrice");
            }
        }

        private void UpdateTotals()
        {
            decimal total = 0;
            foreach (var item in purchaseItems)
            {
                total += item.TotalPrice;
            }
            
            nudTotal.Value = total;
            decimal remaining = total - nudPaid.Value;
            lblRemaining.Text = $"المتبقي: {remaining:N2}";
        }

        private void nudPaid_ValueChanged(object sender, EventArgs e)
        {
            UpdateTotals();
        }

        private void ClearItemForm()
        {
            cmbProduct.SelectedIndex = -1;
            cmbUnit.SelectedIndex = -1;
            nudQuantity.Value = 1;
            nudUnitPrice.Value = 0;
            dtpProductionDate.Checked = false;
            dtpExpiryDate.Checked = false;
            txtBatchNumber.Clear();
            // العودة لحقل المنتج بعد الإضافة
            if (cmbProduct.Enabled) cmbProduct.Focus();
        }

        /// <summary>
        /// تطبيق تنسيق الأرقام: إنجليزية، بدون منازل عشرية إلا عند الحاجة، تحديد عند الدخول.
        /// </summary>
        private void ApplyNumericFormatting()
        {
            var culture = AccountingFormatHelper.DisplayCulture;

            // nudQuantity: أرقام صحيحة فقط
            nudQuantity.DecimalPlaces     = 0;
            nudQuantity.ThousandsSeparator = false;

            // nudUnitPrice: منزلتان عند الحاجة
            nudUnitPrice.DecimalPlaces     = 2;
            nudUnitPrice.ThousandsSeparator = true;

            // nudTotal, nudPaid: عرض فقط
            nudTotal.DecimalPlaces     = 2;
            nudTotal.ThousandsSeparator = true;

            // تطبيق Culture الإنجليزي على DateTimePicker
            foreach (Control c in this.Controls)
                FormSmartHelper.ApplyEnglishCulture(c);
        }

        private void ClearAll()
        {
            purchaseItems.Clear();
            RefreshGrid();
            txtInvoiceNumber.Text = purchaseBLL.GenerateInvoiceNumber();
            txtSupplierInvoiceNumber.Clear();
            dtpInvoiceDate.Value = DateTime.Now;
            cmbSupplier.SelectedIndex = -1;
            cmbPaymentType.SelectedItem = "آجل";
            nudPaid.Value = 0;
            txtNotes.Clear();
            ClearItemForm();
            UpdateTotals();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnAddSupplier_Click(object sender, EventArgs e)
        {
            try
            {
                using (var addForm = new AddSupplierForm())
                {
                    if (addForm.ShowDialog() == DialogResult.OK)
                    {
                        try
                        {
                            int supplierId = purchaseBLL.AddSupplier(addForm.SupplierName, addForm.Phone, addForm.Address);
                            MessageBox.Show("تم إضافة الشركة بنجاح", "نجح", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            LoadSuppliers();
                            cmbSupplier.SelectedValue = supplierId;
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show($"خطأ: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAddProduct_Click(object sender, EventArgs e)
        {
            try
            {
                // فتح نموذج إضافة منتج جديد
                var addProductForm = new SimpleProductForm();
                if (addProductForm.ShowDialog() == DialogResult.OK)
                {
                    // إعادة تحميل المنتجات
                    LoadProducts();
                    
                    // اختيار المنتج المضاف حديثاً
                    if (addProductForm.ProductID > 0)
                    {
                        cmbProduct.SelectedValue = addProductForm.ProductID;
                    }
                }
                LoadProducts();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            LoadProducts();
        }

        // دوال جديدة للتعامل مع AutoComplete والبحث بالباركود
        
        private void cmbSupplier_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                string supplierName = cmbSupplier.Text.Trim();
                
                // التحقق من وجود الشركة
                if (cmbSupplier.SelectedIndex == -1 && !string.IsNullOrWhiteSpace(supplierName))
                {
                    // الشركة غير موجودة، عرض رسالة
                    var result = MessageBox.Show(
                        $"الشركة '{supplierName}' غير موجودة.\nهل تريد إضافتها إلى القائمة؟",
                        "إضافة شركة جديدة",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Question);
                    
                    if (result == DialogResult.Yes)
                    {
                        AddNewSupplier(supplierName);
                    }
                }
                
                e.Handled = true;
                e.SuppressKeyPress = true;
            }
        }
        
        private void AddNewSupplier(string supplierName)
        {
            try
            {
                using (var addForm = new AddSupplierForm(supplierName))
                {
                    if (addForm.ShowDialog() == DialogResult.OK)
                    {
                        try
                        {
                            int supplierId = purchaseBLL.AddSupplier(addForm.SupplierName, addForm.Phone, addForm.Address);
                            MessageBox.Show("تم إضافة الشركة بنجاح", "نجح", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            LoadSuppliers();
                            cmbSupplier.SelectedValue = supplierId;
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show($"خطأ: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        
        private void cmbProduct_TextChanged(object sender, EventArgs e)
        {
            // البحث بالاسم أو الباركود
            string searchText = cmbProduct.Text.Trim();
            if (string.IsNullOrWhiteSpace(searchText) || searchText.Length < 2) return;

            // إذا كان البحث باركود (رقم طويل)
            if (searchText.Length >= 5 && long.TryParse(searchText, out _))
            {
                var product = SearchProductByBarcode(searchText);
                if (product != null)
                {
                    cmbProduct.SelectedValue = product.ProductID;
                    nudQuantity.Focus();
                }
            }
        }
        
        private dynamic SearchProductByBarcode(string barcode)
        {
            try
            {
                using (var conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    
                    // البحث في جدول المنتجات
                    string query = @"
                        SELECT p.PRODUCTID, p.PRODUCTNAME
                        FROM PRODUCTS p
                        WHERE p.BARCODE = @Barcode AND p.ISACTIVE = 1
                        FIRST 1";
                    
                    using (var cmd = new FbCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Barcode", barcode);
                        
                        using (var reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                return new
                                {
                                    ProductID = reader.GetInt32(0),
                                    ProductName = reader.GetString(1)
                                };
                            }
                        }
                    }
                    
                    // البحث في جدول الباركودات
                    query = @"
                        SELECT p.PRODUCTID, p.PRODUCTNAME
                        FROM PRODUCTBARCODES pb
                        INNER JOIN PRODUCTS p ON pb.PRODUCTID = p.PRODUCTID
                        WHERE pb.BARCODE = @Barcode AND pb.ISACTIVE = 1 AND p.ISACTIVE = 1
                        FIRST 1";
                    
                    using (var cmd = new FbCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Barcode", barcode);
                        
                        using (var reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                return new
                                {
                                    ProductID = reader.GetInt32(0),
                                    ProductName = reader.GetString(1)
                                };
                            }
                        }
                    }
                }
            }
            catch { }
            
            return null;
        }

        private void PrintInvoice()
        {
            if (lastPurchaseID > 0)
            {
                try
                {
                    Helpers.InvoicePrinter printer = new Helpers.InvoicePrinter();
                    printer.PrintPurchaseInvoice(lastPurchaseID);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"خطأ في الطباعة: {ex.Message}", "خطأ", 
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("لا توجد فاتورة للطباعة", "تنبيه", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void PrintPaymentVoucher(int voucherID)
        {
            try
            {
                Helpers.VoucherPrinter printer = new Helpers.VoucherPrinter();
                printer.PrintPaymentVoucher(voucherID);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في طباعة سند الصرف: {ex.Message}", "خطأ", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void lblLastPrice_Click(object sender, EventArgs e)
        {

        }

        private void cmbSupplier_SelectedIndexChanged(object sender, EventArgs e)
        {
            // تحميل المنتجات عند كل تغيير في الشركة
            LoadProducts();
            if (cmbProduct.Enabled) cmbProduct.Focus();
        }
    }
}
