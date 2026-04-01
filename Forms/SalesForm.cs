using System;
using System.Linq;
using System.Drawing;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using FirebirdSql.Data.FirebirdClient;
using System.Windows.Forms;
using InventaPro.BLL;
using InventaPro.DAL;
using InventaPro.Models;
using InventaPro.Helpers;

namespace InventaPro.Forms
{
    public partial class SalesForm : Form
    {
        private SaleBLL saleBLL = new SaleBLL();
        private ProductBLL productBLL = new ProductBLL();
        private BindingList<SaleDetail> saleItems = new BindingList<SaleDetail>();
        private BindingSource saleItemsBindingSource = new BindingSource();
        private List<Product> allProducts = new List<Product>();
        private int selectedSupplierId = 0;
        private int lastSaleID = 0;
        
        public SalesForm()
        {
            InitializeComponent();
            this.KeyPreview = true;
            
            // ربط مصدر البيانات بالقائمة
            saleItemsBindingSource.DataSource = saleItems;
            InitializeItemsGrid();
            
            InitializeCustomerBalanceLabel();
            InitializeConsumeSourceCombo();
            WireSelectAll(this);
            UpdateHotkeyLabels();
        }

        private void InitializeItemsGrid()
        {
            dgvItems.AutoGenerateColumns = false;
            dgvItems.Columns.Clear();

            dgvItems.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "ProductName", HeaderText = "المنتج", Width = 250, ReadOnly = true });
            
            var expiryCol = new DataGridViewTextBoxColumn 
            { 
                Name = "ExpiryDate",
                DataPropertyName = "ExpiryDateDisplay", 
                HeaderText = "تاريخ الانتهاء", 
                Width = 100, 
                ReadOnly = true 
            };
            dgvItems.Columns.Add(expiryCol);

            dgvItems.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Quantity", HeaderText = "الكمية", Width = 80, ReadOnly = true, DefaultCellStyle = new DataGridViewCellStyle { Format = AccountingFormatHelper.SmartFormat } });
            dgvItems.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "UnitPrice", HeaderText = "السعر", Width = 100, ReadOnly = true, DefaultCellStyle = new DataGridViewCellStyle { Format = AccountingFormatHelper.SmartFormat } });
            dgvItems.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "TotalPrice", HeaderText = "الإجمالي", Width = 120, ReadOnly = true, DefaultCellStyle = new DataGridViewCellStyle { Format = AccountingFormatHelper.SmartFormat } });
            dgvItems.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "PriceCategoryName", HeaderText = "فئة السعر", Width = 120, ReadOnly = true });

            dgvItems.DataSource = saleItemsBindingSource;
            dgvItems.ReadOnly = false;
        }

        private void InitializeConsumeSourceCombo()
        {
            if (cmbConsumeSource == null) return;

            // إضافة العناصر المطلوبة لعمل المنطق البرمجي (حتى لو كانت القائمة مخفية)
            cmbConsumeSource.Items.Clear();
            cmbConsumeSource.Items.Add("تلقائي"); // Index 0
            cmbConsumeSource.Items.Add("مخفض");   // Index 1
            cmbConsumeSource.Items.Add("عادي");    // Index 2
            // إضافة درجات تخفيض إضافية لضمان عدم حدوث خطأ عند وجود مستويات تخفيض متعددة
            for (int i = 1; i <= 20; i++) cmbConsumeSource.Items.Add($"مخفض {i}");

            cmbConsumeSource.Visible = false;
            // محاولة إخفاء التسمية المرافقة (Label) إذا كانت موجودة (افتراضاً اسمها lblConsumeSource)
            var parent = cmbConsumeSource.Parent;
            if (parent != null)
            {
                foreach (Control ctrl in parent.Controls)
                {
                    if (ctrl is Label && (ctrl.Text.Contains("مصدر") || ctrl.Text.Contains("النوع")))
                    {
                        ctrl.Visible = false;
                    }
                }
            }
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            switch (keyData)
            {
                case Keys.F1:
                    if (cmbProduct.Enabled) cmbProduct.Focus();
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
                    else
                    {
                        btnRemoveItem.PerformClick();
                        return true;
                    }
                case Keys.F5:
                    UpdateTotals();
                    return true;
                case Keys.F9:
                    btnSave.PerformClick();
                    return true;
                case Keys.F12:
                    if (lastSaleID > 0) PrintInvoice();
                    return true;
                case Keys.Escape:
                    this.Close();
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
            if (btnSave != null && btnSave.Text != null && !btnSave.Text.Contains("(F9)")) btnSave.Text += " (F9)";
            if (btnNew != null && btnNew.Text != null && !btnNew.Text.Contains("(F2)")) btnNew.Text += " (F2)";
            if (btnAddItem != null && btnAddItem.Text != null && !btnAddItem.Text.Contains("(F3)")) btnAddItem.Text += " (F3)";
            if (btnRemoveItem != null && btnRemoveItem.Text != null && !btnRemoveItem.Text.Contains("(Del)")) btnRemoveItem.Text += " (Del)";
        }

        private void InitializeCustomerBalanceLabel()
        {
            if (lblCustomerBalance == null) return;
            cmbCustomer.SelectedIndexChanged += UpdateCustomerBalance;
            cmbCustomer.TextChanged += UpdateCustomerBalance;
        }
        
        private void UpdateCustomerBalance(object sender, EventArgs e)
        {
            try
            {
                if (cmbCustomer.SelectedValue != null && int.TryParse(cmbCustomer.SelectedValue.ToString(), out int customerId) && customerId > 0)
                {
                    // حساب مديونية العميل (المبيعات - المدفوع - خصم السوق)
                    decimal totalSales = 0;
                    decimal totalPaid = 0;
                    decimal marketDiscount = 0;
                    
                    using (var conn = DatabaseConnection.GetConnection())
                    {
                        conn.Open();
                        
                        string salesQuery = @"SELECT COALESCE(SUM(TotalAmount), 0) FROM SaleInvoices WHERE CustomerID = @CustomerID";
                        using (var cmd = new FbCommand(salesQuery, conn))
                        {
                            cmd.Parameters.AddWithValue("@CustomerID", customerId);
                            totalSales = Convert.ToDecimal(cmd.ExecuteScalar());
                        }
                        
                        string paidQuery = @"SELECT COALESCE(SUM(PaidAmount), 0) FROM SaleInvoices WHERE CustomerID = @CustomerID";
                        using (var cmd = new FbCommand(paidQuery, conn))
                        {
                            cmd.Parameters.AddWithValue("@CustomerID", customerId);
                            totalPaid = Convert.ToDecimal(cmd.ExecuteScalar());
                        }

                        marketDiscount = new InventaPro.DAL.MarketDiscountDAL().GetTotalAmountByCustomer(customerId, conn);
                    }
                    
                    decimal balance = totalSales - totalPaid - marketDiscount;
                    
                    if (balance > 0)
                    {
                        lblCustomerBalance.Text = $"المديونية: {balance:N0}";
                        lblCustomerBalance.ForeColor = System.Drawing.Color.Red;
                    }
                    else if (balance < 0)
                    {
                        lblCustomerBalance.Text = $"رصيد دائن: {Math.Abs(balance):N0}";
                        lblCustomerBalance.ForeColor = System.Drawing.Color.Green;
                    }
                    else
                    {
                        lblCustomerBalance.Text = "الرصيد: متوازن";
                        lblCustomerBalance.ForeColor = System.Drawing.Color.Blue;
                    }
                }
                else
                {
                    lblCustomerBalance.Text = "الرصيد: -";
                    lblCustomerBalance.ForeColor = System.Drawing.Color.Gray;
                }
                UpdateProductSelectionState();
            }
            catch
            {
                lblCustomerBalance.Text = "الرصيد: -";
                lblCustomerBalance.ForeColor = System.Drawing.Color.Gray;
                UpdateProductSelectionState();
            }
        }

        private void UpdateProductSelectionState()
        {
            try
            {
                bool isCompanySelected = selectedSupplierId > 0;
                bool isCustomerSelected = cmbCustomer.SelectedValue != null && 
                                        int.TryParse(cmbCustomer.SelectedValue.ToString(), out int customerId) && 
                                        customerId > 0;

                bool canSelectProduct = isCompanySelected && isCustomerSelected;

                cmbProduct.Enabled = canSelectProduct;
                cmbUnit.Enabled = canSelectProduct;
                cmbPriceCategory.Enabled = canSelectProduct;
                nudQuantity.Enabled = canSelectProduct;
                nudUnitPrice.Enabled = canSelectProduct;
                btnAddItem.Enabled = canSelectProduct;

                // تنبيه نصي إذا لم يتم الاختيار
                if (!canSelectProduct)
                {
                    if (!isCompanySelected && !isCustomerSelected)
                        lblCustomerBalance.Text = "يرجى اختيار الشركة والعميل أولاً";
                    else if (!isCompanySelected)
                        lblCustomerBalance.Text = "يرجى اختيار الشركة أولاً";
                    else if (!isCustomerSelected)
                        lblCustomerBalance.Text = "يرجى اختيار العميل أولاً";
                        
                    lblCustomerBalance.ForeColor = System.Drawing.Color.OrangeRed;
                }
            }
            catch { }
        }

        private void SalesForm_Load(object sender, EventArgs e)
        {
            // ToolTips للأزرار
            ToolTip tt = new ToolTip();
            tt.SetToolTip(btnSave, "حفظ الفاتورة الحالية (F9)");
            tt.SetToolTip(btnNew, "فاتورة جديدة (F2)");
            tt.SetToolTip(btnAddItem, "إضافة المنتج للقائمة (F3)");
            tt.SetToolTip(btnRemoveItem, "حذف السطر المحدد (Del)");

            LoadSuppliers();
            LoadCustomers();
            LoadProducts();
            LoadUnits();
            // لا نحمل فئات الأسعار هنا - سيتم تحميلها عند اختيار المنتج
            LoadPaymentTerms();
            txtInvoiceNumber.Text = "اختر الشركة أولاً";
            dtpInvoiceDate.Value = DateTime.Now;
            UpdateTotals();

            // ── التنقل بـ Enter: الشركة → العميل → التاريخ → المنتج → نوع البيع → الوحدة → الكمية → إضافة → المنتج
            cmbSupplier.KeyDown += (s, ev) =>
            {
                if (ev.KeyCode == Keys.Enter)
                { ev.SuppressKeyPress = true; cmbCustomer.Focus(); }
            };
            cmbCustomer.KeyDown += (s, ev) =>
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
                { ev.SuppressKeyPress = true; if (cmbPriceCategory.Enabled) cmbPriceCategory.Focus(); }
            };
            cmbPriceCategory.KeyDown += (s, ev) =>
            {
                if (ev.KeyCode == Keys.Enter)
                { ev.SuppressKeyPress = true; if (cmbUnit.Enabled) cmbUnit.Focus(); }
            };
            cmbUnit.KeyDown += (s, ev) =>
            {
                if (ev.KeyCode == Keys.Enter)
                { ev.SuppressKeyPress = true; nudQuantity.Focus(); nudQuantity.Select(0, nudQuantity.Text.Length); }
            };
            nudQuantity.KeyDown += (s, ev) =>
            {
                if (ev.KeyCode == Keys.Enter)
                {
                    ev.SuppressKeyPress = true;
                    btnAddItem.PerformClick();
                }
            };
            // تحديد القيمة عند الدخول
            nudQuantity.Enter  += (s, ev) => nudQuantity.Select(0, nudQuantity.Text.Length);
            nudUnitPrice.Enter += (s, ev) => nudUnitPrice.Select(0, nudUnitPrice.Text.Length);
            nudDiscount.Enter  += (s, ev) => nudDiscount.Select(0, nudDiscount.Text.Length);

            // ── تنسيق الأرقام: إنجليزية، بدون منازل عشرية إلا عند الحاجة ──
            ApplySalesNumericFormatting();
            
            lab.Visible = false;
            // إضافة زر لإضافة عميل جديد فقط
            AddQuickAddButtons();
            FormSmartHelper.SetTabOrderRightToLeft(this);
            UpdateProductSelectionState();
        }

        private void LoadSuppliers()
        {
            try
            {
                if (cmbSupplier == null) return;
                var suppliers = new SupplierDAL().GetAllSuppliers() ?? new List<Supplier>();
                suppliers.Insert(0, new Supplier { SupplierID = 0, SupplierName = "اختر الشركة" });
                cmbSupplier.DataSource    = suppliers;
                cmbSupplier.DisplayMember = "SupplierName";
                cmbSupplier.ValueMember   = "SupplierID";
                cmbSupplier.SelectedIndex = 0;
                // AutoComplete للشركة
                cmbSupplier.AutoCompleteMode   = AutoCompleteMode.None;
                cmbSupplier.DropDownStyle       = ComboBoxStyle.DropDown;
                cmbSupplier.AutoCompleteMode   = AutoCompleteMode.SuggestAppend;
                cmbSupplier.AutoCompleteSource = AutoCompleteSource.ListItems;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في تحميل الشركات: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void cmbSupplier_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                selectedSupplierId = cmbSupplier?.SelectedValue != null ? Convert.ToInt32(cmbSupplier.SelectedValue) : 0;
            }
            catch
            {
                selectedSupplierId = 0;
            }

            saleItems.Clear();
            RefreshGrid();
            UpdateTotals();
            LoadProducts();
            txtInvoiceNumber.Text = selectedSupplierId > 0 ? "سيُولد عند الحفظ" : "اختر الشركة أولاً";
            ClearItemForm();
            UpdateProductSelectionState();
        }

        private void LoadPaymentTerms()
        {
            try
            {
                PaymentTermsDAL paymentTermsDAL = new PaymentTermsDAL();
                var terms = paymentTermsDAL.GetAllPaymentTerms();
                
                // إضافة شروط ال)
                // سيتم استخدامه عند اختيار نوع الدفع "آجل"
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"خطأ في تحميل شروط الدفع: {ex.Message}");
            }
        }

        private void AddQuickAddButtons()
        {
            try
            {
                // إخفاء زر إضافة عميل (الوظيفة منقولة إلى Enter)
                // إضافة معالج Enter لحقل العميل
                cmbCustomer.KeyDown += CmbCustomer_KeyDown;
            }
            catch
            {
                // في حالة فشل إضافة الأزرار، نتجاهل الخطأ
            }
        }
        
        private void CmbCustomer_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                
                // التحقق من أن النص المدخل ليس موجوداً في القائمة
                string customerName = cmbCustomer.Text.Trim();
                
                if (string.IsNullOrWhiteSpace(customerName) || customerName == "نقدي")
                {
                    return;
                }
                
                // البحث عن العميل في القائمة
                bool found = false;
                foreach (var item in cmbCustomer.Items)
                {
                    if (item is Customer customer && customer.CustomerName.Equals(customerName, StringComparison.OrdinalIgnoreCase))
                    {
                        found = true;
                        break;
                    }
                }
                
                if (!found)
                {
                    // عرض رسالة تأكيد
                    DialogResult result = MessageBox.Show(
                        $"العميل '{customerName}' غير موجود.\n\nهل تريد إضافته إلى قائمة العملاء؟",
                        "إضافة عميل جديد",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Question);
                    
                    if (result == DialogResult.Yes)
                    {
                        btnAddCustomer_Click(sender, e);
                    }
                }
            }
        }

        private void LoadUnits()
        {
            // إيقاف الأحداث مؤقتاً
            cmbUnit.SelectedIndexChanged -= cmbUnit_SelectedIndexChanged;
            
            // سيتم تحميل الوحدات عند اختيار المنتج
            cmbUnit.DataSource = null;
            cmbUnit.Items.Clear();
            cmbUnit.SelectedIndex = -1;
            
            // إعادة تفعيل الأحداث
            cmbUnit.SelectedIndexChanged += cmbUnit_SelectedIndexChanged;
        }

        private void LoadUnitsForProduct(int productID)
        {
            try
            {
                // إيقاف الأحداث مؤقتاً أثناء التحميل
                cmbUnit.SelectedIndexChanged -= cmbUnit_SelectedIndexChanged;
                
                using (var conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    // تحميل الوحدات مرتبة حسب DisplayOrder (أكبر وحدة أولاً)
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
                    
                    // السماح بالكتابة للاختيار بالأرقام (إضافة مرة واحدة فقط)
                    if (cmbUnit.DropDownStyle != ComboBoxStyle.DropDown)
                    {
                        cmbUnit.DropDownStyle = ComboBoxStyle.DropDown;
                        cmbUnit.KeyPress -= CmbUnit_KeyPress; // إزالة أولاً لتجنب التكرار
                        cmbUnit.KeyPress += CmbUnit_KeyPress;
                    }
                }
                
                // إعادة تفعيل الأحداث
                cmbUnit.SelectedIndexChanged += cmbUnit_SelectedIndexChanged;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في تحميل الوحدات: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                // إعادة تفعيل الأحداث حتى في حالة الخطأ
                cmbUnit.SelectedIndexChanged += cmbUnit_SelectedIndexChanged;
            }
        }
        
        private void CmbUnit_KeyPress(object sender, KeyPressEventArgs e)
        {
            // السماح بالاختيار بالأرقام: 1 = أكبر وحدة، 2 = الوحدة التالية، إلخ
            if (char.IsDigit(e.KeyChar))
            {
                int index = int.Parse(e.KeyChar.ToString()) - 1;
                if (index >= 0 && index < cmbUnit.Items.Count)
                {
                    cmbUnit.SelectedIndex = index;
                    e.Handled = true;
                }
            }
        }

        private void LoadPriceCategories()
        {
            try
            {
                using (var conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    string query = @"SELECT CategoryID, 
                                    COALESCE(CategoryNameArabic, CategoryName) AS CategoryName 
                                    FROM PriceCategories 
                                    WHERE IsActive = 1 
                                    ORDER BY DisplayOrder";
                    var cmd = new FbCommand(query, conn);
                    var adapter = new FbDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    cmbPriceCategory.DataSource = dt;
                    cmbPriceCategory.DisplayMember = "CategoryName";
                    cmbPriceCategory.ValueMember = "CategoryID";
                    
                    // تجزئة افتراضياً (آخر فئة)
                    if (cmbPriceCategory.Items.Count > 0)
                        cmbPriceCategory.SelectedIndex = cmbPriceCategory.Items.Count - 1;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في تحميل فئات الأسعار: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        
        private void LoadPriceCategoriesForProduct(int productID)
        {
            try
            {
                // إيقاف الأحداث مؤقتاً أثناء التحميل
                cmbPriceCategory.SelectedIndexChanged -= cmbPriceCategory_SelectedIndexChanged;
                
                using (var conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    
                    // تحميل فئات الأسعار التي لها أسعار محددة للمنتج
                    string query = @"
                        SELECT DISTINCT pc.CategoryID, 
                               COALESCE(pc.CategoryNameArabic, pc.CategoryName) AS CategoryName,
                               pc.DisplayOrder
                        FROM PriceCategories pc
                        WHERE pc.IsActive = 1
                          AND EXISTS (
                              SELECT 1 FROM ProductUnitPrices pup
                              WHERE pup.ProductID = @ProductID 
                                AND pup.PriceCategoryID = pc.CategoryID
                                AND pup.SalePrice > 0
                          )
                        ORDER BY pc.DisplayOrder";
                    
                    var cmd = new FbCommand(query, conn);
                    cmd.Parameters.AddWithValue("@ProductID", productID);
                    var adapter = new FbDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    
                    // إذا لم توجد فئات محددة، تحميل جميع الفئات
                    if (dt.Rows.Count == 0)
                    {
                        query = @"SELECT CategoryID, 
                                 COALESCE(CategoryNameArabic, CategoryName) AS CategoryName,
                                 DisplayOrder
                                 FROM PriceCategories 
                                 WHERE IsActive = 1 
                                 ORDER BY DisplayOrder";
                        cmd = new FbCommand(query, conn);
                        adapter = new FbDataAdapter(cmd);
                        dt = new DataTable();
                        adapter.Fill(dt);
                    }

                    cmbPriceCategory.DataSource = dt;
                    cmbPriceCategory.DisplayMember = "CategoryName";
                    cmbPriceCategory.ValueMember = "CategoryID";
                    
                    // السماح بالكتابة للاختيار بالأرقام (إضافة مرة واحدة فقط)
                    if (cmbPriceCategory.DropDownStyle != ComboBoxStyle.DropDown)
                    {
                        cmbPriceCategory.DropDownStyle = ComboBoxStyle.DropDown;
                        cmbPriceCategory.KeyPress -= CmbPriceCategory_KeyPress; // إزالة أولاً لتجنب التكرار
                        cmbPriceCategory.KeyPress += CmbPriceCategory_KeyPress;
                    }
                }
                
                // إعادة تفعيل الأحداث
                cmbPriceCategory.SelectedIndexChanged += cmbPriceCategory_SelectedIndexChanged;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في تحميل فئات الأسعار: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                // إعادة تفعيل الأحداث حتى في حالة الخطأ
                cmbPriceCategory.SelectedIndexChanged += cmbPriceCategory_SelectedIndexChanged;
            }
        }
        
        private void CmbPriceCategory_KeyPress(object sender, KeyPressEventArgs e)
        {
            // السماح بالاختيار بالأرقام: 1 = جملة الجملة، 2 = جملة، 3 = تجزئة
            if (char.IsDigit(e.KeyChar))
            {
                int index = int.Parse(e.KeyChar.ToString()) - 1;
                if (index >= 0 && index < cmbPriceCategory.Items.Count)
                {
                    cmbPriceCategory.SelectedIndex = index;
                    e.Handled = true;
                }
            }
        }

        private void LoadCustomers()
        {
            try
            {
                var customers = saleBLL.GetAllCustomers();
                customers.Insert(0, new Customer { CustomerID = 0, CustomerName = "" }); // عميل فارغ
                
                // تغيير نمط ComboBox للسماح بالكتابة
                cmbCustomer.DropDownStyle = ComboBoxStyle.DropDown;
                
                cmbCustomer.DataSource = customers;
                cmbCustomer.DisplayMember = "CustomerName";
                cmbCustomer.ValueMember = "CustomerID";
                
                // ترك الحقل فارغاً
                cmbCustomer.SelectedIndex = -1;
                cmbCustomer.Text = "";
                
                // تفعيل AutoComplete مع ضمان عدم التعارض
                cmbCustomer.AutoCompleteMode = AutoCompleteMode.None;
                cmbCustomer.DropDownStyle = ComboBoxStyle.DropDown;
                cmbCustomer.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
                cmbCustomer.AutoCompleteSource = AutoCompleteSource.ListItems;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في تحميل العملاء: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadProducts()
        {
            try
            {
                // إيقاف الأحداث مؤقتاً أثناء التحميل
                cmbProduct.SelectedIndexChanged -= cmbProduct_SelectedIndexChanged;
                cmbProduct.TextChanged -= cmbProduct_TextChanged;
                
                productBLL.ClearProductsCache(); // مسح الذاكرة المؤقتة لضمان جلب التواريخ الجديدة
                var products = productBLL.GetAllProductsWithStock();
                if (selectedSupplierId > 0)
                    products = products.FindAll(p => p.SupplierID == selectedSupplierId);
                allProducts = products ?? new List<Product>();
                cmbProduct.DisplayMember = "ProductName";
                cmbProduct.ValueMember = "UniqueKey"; // استخدام المعرف الفريد المركب
                cmbProduct.DataSource = allProducts;
                cmbProduct.SelectedIndex = -1;
                
                // إعادة تفعيل الأحداث
                cmbProduct.SelectedIndexChanged += cmbProduct_SelectedIndexChanged;
                cmbProduct.TextChanged += cmbProduct_TextChanged;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في تحميل المنتجات: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void cmbProduct_TextChanged(object sender, EventArgs e)
        {
            string searchText = cmbProduct.Text.Trim();
            if (string.IsNullOrWhiteSpace(searchText) || searchText.Length < 2) return;

            // إذا كان البحث باركود (رقم طويل)
            if (searchText.Length >= 5 && long.TryParse(searchText, out _))
            {
                var product = SearchProductByBarcode(searchText);
                if (product != null)
                {
                    foreach (var p in allProducts)
                    {
                        if (p.ProductID == product.ProductID)
                        {
                            cmbProduct.SelectedValue = p.UniqueKey;
                            break;
                        }
                    }
                    nudQuantity.Focus(); // الانتقال التلقائي للكمية عند مسح الباركود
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
                          AND (@SupplierID = 0 OR p.SUPPLIERID = @SupplierID)
                        FIRST 1";
                    
                    using (var cmd = new FbCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Barcode", barcode);
                        cmd.Parameters.AddWithValue("@SupplierID", selectedSupplierId);
                        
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
                          AND (@SupplierID = 0 OR p.SUPPLIERID = @SupplierID)
                        FIRST 1";
                    
                    using (var cmd = new FbCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Barcode", barcode);
                        cmd.Parameters.AddWithValue("@SupplierID", selectedSupplierId);
                        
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

        private void cmbProduct_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbProduct.SelectedIndex >= 0 && cmbProduct.SelectedItem != null)
            {
                // التحقق من نوع الكائن قبل التحويل
                if (!(cmbProduct.SelectedItem is Product))
                    return;
                    
                Product product = (Product)cmbProduct.SelectedItem;

                // تحميل الوحدات الخاصة بهذا المنتج
                LoadUnitsForProduct(product.ProductID);
                
                // تحديد أكبر وحدة عددية تلقائياً (أول وحدة في القائمة حسب DisplayOrder)
                if (cmbUnit.Items.Count > 0)
                {
                    cmbUnit.SelectedIndex = 0; // أكبر وحدة (كرتون عادة)
                }
                
                // تحميل فئات الأسعار المتاحة للمنتج
                LoadPriceCategoriesForProduct(product.ProductID);
                
                // تحديد أقل فئة سعر تلقائياً (تجزئة - آخر فئة)
                if (cmbPriceCategory.Items.Count > 0)
                {
                    cmbPriceCategory.SelectedIndex = cmbPriceCategory.Items.Count - 1; // تجزئة
                }
                
                // عرض المخزون
                UpdateStockDisplay();
            }
        }
        
        private void UpdateStockDisplay()
        {
            if (cmbProduct.SelectedIndex < 0 || cmbProduct.SelectedItem == null)
            {
                lblStock.Text = "المخزون: -";
                return;
            }
            
            // محاولة جلب المنتج المختار بدقة من القائمة
            Product product = cmbProduct.SelectedItem as Product;
            if (product == null)
            {
                if (cmbProduct.SelectedValue != null)
                {
                    string key = cmbProduct.SelectedValue.ToString();
                    product = allProducts.FirstOrDefault(p => p.UniqueKey == key);
                }
            }

            if (product == null)
            {
                lblStock.Text = "المخزون: -";
                return;
            }

            // جلب تاريخ الانتهاء مباشرة من قاعدة البيانات لضمان الدقة
            // COALESCE: أولاً من INVENTORYFIFOLAYERS، وإذا فارغ من PURCHASEDETAILS (للبيانات القديمة)
            DateTime? expiryDate = product.ExpiryDate;
            try
            {
                using (var conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    string sql = @"
                        SELECT FIRST 1 COALESCE(f.EXPIRYDATE, pd.EXPIRYDATE) AS EXPIRYDATE
                        FROM INVENTORYFIFOLAYERS f
                        LEFT JOIN PURCHASEDETAILS pd ON pd.PURCHASEDETAILID = f.REFERENCEDETAILID AND f.REFERENCETYPE = 'Purchase'
                        WHERE f.PRODUCTID=@P AND f.REMAININGQTY>0 AND COALESCE(f.ISARCHIVED,0)=0";

                    if (product.HasSupplierDiscount)
                    {
                        if (product.AdjCount == 1) sql += " AND COALESCE(f.SALEPRICE_OVERRIDE,0)>0";
                        else sql += " AND f.ADJ_COUNT=" + product.AdjCount;
                    }
                    else
                    {
                        sql += " AND COALESCE(f.SALEPRICE_OVERRIDE,0)=0";
                    }
                    sql += " ORDER BY f.LAYERDATE, f.LAYERID";

                    using (var cmd = new FbCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@P", product.ProductID);
                        object r = cmd.ExecuteScalar();
                        if (r != null && r != DBNull.Value) expiryDate = Convert.ToDateTime(r);
                    }
                }
            }
            catch { }

            // عرض المخزون بالكراتين والباكت (مع مراعاة إذا كان المنتج مخفضاً)
            string pp = product.StockDisplay ?? "0 وحدة";
            
            // إضافة تاريخ الانتهاء إذا وجد
            string expiryInfo = expiryDate.HasValue 
                ? $" | انتهاء: {expiryDate.Value:yyyy-MM-dd}" 
                : " | انتهاء: -";
                
            lblStock.Text = "المخزون: " + pp + expiryInfo;
            lblStock.ForeColor = product.CurrentStock <= product.MinimumStock ? Color.Red : Color.DarkGreen;
            
            // تحديد مصدر الاستهلاك تلقائياً
            if (cmbConsumeSource != null && cmbConsumeSource.Items.Count > 2)
            {
                if (product.HasSupplierDiscount)
                {
                    int targetIndex = (product.AdjCount == 1) ? 1 : product.AdjCount + 1;
                    if (targetIndex < cmbConsumeSource.Items.Count)
                        cmbConsumeSource.SelectedIndex = targetIndex;
                }
                else
                {
                    cmbConsumeSource.SelectedIndex = 2; // عادي
                }
            }
        }

        private void cmbUnit_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdatePrice();
            UpdateStockDisplay(); // تحديث عرض المخزون عند تغيير الوحدة
        }

        private void cmbPriceCategory_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdatePrice();
        }

        private void UpdatePrice()
        {
            if (cmbProduct.SelectedIndex < 0 || cmbUnit.SelectedIndex < 0 || cmbPriceCategory.SelectedIndex < 0)
            {
                nudUnitPrice.Value = 0;
                return;
            }

            try
            {
                // استخراج معرف المنتج من UniqueKey (مثلاً "123_0" أو "123_1")
                object val = cmbProduct.SelectedValue;
                if (val == null) return;
                
                string uniqueKey = val.ToString();
                int productID = int.Parse(uniqueKey.Split('_')[0]);
                int currentAdjCount = int.Parse(uniqueKey.Split('_')[1]);
                bool isDiscounted = currentAdjCount > 0;
                
                int unitID = Convert.ToInt32(cmbUnit.SelectedValue);
                int priceCategoryID = Convert.ToInt32(cmbPriceCategory.SelectedValue);

                using (var conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    
                    // الحصول على السعر من جدول ProductUnitPrices
                    string query = @"
                        SELECT FIRST 1 SalePrice 
                        FROM ProductUnitPrices 
                        WHERE ProductID = @ProductID 
                          AND UnitID = @UnitID 
                          AND PriceCategoryID = @PriceCategoryID";
                    
                    var cmd = new FbCommand(query, conn);
                    cmd.Parameters.AddWithValue("@ProductID", productID);
                    cmd.Parameters.AddWithValue("@UnitID", unitID);
                    cmd.Parameters.AddWithValue("@PriceCategoryID", priceCategoryID);

                    object result = cmd.ExecuteScalar();
                    
                    if (result != null && result != DBNull.Value)
                    {
                        decimal salePrice = Convert.ToDecimal(result);
                        nudUnitPrice.Value = salePrice;
                    }
                    string q = @"
                        SELECT FIRST 1 SalePrice 
                        FROM ProductUnitPrices 
                        WHERE ProductID = @ProductID 
                          AND UnitID = @UnitID 
                          AND PriceCategoryID = @PriceCategoryID";

                    cmd = new FbCommand(q, conn);
                    cmd.Parameters.AddWithValue("@ProductID", productID);
                    cmd.Parameters.AddWithValue("@UnitID", unitID);
                    cmd.Parameters.AddWithValue("@PriceCategoryID", 1);

                    object r = cmd.ExecuteScalar();

                    if (r != null && r != DBNull.Value)
                    {
                        decimal s = Convert.ToDecimal(r);
                        lab.Text = Convert.ToString(s);
                        
                        
                    }
                }

                // تعديل السعر المقترح إذا كان هناك سعر بيع مخصص لدفعات المنتج
                try
                {
                    // نستخدم المتغيرات المعرفة مسبقاً في دالة UpdatePrice لتجنب أخطاء إعادة التعريف
                    int consumePref = isDiscounted ? 1 : 2; // إذا اخترت النسخة المخفضة، استهلك من المخفض أولاً، والعكس
                    
                    using (var conn2 = DatabaseConnection.GetConnection())
                    {
                        conn2.Open();
                        // الحصول على معامل التحويل للوحدة المختارة
                        decimal conv = 1m;
                        using (var cmdConv = new FbCommand(@"SELECT COALESCE(ConversionFactor,1) FROM ProductUnits WHERE ProductID=@P AND UnitID=@U", conn2))
                        {
                            cmdConv.Parameters.AddWithValue("@P", productID);
                            cmdConv.Parameters.AddWithValue("@U", unitID);
                            object rc = cmdConv.ExecuteScalar();
                            if (rc != null && rc != DBNull.Value) conv = Convert.ToDecimal(rc);
                        }
                        decimal? overridePrice = null;
                        if (consumePref == 1) // من المخفّض أولاً: جلب سعر التجاوز الخاص بالفئة المحددة
                        {
                            string overrideCol = "R_PRICE_OVERRIDE"; // الافتراضي تجزئة
                            if (priceCategoryID == 1) overrideCol = "WW_PRICE_OVERRIDE";
                            else if (priceCategoryID == 2) overrideCol = "W_PRICE_OVERRIDE";
                            else if (priceCategoryID == 3) overrideCol = "R_PRICE_OVERRIDE";

                            string sqlOverride = $@"SELECT MIN({overrideCol}) FROM INVENTORYFIFOLAYERS 
                                                   WHERE PRODUCTID=@P AND ADJ_COUNT=@A AND COALESCE({overrideCol},0)>0 AND COALESCE(REMAININGQTY,0)>0";
                            
                            using (var cmd = new FbCommand(sqlOverride, conn2))
                            {
                                cmd.Parameters.AddWithValue("@P", productID);
                                cmd.Parameters.AddWithValue("@A", currentAdjCount);
                                object r = cmd.ExecuteScalar();
                                if (r != null && r != DBNull.Value) overridePrice = Convert.ToDecimal(r);
                            }
                        }
                        
                        // إذا تم العثور على سعر مخصص للدفعة (Override) لهذه الفئة
                        if (overridePrice.HasValue && overridePrice.Value > 0)
                        {
                            // معامل التحويل للوحدة الحالية
                            nudUnitPrice.Value = Math.Round(overridePrice.Value * conv, 4);
                            
                            // تحديث تسمية التوضيح لتبين أنه سعر مخفض
                            lblStock.Text += " [سعر مخفض]";
                        }
                        else if (consumePref == 1) 
                        {
                            // إذا لم يوجد سعر مخصص للفئة المحددة، نحاول استخدام SALEPRICE_OVERRIDE العام (كخيار احتياطي)
                            using (var cmd = new FbCommand(
                                @"SELECT MIN(SALEPRICE_OVERRIDE) FROM INVENTORYFIFOLAYERS 
                                  WHERE PRODUCTID=@P AND ADJ_COUNT=@A AND COALESCE(SALEPRICE_OVERRIDE,0)>0 AND COALESCE(REMAININGQTY,0)>0", conn2))
                            {
                                cmd.Parameters.AddWithValue("@P", productID);
                                cmd.Parameters.AddWithValue("@A", currentAdjCount);
                                object r = cmd.ExecuteScalar();
                                if (r != null && r != DBNull.Value)
                                {
                                    decimal generalOverride = Convert.ToDecimal(r);
                                    // نحتاج لمعرفة السعر الأساسي للوحدة من جدول الوحدات لربط نسبة التخفيض بفئة السعر المحددة
                                    decimal baseSalePrice = 0;
                                    using (var cmdBase = new FbCommand(@"SELECT SALEPRICE FROM PRODUCTUNITS WHERE PRODUCTID=@P AND ISBASEUNIT=1", conn2))
                                    {
                                        cmdBase.Parameters.AddWithValue("@P", productID);
                                        object rb = cmdBase.ExecuteScalar();
                                        if (rb != null && rb != DBNull.Value) baseSalePrice = Convert.ToDecimal(rb);
                                    }

                                    if (baseSalePrice > 0)
                                    {
                                        decimal ratio = generalOverride / baseSalePrice;
                                        nudUnitPrice.Value = Math.Round(nudUnitPrice.Value * ratio, 4);
                                        lblStock.Text += " [سعر مخفض]";
                                    }
                                }
                            }
                        }
                    }
                }
                catch { /* نتجاهل أي خطأ في التسعير المخصص */ }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في جلب السعر: {ex.Message}", "خطأ",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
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

                if (cmbPriceCategory.SelectedIndex < 0)
                {
                    MessageBox.Show("الرجاء اختيار فئة السعر للمنتج", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (nudQuantity.Value <= 0)
                {
                    MessageBox.Show("الرجاء إدخال الكمية", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (nudUnitPrice.Value <= 0)
                {
                    MessageBox.Show("السعر غير محدد. الرجاء التأكد من إدخال أسعار المنتج في إدارة المنتجات", "تنبيه", 
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // التحقق من نوع الكائن قبل التحويل
                if (!(cmbProduct.SelectedItem is Product))
                {
                    MessageBox.Show("خطأ في اختيار المنتج", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                Product product = (Product)cmbProduct.SelectedItem;
                if (selectedSupplierId <= 0 || product.SupplierID != selectedSupplierId)
                {
                    MessageBox.Show("يجب اختيار الشركة أولاً، ولا يمكن إضافة منتج لا يتبع الشركة المحددة.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                int unitID = Convert.ToInt32(cmbUnit.SelectedValue);
                decimal conversionFactor = 1;
                
                // تحديد مصدر الاستهلاك تلقائياً بناءً على المنتج المختار
                // adjCount = 0 (عادي) -> preference = 2 (عادي)
                // adjCount = 1 (مخفض) -> preference = 1 (مخفض)
                // adjCount > 1 (مخفض 1...) -> preference = adjCount + 1
                int consumePreference = 0;
                if (product.AdjCount == 0) consumePreference = 2; // عادي
                else if (product.AdjCount == 1) consumePreference = 1; // مخفض
                else consumePreference = product.AdjCount + 1; // مخفض 1...
                
                // Check stock - تحويل الكمية المطلوبة إلى الوحدة الأساسية للمقارنة
                decimal requiredQuantityInPacks = nudQuantity.Value;
                
                // الحصول على معامل التحويل وتحديد نوع الوحدة
                using (var conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    string convQuery = @"SELECT ConversionFactor, IsBaseUnit FROM ProductUnits 
                                        WHERE ProductID = @ProductID AND UnitID = @UnitID AND IsActive = 1";
                    using (var cmd = new FbCommand(convQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@ProductID", product.ProductID);
                        cmd.Parameters.AddWithValue("@UnitID", unitID);
                        
                        using (var reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                conversionFactor = Convert.ToDecimal(reader["ConversionFactor"]);
                                requiredQuantityInPacks = nudQuantity.Value * conversionFactor;
                            }
                        }
                    }
                }
                
                // حساب الكمية المحجوزة بالفعل في الفاتورة الحالية لنفس النوع (عادي أو مخفض)
                decimal alreadyReservedInPacks = 0;
                foreach (var saleItem in saleItems.ToList())
                {
                    if (saleItem.ProductID == product.ProductID && saleItem.ConsumePreference == consumePreference)
                    {
                        // تحويل الكمية المحجوزة إلى باكت
                        decimal itemConversionFactor = 1;
                        using (var conn = DatabaseConnection.GetConnection())
                        {
                            conn.Open();
                            string convQuery = @"SELECT ConversionFactor FROM ProductUnits 
                                                WHERE ProductID = @ProductID AND UnitID = @UnitID";
                            using (var cmd = new FbCommand(convQuery, conn))
                            {
                                cmd.Parameters.AddWithValue("@ProductID", saleItem.ProductID);
                                cmd.Parameters.AddWithValue("@UnitID", saleItem.UnitID);
                                object result = cmd.ExecuteScalar();
                                if (result != null && result != DBNull.Value)
                                {
                                    itemConversionFactor = Convert.ToDecimal(result);
                                }
                            }
                        }
                        alreadyReservedInPacks += saleItem.Quantity * itemConversionFactor;
                    }
                }
                
                // الحصول على المخزون الفعلي (عادي أو مخفض) من INVENTORYFIFOLAYERS
                decimal actualStock = 0;
                using (var conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    string stockQuery;
                    if (product.HasSupplierDiscount)
                    {
                        stockQuery = @"SELECT COALESCE(SUM(REMAININGQTY), 0) FROM INVENTORYFIFOLAYERS 
                                      WHERE PRODUCTID = @ProductID AND COALESCE(SALEPRICE_OVERRIDE, 0) > 0 AND COALESCE(ISARCHIVED, 0) = 0";
                    }
                    else
                    {
                        stockQuery = @"SELECT COALESCE(SUM(REMAININGQTY), 0) FROM INVENTORYFIFOLAYERS 
                                      WHERE PRODUCTID = @ProductID AND COALESCE(SALEPRICE_OVERRIDE, 0) = 0 AND COALESCE(ISARCHIVED, 0) = 0";
                    }

                    using (var cmd = new FbCommand(stockQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@ProductID", product.ProductID);
                        actualStock = Convert.ToDecimal(cmd.ExecuteScalar());
                    }
                }
                
                // المخزون المتاح = المخزون الفعلي - المحجوز في الفاتورة الحالية
                decimal availableStock = actualStock - alreadyReservedInPacks;
                
                if (availableStock <= 0)
                {
                    MessageBox.Show("لا يوجد مخزون لهذا المنتج. الرجوع لتحديد منتج آخر.", "تنبيه",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                
                if (requiredQuantityInPacks > availableStock)
                {
                    ProductBLL pBLL = new ProductBLL();
                    var stockUnits = pBLL.GetStockInUnits(product.ProductID);
                    bool lessThanOneUnit = availableStock < conversionFactor; // أقل من وحدة واحدة بالوحدة المختارة
                    string msg = lessThanOneUnit
                        ? $"تحذير: المخزون المتاح أقل من وحدة واحدة ({cmbUnit.Text}).\n\nالمخزون: {stockUnits.Cartons} كرتون و {stockUnits.Packs} باكت.\nالكمية المطلوبة: {nudQuantity.Value} {cmbUnit.Text}.\n\nالرجاء اختيار وحدة أصغر أو منتج آخر."
                        : $"الكمية المطلوبة أكبر من المخزون المتاح.\n\nالمخزون: {stockUnits.Cartons} كرتون و {stockUnits.Packs} باكت.\nالمتاح: {availableStock} (بالوحدة الأساسية).\nالمطلوب: {nudQuantity.Value} {cmbUnit.Text}.\n\nهل تريد إضافة الكمية المتاحة فقط؟";
                    var result = MessageBox.Show(msg, "تنبيه", lessThanOneUnit ? MessageBoxButtons.OK : MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                    if (lessThanOneUnit || result != DialogResult.Yes)
                        return;
                    // المتابعة بالكمية المتاحة: أقصى كمية بالوحدة المختارة
                    decimal maxQtyInUnit = Math.Floor(availableStock / conversionFactor);
                    if (maxQtyInUnit < 1) return;
                    nudQuantity.Value = Math.Max(1, maxQtyInUnit);
                    requiredQuantityInPacks = nudQuantity.Value * conversionFactor;
                }

                // Get unit name for display
                string unitName = cmbUnit.Text;
                string priceCategoryName = cmbPriceCategory.Text;
                int priceCategoryID = Convert.ToInt32(cmbPriceCategory.SelectedValue);

                // التحقق من وجود المنتج بنفس الوحدة وفئة السعر ومصدر الاستهلاك (عادي أو مخفض)
                SaleDetail existingItem = saleItems.FirstOrDefault(saleItem => 
                    saleItem.ProductID == product.ProductID && 
                    saleItem.UnitID == unitID &&
                    saleItem.PriceCategoryID == priceCategoryID &&
                    saleItem.ConsumePreference == consumePreference);
                
                if (existingItem != null)
                {
                    // المنتج موجود بالفعل - دمج الكميات
                    DialogResult result = MessageBox.Show(
                        $"المنتج '{product.ProductName}' موجود بالفعل في الفاتورة بنفس الوحدة وفئة السعر.\n\n" +
                        $"الكمية الحالية: {existingItem.Quantity} {unitName}\n" +
                        $"الكمية الجديدة: {nudQuantity.Value} {unitName}\n\n" +
                        $"هل تريد إضافة الكمية الجديدة إلى الكمية الموجودة؟",
                        "دمج الكميات",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Question);
                    
                    if (result == DialogResult.Yes)
                    {
                        // الحصول على سعر الشراء بالوحدة الأساسية لاحتساب التكلفة عند الدمج
                        decimal purchasePriceMerge = 0;
                        using (var conn = DatabaseConnection.GetConnection())
                        {
                            conn.Open();
                            // جلب سعر الشراء للوحدة الأساسية (IsBaseUnit=1)
                            string priceQuery = @"
                                SELECT FIRST 1 COALESCE(pup.PURCHASEPRICE, 0)
                                FROM PRODUCTUNITPRICES pup
                                INNER JOIN PRODUCTUNITS pu ON pup.PRODUCTID = pu.PRODUCTID AND pup.UNITID = pu.UNITID
                                WHERE pup.PRODUCTID = @ProductID AND pu.ISBASEUNIT = 1
                                  AND pup.ISACTIVE = 1 AND pup.PURCHASEPRICE > 0
                                ORDER BY pup.PRICECATEGORYID";
                            using (var cmd = new FbCommand(priceQuery, conn))
                            {
                                cmd.Parameters.AddWithValue("@ProductID", product.ProductID);
                                object res = cmd.ExecuteScalar();
                                if (res != null && res != DBNull.Value && Convert.ToDecimal(res) > 0)
                                    purchasePriceMerge = Convert.ToDecimal(res);
                            }
                            if (purchasePriceMerge == 0)
                            {
                                using (var cmd = new FbCommand(
                                    "SELECT COALESCE(PurchasePrice,0) FROM ProductUnits WHERE ProductID=@P AND IsBaseUnit=1", conn))
                                {
                                    cmd.Parameters.AddWithValue("@P", product.ProductID);
                                    object res = cmd.ExecuteScalar();
                                    if (res != null && res != DBNull.Value) purchasePriceMerge = Convert.ToDecimal(res);
                                }
                            }
                        }
                        // الكمية الجديدة بالوحدة الأساسية = nudQuantity.Value × conversionFactor
                        decimal newQtyInPacks = nudQuantity.Value * conversionFactor;
                        // دمج الكميات وتحديث التكلفة والربح (التكلفة بالوحدة الأساسية × الكمية بالوحدة الأساسية)
                        existingItem.Quantity += nudQuantity.Value;
                        existingItem.TotalPrice = existingItem.Quantity * existingItem.UnitPrice;
                        existingItem.TotalCost += newQtyInPacks * purchasePriceMerge;
                        existingItem.Profit = existingItem.TotalPrice - existingItem.TotalCost;
                        RefreshGrid();
                        UpdateTotals();
                        ClearItemForm();
                    }
                    return;
                }

                // الحصول على سعر الشراء للمنتج بالوحدة الأساسية من PRODUCTUNITPRICES
                decimal purchasePrice = 0;
                using (var conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    // جلب سعر الشراء للوحدة الأساسية (IsBaseUnit=1) — التكلفة دائماً بالوحدة الأساسية
                    string priceQuery = @"
                        SELECT FIRST 1 COALESCE(pup.PURCHASEPRICE, 0)
                        FROM PRODUCTUNITPRICES pup
                        INNER JOIN PRODUCTUNITS pu ON pup.PRODUCTID = pu.PRODUCTID AND pup.UNITID = pu.UNITID
                        WHERE pup.PRODUCTID = @ProductID AND pu.ISBASEUNIT = 1
                          AND pup.ISACTIVE = 1 AND pup.PURCHASEPRICE > 0
                        ORDER BY pup.PRICECATEGORYID";
                    using (var cmd = new FbCommand(priceQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@ProductID", product.ProductID);
                        object result = cmd.ExecuteScalar();
                        if (result != null && result != DBNull.Value && Convert.ToDecimal(result) > 0)
                            purchasePrice = Convert.ToDecimal(result);
                    }
                    // احتياط: آخر سعر شراء من فواتير الشراء بالوحدة الأساسية
                    if (purchasePrice == 0)
                    {
                        using (var cmd = new FbCommand(@"
                            SELECT FIRST 1 PD.UNITPRICE
                            FROM PURCHASEDETAILS PD
                            INNER JOIN PURCHASEINVOICES PI ON PD.PURCHASEID = PI.PURCHASEID
                            INNER JOIN PRODUCTUNITS PU ON PD.PRODUCTID = PU.PRODUCTID AND PD.UNITID = PU.UNITID
                            WHERE PD.PRODUCTID = @ProductID AND PU.ISBASEUNIT = 1
                            ORDER BY PI.INVOICEDATE DESC", conn))
                        {
                            cmd.Parameters.AddWithValue("@ProductID", product.ProductID);
                            object result = cmd.ExecuteScalar();
                            if (result != null && result != DBNull.Value) purchasePrice = Convert.ToDecimal(result);
                        }
                    }
                    // احتياط أخير: سعر الشراء من ProductUnits للوحدة الأساسية
                    if (purchasePrice == 0)
                    {
                        using (var cmd = new FbCommand(
                            "SELECT COALESCE(PurchasePrice,0) FROM ProductUnits WHERE ProductID=@P AND IsBaseUnit=1", conn))
                        {
                            cmd.Parameters.AddWithValue("@P", product.ProductID);
                            object res = cmd.ExecuteScalar();
                            if (res != null && res != DBNull.Value) purchasePrice = Convert.ToDecimal(res);
                        }
                    }
                }

                // التكلفة الإجمالية = سعر الشراء (بالوحدة الأساسية) × الكمية بالوحدة الأساسية
                // هذا يتوافق مع ما يحسبه DAL من FIFO (quantityInPacks × unitCostBase)
                decimal totalCost = requiredQuantityInPacks * purchasePrice;
                decimal profit = (nudQuantity.Value * nudUnitPrice.Value) - totalCost;
                string productDisplayName = $"{product.ProductName} ({unitName})";

                // جلب بيانات الدفعة الأولى المتوفرة للعرض في الجدول
                string batchNumber = "";
                DateTime? expiryDate = null;
                int adjCount = product.AdjCount;
                using (var conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    // جلب رقم الدفعة وتاريخ الانتهاء - COALESCE من FIFO أولاً ثم PURCHASEDETAILS للبيانات القديمة
                    string batchQuery = @"
                        SELECT FIRST 1 
                            COALESCE(f.BATCHNUMBER, pd.BATCHNUMBER, '') AS BATCHNUMBER,
                            COALESCE(f.EXPIRYDATE, pd.EXPIRYDATE) AS EXPIRYDATE
                        FROM INVENTORYFIFOLAYERS f
                        LEFT JOIN PURCHASEDETAILS pd ON pd.PURCHASEDETAILID = f.REFERENCEDETAILID AND f.REFERENCETYPE = 'Purchase'
                        WHERE f.PRODUCTID = @ProductID AND f.REMAININGQTY > 0 AND COALESCE(f.ISARCHIVED, 0) = 0";

                    if (consumePreference == 1)
                        batchQuery += " AND COALESCE(f.SALEPRICE_OVERRIDE, 0) > 0";
                    else if (consumePreference == 2)
                        batchQuery += " AND COALESCE(f.SALEPRICE_OVERRIDE, 0) = 0";
                    else if (consumePreference > 2)
                        batchQuery += " AND COALESCE(f.SALEPRICE_OVERRIDE, 0) > 0 AND f.ADJ_COUNT = " + (consumePreference - 1);

                    batchQuery += " ORDER BY f.LAYERDATE, f.LAYERID";

                    using (var cmd = new FbCommand(batchQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@ProductID", product.ProductID);
                        using (var reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                batchNumber = reader.IsDBNull(0) ? "" : reader.GetString(0);
                                expiryDate = reader.IsDBNull(1) ? (DateTime?)null : reader.GetDateTime(1);
                            }
                        }
                    }
                }

                SaleDetail newItem = new SaleDetail
                {
                    ProductID = product.ProductID,
                    ProductName = productDisplayName,
                    Quantity = nudQuantity.Value,
                    UnitPrice = nudUnitPrice.Value,
                    TotalPrice = nudQuantity.Value * nudUnitPrice.Value,
                    UnitID = Convert.ToInt32(cmbUnit.SelectedValue),
                    PriceCategoryID = priceCategoryID,
                    PriceCategoryName = priceCategoryName,
                    PurchasePrice = purchasePrice,
                    TotalCost = totalCost,
                    Profit = profit,
                    ConsumePreference = consumePreference,
                    BatchNumber = batchNumber,
                    ExpiryDate = expiryDate,
                    AdjustmentCount = adjCount
                };
                
                saleItems.Add(newItem);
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
                saleItems.RemoveAt(index);
                RefreshGrid();
                UpdateTotals();
            }
        }

        private void nudDiscount_ValueChanged(object sender, EventArgs e)
        {
            UpdateTotals();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                // التحقق من إدخال اسم العميل
                if (string.IsNullOrWhiteSpace(cmbCustomer.Text))
                {
                    MessageBox.Show("الرجاء إدخال اسم العميل", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    cmbCustomer.Focus();
                    return;
                }
                
                if (saleItems.Count == 0)
                {
                    MessageBox.Show("الرجاء إضافة منتجات للفاتورة", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                decimal netAmount = nudTotal.Value; // الصافي = الإجمالي (بدون خصم)
                string paymentTypeToUse;

                // شرط: المبلغ المدفوع لا يتجاوز قيمة الفاتورة
                if (nudPaid.Value > netAmount)
                {
                    MessageBox.Show($"المبلغ المدفوع ({nudPaid.Value:N2} ريال) لا يمكن أن يكون أكبر من إجمالي الفاتورة ({netAmount:N2} ريال).", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    nudPaid.Focus();
                    return;
                }

                // تحديد نوع الفاتورة حسب المبلغ المدفوع
                if (nudPaid.Value <= 0)
                {
                    paymentTypeToUse = "آجل";
                    var warn = MessageBox.Show("تنبيه: المبلغ المدفوع يساوي صفر. الفاتورة ستُسجّل كبيع آجل.\n\nهل المتابعة؟", "بيع آجل", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                    if (warn != DialogResult.Yes) return;
                }
                else if (nudPaid.Value > 0 && nudPaid.Value < netAmount)
                {
                    paymentTypeToUse = "جزئي";
                    var confirm = MessageBox.Show(
                        $"المبلغ المدفوع: {nudPaid.Value:N2} ريال.\nسيتم إصدار سند قبض لهذا المبلغ.\nالباقي ({netAmount - nudPaid.Value:N2} ريال) يُسجّل آجل.\n\nهل المتابعة؟",
                        "بيع جزئي", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    if (confirm != DialogResult.Yes) return;
                }
                else
                {
                    paymentTypeToUse = "نقدي";
                }

                cmbPaymentType.Text = paymentTypeToUse;

                SaleInvoice sale = new SaleInvoice
                {
                    CustomerID = Convert.ToInt32(cmbCustomer.SelectedValue) > 0 ? (int?)Convert.ToInt32(cmbCustomer.SelectedValue) : null,
                    InvoiceNumber = txtInvoiceNumber.Text,
                    InvoiceDate = dtpInvoiceDate.Value,
                    TotalAmount = nudTotal.Value,
                    DiscountAmount = 0,
                    PaidAmount = nudPaid.Value,
                    PaymentType = paymentTypeToUse,
                    TotalCost = 0,
                    TotalProfit = 0,
                    CreatedBy = SessionManager.CurrentUser.UserID,
                    SupplierID = selectedSupplierId > 0 ? (int?)selectedSupplierId : null
                };

                if (!sale.SupplierID.HasValue || sale.SupplierID.Value <= 0)
                {
                    MessageBox.Show("الرجاء اختيار الشركة قبل حفظ الفاتورة.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    cmbSupplier?.Focus();
                    return;
                }

                if (saleItems.Any(i =>
                {
                    var p = allProducts.Find(x => x.ProductID == i.ProductID);
                    return p == null || p.SupplierID != sale.SupplierID;
                }))
                {
                    MessageBox.Show("لا يمكن أن تحتوي الفاتورة على منتجات من أكثر من شركة.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // وحدة عمل واحدة: إنشاء الفاتورة + الترحيل المحاسبي (إذا فشل الترحيل يُلغى البيع)
                int saleId;
                decimal totalCost;
                try
                {
                    saleId = saleBLL.CreateSaleAndPostAccounting(
                        sale, saleItems.ToList(),
                        txtInvoiceNumber.Text, netAmount, nudPaid.Value, paymentTypeToUse,
                        dtpInvoiceDate.Value, out totalCost);
                }
                catch (Exception accEx)
                {
                    MessageBox.Show($"فشل حفظ البيع أو الترحيل المحاسبي: {accEx.Message}", "خطأ",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                lastSaleID = saleId;
                txtInvoiceNumber.Text = sale.SupplierInvoiceNumber ?? sale.InvoiceNumber;
                
                // إنشاء سند قبض تلقائي فقط في حالة البيع الجزئي
                int receiptVoucherID = 0;
                string receiptVoucherNumber = "";
                if (nudPaid.Value > 0 && paymentTypeToUse == "جزئي")
                {
                    try
                    {
                        InventaPro.DAL.PaymentDAL paymentDAL = new InventaPro.DAL.PaymentDAL();
                        
                        InventaPro.Models.PaymentVoucher voucher = new InventaPro.Models.PaymentVoucher
                        {
                            VoucherNumber = paymentDAL.GenerateVoucherNumber("قبض"),
                            VoucherType = "قبض",
                            VoucherDate = DateTime.Now,
                            CustomerID = sale.CustomerID,
                            PartyName = cmbCustomer.Text,
                            TotalAmount = nudPaid.Value,
                            PaymentMethod = cmbPaymentType.Text,
                            Notes = $"سند قبض تلقائي للفاتورة {txtInvoiceNumber.Text}",
                            Status = "Active",
                            CreatedBy = SessionManager.CurrentUser.UserID
                        };
                        
                        List<InventaPro.Models.PaymentVoucherDetail> details = new List<InventaPro.Models.PaymentVoucherDetail>
                        {
                            new InventaPro.Models.PaymentVoucherDetail
                            {
                                SaleInvoiceID = saleId,
                                InvoiceNumber = txtInvoiceNumber.Text,
                                InvoiceTotalAmount = netAmount,
                                PreviousPaidAmount = 0,
                                PaidAmount = nudPaid.Value,
                                RemainingAmount = netAmount - nudPaid.Value
                            }
                        };
                        
                        receiptVoucherID = paymentDAL.CreatePaymentVoucher(voucher, details);
                        receiptVoucherNumber = voucher.VoucherNumber;
                        // ترحيل قيد محاسبي للتحصيل: مدين صندوق/بنك، دائن عملاء
                        try
                        {
                            AccountingBLL accountingBLLReceipt = new AccountingBLL();
                            accountingBLLReceipt.PostCustomerPaymentTransaction(
                                receiptVoucherID, voucher.VoucherNumber, voucher.TotalAmount, voucher.PaymentMethod ?? "نقدي", transactionDate: voucher.VoucherDate);
                        }
                        catch (Exception accEx)
                        {
                            System.Diagnostics.Debug.WriteLine($"قيد سند القبض: {accEx.Message}");
                        }
                    }
                    catch (Exception voucherEx)
                    {
                        // لا نوقف العملية إذا فشل إنشاء السند
                        MessageBox.Show($"تم حفظ الفاتورة لكن فشل إنشاء سند القبض: {voucherEx.Message}", 
                            "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
                
                UIHelper.ShowToast(this, $"تم حفظ الفاتورة بنجاح رقم: {txtInvoiceNumber.Text} ✅");
                
                // عرض خيار الطباعة
                DialogResult printResult = MessageBox.Show("هل تريد طباعة الفاتورة؟", "طباعة", 
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                
                if (printResult == DialogResult.Yes)
                {
                    PrintInvoice();
                }
                
                // عرض خيار طباعة سند القبض إذا تم إنشاؤه
                if (receiptVoucherID > 0)
                {
                    DialogResult voucherPrintResult = MessageBox.Show(
                        $"تم إنشاء سند قبض رقم: {receiptVoucherNumber}\n\nهل تريد طباعة سند القبض؟", 
                        "طباعة سند القبض", 
                        MessageBoxButtons.YesNo, 
                        MessageBoxIcon.Question);
                    
                    if (voucherPrintResult == DialogResult.Yes)
                    {
                        PrintReceiptVoucher(receiptVoucherID);
                    }
                }
                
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
            try
            {
                saleItemsBindingSource.ResetBindings(false);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Grid Refresh Error: " + ex.Message);
            }
        }

        private void UpdateTotals()
        {
            decimal total = 0;
            foreach (var item in saleItems)
            {
                total += item.TotalPrice;
            }
            
            nudTotal.Value = total;
            nudNet.Value = total; // لا خصم — الصافي = الإجمالي
            // المبلغ المدفوع لا يتجاوز قيمة الفاتورة
            if (nudPaid.Value > total)
                nudPaid.Value = total;
            decimal change = nudPaid.Value - total;
            lblChange.Text = $"الباقي: {change:N2}";
        }

        private void ClearItemForm()
        {
            cmbProduct.SelectedIndex = -1;
            cmbUnit.SelectedIndex = -1;
            cmbPriceCategory.SelectedIndex = -1;
            nudQuantity.Value = 1;
            nudUnitPrice.Value = 0;
            lblStock.Text = "المخزون: -";
            // العودة لحقل المنتج بعد الإضافة
            if (cmbProduct.Enabled) cmbProduct.Focus();
        }

        private void ApplySalesNumericFormatting()
        {
            // الكمية: بدون منازل عشرية
            nudQuantity.DecimalPlaces      = 0;
            nudQuantity.ThousandsSeparator = false;

            // السعر والخصم: منزلتان عند الحاجة
            nudUnitPrice.DecimalPlaces      = 2;
            nudUnitPrice.ThousandsSeparator = true;
            nudDiscount.DecimalPlaces       = 2;
            nudDiscount.ThousandsSeparator  = true;
            nudNet.DecimalPlaces            = 2;
            nudNet.ThousandsSeparator       = true;
            nudPaid.DecimalPlaces           = 2;
            nudPaid.ThousandsSeparator      = true;

            // تطبيق Culture الإنجليزي
            FormSmartHelper.ApplyEnglishCulture(this);
        }

        private void ClearAll()
        {
            saleItems.Clear();
            RefreshGrid();
            txtInvoiceNumber.Text = "اختر الشركة أولاً";
            dtpInvoiceDate.Value = DateTime.Now;
            cmbCustomer.SelectedIndex = 0;
            cmbPaymentType.SelectedIndex = 0;
            if (cmbSupplier != null) cmbSupplier.SelectedIndex = 0;
            selectedSupplierId = 0;
            nudDiscount.Value = 0;
            nudPaid.Value = 0;
            ClearItemForm();
            UpdateTotals();
            UpdateProductSelectionState();
        }

        private void PrintInvoice()
        {
            if (lastSaleID > 0)
            {
                try
                {
                    Helpers.InvoicePrinter printer = new Helpers.InvoicePrinter();
                    printer.PrintSaleInvoice(lastSaleID);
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

        private void PrintReceiptVoucher(int voucherID)
        {
            try
            {
                Helpers.VoucherPrinter printer = new Helpers.VoucherPrinter();
                printer.PrintReceiptVoucher(voucherID);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في طباعة سند القبض: {ex.Message}", "خطأ", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAddCustomer_Click(object sender, EventArgs e)
        {
            try
            {
                // الحصول على الاسم المكتوب في حقل العميل
                string prefilledName = cmbCustomer.Text.Trim();
                
                using (var addForm = new AddCustomerForm(prefilledName))
                {
                    if (addForm.ShowDialog() == DialogResult.OK)
                    {
                        try
                        {
                            int customerId = saleBLL.AddCustomer(addForm.CustomerName, addForm.Phone, addForm.Address);
                            MessageBox.Show("تم إضافة العميل بنجاح", "نجح", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            LoadCustomers();
                            cmbCustomer.SelectedValue = customerId;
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

        private void nudPaid_ValueChanged(object sender, EventArgs e)
        {
            UpdateTotals();
        }

        private void lblStock_Click(object sender, EventArgs e) { }
        private void panelItems_Paint(object sender, PaintEventArgs e) { }
        private void nudQuantity_ValueChanged(object sender, EventArgs e) { }
        private void nudTotal_ValueChanged(object sender, EventArgs e) { }

        private void lblPriceCategory_Click(object sender, EventArgs e)
        {

        }

        private void cmbCustomer_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
