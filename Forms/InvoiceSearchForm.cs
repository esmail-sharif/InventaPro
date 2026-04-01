using System;
using System.Data;
using FirebirdSql.Data.FirebirdClient;
using System.Windows.Forms;
using InventaPro.DAL;
using InventaPro.BLL;
using InventaPro.Helpers;

namespace InventaPro.Forms
{
    public partial class InvoiceSearchForm : Form
    {
        private DataTable resultsTable;
        private DataTable fullResultsTable; // جميع النتائج قبل Pagination
        private PaginationHelper pagination;

        private string defaultFilter = "";

        public InvoiceSearchForm()
        {
            InitializeComponent();
            pagination = new PaginationHelper();
        }

        public InvoiceSearchForm(string filterType)
        {
            InitializeComponent();
            pagination = new PaginationHelper();
            defaultFilter = filterType;
        }

        public void SetDefaultFilter(string filterType)
        {
            defaultFilter = filterType;
        }

        private void InvoiceSearchForm_Load(object sender, EventArgs e)
        {
            InitializeFilters();
            InitializePagination();
            LoadAllRecords();
            FormSmartHelper.SetTabOrderRightToLeft(this);
            UpdateHotkeyLabels();
        }
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            switch (keyData)
            {
                case Keys.P:
                    btnPrint.Focus();
                    return true;

                
                case Keys.F1:
                    btnViewDetails.Focus();
                    return true;

                case Keys.F3:
                    btnRegisterPayment.Focus();
                    return true;

                case Keys.F7:
                    btnReturn.Focus();
                    return true;

                case Keys.F5:
                    LoadAllRecords();
                    return true;

                case Keys.Enter:
                    if (dgvResults.Focused && dgvResults.SelectedRows.Count > 0)
                    {
                        ShowDetails();
                        return true;
                    }
                    else
                    {
                        btnSearch.Focus();
                        return true;
                    }

                case Keys.PageDown:
                    if (pagination.HasNextPage)
                    {
                        pagination.NextPage();
                        ApplyPagination();
                    }
                    return true;
                case Keys.PageUp:
                    if (pagination.HasPreviousPage)
                    {
                        pagination.PreviousPage();
                        ApplyPagination();
                    }
                    return true;


                case Keys.Escape:
                    this.Close();
                    return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        private void InitializePagination()
        {
            // إعداد ComboBox لاختيار عدد السجلات
            cmbPageSize.Items.Clear();
            cmbPageSize.Items.AddRange(new object[] { 25, 50, 100, 200 });
            cmbPageSize.SelectedItem = 50;
            
            // ربط الأحداث
            cmbPageSize.SelectedIndexChanged += cmbPageSize_SelectedIndexChanged;
        }

        private void InitializeFilters()
        {
            // نوع السجل
            cmbRecordType.Items.Clear();
            cmbRecordType.Items.Add("الكل");
            cmbRecordType.Items.Add("فواتير المبيعات");
            cmbRecordType.Items.Add("فواتير التوريد");
            cmbRecordType.Items.Add("سندات القبض");
            cmbRecordType.Items.Add("سندات الصرف");
            
            // تعيين الفلترة الافتراضية
            if (!string.IsNullOrEmpty(defaultFilter))
            {
                int index = cmbRecordType.Items.IndexOf(defaultFilter);
                if (index >= 0)
                {
                    cmbRecordType.SelectedIndex = index;
                }
                else
                {
                    cmbRecordType.SelectedIndex = 0;
                }
            }
            else
            {
                cmbRecordType.SelectedIndex = 0;
            }

            // حالة الدفع
            cmbPaymentStatus.Items.Clear();
            cmbPaymentStatus.Items.Add("الكل");
            cmbPaymentStatus.Items.Add("معلقة");
            cmbPaymentStatus.Items.Add("مسددة");
            cmbPaymentStatus.SelectedIndex = 0;

            // التواريخ
            dtpFromDate.Value = DateTime.Now.AddMonths(-1);
            dtpToDate.Value = DateTime.Now;
        }

        private void LoadAllRecords()
        {
            try
            {
                string recordType = cmbRecordType.Text;
                string paymentStatus = cmbPaymentStatus.Text;
                string searchText = txtSearch.Text.Trim();
                string productSearch = txtProductSearch.Text.Trim();
                DateTime fromDate = dtpFromDate.Value.Date;
                DateTime toDate = dtpToDate.Value.Date.AddDays(1).AddSeconds(-1);

                using (var conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    
                    string query = BuildSearchQuery(recordType, paymentStatus, searchText, productSearch, fromDate, toDate);
                    
                    var cmd = new FbCommand(query, conn);
                    AddSearchParameters(cmd, recordType, paymentStatus, searchText, productSearch, fromDate, toDate);
                    
                    var adapter = new FbDataAdapter(cmd);
                    fullResultsTable = new DataTable();
                    adapter.Fill(fullResultsTable);
                    
                    // تطبيق Pagination
                    ApplyPagination();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في تحميل البيانات: {ex.Message}", "خطأ",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ApplyPagination()
        {
            if (fullResultsTable == null || fullResultsTable.Rows.Count == 0)
            {
                dgvResults.DataSource = null;
                UpdatePaginationInfo();
                UpdateSummary();
                return;
            }

            // الحصول على الصفحة الحالية
            resultsTable = pagination.GetPage(fullResultsTable);
            dgvResults.DataSource = resultsTable;
            
            FormatDataGrid();
            UpdatePaginationInfo();
            UpdateSummary();
        }

        private void UpdatePaginationInfo()
        {
            lblPageInfo.Text = pagination.GetPageInfo();
            
            // تحديث حالة الأزرار
            btnFirstPage.Enabled = pagination.HasPreviousPage;
            btnPreviousPage.Enabled = pagination.HasPreviousPage;
            btnNextPage.Enabled = pagination.HasNextPage;
            btnLastPage.Enabled = pagination.HasNextPage;
        }

        private void UpdateHotkeyLabels()
        {
            try
            {
                if (btnPrint != null && btnPrint.Text != null && !btnPrint.Text.Contains("(P)")) btnPrint.Text += " (P)";
                if (btnViewDetails != null && btnViewDetails.Text != null && !btnViewDetails.Text.Contains("(F1)")) btnViewDetails.Text += " (F1)";
                if (btnRegisterPayment != null && btnRegisterPayment.Text != null && !btnRegisterPayment.Text.Contains("(F3)")) btnRegisterPayment.Text += " (F3)";
                if (btnReturn != null && btnReturn.Text != null && !btnReturn.Text.Contains("(F7)")) btnReturn.Text += " (F7)";
            }
            catch { }
        }
        private string BuildSearchQuery(string recordType, string paymentStatus, string searchText, 
            string productSearch, DateTime fromDate, DateTime toDate)
        {
            string query = "";

            // فواتير المبيعات (مع احتساب الخصم والمرتجع)
            if (recordType == "الكل" || recordType == "فواتير المبيعات")
            {
                query += @"
                    SELECT 
                        'مبيعات' AS ""النوع"",
                        s.SALEID AS ""المعرف"",
                        s.CUSTOMERID AS ""PartyID"",
                        s.INVOICENUMBER AS ""الرقم"",
                        s.INVOICEDATE AS ""التاريخ"",
                        c.CUSTOMERNAME AS ""الطرف"",
                        s.TOTALAMOUNT AS ""الإجمالي"",
                        COALESCE(s.DISCOUNTAMOUNT, 0) AS DISCOUNT_COL,
                        (SELECT COALESCE(SUM(r.TOTALAMOUNT), 0) FROM SALERETURNS r WHERE r.SALEID = s.SALEID) AS RETURN_COL,
                        (s.TOTALAMOUNT - COALESCE(s.DISCOUNTAMOUNT, 0) - (SELECT COALESCE(SUM(r.TOTALAMOUNT), 0) FROM SALERETURNS r WHERE r.SALEID = s.SALEID)) AS ""الصافي"",
                        s.PAIDAMOUNT AS ""المدفوع"",
                        (s.TOTALAMOUNT - COALESCE(s.DISCOUNTAMOUNT, 0) - (SELECT COALESCE(SUM(r.TOTALAMOUNT), 0) FROM SALERETURNS r WHERE r.SALEID = s.SALEID) - s.PAIDAMOUNT) AS ""المتبقي"",
                        s.PAYMENTTYPE AS ""طريقة_الدفع"",
                        CASE 
                            WHEN (s.TOTALAMOUNT - COALESCE(s.DISCOUNTAMOUNT, 0) - (SELECT COALESCE(SUM(r.TOTALAMOUNT), 0) FROM SALERETURNS r WHERE r.SALEID = s.SALEID) - s.PAIDAMOUNT) > 0 THEN 'معلقة'
                            ELSE 'مسددة'
                        END AS ""الحالة""
                    FROM SALEINVOICES s
                    LEFT JOIN CUSTOMERS c ON s.CUSTOMERID = c.CUSTOMERID
                    WHERE s.ISACTIVE = 1 AND s.INVOICEDATE BETWEEN @FromDate AND @ToDate";

                if (!string.IsNullOrWhiteSpace(searchText))
                {
                    query += " AND (s.INVOICENUMBER LIKE @Search OR c.CUSTOMERNAME LIKE @Search)";
                }

                if (!string.IsNullOrWhiteSpace(productSearch))
                {
                    query += @" AND EXISTS (
                        SELECT 1 FROM SALEDETAILS sd
                        INNER JOIN PRODUCTS p ON sd.PRODUCTID = p.PRODUCTID
                        WHERE sd.SALEID = s.SALEID AND p.PRODUCTNAME LIKE @ProductSearch
                    )";
                }

                if (paymentStatus == "معلقة")
                {
                    query += @" AND (s.TOTALAMOUNT - COALESCE(s.DISCOUNTAMOUNT, 0) - (SELECT COALESCE(SUM(r.TOTALAMOUNT), 0) FROM SALERETURNS r WHERE r.SALEID = s.SALEID) - s.PAIDAMOUNT) > 0";
                }
                else if (paymentStatus == "مسددة")
                {
                    query += @" AND (s.TOTALAMOUNT - COALESCE(s.DISCOUNTAMOUNT, 0) - (SELECT COALESCE(SUM(r.TOTALAMOUNT), 0) FROM SALERETURNS r WHERE r.SALEID = s.SALEID) - s.PAIDAMOUNT) <= 0";
                }
            }

            // فواتير المشتريات (مع احتساب الخصم والمرتجع)
            if (recordType == "الكل" || recordType == "فواتير التوريد")
            {
                if (query.Length > 0) query += " UNION ALL ";
                
                query += @"
                    SELECT 
                        'مشتريات' AS ""النوع"",
                        p.PURCHASEID AS ""المعرف"",
                        p.SUPPLIERID AS ""PartyID"",
                        p.INVOICENUMBER AS ""الرقم"",
                        p.INVOICEDATE AS ""التاريخ"",
                        s.SUPPLIERNAME AS ""الطرف"",
                        p.TOTALAMOUNT AS ""الإجمالي"",
                        COALESCE(p.DISCOUNTAMOUNT, 0) AS DISCOUNT_COL,
                        (SELECT COALESCE(SUM(r.TOTALRETURNAMOUNT), 0) FROM PURCHASERETURNS r WHERE r.PURCHASEID = p.PURCHASEID) AS RETURN_COL,
                        (p.TOTALAMOUNT - COALESCE(p.DISCOUNTAMOUNT, 0) - (SELECT COALESCE(SUM(r.TOTALRETURNAMOUNT), 0) FROM PURCHASERETURNS r WHERE r.PURCHASEID = p.PURCHASEID)) AS ""الصافي"",
                        p.PAIDAMOUNT AS ""المدفوع"",
                        (p.TOTALAMOUNT - COALESCE(p.DISCOUNTAMOUNT, 0) - (SELECT COALESCE(SUM(r.TOTALRETURNAMOUNT), 0) FROM PURCHASERETURNS r WHERE r.PURCHASEID = p.PURCHASEID) - p.PAIDAMOUNT) AS ""المتبقي"",
                        p.PAYMENTTYPE AS ""طريقة_الدفع"",
                        CASE 
                            WHEN (p.TOTALAMOUNT - COALESCE(p.DISCOUNTAMOUNT, 0) - (SELECT COALESCE(SUM(r.TOTALRETURNAMOUNT), 0) FROM PURCHASERETURNS r WHERE r.PURCHASEID = p.PURCHASEID) - p.PAIDAMOUNT) > 0 THEN 'معلقة'
                            ELSE 'مسددة'
                        END AS ""الحالة""
                    FROM PURCHASEINVOICES p
                    LEFT JOIN SUPPLIERS s ON p.SUPPLIERID = s.SUPPLIERID
                    WHERE p.ISACTIVE = 1 AND p.INVOICEDATE BETWEEN @FromDate AND @ToDate";

                if (!string.IsNullOrWhiteSpace(searchText))
                {
                    query += " AND (p.INVOICENUMBER LIKE @Search OR s.SUPPLIERNAME LIKE @Search)";
                }

                if (!string.IsNullOrWhiteSpace(productSearch))
                {
                    query += @" AND EXISTS (
                        SELECT 1 FROM PURCHASEDETAILS pd
                        INNER JOIN PRODUCTS pr ON pd.PRODUCTID = pr.PRODUCTID
                        WHERE pd.PURCHASEID = p.PURCHASEID AND pr.PRODUCTNAME LIKE @ProductSearch
                    )";
                }

                if (paymentStatus == "معلقة")
                {
                    query += @" AND (p.TOTALAMOUNT - COALESCE(p.DISCOUNTAMOUNT, 0) - (SELECT COALESCE(SUM(r.TOTALRETURNAMOUNT), 0) FROM PURCHASERETURNS r WHERE r.PURCHASEID = p.PURCHASEID) - p.PAIDAMOUNT) > 0";
                }
                else if (paymentStatus == "مسددة")
                {
                    query += @" AND (p.TOTALAMOUNT - COALESCE(p.DISCOUNTAMOUNT, 0) - (SELECT COALESCE(SUM(r.TOTALRETURNAMOUNT), 0) FROM PURCHASERETURNS r WHERE r.PURCHASEID = p.PURCHASEID) - p.PAIDAMOUNT) <= 0";
                }
            }

            // سندات القبض
            if (recordType == "الكل" || recordType == "سندات القبض")
            {
                if (query.Length > 0) query += " UNION ALL ";
                
                query += @"
                    SELECT 
                        'سند قبض' AS ""النوع"",
                        pv.VOUCHERID AS ""المعرف"",
                        pv.CUSTOMERID AS ""PartyID"",
                        pv.VOUCHERNUMBER AS ""الرقم"",
                        pv.VOUCHERDATE AS ""التاريخ"",
                        COALESCE(c.CUSTOMERNAME, pv.PARTYNAME) AS ""الطرف"",
                        pv.TOTALAMOUNT AS ""الإجمالي"",
                        0 AS DISCOUNT_COL,
                        0 AS RETURN_COL,
                        pv.TOTALAMOUNT AS ""الصافي"",
                        pv.TOTALAMOUNT AS ""المدفوع"",
                        0 AS ""المتبقي"",
                        pv.PAYMENTMETHOD AS ""طريقة_الدفع"",
                        'مسددة' AS ""الحالة""
                    FROM PAYMENTVOUCHERS pv
                    LEFT JOIN CUSTOMERS c ON pv.CUSTOMERID = c.CUSTOMERID
                    WHERE pv.VOUCHERTYPE = 'Receipt'
                    AND pv.VOUCHERDATE BETWEEN @FromDate AND @ToDate";

                if (!string.IsNullOrWhiteSpace(searchText))
                {
                    query += " AND (pv.VOUCHERNUMBER LIKE @Search OR COALESCE(c.CUSTOMERNAME, pv.PARTYNAME) LIKE @Search)";
                }
            }

            // سندات الصرف
            if (recordType == "الكل" || recordType == "سندات الصرف")
            {
                if (query.Length > 0) query += " UNION ALL ";
                
                query += @"
                    SELECT 
                        'سند صرف' AS ""النوع"",
                        pv.VOUCHERID AS ""المعرف"",
                        pv.SUPPLIERID AS ""PartyID"",
                        pv.VOUCHERNUMBER AS ""الرقم"",
                        pv.VOUCHERDATE AS ""التاريخ"",
                        COALESCE(s.SUPPLIERNAME, pv.PARTYNAME) AS ""الطرف"",
                        pv.TOTALAMOUNT AS ""الإجمالي"",
                        0 AS DISCOUNT_COL,
                        0 AS RETURN_COL,
                        pv.TOTALAMOUNT AS ""الصافي"",
                        pv.TOTALAMOUNT AS ""المدفوع"",
                        0 AS ""المتبقي"",
                        pv.PAYMENTMETHOD AS ""طريقة_الدفع"",
                        'مسددة' AS ""الحالة""
                    FROM PAYMENTVOUCHERS pv
                    LEFT JOIN SUPPLIERS s ON pv.SUPPLIERID = s.SUPPLIERID
                    WHERE pv.VOUCHERTYPE = 'Payment'
                    AND pv.VOUCHERDATE BETWEEN @FromDate AND @ToDate";

                if (!string.IsNullOrWhiteSpace(searchText))
                {
                    query += " AND (pv.VOUCHERNUMBER LIKE @Search OR COALESCE(s.SUPPLIERNAME, pv.PARTYNAME) LIKE @Search)";
                }
            }

            query += " ORDER BY 5 DESC, 4 DESC";

            return query;
        }

        private void AddSearchParameters(FbCommand cmd, string recordType, string paymentStatus, 
            string searchText, string productSearch, DateTime fromDate, DateTime toDate)
        {
            cmd.Parameters.AddWithValue("@FromDate", fromDate);
            cmd.Parameters.AddWithValue("@ToDate", toDate);

            if (!string.IsNullOrWhiteSpace(searchText))
            {
                cmd.Parameters.AddWithValue("@Search", "%" + searchText + "%");
            }

            if (!string.IsNullOrWhiteSpace(productSearch))
            {
                cmd.Parameters.AddWithValue("@ProductSearch", "%" + productSearch + "%");
            }
        }

        private void FormatDataGrid()
        {
            if (dgvResults.Columns.Count == 0) return;
            // دعم أسماء الأعمدة كما يُرجعها Firebird (قد تكون بحروف كبيرة أو مختلفة)
            string colId = GetColumnName(dgvResults, "المعرف");
            string colParty = GetColumnName(dgvResults, "PartyID");
            string colTotal = GetColumnName(dgvResults, "الإجمالي");
            string colDiscount = GetColumnName(dgvResults, "DISCOUNT_COL") ?? GetColumnName(dgvResults, "الخصم") ?? GetColumnNameByIndexOrContains(dgvResults, 7, "خصم", "DISCOUNT");
            string colReturn = GetColumnName(dgvResults, "RETURN_COL") ?? GetColumnName(dgvResults, "المرتجع") ?? GetColumnNameByIndexOrContains(dgvResults, 8, "مرتجع", "RETURN");
            string colNet = GetColumnName(dgvResults, "الصافي");
            string colPaid = GetColumnName(dgvResults, "المدفوع");
            string colRemaining = GetColumnName(dgvResults, "المتبقي");

            if (colId != null) dgvResults.Columns[colId].Visible = false;
            if (colParty != null) dgvResults.Columns[colParty].Visible = false;

            if (colTotal != null) { dgvResults.Columns[colTotal].DefaultCellStyle.Format = "N2"; dgvResults.Columns[colTotal].Width = Math.Max(80, dgvResults.Columns[colTotal].Width); }
            if (colDiscount != null)
            {
                dgvResults.Columns[colDiscount].HeaderText = "الخصم";
                dgvResults.Columns[colDiscount].DefaultCellStyle.Format = "N2";
                dgvResults.Columns[colDiscount].Width = Math.Max(75, dgvResults.Columns[colDiscount].Width);
                dgvResults.Columns[colDiscount].Visible = true;
            }
            if (colReturn != null)
            {
                dgvResults.Columns[colReturn].HeaderText = "المرتجع";
                dgvResults.Columns[colReturn].DefaultCellStyle.Format = "N2";
                dgvResults.Columns[colReturn].Width = Math.Max(75, dgvResults.Columns[colReturn].Width);
                dgvResults.Columns[colReturn].Visible = true;
            }
            if (colNet != null) dgvResults.Columns[colNet].DefaultCellStyle.Format = "N2";
            if (colPaid != null) dgvResults.Columns[colPaid].DefaultCellStyle.Format = "N2";
            if (colRemaining != null)
            {
                dgvResults.Columns[colRemaining].DefaultCellStyle.Format = "N2";
                dgvResults.Columns[colRemaining].DefaultCellStyle.ForeColor = System.Drawing.Color.Red;
                dgvResults.Columns[colRemaining].DefaultCellStyle.Font =
                    new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold);
            }

                // تلوين النوع والحالة
                string colType = GetColumnName(dgvResults, "النوع");
                string colStatus = GetColumnName(dgvResults, "الحالة");
                foreach (DataGridViewRow row in dgvResults.Rows)
                {
                    string type = colType != null && row.Cells[colType].Value != null ? row.Cells[colType].Value.ToString() : "";
                    if (colType != null)
                    {
                        if (type == "مبيعات") row.Cells[colType].Style.ForeColor = System.Drawing.Color.Green;
                        else if (type == "مشتريات") row.Cells[colType].Style.ForeColor = System.Drawing.Color.Blue;
                        else if (type == "سند قبض") row.Cells[colType].Style.ForeColor = System.Drawing.Color.DarkGreen;
                        else if (type == "سند صرف") row.Cells[colType].Style.ForeColor = System.Drawing.Color.DarkRed;
                    }
                    if (colStatus != null)
                    {
                        string status = row.Cells[colStatus].Value?.ToString();
                        if (status == "معلقة")
                        {
                            row.Cells[colStatus].Style.ForeColor = System.Drawing.Color.Red;
                            row.Cells[colStatus].Style.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold);
                        }
                    }
                }
        }

        /// <summary>الحصول على اسم العمود الفعلي (دعم حالة الأحرف كما يُرجعها Firebird).</summary>
        private static string GetColumnName(DataGridView dgv, string preferredName)
        {
            if (dgv.Columns.Contains(preferredName)) return preferredName;
            foreach (DataGridViewColumn c in dgv.Columns)
                if (string.Equals(c.Name, preferredName, StringComparison.OrdinalIgnoreCase)) return c.Name;
            return null;
        }

        /// <summary>البحث عن عمود بالترتيب (الفهرس) أو باسم يحتوي على النص (للخصم والمرتجع).</summary>
        private static string GetColumnNameByIndexOrContains(DataGridView dgv, int columnIndex, string arabicContains, string englishContains)
        {
            if (columnIndex >= 0 && columnIndex < dgv.Columns.Count)
                return dgv.Columns[columnIndex].Name;
            foreach (DataGridViewColumn c in dgv.Columns)
            {
                if (!string.IsNullOrEmpty(c.Name))
                {
                    if (!string.IsNullOrEmpty(arabicContains) && c.Name.IndexOf(arabicContains, StringComparison.OrdinalIgnoreCase) >= 0) return c.Name;
                    if (!string.IsNullOrEmpty(englishContains) && c.Name.IndexOf(englishContains, StringComparison.OrdinalIgnoreCase) >= 0) return c.Name;
                }
            }
            return null;
        }

        private static string GetTableColumnName(DataTable dt, string preferredName)
        {
            if (dt.Columns.Contains(preferredName)) return preferredName;
            foreach (DataColumn c in dt.Columns)
                if (string.Equals(c.ColumnName, preferredName, StringComparison.OrdinalIgnoreCase)) return c.ColumnName;
            return null;
        }

        private void UpdateSummary()
        {
            if (resultsTable == null || resultsTable.Rows.Count == 0)
            {
                lblSummary.Text = "لا توجد نتائج";
                return;
            }

            decimal totalAmount = 0;
            decimal totalPaid = 0;
            decimal totalRemaining = 0;
            int count = resultsTable.Rows.Count;
            string colTotal = GetTableColumnName(resultsTable, "الإجمالي");
            string colPaid = GetTableColumnName(resultsTable, "المدفوع");
            string colRem = GetTableColumnName(resultsTable, "المتبقي");
            foreach (DataRow row in resultsTable.Rows)
            {
                if (colTotal != null && row[colTotal] != DBNull.Value) totalAmount += Convert.ToDecimal(row[colTotal]);
                if (colPaid != null && row[colPaid] != DBNull.Value) totalPaid += Convert.ToDecimal(row[colPaid]);
                if (colRem != null && row[colRem] != DBNull.Value) totalRemaining += Convert.ToDecimal(row[colRem]);
            }

            lblSummary.Text = $"العدد: {count} | الإجمالي: {totalAmount:N2} | المدفوع: {totalPaid:N2} | المتبقي: {totalRemaining:N2}";
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            LoadAllRecords();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtSearch.Clear();
            txtProductSearch.Clear();
            cmbRecordType.SelectedIndex = 0;
            cmbPaymentStatus.SelectedIndex = 0;
            dtpFromDate.Value = DateTime.Now.AddMonths(-1);
            dtpToDate.Value = DateTime.Now;
            LoadAllRecords();
        }

        private void btnViewDetails_Click(object sender, EventArgs e)
        {
            if (dgvResults.SelectedRows.Count == 0)
            {
                MessageBox.Show("الرجاء اختيار سجل", "تنبيه",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            ShowDetails();
        }

        private void dgvResults_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                ShowDetails();
            }
        }

        private void ShowDetails()
        {
            string type = dgvResults.SelectedRows[0].Cells["النوع"].Value.ToString();
            int id = Convert.ToInt32(dgvResults.SelectedRows[0].Cells["المعرف"].Value);
            string number = dgvResults.SelectedRows[0].Cells["الرقم"].Value.ToString();

            InvoiceDetailsForm detailsForm = new InvoiceDetailsForm(type, id, number);
            detailsForm.ShowDialog();
        }

        private void btnRegisterPayment_Click(object sender, EventArgs e)
        {
            if (dgvResults.SelectedRows.Count == 0)
            {
                MessageBox.Show("الرجاء اختيار فاتورة", "تنبيه",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string type = dgvResults.SelectedRows[0].Cells["النوع"].Value.ToString();
            decimal remaining = Convert.ToDecimal(dgvResults.SelectedRows[0].Cells["المتبقي"].Value);

            if (remaining <= 0)
            {
                MessageBox.Show("هذه الفاتورة مسددة بالكامل", "تنبيه",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (type == "مبيعات")
            {
                int saleId = Convert.ToInt32(dgvResults.SelectedRows[0].Cells["المعرف"].Value);
                int? customerId = null;
                if (dgvResults.Columns.Contains("PartyID") && dgvResults.SelectedRows[0].Cells["PartyID"].Value != null && dgvResults.SelectedRows[0].Cells["PartyID"].Value != DBNull.Value)
                    customerId = Convert.ToInt32(dgvResults.SelectedRows[0].Cells["PartyID"].Value);
                CustomerPaymentForm paymentForm = new CustomerPaymentForm(customerId, saleId);
                if (paymentForm.ShowDialog() == DialogResult.OK)
                {
                    LoadAllRecords();
                }
            }
            else if (type == "مشتريات")
            {
                int? supplierId = null;
                if (dgvResults.Columns.Contains("PartyID") && dgvResults.SelectedRows[0].Cells["PartyID"].Value != null && dgvResults.SelectedRows[0].Cells["PartyID"].Value != DBNull.Value)
                    supplierId = Convert.ToInt32(dgvResults.SelectedRows[0].Cells["PartyID"].Value);
                SupplierPaymentVouchersForm paymentForm = new SupplierPaymentVouchersForm(supplierId);
                paymentForm.ShowDialog();
                LoadAllRecords();
            }
            else
            {
                MessageBox.Show("لا يمكن تسجيل دفعة للسندات", "تنبيه",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            if (dgvResults.SelectedRows.Count == 0)
            {
                MessageBox.Show("الرجاء اختيار سجل للطباعة", "تنبيه",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string type = dgvResults.SelectedRows[0].Cells["النوع"].Value.ToString();
            int id = Convert.ToInt32(dgvResults.SelectedRows[0].Cells["المعرف"].Value);

            try
            {
                if (type == "سند قبض" || type == "سند صرف")
                {
                    InventaPro.Helpers.VoucherPrinter printer = new InventaPro.Helpers.VoucherPrinter();
                    if (type == "سند قبض")
                    {
                        printer.PrintReceiptVoucher(id);
                    }
                    else
                    {
                        printer.PrintPaymentVoucher(id);
                    }
                }
                else if (type == "مبيعات")
                {
                    var printer = new InventaPro.Helpers.InvoicePrinter();
                    printer.PrintSaleInvoice(id);
                }
                else if (type == "مشتريات")
                {
                    var printer = new InventaPro.Helpers.InvoicePrinter();
                    printer.PrintPurchaseInvoice(id);
                }
                else
                {
                    MessageBox.Show("لا تدعم الطباعة لهذا النوع من السجلات", "تنبيه",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في الطباعة: {ex.Message}", "خطأ",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnReturn_Click(object sender, EventArgs e)
        {
            if (dgvResults.SelectedRows.Count == 0)
            {
                MessageBox.Show("الرجاء اختيار فاتورة", "تنبيه",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string type = dgvResults.SelectedRows[0].Cells["النوع"].Value.ToString();

            if (type == "مبيعات")
            {
                SaleReturnsForm returnForm = new SaleReturnsForm();
                returnForm.ShowDialog();
                LoadAllRecords();
            }
            else if (type == "مشتريات")
            {
                PurchaseReturnsForm returnForm = new PurchaseReturnsForm();
                returnForm.ShowDialog();
                LoadAllRecords();
            }
            else
            {
                MessageBox.Show("لا يمكن إرجاع السندات", "تنبيه",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            if (dgvResults.SelectedRows.Count == 0)
            {
                MessageBox.Show("الرجاء اختيار سجل للإلغاء", "تنبيه",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string type = dgvResults.SelectedRows[0].Cells["النوع"].Value.ToString();
            int id = Convert.ToInt32(dgvResults.SelectedRows[0].Cells["المعرف"].Value);
            string number = dgvResults.SelectedRows[0].Cells["الرقم"].Value.ToString();

            DialogResult result = MessageBox.Show(
                $"هل أنت متأكد من إلغاء {type} رقم {number}؟\n\n" +
                "تحذير: هذا الإجراء لا يمكن التراجع عنه!",
                "تأكيد الإلغاء",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result != DialogResult.Yes)
                return;

            // منع تعديل/إلغاء الفواتير المرحّلة — يسمح فقط بعكسها من شاشة القيود
            var accountingDAL = new InventaPro.DAL.AccountingDAL();
            if (type == "مبيعات" && accountingDAL.HasTransactionByReference("SaleInvoice", id))
            {
                MessageBox.Show("هذه الفاتورة مرحّلة محاسبياً.\nلا يُسمح بتعديلها أو إلغائها من هنا؛ يسمح فقط بعكس القيد من شاشة المعاملات المحاسبية.", "تنبيه",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (type == "مشتريات" && accountingDAL.HasTransactionByReference("PurchaseInvoice", id))
            {
                MessageBox.Show("هذه الفاتورة مرحّلة محاسبياً.\nلا يُسمح بتعديلها أو إلغائها من هنا؛ يسمح فقط بعكس القيد من شاشة المعاملات المحاسبية.", "تنبيه",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (var conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    var transaction = conn.BeginTransaction();

                    try
                    {
                        if (type == "مبيعات")
                        {
                            CancelSaleInvoice(conn, transaction, id);
                        }
                        else if (type == "مشتريات")
                        {
                            CancelPurchaseInvoice(conn, transaction, id);
                        }
                        else if (type == "سند قبض" || type == "سند صرف")
                        {
                            CancelVoucher(conn, transaction, id);
                        }

                        transaction.Commit();

                        // قيد عكسي احترافي: إنشاء قيد عكسي للقيد المحاسبي ثم وضع القيد الأصلي كـ Void
                        var accountingBLL = new AccountingBLL();
                        int? txnId = null;
                        if (type == "مبيعات")
                            txnId = accountingDAL.GetTransactionIdByReference("SaleInvoice", id);
                        else if (type == "مشتريات")
                            txnId = accountingDAL.GetTransactionIdByReference("PurchaseInvoice", id);
                        else if (type == "سند قبض" || type == "سند صرف")
                            txnId = accountingDAL.GetTransactionIdByReference("PaymentVoucher", id);
                        if (txnId.HasValue)
                        {
                            try
                            {
                                accountingBLL.VoidTransaction(txnId.Value);
                            }
                            catch (Exception accEx)
                            {
                                MessageBox.Show($"تم إلغاء السجل.\nتنبيه محاسبي: لم يتم ترحيل القيد العكسي: {accEx.Message}", "تنبيه",
                                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            }
                        }

                        MessageBox.Show("تم إلغاء السجل بنجاح", "نجح",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);

                        LoadAllRecords();
                    }
                    catch
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في إلغاء السجل: {ex.Message}", "خطأ",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CancelSaleInvoice(FbConnection conn, FbTransaction transaction, int saleID)
        {
            // إرجاع المخزون
            string getDetailsQuery = @"
                SELECT ProductID, UnitID, Quantity 
                FROM SaleDetails 
                WHERE SaleID = @SaleID";

            using (var cmd = new FbCommand(getDetailsQuery, conn, transaction))
            {
                cmd.Parameters.AddWithValue("@SaleID", saleID);
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        int productID = Convert.ToInt32(reader["PRODUCTID"]);
                        int unitID = Convert.ToInt32(reader["UnitID"]);
                        decimal quantity = Convert.ToDecimal(reader["Quantity"]);

                        // الحصول على معامل التحويل
                        decimal conversionFactor = 1;
                        string convQuery = "SELECT ConversionFactor FROM ProductUnits WHERE UnitID = @UnitID AND ProductID = @ProductID";
                        using (var convCmd = new FbCommand(convQuery, conn, transaction))
                        {
                            convCmd.Parameters.AddWithValue("@UnitID", unitID);
                            convCmd.Parameters.AddWithValue("@ProductID", productID);
                            object result = convCmd.ExecuteScalar();
                            if (result != null && result != DBNull.Value)
                            {
                                conversionFactor = Convert.ToDecimal(result);
                            }
                        }

                        decimal quantityInPacks = quantity * conversionFactor;

                        // إضافة حركة مخزون (إرجاع)
                        string insertStockQuery = @"
                            INSERT INTO StockTransactions (ProductID, TransactionType, Quantity, ReferenceID, ReferenceType, TransactionDate, Notes)
                            VALUES (@ProductID, 'دخول', @Quantity, @SaleID, 'SaleCancelled', CURRENT_TIMESTAMP, 'إلغاء فاتورة بيع')";

                        using (var stockCmd = new FbCommand(insertStockQuery, conn, transaction))
                        {
                            stockCmd.Parameters.AddWithValue("@ProductID", productID);
                            stockCmd.Parameters.AddWithValue("@Quantity", quantityInPacks);
                            stockCmd.Parameters.AddWithValue("@SaleID", saleID);
                            stockCmd.ExecuteNonQuery();
                        }
                    }
                }
            }

            // تحديث حالة الفاتورة
            string updateQuery = "UPDATE SaleInvoices SET Status = 'ملغية', Notes = Notes || ' [ملغية في ' || CURRENT_TIMESTAMP || ']' WHERE SaleID = @SaleID";
            using (var cmd = new FbCommand(updateQuery, conn, transaction))
            {
                cmd.Parameters.AddWithValue("@SaleID", saleID);
                cmd.ExecuteNonQuery();
            }
        }

        private void CancelPurchaseInvoice(FbConnection conn, FbTransaction transaction, int purchaseID)
        {
            // خصم المخزون
            string getDetailsQuery = @"
                SELECT ProductID, UnitID, Quantity 
                FROM PurchaseDetails 
                WHERE PurchaseID = @PurchaseID";

            using (var cmd = new FbCommand(getDetailsQuery, conn, transaction))
            {
                cmd.Parameters.AddWithValue("@PurchaseID", purchaseID);
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        int productID = Convert.ToInt32(reader["PRODUCTID"]);
                        int unitID = Convert.ToInt32(reader["UnitID"]);
                        decimal quantity = Convert.ToDecimal(reader["Quantity"]);

                        // الحصول على معامل التحويل
                        decimal conversionFactor = 1;
                        string convQuery = "SELECT ConversionFactor FROM ProductUnits WHERE UnitID = @UnitID AND ProductID = @ProductID";
                        using (var convCmd = new FbCommand(convQuery, conn, transaction))
                        {
                            convCmd.Parameters.AddWithValue("@UnitID", unitID);
                            convCmd.Parameters.AddWithValue("@ProductID", productID);
                            object result = convCmd.ExecuteScalar();
                            if (result != null && result != DBNull.Value)
                            {
                                conversionFactor = Convert.ToDecimal(result);
                            }
                        }

                        decimal quantityInPacks = quantity * conversionFactor;

                        // إضافة حركة مخزون (خصم)
                        string insertStockQuery = @"
                            INSERT INTO StockTransactions (ProductID, TransactionType, Quantity, ReferenceID, ReferenceType, TransactionDate, Notes)
                            VALUES (@ProductID, 'خروج', @Quantity, @PurchaseID, 'PurchaseCancelled', CURRENT_TIMESTAMP, 'إلغاء فاتورة شراء')";

                        using (var stockCmd = new FbCommand(insertStockQuery, conn, transaction))
                        {
                            stockCmd.Parameters.AddWithValue("@ProductID", productID);
                            stockCmd.Parameters.AddWithValue("@Quantity", -quantityInPacks);
                            stockCmd.Parameters.AddWithValue("@PurchaseID", purchaseID);
                            stockCmd.ExecuteNonQuery();
                        }
                    }
                }
            }

            // تحديث حالة الفاتورة
            string updateQuery = "UPDATE PurchaseInvoices SET Status = 'ملغية', Notes = Notes || ' [ملغية في ' || CURRENT_TIMESTAMP || ']' WHERE PurchaseID = @PurchaseID";
            using (var cmd = new FbCommand(updateQuery, conn, transaction))
            {
                cmd.Parameters.AddWithValue("@PurchaseID", purchaseID);
                cmd.ExecuteNonQuery();
            }
        }

        private void CancelVoucher(FbConnection conn, FbTransaction transaction, int voucherID)
        {
            // إلغاء السند وإرجاع المبالغ للفواتير
            string getDetailsQuery = @"
                SELECT SaleInvoiceID, PurchaseInvoiceID, PaidAmount 
                FROM PaymentVoucherDetails 
                WHERE VoucherID = @VoucherID";

            using (var cmd = new FbCommand(getDetailsQuery, conn, transaction))
            {
                cmd.Parameters.AddWithValue("@VoucherID", voucherID);
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        decimal paidAmount = Convert.ToDecimal(reader["PaidAmount"]);

                        if (reader["SaleInvoiceID"] != DBNull.Value)
                        {
                            int saleID = Convert.ToInt32(reader["SaleInvoiceID"]);
                            string updateQuery = "UPDATE SaleInvoices SET PaidAmount = PaidAmount - @Amount WHERE SaleID = @SaleID";
                            using (var updateCmd = new FbCommand(updateQuery, conn, transaction))
                            {
                                updateCmd.Parameters.AddWithValue("@Amount", paidAmount);
                                updateCmd.Parameters.AddWithValue("@SaleID", saleID);
                                updateCmd.ExecuteNonQuery();
                            }
                        }
                        else if (reader["PurchaseInvoiceID"] != DBNull.Value)
                        {
                            int purchaseID = Convert.ToInt32(reader["PurchaseInvoiceID"]);
                            string updateQuery = "UPDATE PurchaseInvoices SET PaidAmount = PaidAmount - @Amount WHERE PurchaseID = @PurchaseID";
                            using (var updateCmd = new FbCommand(updateQuery, conn, transaction))
                            {
                                updateCmd.Parameters.AddWithValue("@Amount", paidAmount);
                                updateCmd.Parameters.AddWithValue("@PurchaseID", purchaseID);
                                updateCmd.ExecuteNonQuery();
                            }
                        }
                    }
                }
            }

            // تحديث حالة السند
            string updateVoucherQuery = "UPDATE PaymentVouchers SET Status = 'ملغي', Notes = Notes || ' [ملغي في ' || CURRENT_TIMESTAMP || ']' WHERE VoucherID = @VoucherID";
            using (var cmd = new FbCommand(updateVoucherQuery, conn, transaction))
            {
                cmd.Parameters.AddWithValue("@VoucherID", voucherID);
                cmd.ExecuteNonQuery();
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        

        // أحداث أزرار التنقل
        private void btnFirstPage_Click(object sender, EventArgs e)
        {
            pagination.FirstPage();
            ApplyPagination();
        }

        private void btnPreviousPage_Click(object sender, EventArgs e)
        {
            pagination.PreviousPage();
            ApplyPagination();
        }

        private void btnNextPage_Click(object sender, EventArgs e)
        {
            pagination.NextPage();
            ApplyPagination();
        }

        private void btnLastPage_Click(object sender, EventArgs e)
        {
            pagination.LastPage();
            ApplyPagination();
        }

        private void cmbPageSize_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbPageSize.SelectedItem != null)
            {
                pagination.PageSize = Convert.ToInt32(cmbPageSize.SelectedItem);
                ApplyPagination();
            }
        }
    }
}
