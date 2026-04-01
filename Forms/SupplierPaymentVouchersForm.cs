using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using FirebirdSql.Data.FirebirdClient;
using InventaPro.DAL;
using InventaPro.BLL;
using InventaPro.Helpers;

namespace InventaPro.Forms
{
    public partial class SupplierPaymentVouchersForm : Form
    {
        private int selectedVoucherID = 0;
        private int? _presetSupplierId;
        private decimal? _presetAmount;

        public SupplierPaymentVouchersForm()
        {
            InitializeComponent();
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            switch (keyData)
            {
                case Keys.Enter:
                    if (!(ActiveControl is DataGridView) && !(ActiveControl is NumericUpDown))
                    {
                        SelectNextControl(ActiveControl, true, true, true, true);
                        return true;
                    }
                    break;
                case Keys.P:
                    btnPrint.Focus();
                    return true;
                case Keys.F2:
                    btnNew.Focus();
                    return true;
                case Keys.F9:
                    btnSave_Click(null, null);
                    return true;
                case Keys.Escape:
                    this.Close();
                    return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        /// <summary>فتح النموذج مع تعبئة الشركة (مثلاً من بحث الفواتير عند تسجيل دفعة).</summary>
        public SupplierPaymentVouchersForm(int? supplierId) : this(supplierId, null) { }

        /// <summary>فتح النموذج مع تعبئة الشركة والمبلغ (مثلاً من فاتورة توريد محددة).</summary>
        public SupplierPaymentVouchersForm(int? supplierId, decimal? amountToPay)
        {
            InitializeComponent();
            _presetSupplierId = supplierId;
            _presetAmount = amountToPay;
        }

        private void SupplierPaymentVouchersForm_Load(object sender, EventArgs e)
        {
            LoadSuppliers();
            SetupFilters();
            LoadVouchers(GetSupplierIdFilter(), GetFilterFromDate(), GetFilterToDate());
            LoadDiscountVouchers(GetSupplierIdFilter(), GetFilterFromDate(), GetFilterToDate());
            GenerateVoucherNumber();
            dtpVoucherDate.Value = DateTime.Now;
            nudProfitPercentage.Value = 2.5m;
            CalculateProfit();

            if (_presetSupplierId.HasValue && _presetSupplierId.Value > 0)
            {
                for (int i = 0; i < cmbSupplier.Items.Count; i++)
                {
                    if (cmbSupplier.Items[i] is ComboBoxItem item && item.Value == _presetSupplierId.Value)
                    {
                        cmbSupplier.SelectedIndex = i;
                        break;
                    }
                }
            }
            if (_presetAmount.HasValue && _presetAmount.Value > 0)
                nudAmount.Value = Math.Min(_presetAmount.Value, nudAmount.Maximum);

            cmbSupplier.SelectedIndexChanged += (s, ev) => 
            { 
                RefreshSupplierSummary();
            };
            
            RefreshSupplierSummary();
            
            try { DatabaseUpdater.UpdatePaymentVouchersTable(); } catch { /* عمود قد يكون موجوداً */ }
            FormSmartHelper.SetTabOrderRightToLeft(this);
            UpdateHotkeyLabels();
        }

        private void SetupFilters()
        {
            // إعداد ComboBox للشركات في التصفية
            cmbFilterSupplier.Items.Clear();
            cmbFilterSupplier.Items.Add(new ComboBoxItem { Value = 0, Text = "الكل (جميع الشركات)" });
            foreach (var item in cmbSupplier.Items)
            {
                if (item is ComboBoxItem ci && ci.Value > 0)
                    cmbFilterSupplier.Items.Add(ci);
            }
            cmbFilterSupplier.DisplayMember = "Text";
            cmbFilterSupplier.ValueMember = "Value";
            cmbFilterSupplier.SelectedIndex = 0;

            // إعداد التواريخ الافتراضية
            dtpFilterFrom.Value = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
            dtpFilterTo.Value = DateTime.Today;

            // ربط الأحداث
            cmbFilterSupplier.SelectedIndexChanged += (s, ev) => RefreshVoucherLists();
            dtpFilterFrom.ValueChanged += (s, ev) => RefreshVoucherLists();
            dtpFilterTo.ValueChanged += (s, ev) => RefreshVoucherLists();
        }

        private void RefreshVoucherLists()
        {
            LoadVouchers(GetSupplierIdFilter(), GetFilterFromDate(), GetFilterToDate());
            LoadDiscountVouchers(GetSupplierIdFilter(), GetFilterFromDate(), GetFilterToDate());
        }

        private void RefreshSupplierSummary()
        {
            if (cmbSupplier.SelectedItem is ComboBoxItem ci && ci.Value > 0)
            {
                int supplierID = ci.Value;
                
                // مزامنة فلتر الشركة مع الشركة المختارة في الشاشة الرئيسية لسهولة العرض
                if (cmbFilterSupplier != null)
                {
                    foreach (ComboBoxItem item in cmbFilterSupplier.Items)
                    {
                        if (item.Value == supplierID)
                        {
                            cmbFilterSupplier.SelectedItem = item;
                            break;
                        }
                    }
                }
            }

            RefreshSupplierBalance();
            RefreshSupplierReturns();
            RefreshSupplierDiscounts();
            RefreshTotalSupplierProfit();
        }

        private void RefreshSupplierReturns()
        {
            try
            {
                if (cmbSupplier.SelectedIndex <= 0 || !(cmbSupplier.SelectedItem is ComboBoxItem item))
                {
                    if (lblTotalReturns != null) lblTotalReturns.Text = "إجمالي المرتجعات: -";
                    return;
                }
                
                using (var conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    string query = "SELECT COALESCE(SUM(TOTALRETURNAMOUNT), 0) FROM PURCHASERETURNS WHERE SUPPLIERID = @SupplierID";
                    using (var cmd = new FbCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@SupplierID", item.Value);
                        decimal totalReturns = Convert.ToDecimal(cmd.ExecuteScalar());
                        if (lblTotalReturns != null)
                            lblTotalReturns.Text = $"إجمالي المرتجعات: {totalReturns:N2} ريال";
                    }
                }
            }
            catch
            {
                if (lblTotalReturns != null) lblTotalReturns.Text = "إجمالي المرتجعات: -";
            }
        }

        private void RefreshSupplierDiscounts()
        {
            try
            {
                if (cmbSupplier.SelectedIndex <= 0 || !(cmbSupplier.SelectedItem is ComboBoxItem item))
                {
                    if (lblTotalDiscounts != null) lblTotalDiscounts.Text = "إجمالي الخصومات: -";
                    return;
                }
                
                using (var conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    // الخصومات من فواتير المشتريات + الخصومات من BatchCostAdjustments
                    string query = @"
                        SELECT 
                            (SELECT COALESCE(SUM(DISCOUNTAMOUNT), 0) FROM PURCHASEINVOICES WHERE SUPPLIERID = @SupplierID) +
                            (SELECT COALESCE(SUM(INVENTORYIMPACT), 0) FROM BATCHCOSTADJUSTMENTS WHERE SUPPLIERID = @SupplierID AND STATUS = 'Posted')
                        FROM RDB$DATABASE";
                        
                    using (var cmd = new FbCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@SupplierID", item.Value);
                        decimal totalDiscounts = Convert.ToDecimal(cmd.ExecuteScalar());
                        if (lblTotalDiscounts != null)
                            lblTotalDiscounts.Text = $"إجمالي الخصومات: {totalDiscounts:N2} ريال";
                    }
                }
            }
            catch
            {
                if (lblTotalDiscounts != null) lblTotalDiscounts.Text = "إجمالي الخصومات: -";
            }
        }

        private void UpdateHotkeyLabels()
        {
            try
            {
                if (btnSave != null && btnSave.Text != null && !btnSave.Text.Contains("(F9)")) btnSave.Text += " (F9)";
                if (btnNew != null && btnNew.Text != null && !btnNew.Text.Contains("(F2)")) btnNew.Text += " (F2)";
                if (btnPrint != null && btnPrint.Text != null && !btnPrint.Text.Contains("(P)")) btnPrint.Text += " (P)";
            }
            catch { }
        }

        private void RefreshSupplierBalance()
        {
            try
            {
                if (cmbSupplier.SelectedIndex <= 0 || !(cmbSupplier.SelectedItem is ComboBoxItem item))
                {
                    if (lblSupplierBalance != null) lblSupplierBalance.Text = "المبلغ الآجل للشركة: -";
                return;
            }
            var bll = new SupplierBalanceBLL();
            decimal balance = bll.GetSupplierBalance(item.Value);
            if (lblSupplierBalance != null)
                lblSupplierBalance.Text = $"المبلغ الآجل للشركة: {balance:N2} ريال";
            }
            catch
            {
                if (lblSupplierBalance != null) lblSupplierBalance.Text = "المبلغ الآجل للشركة: -";
            }
        }
        
        private void RefreshTotalSupplierProfit()
        {
            try
            {
                if (cmbSupplier.SelectedIndex <= 0 || !(cmbSupplier.SelectedItem is ComboBoxItem item))
                {
                    if (lblTotalSupplierProfit != null) lblTotalSupplierProfit.Text = "إجمالي نسبة الأرباح من هذه الشركة: -";
                return;
            }
            int supplierID = item.Value;
            decimal total = GetTotalSupplierPaymentProfit(supplierID);
            if (lblTotalSupplierProfit != null)
                lblTotalSupplierProfit.Text = $"إجمالي نسبة الأرباح من هذه الشركة: {total:N2} ريال";
            }
            catch
            {
                if (lblTotalSupplierProfit != null)
                    lblTotalSupplierProfit.Text = "إجمالي نسبة الأرباح من هذه الشركة: -";
            }
        }
        
        private decimal GetTotalSupplierPaymentProfit(int supplierID)
        {
            try
            {
                using (var conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    string query = "SELECT COALESCE(SUM(PROFITAMOUNT), 0) FROM SUPPLIERPAYMENTPROFIT WHERE SUPPLIERID = @SupplierID";
                    using (var cmd = new FbCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@SupplierID", supplierID);
                        object r = cmd.ExecuteScalar();
                        return r != null && r != DBNull.Value ? Convert.ToDecimal(r) : 0;
                    }
                }
            }
            catch { return 0; }
        }
        
        private void nudAmount_ValueChanged(object sender, EventArgs e)
        {
            CalculateProfit();
        }
        
        private void nudProfitPercentage_ValueChanged(object sender, EventArgs e)
        {
            CalculateProfit();
        }
        
        private void CalculateProfit()
        {
            try
            {
                decimal amount = nudAmount.Value;
                decimal profitPercentage = nudProfitPercentage.Value;
                decimal profitAmount = (amount * profitPercentage) / 100;
                
                lblProfitAmountValue.Text = $"{profitAmount:N2} ريال";
            }
            catch
            {
                lblProfitAmountValue.Text = "0.00 ريال";
            }
        }

        private int? GetSupplierIdFilter()
        {
            if (cmbFilterSupplier?.SelectedItem is ComboBoxItem ci && ci.Value > 0) return ci.Value;
            return null;
        }

        private DateTime? GetFilterFromDate()
        {
            return dtpFilterFrom?.Value.Date;
        }

        private DateTime? GetFilterToDate()
        {
            return dtpFilterTo?.Value.Date;
        }

        private void LoadVouchers(int? supplierIdFilter, DateTime? fromDate, DateTime? toDate)
        {
            try
            {
                string query = @"
                    SELECT 
                        pv.VOUCHERID,
                        pv.VOUCHERNUMBER AS VOUCHERNUMBER_AR,
                        pv.VOUCHERDATE AS VOUCHERDATE_AR,
                        s.SUPPLIERNAME AS SUPPLIERNAME_AR,
                        pv.TOTALAMOUNT AS AMOUNT_AR,
                        pv.PAYMENTMETHOD AS PAYMENTMETHOD_AR,
                        COALESCE((SELECT FIRST 1 spp.PROFITPERCENTAGE
                                  FROM SUPPLIERPAYMENTPROFIT spp
                                  WHERE spp.SUPPLIERID = pv.SUPPLIERID
                                    AND CAST(spp.PAYMENTDATE AS DATE) = CAST(pv.VOUCHERDATE AS DATE)
                                  ORDER BY spp.PAYMENTPROFITID DESC), 0) AS PROFITPCT_AR,
                        COALESCE((SELECT FIRST 1 spp.PROFITAMOUNT
                                  FROM SUPPLIERPAYMENTPROFIT spp
                                  WHERE spp.SUPPLIERID = pv.SUPPLIERID
                                    AND CAST(spp.PAYMENTDATE AS DATE) = CAST(pv.VOUCHERDATE AS DATE)
                                  ORDER BY spp.PAYMENTPROFITID DESC), 0) AS PROFITAMOUNT_AR,
                        pv.NOTES AS NOTES_AR
                    FROM PAYMENTVOUCHERS pv
                    LEFT JOIN SUPPLIERS s ON pv.SUPPLIERID = s.SUPPLIERID
                    WHERE (pv.VOUCHERTYPE = 'Payment' OR pv.VOUCHERTYPE = 'صرف') AND pv.SUPPLIERID IS NOT NULL";
                if (supplierIdFilter.HasValue && supplierIdFilter.Value > 0)
                    query += " AND pv.SUPPLIERID = @SupplierID";
                if (fromDate.HasValue)
                    query += " AND CAST(pv.VOUCHERDATE AS DATE) >= @FromDate";
                if (toDate.HasValue)
                    query += " AND CAST(pv.VOUCHERDATE AS DATE) <= @ToDate";
                query += " ORDER BY pv.VOUCHERDATE DESC, pv.VOUCHERID DESC";

                using (var conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    var cmd = new FbCommand(query, conn);
                    if (supplierIdFilter.HasValue && supplierIdFilter.Value > 0)
                        cmd.Parameters.AddWithValue("@SupplierID", supplierIdFilter.Value);
                    if (fromDate.HasValue)
                        cmd.Parameters.AddWithValue("@FromDate", fromDate.Value);
                    if (toDate.HasValue)
                        cmd.Parameters.AddWithValue("@ToDate", toDate.Value);
                    var adapter = new FbDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dgvVouchers.DataSource = dt;
                    GridHelper.ApplyStyle(dgvVouchers);
                    GridHelper.SetColumn(dgvVouchers, "VOUCHERID",         "", visible: false);
                    GridHelper.SetColumn(dgvVouchers, "VOUCHERNUMBER_AR",  "رقم السند",       130);
                    GridHelper.SetColumn(dgvVouchers, "VOUCHERDATE_AR",    "التاريخ",          110, align: DataGridViewContentAlignment.MiddleCenter);
                    GridHelper.SetColumn(dgvVouchers, "SUPPLIERNAME_AR",   "الشركة",           180);
                    GridHelper.SetColumn(dgvVouchers, "AMOUNT_AR",         "المبلغ",           110);
                    GridHelper.SetColumn(dgvVouchers, "PAYMENTMETHOD_AR",  "طريقة الدفع",     120, align: DataGridViewContentAlignment.MiddleCenter);
                    GridHelper.SetColumn(dgvVouchers, "PROFITPCT_AR",      "نسبة الربح %",     90, align: DataGridViewContentAlignment.MiddleCenter);
                    GridHelper.SetColumn(dgvVouchers, "PROFITAMOUNT_AR",   "مبلغ الربح",      110);
                    GridHelper.SetColumn(dgvVouchers, "NOTES_AR",          "ملاحظات",         180);
                    GridHelper.ApplySmartFormat(dgvVouchers, "AMOUNT_AR", "PROFITPCT_AR", "PROFITAMOUNT_AR");
                    GridHelper.ApplyDateFormat(dgvVouchers, "VOUCHERDATE_AR");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في تحميل السندات: {ex.Message}", "خطأ",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadDiscountVouchers(int? supplierIdFilter, DateTime? fromDate, DateTime? toDate)
        {
            try
            {
                string query = @"
                    SELECT 
                        b.ADJUSTMENTID AS ADJUSTMENTID_AR,
                        b.CREATEDAT AS VOUCHERDATE_AR,
                        s.SUPPLIERNAME AS SUPPLIERNAME_AR,
                        COALESCE(pr.PRODUCTNAME, '') AS PRODUCTNAME_AR,
                        COALESCE(u.UNITNAME, '') AS UNITNAME_AR,
                        b.REMAININGQTY AS REMAININGQTY_AR,
                        b.OLDCOST AS OLDCOST_AR,
                        b.NEWCOST AS NEWCOST_AR,
                        b.INVENTORYIMPACT AS DISCOUNTAMOUNT_AR,
                        CASE WHEN COALESCE(f.SALEPRICE_OVERRIDE,0) > 0 THEN 'مخفض' ELSE 'عادي' END AS STOCKTYPE_AR,
                        b.TRANSACTIONID AS TRANSACTIONID_AR
                    FROM BATCHCOSTADJUSTMENTS b
                    LEFT JOIN SUPPLIERS s ON b.SUPPLIERID = s.SUPPLIERID
                    LEFT JOIN INVENTORYFIFOLAYERS f ON b.LAYERID = f.LAYERID
                    LEFT JOIN PRODUCTS pr ON f.PRODUCTID = pr.PRODUCTID
                    LEFT JOIN PRODUCTUNITS u ON (
                        SELECT FIRST 1 pd.UNITID FROM PURCHASEDETAILS pd
                        WHERE pd.PURCHASEID = f.REFERENCEID AND pd.PRODUCTID = f.PRODUCTID
                    ) = u.UNITID
                    WHERE b.STATUS = 'Posted'";
                if (supplierIdFilter.HasValue && supplierIdFilter.Value > 0)
                    query += " AND b.SUPPLIERID = @SupplierID";
                if (fromDate.HasValue)
                    query += " AND CAST(b.CREATEDAT AS DATE) >= @FromDate";
                if (toDate.HasValue)
                    query += " AND CAST(b.CREATEDAT AS DATE) <= @ToDate";
                query += " ORDER BY b.CREATEDAT DESC, b.ADJUSTMENTID DESC";

                using (var conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    var cmd = new FbCommand(query, conn);
                    if (supplierIdFilter.HasValue && supplierIdFilter.Value > 0)
                        cmd.Parameters.AddWithValue("@SupplierID", supplierIdFilter.Value);
                    if (fromDate.HasValue)
                        cmd.Parameters.AddWithValue("@FromDate", fromDate.Value);
                    if (toDate.HasValue)
                        cmd.Parameters.AddWithValue("@ToDate", toDate.Value);
                    var adapter = new FbDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dgvDiscountVouchers.DataSource = dt;
                    GridHelper.ApplyStyle(dgvDiscountVouchers);
                    GridHelper.SetColumn(dgvDiscountVouchers, "ADJUSTMENTID_AR",  "رقم سند الخصم",       120);
                    GridHelper.SetColumn(dgvDiscountVouchers, "VOUCHERDATE_AR",   "التاريخ",              110, align: DataGridViewContentAlignment.MiddleCenter);
                    GridHelper.SetColumn(dgvDiscountVouchers, "SUPPLIERNAME_AR",  "الشركة",               160);
                    GridHelper.SetColumn(dgvDiscountVouchers, "PRODUCTNAME_AR",   "المنتج",               180);
                    GridHelper.SetColumn(dgvDiscountVouchers, "UNITNAME_AR",      "الوحدة",                80);
                    GridHelper.SetColumn(dgvDiscountVouchers, "REMAININGQTY_AR",  "الكمية المتبقية",      110);
                    GridHelper.SetColumn(dgvDiscountVouchers, "STOCKTYPE_AR",     "النوع",                 80, align: DataGridViewContentAlignment.MiddleCenter);
                    GridHelper.SetColumn(dgvDiscountVouchers, "OLDCOST_AR",       "التكلفة القديمة",      110);
                    GridHelper.SetColumn(dgvDiscountVouchers, "NEWCOST_AR",       "التكلفة الجديدة",      110);
                    GridHelper.SetColumn(dgvDiscountVouchers, "DISCOUNTAMOUNT_AR","مبلغ الخصم",           120);
                    GridHelper.SetColumn(dgvDiscountVouchers, "TRANSACTIONID_AR", "", visible: false);
                    GridHelper.ApplySmartFormat(dgvDiscountVouchers, "REMAININGQTY_AR", "OLDCOST_AR", "NEWCOST_AR", "DISCOUNTAMOUNT_AR");
                    GridHelper.ApplyDateFormat(dgvDiscountVouchers, "VOUCHERDATE_AR");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في تحميل سندات الخصم: {ex.Message}", "خطأ",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void tabMain_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (tabMain.SelectedTab == tabDiscounts)
                LoadDiscountVouchers(GetSupplierIdFilter(), GetFilterFromDate(), GetFilterToDate());
        }

        private void LoadSuppliers()
        {
            try
            {
                string query = @"
                    SELECT SUPPLIERID, SUPPLIERNAME 
                    FROM SUPPLIERS 
                    WHERE ISACTIVE = 1 
                    ORDER BY SUPPLIERNAME";

                using (var conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    var cmd    = new FbCommand(query, conn);
                    var reader = cmd.ExecuteReader();

                    cmbSupplier.Items.Clear();
                    cmbSupplier.Items.Add("-- اختر الشركة --");

                    var autoSource = new AutoCompleteStringCollection();
                    while (reader.Read())
                    {
                        var item = new ComboBoxItem
                        {
                            Value = reader.GetInt32(0),
                            Text  = reader.GetString(1)
                        };
                        cmbSupplier.Items.Add(item);
                        autoSource.Add(item.Text);
                    }

                    cmbSupplier.DisplayMember = "Text";
                    cmbSupplier.ValueMember   = "Value";
                    cmbSupplier.SelectedIndex = 0;

                    // AutoComplete — يجب تعيين DropDownStyle أولاً ثم AutoComplete
                    cmbSupplier.DropDownStyle            = ComboBoxStyle.DropDown;
                    cmbSupplier.AutoCompleteMode         = AutoCompleteMode.SuggestAppend;
                    cmbSupplier.AutoCompleteSource       = AutoCompleteSource.CustomSource;
                    cmbSupplier.AutoCompleteCustomSource = autoSource;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في تحميل الشركات: {ex.Message}", "خطأ",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ClearForm()
        {
            selectedVoucherID = 0;
            GenerateVoucherNumber();
            dtpVoucherDate.Value = DateTime.Now;
            cmbSupplier.SelectedIndex = 0;
            nudAmount.Value = 0;
            nudProfitPercentage.Value = 2.5m;
            cmbPaymentMethod.SelectedIndex = 0;
            txtNotes.Clear();
            if (txtSupplierReceiptNo != null) txtSupplierReceiptNo.Clear();
            btnSave.Text = "حفظ";
            btnSave.Enabled = true;
            btnSave.Visible = true;
            SetVoucherFieldsEditable(true);
            CalculateProfit();
        }

        private void SetVoucherFieldsEditable(bool editable)
        {
            cmbSupplier.Enabled = editable;
            nudAmount.Enabled = editable;
            dtpVoucherDate.Enabled = editable;
            cmbPaymentMethod.Enabled = editable;
            txtNotes.Enabled = editable;
            nudProfitPercentage.Enabled = editable;
            if (txtSupplierReceiptNo != null) txtSupplierReceiptNo.Enabled = editable;
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        private void GenerateVoucherNumber()
        {
            try
            {
                // رقم تسلسلي خاص بكل شركة من SUPPLIERS.LASTPAYMENTVOUCHERNUMBER
                int? supplierId = null;
                if (cmbSupplier.SelectedItem is ComboBoxItem item && item.Value > 0)
                    supplierId = item.Value;

                if (!supplierId.HasValue)
                {
                    txtVoucherNumber.Text = $"PAY-{DateTime.Now:yyyyMMddHHmmss}";
                    return;
                }

                using (var conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    using (var tran = conn.BeginTransaction())
                    {
                        string prefix = "PAY";
                        int lastNumber = 0;

                        using (var cmd = new FbCommand(
                            "SELECT COALESCE(INVOICEPREFIX,'') AS INVOICEPREFIX, COALESCE(LASTPAYMENTVOUCHERNUMBER,0) AS LASTNUM FROM SUPPLIERS WHERE SUPPLIERID=@Id",
                            conn, tran))
                        {
                            cmd.Parameters.AddWithValue("@Id", supplierId.Value);
                            using (var r = cmd.ExecuteReader())
                            {
                                if (r.Read())
                                {
                                    string p = r["INVOICEPREFIX"]?.ToString();
                                    prefix = string.IsNullOrWhiteSpace(p) ? $"S{supplierId}-PAY" : $"{p}-PAY";
                                    lastNumber = Convert.ToInt32(r["LASTNUM"]);
                                }
                            }
                        }

                        int next = lastNumber + 1;
                        using (var upd = new FbCommand(
                            "UPDATE SUPPLIERS SET LASTPAYMENTVOUCHERNUMBER=@N WHERE SUPPLIERID=@Id", conn, tran))
                        {
                            upd.Parameters.AddWithValue("@N", next);
                            upd.Parameters.AddWithValue("@Id", supplierId.Value);
                            upd.ExecuteNonQuery();
                        }
                        tran.Commit();
                        txtVoucherNumber.Text = $"{prefix}-{next:D5}";
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في توليد رقم السند: {ex.Message}", "خطأ",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (selectedVoucherID != 0)
            {
                MessageBox.Show("السند محفوظ ولا يمكن تعديله. استخدم زر (جديد) لإضافة سند جديد.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (!ValidateForm())
                return;

            try
            {
                using (var conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    using (var transaction = conn.BeginTransaction())
                    {
                        try
                        {
                            string query;
                            int voucherID = selectedVoucherID;
                            
                            if (selectedVoucherID == 0)
                            {
                                // إضافة سند جديد
                                query = @"
                                    INSERT INTO PAYMENTVOUCHERS 
                                    (VOUCHERNUMBER, VOUCHERTYPE, VOUCHERDATE, SUPPLIERID, PARTYNAME, TOTALAMOUNT, PAYMENTMETHOD, NOTES, SUPPLIERRECEIPTNO, STATUS, ISACTIVE, CREATEDBY, CREATEDAT)
                                    VALUES 
                                    (@VoucherNumber, 'Payment', @VoucherDate, @SupplierID, @PartyName, @Amount, @PaymentMethod, @Notes, @SupplierReceiptNo, 'مكتمل', 1, 1, CURRENT_TIMESTAMP)
                                    RETURNING VOUCHERID";
                                var cmd = new FbCommand(query, conn, transaction);
                                cmd.Parameters.AddWithValue("@VoucherNumber", txtVoucherNumber.Text);
                                cmd.Parameters.AddWithValue("@VoucherDate", dtpVoucherDate.Value.ToString("yyyy-MM-dd"));
                                int supplierID = 0;
                                string supplierName = "";
                                if (cmbSupplier.SelectedIndex > 0)
                                {
                                    var item = (ComboBoxItem)cmbSupplier.SelectedItem;
                                    supplierID = item.Value;
                                    supplierName = item.Text;
                                }
                                cmd.Parameters.AddWithValue("@SupplierID", supplierID > 0 ? (object)supplierID : DBNull.Value);
                                cmd.Parameters.AddWithValue("@PartyName", supplierName);
                                cmd.Parameters.AddWithValue("@Amount", nudAmount.Value);
                                cmd.Parameters.AddWithValue("@PaymentMethod", cmbPaymentMethod.Text);
                                cmd.Parameters.AddWithValue("@Notes", txtNotes.Text);
                                cmd.Parameters.AddWithValue("@SupplierReceiptNo", (object)(txtSupplierReceiptNo != null ? txtSupplierReceiptNo.Text.Trim() : null) ?? DBNull.Value);
                                
                                voucherID = Convert.ToInt32(cmd.ExecuteScalar());
                                
                                // توزيع مبلغ الدفع على فواتير التوريد المعلقة وتحديث PAIDAMOUNT (ترابط دفعات الشركات)
                                if (supplierID > 0 && nudAmount.Value > 0)
                                {
                                    decimal remainingToAllocate = nudAmount.Value;
                                    string pendingQuery = @"
                                        SELECT PURCHASEID, INVOICENUMBER, TOTALAMOUNT,
                                               COALESCE(PAIDAMOUNT, 0) AS PAIDAMOUNT,
                                               (TOTALAMOUNT - COALESCE(PAIDAMOUNT, 0)) AS REMAININGAMOUNT
                                        FROM PURCHASEINVOICES
                                        WHERE SUPPLIERID = @SupplierID AND COALESCE(ISACTIVE, 1) = 1
                                          AND (TOTALAMOUNT - COALESCE(PAIDAMOUNT, 0)) > 0
                                        ORDER BY INVOICEDATE ASC, PURCHASEID ASC";
                                    using (var pendingCmd = new FbCommand(pendingQuery, conn, transaction))
                                    {
                                        pendingCmd.Parameters.AddWithValue("@SupplierID", supplierID);
                                        using (var reader = pendingCmd.ExecuteReader())
                                        {
                                            while (reader.Read() && remainingToAllocate > 0)
                                            {
                                                int purchaseID = reader.GetInt32(0);
                                                string invNumber = reader.IsDBNull(1) ? "" : reader.GetString(1);
                                                decimal totalAmount = reader.GetDecimal(2);
                                                decimal previousPaid = reader.GetDecimal(3);
                                                decimal remainingAmount = reader.GetDecimal(4);
                                                decimal alloc = Math.Min(remainingToAllocate, remainingAmount);
                                                if (alloc <= 0) continue;
                                                decimal newPaid = previousPaid + alloc;
                                                decimal remainingAfter = totalAmount - newPaid;
                                                remainingToAllocate -= alloc;
                                                
                                                string insDetail = @"
                                                    INSERT INTO PAYMENTVOUCHERDETAILS 
                                                    (VOUCHERID, PURCHASEINVOICEID, INVOICENUMBER, INVOICETOTALAMOUNT, PREVIOUSPAIDAMOUNT, PAIDAMOUNT, REMAININGAMOUNT, NOTES)
                                                    VALUES (@VoucherID, @PurchaseID, @InvNumber, @TotalAmount, @PrevPaid, @PaidAmount, @RemainingAmount, @Notes)";
                                                using (var detailCmd = new FbCommand(insDetail, conn, transaction))
                                                {
                                                    detailCmd.Parameters.AddWithValue("@VoucherID", voucherID);
                                                    detailCmd.Parameters.AddWithValue("@PurchaseID", purchaseID);
                                                    detailCmd.Parameters.AddWithValue("@InvNumber", (object)invNumber ?? DBNull.Value);
                                                    detailCmd.Parameters.AddWithValue("@TotalAmount", totalAmount);
                                                    detailCmd.Parameters.AddWithValue("@PrevPaid", previousPaid);
                                                    detailCmd.Parameters.AddWithValue("@PaidAmount", alloc);
                                                    detailCmd.Parameters.AddWithValue("@RemainingAmount", remainingAfter);
                                                    detailCmd.Parameters.AddWithValue("@Notes", DBNull.Value);
                                                    detailCmd.ExecuteNonQuery();
                                                }
                                                string updInv = @"UPDATE PURCHASEINVOICES SET PAIDAMOUNT = PAIDAMOUNT + @Alloc WHERE PURCHASEID = @PurchaseID";
                                                using (var updCmd = new FbCommand(updInv, conn, transaction))
                                                {
                                                    updCmd.Parameters.AddWithValue("@Alloc", alloc);
                                                    updCmd.Parameters.AddWithValue("@PurchaseID", purchaseID);
                                                    updCmd.ExecuteNonQuery();
                                                }
                                            }
                                        }
                                    }
                                }
                                
                                // حفظ الربح في جدول SUPPLIERPAYMENTPROFIT
                                if (supplierID > 0 && nudAmount.Value > 0)
                                {
                                    decimal profitAmount = (nudAmount.Value * nudProfitPercentage.Value) / 100;
                                    
                                    string profitQuery = @"
                                        INSERT INTO SUPPLIERPAYMENTPROFIT 
                                        (SUPPLIERID, PAYMENTAMOUNT, PROFITPERCENTAGE, PROFITAMOUNT, PAYMENTDATE, NOTES, CREATEDBY, CREATEDAT)
                                        VALUES 
                                        (@SupplierID, @PaymentAmount, @ProfitPercentage, @ProfitAmount, @PaymentDate, @Notes, @CreatedBy, CURRENT_TIMESTAMP)";
                                    
                                    var profitCmd = new FbCommand(profitQuery, conn, transaction);
                                    profitCmd.Parameters.AddWithValue("@SupplierID", supplierID);
                                    profitCmd.Parameters.AddWithValue("@PaymentAmount", nudAmount.Value);
                                    profitCmd.Parameters.AddWithValue("@ProfitPercentage", nudProfitPercentage.Value);
                                    profitCmd.Parameters.AddWithValue("@ProfitAmount", profitAmount);
                                    profitCmd.Parameters.AddWithValue("@PaymentDate", dtpVoucherDate.Value);
                                    profitCmd.Parameters.AddWithValue("@Notes", $"ربح من سند دفع رقم: {txtVoucherNumber.Text}");
                                    profitCmd.Parameters.AddWithValue("@CreatedBy", 1); // User ID
                                    
                                    profitCmd.ExecuteNonQuery();
                                }
                            }
                            transaction.Commit();

                            if (selectedVoucherID == 0 && voucherID > 0 && nudAmount.Value > 0)
                            {
                                try
                                {
                                    var accountingBLL = new AccountingBLL();
                                    decimal commission = (nudAmount.Value * nudProfitPercentage.Value) / 100;
                                    accountingBLL.PostSupplierPaymentTransaction(
                                        voucherID, txtVoucherNumber.Text, nudAmount.Value,
                                        cmbPaymentMethod.Text,
                                        transactionDate: dtpVoucherDate.Value,
                                        commissionAmount: commission);
                                }
                                catch (Exception accEx)
                                {
                                    MessageBox.Show($"تم حفظ السند. تحذير: لم يتم ترحيل القيد المحاسبي: {accEx.Message}", "تنبيه",
                                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                }
                            }

                            string successMessage = selectedVoucherID == 0 ? "تم حفظ السند بنجاح" : "تم تحديث السند بنجاح";
                            int supplierIDForMsg = 0;
                            if (cmbSupplier.SelectedIndex > 0 && cmbSupplier.SelectedItem is ComboBoxItem selItem)
                                supplierIDForMsg = selItem.Value;
                            if (selectedVoucherID == 0 && nudAmount.Value > 0)
                            {
                                decimal profitAmount = (nudAmount.Value * nudProfitPercentage.Value) / 100;
                                successMessage += $"\n\n💰 ربح هذه الدفعة: {profitAmount:N2} ريال ({nudProfitPercentage.Value}%)";
                                if (supplierIDForMsg > 0)
                                {
                                    decimal totalSupplierProfit = GetTotalSupplierPaymentProfit(supplierIDForMsg);
                                    successMessage += $"\n\n📊 إجمالي نسبة الأرباح من هذه الشركة: {totalSupplierProfit:N2} ريال";
                                }
                            }
                            
                            MessageBox.Show(successMessage, "نجح", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            LoadVouchers(GetSupplierIdFilter(), GetFilterFromDate(), GetFilterToDate());
                            LoadDiscountVouchers(GetSupplierIdFilter(), GetFilterFromDate(), GetFilterToDate());
                            RefreshSupplierBalance();
                            ClearForm();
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
                MessageBox.Show($"خطأ في حفظ السند: {ex.Message}", "خطأ",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool ValidateForm()
        {
            if (string.IsNullOrWhiteSpace(txtVoucherNumber.Text))
            {
                MessageBox.Show("الرجاء إدخال رقم السند", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtVoucherNumber.Focus();
                return false;
            }

            if (cmbSupplier.SelectedIndex <= 0)
            {
                MessageBox.Show("الرجاء اختيار الشركة", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbSupplier.Focus();
                return false;
            }

            if (nudAmount.Value <= 0)
            {
                MessageBox.Show("الرجاء إدخال المبلغ", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                nudAmount.Focus();
                return false;
            }

            if (cmbPaymentMethod.SelectedIndex < 0)
            {
                MessageBox.Show("الرجاء اختيار طريقة الدفع", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbPaymentMethod.Focus();
                return false;
            }

            return true;
        }

        private void dgvVouchers_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                int voucherID = Convert.ToInt32(dgvVouchers.Rows[e.RowIndex].Cells["VOUCHERID"].Value);
                LoadVoucherData(voucherID);
            }
        }

        private void LoadVoucherData(int voucherID)
        {
            try
            {
                using (var conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    string query = @"
                        SELECT VOUCHERNUMBER, VOUCHERDATE, SUPPLIERID, TOTALAMOUNT, PAYMENTMETHOD, NOTES
                        FROM PAYMENTVOUCHERS
                        WHERE VOUCHERID = @VoucherID";
                    var cmd = new FbCommand(query, conn);
                    cmd.Parameters.AddWithValue("@VoucherID", voucherID);
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            selectedVoucherID = voucherID;
                            txtVoucherNumber.Text = reader.GetString(0);
                            dtpVoucherDate.Value = reader.GetDateTime(1);
                            if (!reader.IsDBNull(2))
                            {
                                int supplierID = reader.GetInt32(2);
                                for (int i = 0; i < cmbSupplier.Items.Count; i++)
                                {
                                    if (cmbSupplier.Items[i] is ComboBoxItem item && item.Value == supplierID)
                                    {
                                        cmbSupplier.SelectedIndex = i;
                                        break;
                                    }
                                }
                            }
                            nudAmount.Value = reader.GetDecimal(3);
                            cmbPaymentMethod.Text = reader.IsDBNull(4) ? "" : reader.GetString(4);
                            txtNotes.Text = reader.IsDBNull(5) ? "" : reader.GetString(5);
                            SetVoucherFieldsEditable(false);
                            btnSave.Visible = false;
                            btnSave.Enabled = false;
                        }
                    }
                    if (selectedVoucherID == voucherID && txtSupplierReceiptNo != null)
                    {
                        try
                        {
                            string q2 = "SELECT COALESCE(SUPPLIERRECEIPTNO, '') FROM PAYMENTVOUCHERS WHERE VOUCHERID = @VoucherID";
                            using (var cmd2 = new FbCommand(q2, conn))
                            {
                                cmd2.Parameters.AddWithValue("@VoucherID", voucherID);
                                object v = cmd2.ExecuteScalar();
                                txtSupplierReceiptNo.Text = v != null && v != DBNull.Value ? v.ToString() : "";
                            }
                        }
                        catch { /* عمود قد يكون غير موجود */ }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في تحميل بيانات السند: {ex.Message}", "خطأ",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvVouchers.SelectedRows.Count == 0)
            {
                MessageBox.Show("الرجاء اختيار سند للحذف", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var result = MessageBox.Show("هل أنت متأكد من حذف هذا السند؟", "تأكيد الحذف",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                try
                {
                    int selectedVoucherID = Convert.ToInt32(dgvVouchers.SelectedRows[0].Cells["VOUCHERID"].Value);

                    using (var conn = DatabaseConnection.GetConnection())
                    {
                        conn.Open();
                        string query = "DELETE FROM PAYMENTVOUCHERS WHERE VOUCHERID = @VoucherID";
                        var cmd = new FbCommand(query, conn);
                        cmd.Parameters.AddWithValue("@VoucherID", selectedVoucherID);
                        cmd.ExecuteNonQuery();

                        MessageBox.Show("تم حذف السند بنجاح", "نجح", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadVouchers(GetSupplierIdFilter(), GetFilterFromDate(), GetFilterToDate());
                        LoadDiscountVouchers(GetSupplierIdFilter(), GetFilterFromDate(), GetFilterToDate());
                        RefreshSupplierBalance();
                        ClearForm();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"خطأ في حذف السند: {ex.Message}", "خطأ",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            if (dgvVouchers.SelectedRows.Count == 0)
            {
                MessageBox.Show("الرجاء اختيار سند للطباعة", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                int voucherId = Convert.ToInt32(dgvVouchers.SelectedRows[0].Cells["VOUCHERID"].Value);
                var printer = new InventaPro.Helpers.VoucherPrinter();
                printer.PrintPaymentVoucher(voucherId);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في الطباعة: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        
        // Helper class for ComboBox items
        private class ComboBoxItem
        {
            public int Value { get; set; }
            public string Text { get; set; }
            public override string ToString() => Text;
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void lblTotalDiscounts_Click(object sender, EventArgs e)
        {

        }
    }
}
