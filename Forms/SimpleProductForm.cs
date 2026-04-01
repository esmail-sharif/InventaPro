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

namespace InventaPro.Forms
{
    public partial class SimpleProductForm : Form
    {
        private int productID = 0;
        public int ProductID => productID;
        
        private bool isEditMode = false;
        private int  _adjCount  = 0;  // 0=عادي، 1=مخفض، 2=مخفض1...
        private ProductBLL productBLL = new ProductBLL();

        // قاموس لربط أسماء الوحدات بفئات الأسعار
        private Dictionary<string, int> priceCategoryIDs;

        public SimpleProductForm()
        {
            InitializeComponent();
            InitializeFormData();
            AttachPriceCalculationEvents();
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            switch (keyData)
            {
                
                case Keys.F9:
                    BtnSave_Click(null, null);
                    return true;

                case Keys.Escape:
                    this.Close();
                    return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        public SimpleProductForm(int productID) : this()
        {
            this.productID = productID;
            this.isEditMode = true;
        }

        // constructor مع AdjCount لتحديد نوع الأسعار (عادي=0، مخفض=1، مخفض1=2...)
        public SimpleProductForm(int productID, int adjCount) : this()
        {
            this.productID = productID;
            this.isEditMode = true;
            this._adjCount = adjCount;
        }

        private void InitializeFormData()
        {
            priceCategoryIDs = new Dictionary<string, int>();
            LoadCategories();
            LoadSuppliers();
            LoadPriceCategoryIDs();
        }

        private void LoadSuppliers()
        {
            try
            {
                var dal = new SupplierDAL();
                var suppliers = dal.GetAllSuppliers();
                
                cmbSupplier.DataSource = suppliers;
                cmbSupplier.DisplayMember = "SupplierName";
                cmbSupplier.ValueMember = "SupplierID";
                cmbSupplier.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في تحميل الشركات: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        
        private void AttachPriceCalculationEvents()
        {
            // ربط أحداث تغيير أسعار الشراء لحساب الأسعار الأخرى تلقائياً
            nudCartonWholesalePurchase.ValueChanged += CartonPurchasePriceChanged;
            nudPackWholesalePurchase.ValueChanged += PackPurchasePriceChanged;
            nudPieceWholesalePurchase.ValueChanged += PiecePurchasePriceChanged;

            // ربط أحداث تغيير أسعار البيع لحساب الوحدات الأخرى تلقائياً
            // جملة الجملة
            nudCartonWholesaleSale.ValueChanged  += (s, e) => PropagateSalePrice(s, "Carton", "WW");
            nudPackWholesaleSale.ValueChanged     += (s, e) => PropagateSalePrice(s, "Pack",   "WW");
            nudPieceWholesaleSale.ValueChanged    += (s, e) => PropagateSalePrice(s, "Piece",  "WW");
            // جملة
            nudCartonRetailSale.ValueChanged      += (s, e) => PropagateSalePrice(s, "Carton", "W");
            nudPackRetailSale.ValueChanged        += (s, e) => PropagateSalePrice(s, "Pack",   "W");
            nudPieceRetailSale.ValueChanged       += (s, e) => PropagateSalePrice(s, "Piece",  "W");
            // تجزئة
            nudCartonDistributorSale.ValueChanged += (s, e) => PropagateSalePrice(s, "Carton", "R");
            nudPackDistributorSale.ValueChanged   += (s, e) => PropagateSalePrice(s, "Pack",   "R");
            nudPieceDistributorSale.ValueChanged  += (s, e) => PropagateSalePrice(s, "Piece",  "R");

            // ربط أحداث تغيير معاملات التحويل لإعادة حساب الأسعار
            nudPacksPerCarton.ValueChanged += ConversionFactorChanged;
            nudPiecesPerPack.ValueChanged += ConversionFactorChanged;

            // ربط أحداث التحقق من أسعار البيع
            AttachSalePriceValidationEvents();
        }

        /// <summary>
        /// عند تغيير سعر بيع وحدة معينة لفئة معينة، يُحسب ويُعبّأ سعر الوحدات الأخرى تلقائياً.
        /// المنطق: سعر الوحدة الأساسية = سعر الوحدة المُدخلة ÷ معاملها
        ///         سعر الوحدة الأخرى    = سعر الوحدة الأساسية × معامل الوحدة الأخرى
        /// </summary>
        private void PropagateSalePrice(object sender, string sourceUnit, string category)
        {
            if (isCalculatingPrices) return;
            try
            {
                isCalculatingPrices = true;

                // تحديد الحقل المصدر وقيمته
                decimal sourcePrice = 0;
                switch (sourceUnit)
                {
                    case "Carton":
                        sourcePrice = category == "WW" ? nudCartonWholesaleSale.Value
                                    : category == "W"  ? nudCartonRetailSale.Value
                                    :                    nudCartonDistributorSale.Value;
                        break;
                    case "Pack":
                        sourcePrice = category == "WW" ? nudPackWholesaleSale.Value
                                    : category == "W"  ? nudPackRetailSale.Value
                                    :                    nudPackDistributorSale.Value;
                        break;
                    case "Piece":
                        sourcePrice = category == "WW" ? nudPieceWholesaleSale.Value
                                    : category == "W"  ? nudPieceRetailSale.Value
                                    :                    nudPieceDistributorSale.Value;
                        break;
                }

                if (sourcePrice <= 0) return;

                // حساب سعر الوحدة الأساسية (القطعة) من المصدر
                decimal pricePerPiece;
                switch (sourceUnit)
                {
                    case "Carton":
                        decimal packsPerCarton = nudPacksPerCarton.Value > 0 ? nudPacksPerCarton.Value : 1;
                        decimal piecesPerPack  = nudPiecesPerPack.Value  > 0 ? nudPiecesPerPack.Value  : 1;
                        pricePerPiece = sourcePrice / (packsPerCarton * piecesPerPack);
                        break;
                    case "Pack":
                        decimal ppp = nudPiecesPerPack.Value > 0 ? nudPiecesPerPack.Value : 1;
                        pricePerPiece = sourcePrice / ppp;
                        break;
                    default: // Piece
                        pricePerPiece = sourcePrice;
                        break;
                }

                // تعبئة الوحدات الأخرى بناءً على سعر القطعة
                decimal ppc = nudPacksPerCarton.Value > 0 ? nudPacksPerCarton.Value : 1;
                decimal ppk = nudPiecesPerPack.Value  > 0 ? nudPiecesPerPack.Value  : 1;

                decimal packPrice   = Math.Round(pricePerPiece * ppk,        2);
                decimal cartonPrice = Math.Round(pricePerPiece * ppk * ppc,  2);
                decimal piecePrice  = Math.Round(pricePerPiece,              2);

                switch (category)
                {
                    case "WW": // جملة الجملة
                        if (sourceUnit != "Carton" && chkCarton.Checked) nudCartonWholesaleSale.Value  = cartonPrice;
                        if (sourceUnit != "Pack"   && chkPack.Checked)   nudPackWholesaleSale.Value    = packPrice;
                        if (sourceUnit != "Piece"  && chkPiece.Checked)  nudPieceWholesaleSale.Value   = piecePrice;
                        break;
                    case "W": // جملة
                        if (sourceUnit != "Carton" && chkCarton.Checked) nudCartonRetailSale.Value     = cartonPrice;
                        if (sourceUnit != "Pack"   && chkPack.Checked)   nudPackRetailSale.Value       = packPrice;
                        if (sourceUnit != "Piece"  && chkPiece.Checked)  nudPieceRetailSale.Value      = piecePrice;
                        break;
                    case "R": // تجزئة
                        if (sourceUnit != "Carton" && chkCarton.Checked) nudCartonDistributorSale.Value = cartonPrice;
                        if (sourceUnit != "Pack"   && chkPack.Checked)   nudPackDistributorSale.Value   = packPrice;
                        if (sourceUnit != "Piece"  && chkPiece.Checked)  nudPieceDistributorSale.Value  = piecePrice;
                        break;
                }

                // تحقق من الألوان بعد التعبئة
                ValidateSalePrices(sender, EventArgs.Empty);
            }
            finally
            {
                isCalculatingPrices = false;
            }
        }
        
        private void AttachSalePriceValidationEvents()
        {
            // أحداث أسعار الكرتون
            nudCartonWholesalePurchase.ValueChanged += ValidateSalePrices;
            nudCartonWholesaleSale.ValueChanged += (s, e) => ValidateSalePrice(nudCartonWholesalePurchase, nudCartonWholesaleSale, "كرتون - جملة الجملة");
            nudCartonRetailSale.ValueChanged += (s, e) => ValidateSalePrice(nudCartonWholesalePurchase, nudCartonRetailSale, "كرتون - جملة");
            nudCartonDistributorSale.ValueChanged += (s, e) => ValidateSalePrice(nudCartonWholesalePurchase, nudCartonDistributorSale, "كرتون - تجزئة");
            
            // أحداث أسعار الباكت
            nudPackWholesalePurchase.ValueChanged += ValidateSalePrices;
            nudPackWholesaleSale.ValueChanged += (s, e) => ValidateSalePrice(nudPackWholesalePurchase, nudPackWholesaleSale, "باكت - جملة الجملة");
            nudPackRetailSale.ValueChanged += (s, e) => ValidateSalePrice(nudPackWholesalePurchase, nudPackRetailSale, "باكت - جملة");
            nudPackDistributorSale.ValueChanged += (s, e) => ValidateSalePrice(nudPackWholesalePurchase, nudPackDistributorSale, "باكت - تجزئة");
            
            // أحداث أسعار القطعة
            nudPieceWholesalePurchase.ValueChanged += ValidateSalePrices;
            nudPieceWholesaleSale.ValueChanged += (s, e) => ValidateSalePrice(nudPieceWholesalePurchase, nudPieceWholesaleSale, "قطعة - جملة الجملة");
            nudPieceRetailSale.ValueChanged += (s, e) => ValidateSalePrice(nudPieceWholesalePurchase, nudPieceRetailSale, "قطعة - جملة");
            nudPieceDistributorSale.ValueChanged += (s, e) => ValidateSalePrice(nudPieceWholesalePurchase, nudPieceDistributorSale, "قطعة - تجزئة");
        }

        private void SimpleProductForm_Load(object sender, EventArgs e)
        {
            if (isEditMode && productID > 0)
                LoadProductData();

            // ── AutoComplete للشركة والفئة ────────────────────────────────────
            ApplyAutoComplete();

            // ── التنقل بـ Enter: الكود → الاسم → الشركة → الفئة → الحد الأدنى ──
            txtCode.KeyDown += (s, ev) =>
            {
                if (ev.KeyCode == Keys.Enter)
                { ev.SuppressKeyPress = true; txtName.Focus(); txtName.SelectAll(); }
            };
            txtName.KeyDown += (s, ev) =>
            {
                if (ev.KeyCode == Keys.Enter)
                { ev.SuppressKeyPress = true; cmbSupplier.Focus(); }
            };
            cmbSupplier.KeyDown += (s, ev) =>
            {
                if (ev.KeyCode == Keys.Enter)
                { ev.SuppressKeyPress = true; cmbCategory.Focus(); }
            };
            cmbCategory.KeyDown += (s, ev) =>
            {
                if (ev.KeyCode == Keys.Enter)
                { ev.SuppressKeyPress = true; nudMinStock.Focus(); nudMinStock.Select(0, nudMinStock.Text.Length); }
            };
            nudMinStock.KeyDown += (s, ev) =>
            {
                if (ev.KeyCode == Keys.Enter)
                { ev.SuppressKeyPress = true; btnSave.Focus(); }
            };

            // تحديد القيمة عند الدخول لجميع حقول الأرقام في النموذج
            WireAllNumericSelect(this);

            // ── تنسيق الأرقام ─────────────────────────────────────────────────
            nudMinStock.DecimalPlaces      = 0;
            nudMinStock.ThousandsSeparator = false;

            // تطبيق Culture الإنجليزي
            InventaPro.Helpers.FormSmartHelper.ApplyEnglishCulture(this);

            InventaPro.Helpers.FormSmartHelper.SetTabOrderRightToLeft(this);

            // الـ focus على أول حقل
            if (!isEditMode) txtCode.Focus();
        }

        private void ApplyAutoComplete()
        {
            // cmbSupplier — DropDown مع AutoComplete
            cmbSupplier.AutoCompleteMode   = AutoCompleteMode.None;
            cmbSupplier.DropDownStyle       = ComboBoxStyle.DropDown;
            cmbSupplier.AutoCompleteMode   = AutoCompleteMode.SuggestAppend;
            cmbSupplier.AutoCompleteSource = AutoCompleteSource.ListItems;

            // cmbCategory — DropDown مع AutoComplete
            cmbCategory.AutoCompleteMode   = AutoCompleteMode.None;
            cmbCategory.DropDownStyle       = ComboBoxStyle.DropDown;
            cmbCategory.AutoCompleteMode   = AutoCompleteMode.SuggestAppend;
            cmbCategory.AutoCompleteSource = AutoCompleteSource.ListItems;
        }

        /// <summary>يُطبَّق على كل NumericUpDown في النموذج — يحدد القيمة عند الدخول.</summary>
        private void WireAllNumericSelect(System.Windows.Forms.Control root)
        {
            foreach (System.Windows.Forms.Control c in root.Controls)
            {
                if (c is System.Windows.Forms.NumericUpDown nud)
                    nud.Enter += (s, ev) =>
                    {
                        var n = (System.Windows.Forms.NumericUpDown)s;
                        n.Select(0, n.Text.Length);
                    };
                if (c.HasChildren) WireAllNumericSelect(c);
            }
        }

        private void LoadCategories()
        {
            try
            {
                using (var conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    string query = "SELECT CATEGORYID, CATEGORYNAME FROM CATEGORIES WHERE ISACTIVE = 1 ORDER BY CATEGORYNAME";
                    var cmd = new FbCommand(query, conn);
                    var adapter = new FbDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    cmbCategory.DataSource = dt;
                    cmbCategory.DisplayMember = "CATEGORYNAME";
                    cmbCategory.ValueMember = "CATEGORYID";
                    cmbCategory.SelectedIndex = -1;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في تحميل الفئات: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadPriceCategoryIDs()
        {
            try
            {
                using (var conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    string query = @"SELECT CATEGORYID, CATEGORYNAMEARABIC FROM PRICECATEGORIES 
                                    WHERE ISACTIVE = 1 ORDER BY DISPLAYORDER";
                    var cmd = new FbCommand(query, conn);
                    var reader = cmd.ExecuteReader();

                    while (reader.Read())
                    {
                        int categoryID = reader.GetInt32(0);
                        string categoryName = reader.IsDBNull(1) ? "" : reader.GetString(1);
                        priceCategoryIDs[categoryName] = categoryID;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في تحميل فئات الأسعار: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void UnitsChanged(object sender, EventArgs e)
        {
            // إظهار/إخفاء لوحات الأسعار حسب الوحدات المختارة
            pnlCartonPrices.Visible = chkCarton.Checked;
            pnlPackPrices.Visible = chkPack.Checked;
            pnlPiecePrices.Visible = chkPiece.Checked;
            
            // إظهار/إخفاء حقول معاملات التحويل
            // حقل "قطعة/باكت" يظهر فقط عندما تكون القطعة والباكت مختارين معاً
            lblPiecesPerPack.Visible = chkPiece.Checked && chkPack.Checked;
            nudPiecesPerPack.Visible = chkPiece.Checked && chkPack.Checked;
            
            // حقل "باكت/كرتون" يظهر فقط عندما يكون الكرتون والباكت مختارين معاً
            lblPacksPerCarton.Visible = chkCarton.Checked && chkPack.Checked;
            nudPacksPerCarton.Visible = chkCarton.Checked && chkPack.Checked;
            
            // تحديث معاملات التحويل عند تغيير الوحدات
            UpdateConversionFactors();
        }
        
        private void UpdateConversionFactors()
        {
            // إذا كان الكرتون والباكت مختارين، نحسب معامل التحويل
            if (chkCarton.Checked && chkPack.Checked)
            {
                // إذا كانت القطعة مختارة أيضاً
                if (chkPiece.Checked && nudPiecesPerPack.Value > 0)
                {
                    // معامل الكرتون = باكت/كرتون × قطعة/باكت
                    // لا نحتاج لحساب شيء هنا، المستخدم يدخل القيم يدوياً
                }
            }
            
            // إذا تم إلغاء وحدة الباكت، نخفي حقول معاملات التحويل
            if (!chkPack.Checked)
            {
                lblPiecesPerPack.Visible = false;
                nudPiecesPerPack.Visible = false;
                lblPacksPerCarton.Visible = false;
                nudPacksPerCarton.Visible = false;
            }
            
            // ملاحظة مهمة: عند إلغاء وحدة، لا نقوم بتصفير أسعار الشراء للوحدات الأخرى
            // الحقول تحتفظ بقيمها، وعند الحفظ يتم قراءة القيم من الحقول الظاهرة فقط
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (!ValidateInput()) return;

            try
            {
                using (var conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    using (var transaction = conn.BeginTransaction())
                    {
                        try
                        {
                            if (isEditMode)
                            {
                                UpdateProduct(conn, transaction);
                            }
                            else
                            {
                                productID = InsertProduct(conn, transaction);
                            }

                            // حذف البيانات القديمة
                            DeleteOldUnitsAndPrices(conn, transaction);

                            // إدراج الوحدات والأسعار الجديدة
                            InsertUnitsAndPrices(conn, transaction);

                            transaction.Commit();
                            MessageBox.Show("تم حفظ المنتج بنجاح!", "نجح", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            this.DialogResult = DialogResult.OK;
                            this.Close();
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
                MessageBox.Show($"خطأ في حفظ المنتج: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool ValidateInput()
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("يرجى إدخال اسم المنتج", "تحقق", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtName.Focus();
                return false;
            }

            if (cmbCategory.SelectedValue == null)
            {
                MessageBox.Show("يرجى اختيار فئة المنتج", "تحقق", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbCategory.Focus();
                return false;
            }

            if (cmbSupplier.SelectedValue == null)
            {
                MessageBox.Show("يرجى اختيار الشركة", "تحقق", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbSupplier.Focus();
                return false;
            }

            // التحقق من عدم تكرار الكود
            if (!string.IsNullOrWhiteSpace(txtCode.Text))
            {
                try
                {
                    using (var conn = DatabaseConnection.GetConnection())
                    {
                        conn.Open();
                        string checkSql = isEditMode
                            ? "SELECT COUNT(*) FROM PRODUCTS WHERE INTERNALCODE = @Code AND PRODUCTID <> @ID"
                            : "SELECT COUNT(*) FROM PRODUCTS WHERE INTERNALCODE = @Code";
                        using (var cmd = new FbCommand(checkSql, conn))
                        {
                            cmd.Parameters.AddWithValue("@Code", txtCode.Text.Trim());
                            if (isEditMode) cmd.Parameters.AddWithValue("@ID", productID);
                            int count = Convert.ToInt32(cmd.ExecuteScalar());
                            if (count > 0)
                            {
                                MessageBox.Show($"الكود '{txtCode.Text.Trim()}' مستخدم لمنتج آخر، يرجى اختيار كود مختلف.",
                                    "كود مكرر", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                txtCode.Focus();
                                txtCode.SelectAll();
                                return false;
                            }
                        }
                    }
                }
                catch { /* تجاهل خطأ التحقق */ }
            }

            if (!chkCarton.Checked && !chkPack.Checked && !chkPiece.Checked)
            {
                MessageBox.Show("يرجى اختيار وحدة واحدة على الأقل", "تحقق", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            
            // التحقق من أن أسعار البيع أكبر من أو تساوي أسعار الشراء
            if (!ValidateAllSalePrices())
            {
                return false;
            }

            return true;
        }
        
        private bool ValidateAllSalePrices()
        {
            List<string> errors = new List<string>();
            
            // التحقق من أسعار الكرتون
            if (chkCarton.Checked && nudCartonWholesalePurchase.Value > 0)
            {
                if (nudCartonWholesaleSale.Value < nudCartonWholesalePurchase.Value)
                    errors.Add("كرتون - جملة الجملة: سعر البيع أقل من سعر الشراء");
                if (nudCartonRetailSale.Value < nudCartonWholesalePurchase.Value)
                    errors.Add("كرتون - جملة: سعر البيع أقل من سعر الشراء");
                if (nudCartonDistributorSale.Value < nudCartonWholesalePurchase.Value)
                    errors.Add("كرتون - تجزئة: سعر البيع أقل من سعر الشراء");
            }
            
            // التحقق من أسعار الباكت
            if (chkPack.Checked && nudPackWholesalePurchase.Value > 0)
            {
                if (nudPackWholesaleSale.Value < nudPackWholesalePurchase.Value)
                    errors.Add("باكت - جملة الجملة: سعر البيع أقل من سعر الشراء");
                if (nudPackRetailSale.Value < nudPackWholesalePurchase.Value)
                    errors.Add("باكت - جملة: سعر البيع أقل من سعر الشراء");
                if (nudPackDistributorSale.Value < nudPackWholesalePurchase.Value)
                    errors.Add("باكت - تجزئة: سعر البيع أقل من سعر الشراء");
            }
            
            // التحقق من أسعار القطعة
            if (chkPiece.Checked && nudPieceWholesalePurchase.Value > 0)
            {
                if (nudPieceWholesaleSale.Value < nudPieceWholesalePurchase.Value)
                    errors.Add("قطعة - جملة الجملة: سعر البيع أقل من سعر الشراء");
                if (nudPieceRetailSale.Value < nudPieceWholesalePurchase.Value)
                    errors.Add("قطعة - جملة: سعر البيع أقل من سعر الشراء");
                if (nudPieceDistributorSale.Value < nudPieceWholesalePurchase.Value)
                    errors.Add("قطعة - تجزئة: سعر البيع أقل من سعر الشراء");
            }
            
            if (errors.Count > 0)
            {
                string message = "تحذير: أسعار البيع التالية أقل من أسعار الشراء:\n\n";
                message += string.Join("\n", errors);
                message += "\n\nهل تريد المتابعة على أي حال؟";
                
                DialogResult result = MessageBox.Show(message, "تحذير - أسعار غير صحيحة", 
                    MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                
                return result == DialogResult.Yes;
            }
            
            return true;
        }
        
        private void ValidateSalePrice(NumericUpDown purchaseControl, NumericUpDown saleControl, string unitCategory)
        {
            if (purchaseControl.Value > 0 && saleControl.Value < purchaseControl.Value)
            {
                // تلوين الحقل باللون الأحمر الفاتح
                saleControl.BackColor = Color.FromArgb(255, 200, 200);
                System.Diagnostics.Debug.WriteLine($"⚠️ تحذير: {unitCategory} - سعر البيع ({saleControl.Value}) أقل من سعر الشراء ({purchaseControl.Value})");
            }
            else
            {
                // إعادة اللون الطبيعي
                saleControl.BackColor = SystemColors.Window;
            }
        }
        
        private void ValidateSalePrices(object sender, EventArgs e)
        {
            // التحقق من جميع أسعار البيع عند تغيير سعر الشراء
            if (chkCarton.Checked)
            {
                ValidateSalePrice(nudCartonWholesalePurchase, nudCartonWholesaleSale, "كرتون - جملة الجملة");
                ValidateSalePrice(nudCartonWholesalePurchase, nudCartonRetailSale, "كرتون - جملة");
                ValidateSalePrice(nudCartonWholesalePurchase, nudCartonDistributorSale, "كرتون - تجزئة");
            }
            
            if (chkPack.Checked)
            {
                ValidateSalePrice(nudPackWholesalePurchase, nudPackWholesaleSale, "باكت - جملة الجملة");
                ValidateSalePrice(nudPackWholesalePurchase, nudPackRetailSale, "باكت - جملة");
                ValidateSalePrice(nudPackWholesalePurchase, nudPackDistributorSale, "باكت - تجزئة");
            }
            
            if (chkPiece.Checked)
            {
                ValidateSalePrice(nudPieceWholesalePurchase, nudPieceWholesaleSale, "قطعة - جملة الجملة");
                ValidateSalePrice(nudPieceWholesalePurchase, nudPieceRetailSale, "قطعة - جملة");
                ValidateSalePrice(nudPieceWholesalePurchase, nudPieceDistributorSale, "قطعة - تجزئة");
            }
        }

        private int InsertProduct(FbConnection conn, FbTransaction transaction)
        {
            string query = @"INSERT INTO PRODUCTS (INTERNALCODE, PRODUCTNAME, CATEGORYID, SUPPLIERID, MINIMUMSTOCK, ISACTIVE, CREATEDAT)
                            VALUES (@Code, @Name, @CategoryID, @SupplierID, @MinStock, @IsActive, CURRENT_TIMESTAMP)
                            RETURNING PRODUCTID";

            var cmd = new FbCommand(query, conn, transaction);
            cmd.Parameters.AddWithValue("@Code", txtCode.Text.Trim());
            cmd.Parameters.AddWithValue("@Name", txtName.Text.Trim());
            cmd.Parameters.AddWithValue("@CategoryID", cmbCategory.SelectedValue ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@SupplierID", cmbSupplier.SelectedValue ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@MinStock", nudMinStock.Value);
            cmd.Parameters.AddWithValue("@IsActive", chkActive.Checked ? 1 : 0);

            return Convert.ToInt32(cmd.ExecuteScalar());
        }

        private void UpdateProduct(FbConnection conn, FbTransaction transaction)
        {
            string query = @"UPDATE PRODUCTS SET 
                            INTERNALCODE = @Code,
                            PRODUCTNAME = @Name,
                            CATEGORYID = @CategoryID,
                            SUPPLIERID = @SupplierID,
                            MINIMUMSTOCK = @MinStock,
                            ISACTIVE = @IsActive,
                            UPDATEDAT = CURRENT_TIMESTAMP
                            WHERE PRODUCTID = @ProductID";

            var cmd = new FbCommand(query, conn, transaction);
            cmd.Parameters.AddWithValue("@Code", txtCode.Text.Trim());
            cmd.Parameters.AddWithValue("@Name", txtName.Text.Trim());
            cmd.Parameters.AddWithValue("@CategoryID", cmbCategory.SelectedValue ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@SupplierID", cmbSupplier.SelectedValue ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@MinStock", nudMinStock.Value);
            cmd.Parameters.AddWithValue("@IsActive", chkActive.Checked ? 1 : 0);
            cmd.Parameters.AddWithValue("@ProductID", productID);

            cmd.ExecuteNonQuery();
        }

        private void DeleteOldUnitsAndPrices(FbConnection conn, FbTransaction transaction)
        {
            var cmd1 = new FbCommand("DELETE FROM PRODUCTUNITPRICES WHERE PRODUCTID = @ProductID", conn, transaction);
            cmd1.Parameters.AddWithValue("@ProductID", productID);
            cmd1.ExecuteNonQuery();

            var cmd2 = new FbCommand("DELETE FROM PRODUCTUNITS WHERE PRODUCTID = @ProductID", conn, transaction);
            cmd2.Parameters.AddWithValue("@ProductID", productID);
            cmd2.ExecuteNonQuery();
        }

        private void InsertUnitsAndPrices(FbConnection conn, FbTransaction transaction)
        {
            var selectedUnits = new List<(string name, decimal factor, int order)>();
            
            if (chkCarton.Checked)
                selectedUnits.Add(("كرتون", nudPacksPerCarton.Value * nudPiecesPerPack.Value, 0));
            if (chkPack.Checked)
                selectedUnits.Add(("باكت", nudPiecesPerPack.Value, 1));
            if (chkPiece.Checked)
                selectedUnits.Add(("قطعة", 1, 2));

            foreach (var unit in selectedUnits)
            {
                // إدراج الوحدة
                string unitQuery = @"INSERT INTO PRODUCTUNITS (PRODUCTID, UNITNAME, CONVERSIONFACTOR, ISBASEUNIT, DISPLAYORDER, ISACTIVE, CREATEDAT)
                                    VALUES (@ProductID, @UnitName, @ConversionFactor, @IsBaseUnit, @DisplayOrder, 1, CURRENT_TIMESTAMP)
                                    RETURNING UNITID";

                var unitCmd = new FbCommand(unitQuery, conn, transaction);
                unitCmd.Parameters.AddWithValue("@ProductID", productID);
                unitCmd.Parameters.AddWithValue("@UnitName", unit.name);
                unitCmd.Parameters.AddWithValue("@ConversionFactor", unit.factor);
                unitCmd.Parameters.AddWithValue("@IsBaseUnit", unit.name == "قطعة" ? 1 : 0);
                unitCmd.Parameters.AddWithValue("@DisplayOrder", unit.order);

                int unitID = Convert.ToInt32(unitCmd.ExecuteScalar());

                // إدراج الأسعار لكل فئة
                InsertPricesForUnit(conn, transaction, unitID, unit.name);
            }
        }

        private void InsertPricesForUnit(FbConnection conn, FbTransaction transaction, int unitID, string unitName)
        {
            var prices = GetPricesForUnit(unitName);

            foreach (var price in prices)
            {
                if (price.purchasePrice > 0 || price.salePrice > 0)
                {
                    string priceQuery = @"INSERT INTO PRODUCTUNITPRICES 
                                        (PRODUCTID, UNITID, PRICECATEGORYID, PURCHASEPRICE, SALEPRICE, MINSALEPRICE, PROFITAMOUNT, PROFITPERCENTAGE, ISACTIVE, CREATEDAT)
                                        VALUES (@ProductID, @UnitID, @PriceCategoryID, @PurchasePrice, @SalePrice, @MinSalePrice, @ProfitAmount, @ProfitPercentage, 1, CURRENT_TIMESTAMP)";

                    var priceCmd = new FbCommand(priceQuery, conn, transaction);
                    priceCmd.Parameters.AddWithValue("@ProductID", productID);
                    priceCmd.Parameters.AddWithValue("@UnitID", unitID);
                    priceCmd.Parameters.AddWithValue("@PriceCategoryID", price.categoryID);
                    priceCmd.Parameters.AddWithValue("@PurchasePrice", price.purchasePrice);
                    priceCmd.Parameters.AddWithValue("@SalePrice", price.salePrice);
                    priceCmd.Parameters.AddWithValue("@MinSalePrice", price.salePrice * 0.9m);
                    
                    decimal profitAmount = price.salePrice - price.purchasePrice;
                    decimal profitPercentage = price.purchasePrice > 0 ? (profitAmount / price.purchasePrice) * 100 : 0;
                    
                    priceCmd.Parameters.AddWithValue("@ProfitAmount", profitAmount);
                    priceCmd.Parameters.AddWithValue("@ProfitPercentage", profitPercentage);

                    priceCmd.ExecuteNonQuery();
                    
                    string histQuery = @"INSERT INTO PRODUCTPRICINGHISTORY 
                                         (PRODUCTID, UNITID, PRICECATEGORYID, SALEPRICE, EFFECTIVEDATE, ISACTIVE, CREATEDBY, CREATEDAT)
                                         VALUES (@ProductID, @UnitID, @PriceCategoryID, @SalePrice, @EffectiveDate, 1, @CreatedBy, CURRENT_TIMESTAMP)";
                    var histCmd = new FbCommand(histQuery, conn, transaction);
                    histCmd.Parameters.AddWithValue("@ProductID", productID);
                    histCmd.Parameters.AddWithValue("@UnitID", unitID);
                    histCmd.Parameters.AddWithValue("@PriceCategoryID", price.categoryID);
                    histCmd.Parameters.AddWithValue("@SalePrice", price.salePrice);
                    histCmd.Parameters.AddWithValue("@EffectiveDate", DateTime.Today);
                    histCmd.Parameters.AddWithValue("@CreatedBy", SessionManager.CurrentUser != null ? (object)SessionManager.CurrentUser.UserID : DBNull.Value);
                    histCmd.ExecuteNonQuery();
                }
            }
        }

        private List<(int categoryID, decimal purchasePrice, decimal salePrice)> GetPricesForUnit(string unitName)
        {
            var prices = new List<(int, decimal, decimal)>();
            
            // الحصول على سعر الشراء من الحقل المناسب
            decimal purchasePrice = 0;
            
            switch (unitName)
            {
                case "كرتون":
                    purchasePrice = nudCartonWholesalePurchase.Value;
                    if (priceCategoryIDs.ContainsKey("جملة الجملة"))
                        prices.Add((priceCategoryIDs["جملة الجملة"], purchasePrice, nudCartonWholesaleSale.Value));
                    if (priceCategoryIDs.ContainsKey("جملة"))
                        prices.Add((priceCategoryIDs["جملة"], purchasePrice, nudCartonRetailSale.Value));
                    if (priceCategoryIDs.ContainsKey("تجزئة"))
                        prices.Add((priceCategoryIDs["تجزئة"], purchasePrice, nudCartonDistributorSale.Value));
                    break;

                case "باكت":
                    purchasePrice = nudPackWholesalePurchase.Value;
                    if (priceCategoryIDs.ContainsKey("جملة الجملة"))
                        prices.Add((priceCategoryIDs["جملة الجملة"], purchasePrice, nudPackWholesaleSale.Value));
                    if (priceCategoryIDs.ContainsKey("جملة"))
                        prices.Add((priceCategoryIDs["جملة"], purchasePrice, nudPackRetailSale.Value));
                    if (priceCategoryIDs.ContainsKey("تجزئة"))
                        prices.Add((priceCategoryIDs["تجزئة"], purchasePrice, nudPackDistributorSale.Value));
                    break;

                case "قطعة":
                    purchasePrice = nudPieceWholesalePurchase.Value;
                    if (priceCategoryIDs.ContainsKey("جملة الجملة"))
                        prices.Add((priceCategoryIDs["جملة الجملة"], purchasePrice, nudPieceWholesaleSale.Value));
                    if (priceCategoryIDs.ContainsKey("جملة"))
                        prices.Add((priceCategoryIDs["جملة"], purchasePrice, nudPieceRetailSale.Value));
                    if (priceCategoryIDs.ContainsKey("تجزئة"))
                        prices.Add((priceCategoryIDs["تجزئة"], purchasePrice, nudPieceDistributorSale.Value));
                    break;
            }

            return prices;
        }

        private void BtnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void LoadProductData()
        {
            try
            {
                System.Diagnostics.Debug.WriteLine($"=== بدء تحميل بيانات المنتج {productID} ===");
                
                using (var conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    
                    // بيانات المنتج الأساسية
                    string productQuery = @"SELECT INTERNALCODE, PRODUCTNAME, CATEGORYID, SUPPLIERID, MINIMUMSTOCK, ISACTIVE 
                                           FROM PRODUCTS WHERE PRODUCTID = @ProductID";
                    var cmd = new FbCommand(productQuery, conn);
                    cmd.Parameters.AddWithValue("@ProductID", productID);
                    
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            txtCode.Text = reader["INTERNALCODE"].ToString();
                            txtName.Text = reader["PRODUCTNAME"].ToString();
                            if (reader["CATEGORYID"] != DBNull.Value)
                                cmbCategory.SelectedValue = Convert.ToInt32(reader["CATEGORYID"]);
                            if (reader["SUPPLIERID"] != DBNull.Value)
                                cmbSupplier.SelectedValue = Convert.ToInt32(reader["SUPPLIERID"]);
                            nudMinStock.Value = Convert.ToDecimal(reader["MINIMUMSTOCK"]);
                            chkActive.Checked = Convert.ToInt32(reader["ISACTIVE"]) == 1;
                            
                            System.Diagnostics.Debug.WriteLine($"✓ تم تحميل البيانات الأساسية: {txtName.Text}");
                        }
                    }
                    
                    // تحميل الوحدات
                    string unitsQuery = @"SELECT UNITNAME, CONVERSIONFACTOR FROM PRODUCTUNITS 
                                         WHERE PRODUCTID = @ProductID AND ISACTIVE = 1 
                                         ORDER BY DISPLAYORDER";
                    cmd = new FbCommand(unitsQuery, conn);
                    cmd.Parameters.AddWithValue("@ProductID", productID);
                    
                    var unitFactors = new Dictionary<string, decimal>();
                    
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            string unitName = reader["UNITNAME"].ToString();
                            decimal factor = Convert.ToDecimal(reader["CONVERSIONFACTOR"]);
                            unitFactors[unitName] = factor;
                            
                            switch (unitName)
                            {
                                case "كرتون":
                                    chkCarton.Checked = true;
                                    break;
                                case "باكت":
                                    chkPack.Checked = true;
                                    break;
                                case "قطعة":
                                    chkPiece.Checked = true;
                                    break;
                            }
                        }
                    }
                    
                    // حساب معاملات التحويل
                    if (unitFactors.ContainsKey("قطعة") && unitFactors.ContainsKey("باكت"))
                    {
                        nudPiecesPerPack.Value = unitFactors["باكت"];
                    }
                    
                    if (unitFactors.ContainsKey("كرتون") && unitFactors.ContainsKey("باكت"))
                    {
                        decimal cartonFactor = unitFactors["كرتون"];
                        decimal packFactor = unitFactors["باكت"];
                        if (packFactor > 0)
                        {
                            nudPacksPerCarton.Value = cartonFactor / packFactor;
                        }
                    }
                    
                    // تحميل الأسعار
                    LoadPrices(conn);
                }
                
                this.Text = $"تعديل منتج: {txtName.Text}";
                System.Diagnostics.Debug.WriteLine($"=== انتهاء تحميل بيانات المنتج {productID} ===");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في تحميل بيانات المنتج: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                System.Diagnostics.Debug.WriteLine($"تفاصيل خطأ تحميل البيانات: {ex}");
            }
        }

        private void LoadPrices(FbConnection conn)
        {
            try
            {
                isCalculatingPrices = true;

                // --- 1. تحقق من وجود تخفيض نشط على هذا المنتج ---
                // الأسعار المخفضة مخزنة في INVENTORYFIFOLAYERS (R/W/WW_PRICE_OVERRIDE)
                // نجلب أول طبقة نشطة غير مؤرشفة لها SALEPRICE_OVERRIDE > 0
                decimal? discR = null, discW = null, discWW = null;
                decimal? discUnitCost = null;

                string discQuery = _adjCount == 0
                    // عادي: لا نجلب أسعار مخفضة
                    ? null
                    // مخفض أو مخفض1: نجلب الطبقة التي ADJ_COUNT يطابق _adjCount
                    : @"
                    SELECT FIRST 1
                        COALESCE(R_PRICE_OVERRIDE,  0) AS R_OVR,
                        COALESCE(W_PRICE_OVERRIDE,  0) AS W_OVR,
                        COALESCE(WW_PRICE_OVERRIDE, 0) AS WW_OVR,
                        UNITCOST
                    FROM INVENTORYFIFOLAYERS
                    WHERE PRODUCTID = @ProductID
                      AND COALESCE(ADJ_COUNT, 0) = @AdjCount
                      AND COALESCE(SALEPRICE_OVERRIDE, 0) > 0
                      AND COALESCE(ISARCHIVED, 0) = 0
                      AND REMAININGQTY > 0
                    ORDER BY LAYERDATE DESC, LAYERID DESC";

                if (discQuery != null)
                {
                    using (var discCmd = new FbCommand(discQuery, conn))
                    {
                        discCmd.Parameters.AddWithValue("@ProductID", productID);
                        discCmd.Parameters.AddWithValue("@AdjCount", _adjCount);
                        using (var dr = discCmd.ExecuteReader())
                        {
                            if (dr.Read())
                            {
                                decimal r  = Convert.ToDecimal(dr["R_OVR"]);
                                decimal w  = Convert.ToDecimal(dr["W_OVR"]);
                                decimal ww = Convert.ToDecimal(dr["WW_OVR"]);
                                if (r > 0) { discR = r; discW = w > 0 ? w : (decimal?)null; discWW = ww > 0 ? ww : (decimal?)null; }
                                if (dr["UNITCOST"] != DBNull.Value)
                                    discUnitCost = Convert.ToDecimal(dr["UNITCOST"]);
                            }
                        }
                    }
                }

                bool hasDiscount = discR.HasValue;

                // --- 2. تحميل الأسعار الأصلية من PRODUCTUNITPRICES ---
                string query = @"SELECT pup.PURCHASEPRICE, pup.SALEPRICE, pup.PRICECATEGORYID,
                                       pu.UNITNAME, pu.CONVERSIONFACTOR, pc.CATEGORYNAMEARABIC
                                FROM PRODUCTUNITPRICES pup
                                INNER JOIN PRODUCTUNITS pu ON pup.UNITID = pu.UNITID
                                INNER JOIN PRICECATEGORIES pc ON pup.PRICECATEGORYID = pc.CATEGORYID
                                WHERE pup.PRODUCTID = @ProductID AND pup.ISACTIVE = 1
                                ORDER BY pu.DISPLAYORDER, pc.DISPLAYORDER";

                // نحتاج معامل تحويل الوحدة الأساسية لحساب أسعار الكرتون/القطعة من سعر الباكت المخفض
                // نجمع معاملات التحويل أولاً
                var convFactors = new Dictionary<string, decimal>(); // unitName -> conversionFactor

                var cmd = new FbCommand(query, conn);
                cmd.Parameters.AddWithValue("@ProductID", productID);

                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        string unitName     = reader["UNITNAME"].ToString();
                        string categoryName = reader["CATEGORYNAMEARABIC"].ToString();
                        decimal purchasePrice = Convert.ToDecimal(reader["PURCHASEPRICE"]);
                        decimal salePrice     = Convert.ToDecimal(reader["SALEPRICE"]);
                        decimal convFactor    = Convert.ToDecimal(reader["CONVERSIONFACTOR"]);

                        if (!convFactors.ContainsKey(unitName))
                            convFactors[unitName] = convFactor;

                        if (hasDiscount)
                        {
                            // --- حساب سعر البيع المخفض لهذه الوحدة وهذه الفئة ---
                            // الأسعار المخفضة في FIFO مخزنة بالوحدة الأساسية (باكت)
                            // نحوّلها للوحدة الحالية بضرب معامل التحويل
                            decimal baseConv = convFactors.ContainsKey("باكت") ? convFactors["باكت"] : 1m;
                            // نسبة التحويل من الوحدة الأساسية للوحدة الحالية
                            decimal ratio = baseConv > 0 ? convFactor / baseConv : convFactor;

                            decimal discSalePrice = salePrice; // الافتراضي: السعر الأصلي
                            switch (categoryName)
                            {
                                case "تجزئة":
                                    if (discR.HasValue && discR.Value > 0)
                                        discSalePrice = Math.Round(discR.Value * ratio, 2);
                                    break;
                                case "جملة":
                                    if (discW.HasValue && discW.Value > 0)
                                        discSalePrice = Math.Round(discW.Value * ratio, 2);
                                    else if (discR.HasValue)
                                        discSalePrice = Math.Round(discR.Value * ratio, 2);
                                    break;
                                case "جملة الجملة":
                                    if (discWW.HasValue && discWW.Value > 0)
                                        discSalePrice = Math.Round(discWW.Value * ratio, 2);
                                    else if (discR.HasValue)
                                        discSalePrice = Math.Round(discR.Value * ratio, 2);
                                    break;
                            }

                            // سعر الشراء المخفض = تكلفة FIFO × معامل التحويل (إن توفر)
                            decimal discPurchasePrice = purchasePrice;
                            if (discUnitCost.HasValue && discUnitCost.Value > 0)
                                discPurchasePrice = Math.Round(discUnitCost.Value * ratio, 2);

                            SetPriceValue(unitName, categoryName, discPurchasePrice, discSalePrice);
                        }
                        else
                        {
                            SetPriceValue(unitName, categoryName, purchasePrice, salePrice);
                        }
                    }
                }

                // --- 3. إشارة بصرية واضحة عند عرض الأسعار المخفضة ---
                if (hasDiscount)
                {
                    string typeLabel = _adjCount == 1 ? "مخفض" : $"مخفض {_adjCount - 1}";
                    grpPrices.Text = $"الأسعار  ⚠ يعرض الأسعار [{typeLabel}] الحالية";
                    grpPrices.ForeColor = System.Drawing.Color.DarkRed;
                }
                else
                {
                    grpPrices.Text = "الأسعار";
                    grpPrices.ForeColor = System.Drawing.SystemColors.ControlText;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في تحميل الأسعار: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                isCalculatingPrices = false;
            }
        }

        private void SetPriceValue(string unitName, string categoryName, decimal purchasePrice, decimal salePrice)
        {
            System.Diagnostics.Debug.WriteLine($"تعيين السعر: {unitName} - {categoryName} - شراء: {purchasePrice} - بيع: {salePrice}");
            
            try
            {
                switch (unitName)
                {
                    case "كرتون":
                        // سعر الشراء واحد لجميع الفئات
                        if (purchasePrice > 0)
                        {
                            nudCartonWholesalePurchase.Value = purchasePrice;
                        }
                        
                        // أسعار البيع حسب الفئة
                        switch (categoryName)
                        {
                            case "جملة الجملة":
                                nudCartonWholesaleSale.Value = salePrice;
                                System.Diagnostics.Debug.WriteLine($"✓ تم تعيين كرتون - جملة الجملة - بيع: {salePrice}");
                                break;
                            case "جملة":
                                nudCartonRetailSale.Value = salePrice;
                                System.Diagnostics.Debug.WriteLine($"✓ تم تعيين كرتون - جملة - بيع: {salePrice}");
                                break;
                            case "تجزئة":
                                nudCartonDistributorSale.Value = salePrice;
                                System.Diagnostics.Debug.WriteLine($"✓ تم تعيين كرتون - تجزئة - بيع: {salePrice}");
                                break;
                        }
                        break;

                    case "باكت":
                        // سعر الشراء واحد لجميع الفئات
                        if (purchasePrice > 0)
                        {
                            nudPackWholesalePurchase.Value = purchasePrice;
                        }
                        
                        // أسعار البيع حسب الفئة
                        switch (categoryName)
                        {
                            case "جملة الجملة":
                                nudPackWholesaleSale.Value = salePrice;
                                System.Diagnostics.Debug.WriteLine($"✓ تم تعيين باكت - جملة الجملة - بيع: {salePrice}");
                                break;
                            case "جملة":
                                nudPackRetailSale.Value = salePrice;
                                System.Diagnostics.Debug.WriteLine($"✓ تم تعيين باكت - جملة - بيع: {salePrice}");
                                break;
                            case "تجزئة":
                                nudPackDistributorSale.Value = salePrice;
                                System.Diagnostics.Debug.WriteLine($"✓ تم تعيين باكت - تجزئة - بيع: {salePrice}");
                                break;
                        }
                        break;

                    case "قطعة":
                        // سعر الشراء واحد لجميع الفئات
                        if (purchasePrice > 0)
                        {
                            nudPieceWholesalePurchase.Value = purchasePrice;
                        }
                        
                        // أسعار البيع حسب الفئة
                        switch (categoryName)
                        {
                            case "جملة الجملة":
                                nudPieceWholesaleSale.Value = salePrice;
                                System.Diagnostics.Debug.WriteLine($"✓ تم تعيين قطعة - جملة الجملة - بيع: {salePrice}");
                                break;
                            case "جملة":
                                nudPieceRetailSale.Value = salePrice;
                                System.Diagnostics.Debug.WriteLine($"✓ تم تعيين قطعة - جملة - بيع: {salePrice}");
                                break;
                            case "تجزئة":
                                nudPieceDistributorSale.Value = salePrice;
                                System.Diagnostics.Debug.WriteLine($"✓ تم تعيين قطعة - تجزئة - بيع: {salePrice}");
                                break;
                        }
                        break;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"خطأ في تعيين السعر: {ex.Message}");
                MessageBox.Show($"خطأ في تعيين السعر لـ {unitName} - {categoryName}: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void grpUnits_Enter(object sender, EventArgs e)
        {

        }
        
        // ===== حساب أسعار الشراء التلقائي =====
        
        private bool isCalculatingPrices = false; // لمنع التكرار اللانهائي
        
        private void CartonPurchasePriceChanged(object sender, EventArgs e)
        {
            if (isCalculatingPrices) return;
            
            try
            {
                isCalculatingPrices = true;
                
                // إذا تم تغيير سعر شراء الكرتون، نحسب أسعار الباكت والقطعة
                if (chkCarton.Checked && nudCartonWholesalePurchase.Value > 0)
                {
                    decimal cartonPrice = nudCartonWholesalePurchase.Value;
                    
                    // حساب سعر الباكت
                    if (chkPack.Checked && nudPacksPerCarton.Value > 0)
                    {
                        decimal packPrice = cartonPrice / nudPacksPerCarton.Value;
                        nudPackWholesalePurchase.Value = Math.Round(packPrice, 2);
                        
                        // حساب سعر القطعة
                        if (chkPiece.Checked && nudPiecesPerPack.Value > 0)
                        {
                            decimal piecePrice = packPrice / nudPiecesPerPack.Value;
                            nudPieceWholesalePurchase.Value = Math.Round(piecePrice, 2);
                        }
                    }
                    else if (chkPiece.Checked && nudPiecesPerPack.Value > 0 && nudPacksPerCarton.Value > 0)
                    {
                        // إذا لم يكن الباكت مختاراً، نحسب سعر القطعة مباشرة
                        decimal totalPieces = nudPacksPerCarton.Value * nudPiecesPerPack.Value;
                        decimal piecePrice = cartonPrice / totalPieces;
                        nudPieceWholesalePurchase.Value = Math.Round(piecePrice, 2);
                    }
                }
            }
            finally
            {
                isCalculatingPrices = false;
            }
        }
        
        private void PackPurchasePriceChanged(object sender, EventArgs e)
        {
            if (isCalculatingPrices) return;
            
            try
            {
                isCalculatingPrices = true;
                
                // إذا تم تغيير سعر شراء الباكت، نحسب أسعار الكرتون والقطعة
                if (chkPack.Checked && nudPackWholesalePurchase.Value > 0)
                {
                    decimal packPrice = nudPackWholesalePurchase.Value;
                    
                    // حساب سعر الكرتون
                    if (chkCarton.Checked && nudPacksPerCarton.Value > 0)
                    {
                        decimal cartonPrice = packPrice * nudPacksPerCarton.Value;
                        nudCartonWholesalePurchase.Value = Math.Round(cartonPrice, 2);
                    }
                    
                    // حساب سعر القطعة
                    if (chkPiece.Checked && nudPiecesPerPack.Value > 0)
                    {
                        decimal piecePrice = packPrice / nudPiecesPerPack.Value;
                        nudPieceWholesalePurchase.Value = Math.Round(piecePrice, 2);
                    }
                }
            }
            finally
            {
                isCalculatingPrices = false;
            }
        }
        
        private void PiecePurchasePriceChanged(object sender, EventArgs e)
        {
            if (isCalculatingPrices) return;
            
            try
            {
                isCalculatingPrices = true;
                
                // إذا تم تغيير سعر شراء القطعة، نحسب أسعار الباكت والكرتون
                if (chkPiece.Checked && nudPieceWholesalePurchase.Value > 0)
                {
                    decimal piecePrice = nudPieceWholesalePurchase.Value;
                    
                    // حساب سعر الباكت
                    if (chkPack.Checked && nudPiecesPerPack.Value > 0)
                    {
                        decimal packPrice = piecePrice * nudPiecesPerPack.Value;
                        nudPackWholesalePurchase.Value = Math.Round(packPrice, 2);
                        
                        // حساب سعر الكرتون
                        if (chkCarton.Checked && nudPacksPerCarton.Value > 0)
                        {
                            decimal cartonPrice = packPrice * nudPacksPerCarton.Value;
                            nudCartonWholesalePurchase.Value = Math.Round(cartonPrice, 2);
                        }
                    }
                    else if (chkCarton.Checked && nudPiecesPerPack.Value > 0 && nudPacksPerCarton.Value > 0)
                    {
                        // إذا لم يكن الباكت مختاراً، نحسب سعر الكرتون مباشرة
                        decimal totalPieces = nudPacksPerCarton.Value * nudPiecesPerPack.Value;
                        decimal cartonPrice = piecePrice * totalPieces;
                        nudCartonWholesalePurchase.Value = Math.Round(cartonPrice, 2);
                    }
                }
            }
            finally
            {
                isCalculatingPrices = false;
            }
        }
        
        private void ConversionFactorChanged(object sender, EventArgs e)
        {
            if (isCalculatingPrices) return;

            // إعادة حساب أسعار الشراء من الوحدة الأكبر
            if (chkCarton.Checked && nudCartonWholesalePurchase.Value > 0)
                CartonPurchasePriceChanged(sender, e);
            else if (chkPack.Checked && nudPackWholesalePurchase.Value > 0)
                PackPurchasePriceChanged(sender, e);
            else if (chkPiece.Checked && nudPieceWholesalePurchase.Value > 0)
                PiecePurchasePriceChanged(sender, e);

            // إعادة حساب أسعار البيع لكل فئة من الوحدة الأكبر المتاحة
            foreach (string cat in new[] { "WW", "W", "R" })
            {
                string srcUnit = chkCarton.Checked ? "Carton"
                               : chkPack.Checked   ? "Pack"
                               :                     "Piece";
                PropagateSalePrice(sender, srcUnit, cat);
            }
        }

        private void nudPiecesPerPack_ValueChanged(object sender, EventArgs e)
        {

        }

        private void lblPackDistributor_Click(object sender, EventArgs e)
        {

        }

        private void lblPackWholesale_Click(object sender, EventArgs e)
        {

        }
    }
}
