using System;
using System.Data;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using FirebirdSql.Data.FirebirdClient;
using InventaPro.DAL;
using InventaPro.Helpers;

namespace InventaPro.Forms
{
    public partial class SalesInvoiceSearchForm : Form
    {
        private DataTable resultsTable;
        private DataTable fullResultsTable;
        private PaginationHelper pagination;
        private System.Windows.Forms.Timer _searchTimer;

        // ── Inline Details Panel ─────────────────────────────────────────────
        private Panel          _detailsPanel;
        private DataGridView   _dgvDetails;
        private Label          _lblDetailsHeader;
        private int            _expandedSaleId   = -1;
        private int            _expandedRowIndex = -1;

        // ── Inline Returns Panel ─────────────────────────────────────────────
        private Panel          _returnsPanel;
        private DataGridView   _dgvReturns;
        private Label          _lblReturnsHeader;
        private int            _expandedReturnSaleId = -1;

        public SalesInvoiceSearchForm()
        {
            InitializeComponent();
            pagination = new PaginationHelper();

            _searchTimer = new System.Windows.Forms.Timer { Interval = 400 };
            _searchTimer.Tick += (s, e) => { _searchTimer.Stop(); pagination.CurrentPage = 1; LoadAllRecords(); };

            BuildDetailsPanel();
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            switch (keyData)
            {
                case Keys.Enter:
                    // Enter ينتقل للحقل التالي (إلا إذا كان الـ focus على الجدول)
                    if (!(ActiveControl is DataGridView))
                    {
                        SelectNextControl(ActiveControl, true, true, true, true);
                        return true;
                    }
                    break;
                case Keys.F5:    LoadAllRecords(); return true;
                case Keys.F1:    btnViewDetails.PerformClick(); return true;
                case Keys.F3:    btnRegisterPayment.PerformClick(); return true;
                case Keys.F7:    btnReturn.PerformClick(); return true;
                case Keys.PageDown:
                    if (pagination.HasNextPage) { pagination.NextPage(); ApplyPagination(); }
                    return true;
                case Keys.PageUp:
                    if (pagination.HasPreviousPage) { pagination.PreviousPage(); ApplyPagination(); }
                    return true;
                case Keys.Escape: this.Close(); return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        private void SalesInvoiceSearchForm_Load(object sender, EventArgs e)
        {
            if (this.DesignMode) return;
            InitializeFilters();
            InitializePagination();
            LoadAllRecords();
            FormSmartHelper.SetTabOrderRightToLeft(this);
        }

        private void InitializeFilters()
        {
            cmbSearchType.Items.Clear();
            cmbSearchType.Items.AddRange(new object[] { "الكل", "رقم الفاتورة", "اسم العميل", "اسم المنتج" });
            cmbSearchType.SelectedIndex = 0;

            cmbPaymentStatus.Items.Clear();
            cmbPaymentStatus.Items.AddRange(new object[] { "الكل", "مسددة", "معلقة", "مدفوع جزئياً" });
            cmbPaymentStatus.SelectedIndex = 0;

            LoadCustomers();
            LoadSuppliers();

            // ربط أحداث التغيير التلقائي
            txtSearch.TextChanged              += OnFilterChanged;
            cmbSearchType.SelectedIndexChanged += OnFilterChanged;
            cmbCustomer.SelectedIndexChanged   += OnFilterChanged;
            cmbCustomer.TextChanged            += OnFilterChanged;   // بحث أثناء الكتابة
            cmbSupplier.SelectedIndexChanged   += OnFilterChanged;
            cmbSupplier.TextChanged            += OnFilterChanged;   // بحث أثناء الكتابة
            cmbPaymentStatus.SelectedIndexChanged += OnFilterChanged;
            dtpFromDate.ValueChanged           += OnFilterChanged;
            dtpToDate.ValueChanged             += OnFilterChanged;
            dtpFromDate.CloseUp                += OnFilterChanged;
            dtpToDate.CloseUp                  += OnFilterChanged;
        }

        private void OnFilterChanged(object sender, EventArgs e)
        {
            _searchTimer.Stop();
            _searchTimer.Start();
        }

        private void InitializePagination()
        {
            cmbPageSize.Items.Clear();
            cmbPageSize.Items.AddRange(new object[] { 25, 50, 100, 200 });
            cmbPageSize.SelectedItem = 50;
            cmbPageSize.SelectedIndexChanged += cmbPageSize_SelectedIndexChanged;
        }

        private void LoadCustomers()
        {
            try
            {
                using (var conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    var adapter = new FbDataAdapter(
                        "SELECT 0 AS CUSTOMERID, 'الكل' AS CUSTOMERNAME FROM RDB$DATABASE UNION ALL SELECT CUSTOMERID, CUSTOMERNAME FROM CUSTOMERS WHERE ISACTIVE=1 ORDER BY 1", conn);
                    var dt = new DataTable();
                    adapter.Fill(dt);
                    cmbCustomer.DataSource    = dt;
                    cmbCustomer.DisplayMember = "CUSTOMERNAME";
                    cmbCustomer.ValueMember   = "CUSTOMERID";
                    cmbCustomer.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في تحميل العملاء: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadSuppliers()
        {
            try
            {
                using (var conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    var adapter = new FbDataAdapter(
                        "SELECT 0 AS SUPPLIERID, 'الكل' AS SUPPLIERNAME FROM RDB$DATABASE UNION ALL SELECT SUPPLIERID, SUPPLIERNAME FROM SUPPLIERS WHERE ISACTIVE=1 ORDER BY 1", conn);
                    var dt = new DataTable();
                    adapter.Fill(dt);
                    cmbSupplier.DataSource    = dt;
                    cmbSupplier.DisplayMember = "SUPPLIERNAME";
                    cmbSupplier.ValueMember   = "SUPPLIERID";
                    cmbSupplier.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في تحميل الشركات: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadAllRecords()
        {
            try
            {
                string searchText = txtSearch.Text.Trim();

                int custVal = 0;
                if (cmbCustomer.SelectedValue != null)
                    int.TryParse(cmbCustomer.SelectedValue.ToString(), out custVal);
                int suppVal = 0;
                if (cmbSupplier.SelectedValue != null)
                    int.TryParse(cmbSupplier.SelectedValue.ToString(), out suppVal);

                int? customerId = custVal > 0 ? (int?)custVal : null;
                int? supplierId = suppVal > 0 ? (int?)suppVal : null;

                string payStatus   = cmbPaymentStatus.SelectedItem?.ToString() ?? "الكل";
                DateTime? fromDate = dtpFromDate.Checked ? dtpFromDate.Value : (DateTime?)null;
                DateTime? toDate   = dtpToDate.Checked   ? dtpToDate.Value   : (DateTime?)null;

                fullResultsTable = GetSalesInvoices(searchText, customerId, supplierId, payStatus, fromDate, toDate);
                pagination.CurrentPage = 1;
                DisplayCurrentPage();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في تحميل البيانات: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private DataTable GetSalesInvoices(string searchText, int? customerId, int? supplierId,
            string paymentStatus, DateTime? fromDate, DateTime? toDate)
        {
            string query = @"
                SELECT
                    si.SALEID, si.CUSTOMERID,
                    si.INVOICENUMBER, si.INVOICEDATE,
                    c.CUSTOMERNAME,
                    sup.SUPPLIERNAME,
                    si.TOTALAMOUNT,
                    COALESCE(si.DISCOUNTAMOUNT,0) AS DISCOUNTAMOUNT,
                    COALESCE((SELECT SUM(r.TOTALAMOUNT) FROM SALERETURNS r WHERE r.SALEID = si.SALEID), 0) AS RETURNAMOUNT,
                    (si.TOTALAMOUNT - COALESCE(si.DISCOUNTAMOUNT,0)
                     - COALESCE((SELECT SUM(r.TOTALAMOUNT) FROM SALERETURNS r WHERE r.SALEID = si.SALEID), 0)) AS NETAMOUNT,
                    si.PAIDAMOUNT,
                    (si.TOTALAMOUNT - COALESCE(si.DISCOUNTAMOUNT,0)
                     - COALESCE((SELECT SUM(r.TOTALAMOUNT) FROM SALERETURNS r WHERE r.SALEID = si.SALEID), 0)
                     - si.PAIDAMOUNT) AS REMAININGAMOUNT,
                    si.PAYMENTTYPE,
                    CASE
                        WHEN (si.TOTALAMOUNT - COALESCE(si.DISCOUNTAMOUNT,0)
                              - COALESCE((SELECT SUM(r.TOTALAMOUNT) FROM SALERETURNS r WHERE r.SALEID = si.SALEID), 0)
                              - si.PAIDAMOUNT) <= 0 THEN 'مسددة'
                        WHEN si.PAIDAMOUNT > 0 THEN 'مدفوع جزئياً'
                        ELSE 'معلقة'
                    END AS PAYMENTSTATUS,
                    CASE
                        WHEN (si.TOTALAMOUNT - COALESCE(si.DISCOUNTAMOUNT,0)
                              - COALESCE((SELECT SUM(r.TOTALAMOUNT) FROM SALERETURNS r WHERE r.SALEID = si.SALEID), 0)
                              - si.PAIDAMOUNT) > 0 THEN '⏳'
                        ELSE '✓'
                    END AS STATUS_ICON
                FROM SALEINVOICES si
                LEFT JOIN CUSTOMERS c   ON si.CUSTOMERID = c.CUSTOMERID
                LEFT JOIN SUPPLIERS sup ON si.SUPPLIERID = sup.SUPPLIERID
                WHERE si.ISACTIVE = 1";

            var conditions = new List<string>();
            var parameters = new List<FbParameter>();

            if (!string.IsNullOrWhiteSpace(searchText))
            {
                conditions.Add(@"(si.INVOICENUMBER LIKE @Search OR c.CUSTOMERNAME LIKE @Search OR
                    EXISTS (SELECT 1 FROM SALEDETAILS sd
                            INNER JOIN PRODUCTS p ON sd.PRODUCTID=p.PRODUCTID
                            WHERE sd.SALEID=si.SALEID AND p.PRODUCTNAME LIKE @Search))");
                parameters.Add(new FbParameter("@Search", "%" + searchText + "%"));
            }
            if (customerId.HasValue && customerId.Value > 0)
            {
                conditions.Add("si.CUSTOMERID = @CustomerID");
                parameters.Add(new FbParameter("@CustomerID", customerId.Value));
            }
            if (supplierId.HasValue && supplierId.Value > 0)
            {
                conditions.Add("si.SUPPLIERID = @SupplierID");
                parameters.Add(new FbParameter("@SupplierID", supplierId.Value));
            }
            if (paymentStatus == "مسددة")
                conditions.Add("(si.TOTALAMOUNT - COALESCE(si.DISCOUNTAMOUNT,0) - si.PAIDAMOUNT) <= 0");
            else if (paymentStatus == "معلقة")
                conditions.Add("(si.TOTALAMOUNT - COALESCE(si.DISCOUNTAMOUNT,0) - si.PAIDAMOUNT) > 0 AND COALESCE(si.PAIDAMOUNT,0) = 0");
            else if (paymentStatus == "مدفوع جزئياً")
                conditions.Add("(si.TOTALAMOUNT - COALESCE(si.DISCOUNTAMOUNT,0) - si.PAIDAMOUNT) > 0 AND si.PAIDAMOUNT > 0");

            if (fromDate.HasValue) { conditions.Add("si.INVOICEDATE >= @FromDate"); parameters.Add(new FbParameter("@FromDate", fromDate.Value)); }
            if (toDate.HasValue)   { conditions.Add("si.INVOICEDATE <= @ToDate");   parameters.Add(new FbParameter("@ToDate",   toDate.Value)); }

            if (conditions.Count > 0) query += " AND " + string.Join(" AND ", conditions);
            query += " ORDER BY si.INVOICEDATE DESC, si.INVOICENUMBER DESC";

            using (var conn = DatabaseConnection.GetConnection())
            {
                conn.Open();
                var cmd = new FbCommand(query, conn);
                cmd.Parameters.AddRange(parameters.ToArray());
                var adapter = new FbDataAdapter(cmd);
                var dt = new DataTable();
                adapter.Fill(dt);
                return dt;
            }
        }

        private void ApplyPagination()
        {
            CollapseDetails();
            if (fullResultsTable == null || fullResultsTable.Rows.Count == 0)
            { dgvResults.DataSource = null; UpdatePaginationInfo(); UpdateSummary(); return; }
            resultsTable = pagination.GetPage(fullResultsTable);
            dgvResults.DataSource = resultsTable;
            FormatDataGrid();
            UpdatePaginationInfo();
            UpdateSummary();
        }

        private void DisplayCurrentPage()
        {
            CollapseDetails();
            if (fullResultsTable == null || fullResultsTable.Rows.Count == 0)
            { dgvResults.DataSource = null; UpdatePaginationInfo(); UpdateSummary(); return; }
            resultsTable = pagination.GetPage(fullResultsTable);
            dgvResults.DataSource = resultsTable;
            FormatDataGrid();
            UpdatePaginationInfo();
            UpdateSummary();
        }

        private void UpdatePaginationInfo()
        {
            lblPageInfo.Text = pagination.GetPageInfo();
            btnFirstPage.Enabled    = pagination.HasPreviousPage;
            btnPreviousPage.Enabled = pagination.HasPreviousPage;
            btnNextPage.Enabled     = pagination.HasNextPage;
            btnLastPage.Enabled     = pagination.HasNextPage;
        }

        private void UpdateSummary()
        {
            if (fullResultsTable != null && fullResultsTable.Rows.Count > 0)
            {
                decimal total     = fullResultsTable.AsEnumerable().Sum(r => r.Field<decimal>("TOTALAMOUNT"));
                decimal paid      = fullResultsTable.AsEnumerable().Sum(r => r.Field<decimal>("PAIDAMOUNT"));
                decimal remaining = fullResultsTable.AsEnumerable().Sum(r => r.Field<decimal>("REMAININGAMOUNT"));
                lblSummary.Text = $"النتائج: {fullResultsTable.Rows.Count:N0} فاتورة  |  الإجمالي: {total:N2}  |  المدفوع: {paid:N2}  |  المتبقي: {remaining:N2}";
            }
            else
                lblSummary.Text = "لا توجد نتائج";
        }

        private void FormatDataGrid()
        {
            if (dgvResults.Columns.Count == 0) return;

            // عمود تفاصيل الفاتورة ▼
            if (!dgvResults.Columns.Contains("colExpand"))
            {
                var btnCol = new DataGridViewButtonColumn
                {
                    Name        = "colExpand",
                    HeaderText  = "",
                    Text        = "▼",
                    UseColumnTextForButtonValue = true,
                    Width       = 36,
                    FlatStyle   = FlatStyle.Flat,
                    DefaultCellStyle = { BackColor = System.Drawing.Color.FromArgb(52, 152, 219),
                                         ForeColor = System.Drawing.Color.White,
                                         Font      = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Bold) }
                };
                dgvResults.Columns.Insert(0, btnCol);
                dgvResults.CellClick -= dgvResults_CellClick;
                dgvResults.CellClick += dgvResults_CellClick;
            }

            // عمود مرتجعات الفاتورة ↩
            if (!dgvResults.Columns.Contains("colExpandReturn"))
            {
                var retCol = new DataGridViewButtonColumn
                {
                    Name        = "colExpandReturn",
                    HeaderText  = "",
                    Text        = "↩",
                    UseColumnTextForButtonValue = true,
                    Width       = 36,
                    FlatStyle   = FlatStyle.Flat,
                    DefaultCellStyle = { BackColor = System.Drawing.Color.FromArgb(39, 174, 96),
                                         ForeColor = System.Drawing.Color.White,
                                         Font      = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Bold) }
                };
                dgvResults.Columns.Insert(1, retCol);
                dgvResults.CellClick -= dgvResults_ReturnCellClick;
                dgvResults.CellClick += dgvResults_ReturnCellClick;
            }

            // عمود سندات الخصومات 🏷
            if (!dgvResults.Columns.Contains("colDiscounts"))
            {
                var discCol = new DataGridViewButtonColumn
                {
                    Name        = "colDiscounts",
                    HeaderText  = "",
                    Text        = "🏷",
                    UseColumnTextForButtonValue = true,
                    Width       = 36,
                    FlatStyle   = FlatStyle.Flat,
                    DefaultCellStyle = { BackColor = System.Drawing.Color.FromArgb(230, 126, 34),
                                         ForeColor = System.Drawing.Color.White,
                                         Font      = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Bold),
                                         Alignment = DataGridViewContentAlignment.MiddleCenter }
                };
                dgvResults.Columns.Insert(2, discCol);
                dgvResults.CellClick -= dgvResults_DiscountCellClick;
                dgvResults.CellClick += dgvResults_DiscountCellClick;
            }

            // عمود سندات السداد 💵
            if (!dgvResults.Columns.Contains("colPayments"))
            {
                var payCol = new DataGridViewButtonColumn
                {
                    Name        = "colPayments",
                    HeaderText  = "",
                    Text        = "💵",
                    UseColumnTextForButtonValue = true,
                    Width       = 36,
                    FlatStyle   = FlatStyle.Flat,
                    DefaultCellStyle = { BackColor = System.Drawing.Color.FromArgb(22, 160, 133),
                                         ForeColor = System.Drawing.Color.White,
                                         Font      = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Bold),
                                         Alignment = DataGridViewContentAlignment.MiddleCenter }
                };
                dgvResults.Columns.Insert(3, payCol);
                dgvResults.CellClick -= dgvResults_PaymentCellClick;
                dgvResults.CellClick += dgvResults_PaymentCellClick;
            }

            GridHelper.ApplyStyle(dgvResults);
            if (dgvResults.Columns.Contains("SALEID"))      dgvResults.Columns["SALEID"].Visible = false;
            if (dgvResults.Columns.Contains("CUSTOMERID"))  dgvResults.Columns["CUSTOMERID"].Visible = false;
            if (dgvResults.Columns.Contains("STATUS_ICON")) { dgvResults.Columns["STATUS_ICON"].HeaderText = ""; dgvResults.Columns["STATUS_ICON"].Width = 30; }
            if (dgvResults.Columns.Contains("INVOICENUMBER"))   dgvResults.Columns["INVOICENUMBER"].HeaderText   = "رقم الفاتورة";
            if (dgvResults.Columns.Contains("INVOICEDATE"))     dgvResults.Columns["INVOICEDATE"].HeaderText     = "التاريخ";
            if (dgvResults.Columns.Contains("CUSTOMERNAME"))    dgvResults.Columns["CUSTOMERNAME"].HeaderText    = "العميل";
            if (dgvResults.Columns.Contains("SUPPLIERNAME"))    dgvResults.Columns["SUPPLIERNAME"].HeaderText    = "الشركة";
            if (dgvResults.Columns.Contains("TOTALAMOUNT"))     dgvResults.Columns["TOTALAMOUNT"].HeaderText     = "الإجمالي";
            if (dgvResults.Columns.Contains("DISCOUNTAMOUNT"))  dgvResults.Columns["DISCOUNTAMOUNT"].HeaderText  = "الخصم";
            if (dgvResults.Columns.Contains("RETURNAMOUNT"))    dgvResults.Columns["RETURNAMOUNT"].HeaderText    = "المرتجع";
            if (dgvResults.Columns.Contains("NETAMOUNT"))       dgvResults.Columns["NETAMOUNT"].HeaderText       = "الصافي";
            if (dgvResults.Columns.Contains("PAIDAMOUNT"))      dgvResults.Columns["PAIDAMOUNT"].HeaderText      = "المدفوع";
            if (dgvResults.Columns.Contains("REMAININGAMOUNT")) dgvResults.Columns["REMAININGAMOUNT"].HeaderText = "المتبقي";
            if (dgvResults.Columns.Contains("PAYMENTTYPE"))     dgvResults.Columns["PAYMENTTYPE"].HeaderText     = "طريقة الدفع";
            if (dgvResults.Columns.Contains("PAYMENTSTATUS"))   dgvResults.Columns["PAYMENTSTATUS"].HeaderText   = "الحالة";

            foreach (var col in new[] { "TOTALAMOUNT","DISCOUNTAMOUNT","RETURNAMOUNT","NETAMOUNT","PAIDAMOUNT","REMAININGAMOUNT" })
                if (dgvResults.Columns.Contains(col)) dgvResults.Columns[col].DefaultCellStyle.Format = AccountingFormatHelper.SmartFormat;
            if (dgvResults.Columns.Contains("INVOICEDATE"))
                dgvResults.Columns["INVOICEDATE"].DefaultCellStyle.Format = "yyyy/MM/dd";

            // ── النصوص في وسط كل الخلايا ────────────────────────────────────
            foreach (DataGridViewColumn col in dgvResults.Columns)
                col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            // أعمدة النص الطويل → يمين
            foreach (var n in new[] { "CUSTOMERNAME","SUPPLIERNAME","INVOICENUMBER","PAYMENTTYPE" })
                if (dgvResults.Columns.Contains(n))
                    dgvResults.Columns[n].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;

            foreach (DataGridViewRow row in dgvResults.Rows)
            {
                string status = row.Cells["PAYMENTSTATUS"].Value?.ToString();
                if (status == "مسددة")              row.Cells["PAYMENTSTATUS"].Style.ForeColor = System.Drawing.Color.Green;
                else if (status == "مدفوع جزئياً") row.Cells["PAYMENTSTATUS"].Style.ForeColor = System.Drawing.Color.Orange;
                else if (status == "معلقة")
                {
                    row.Cells["PAYMENTSTATUS"].Style.ForeColor   = System.Drawing.Color.Red;
                    row.Cells["REMAININGAMOUNT"].Style.ForeColor = System.Drawing.Color.Red;
                }
            }

            // تطبيق FullFormat لضمان عرض الأعمدة وارتفاع الصفوف
            GridHelper.ApplyStyle(dgvResults);
            dgvResults.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            foreach (DataGridViewColumn col in dgvResults.Columns)
                if (col.Visible) col.MinimumWidth = col.Name.Contains("NAME") ? 140 : 80;
        }

        // ── Inline Details Panel ─────────────────────────────────────────────

        private void BuildDetailsPanel()
        {
            (_detailsPanel, _dgvDetails, _lblDetailsHeader) =
                GridHelper.BuildDetailsPanel(this, pnlActions, CollapseDetails);

            (_returnsPanel, _dgvReturns, _lblReturnsHeader) =
                GridHelper.BuildDetailsPanel(this, pnlActions, CollapseReturns);
            _lblReturnsHeader.BackColor = System.Drawing.Color.FromArgb(39, 174, 96);
        }

        private void dgvResults_ReturnCellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;
            if (dgvResults.Columns[e.ColumnIndex].Name != "colExpandReturn") return;

            int saleId = Convert.ToInt32(dgvResults.Rows[e.RowIndex].Cells["SALEID"].Value);
            string invNum = dgvResults.Rows[e.RowIndex].Cells["INVOICENUMBER"].Value?.ToString() ?? "";

            if (_expandedReturnSaleId == saleId && _returnsPanel.Visible)
            { CollapseReturns(); return; }

            _expandedReturnSaleId = saleId;
            _lblReturnsHeader.Text = $"  مرتجعات الفاتورة: {invNum}";
            _dgvReturns.DataSource = LoadSaleReturnsForInvoice(saleId);
            GridHelper.FormatDetailsGrid(_dgvReturns);

            // تحديث أيقونة زر المرتجع
            foreach (DataGridViewRow row in dgvResults.Rows)
                if (dgvResults.Columns.Contains("colExpandReturn"))
                    row.Cells["colExpandReturn"].Value = row.Index == e.RowIndex ? "↩▲" : "↩";

            _returnsPanel.Visible = true;
            _returnsPanel.BringToFront();
            pnlActions.BringToFront();
        }

        private void dgvResults_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;
            if (dgvResults.Columns[e.ColumnIndex].Name != "colExpand") return;

            int saleId = Convert.ToInt32(dgvResults.Rows[e.RowIndex].Cells["SALEID"].Value);
            string invNum = dgvResults.Rows[e.RowIndex].Cells["INVOICENUMBER"].Value?.ToString() ?? "";

            // toggle: نفس الصف → أغلق
            if (_expandedSaleId == saleId && _detailsPanel.Visible)
            {
                CollapseDetails();
                return;
            }

            ExpandDetails(saleId, invNum, e.RowIndex);
        }

        private void ExpandDetails(int saleId, string invNum, int rowIndex)
        {
            _expandedSaleId   = saleId;
            _expandedRowIndex = rowIndex;

            // تحديث عنوان الـ panel
            _lblDetailsHeader.Text = $"  تفاصيل الفاتورة: {invNum}";

            // تحميل التفاصيل
            _dgvDetails.DataSource = LoadInvoiceDetails(saleId);
            FormatDetailsGrid();

            // تحديث أيقونة الزر في الصف المحدد
            UpdateExpandButtons(rowIndex);

            _detailsPanel.Visible = true;
            _detailsPanel.BringToFront();
            pnlActions.BringToFront();
        }

        private void CollapseDetails()
        {
            _detailsPanel.Visible = false;
            _expandedSaleId       = -1;
            CollapseReturns();
            GridHelper.ResetExpandIcons(dgvResults);
        }

        private void UpdateExpandButtons(int expandedRow)
        {
            GridHelper.UpdateExpandIcons(dgvResults, expandedRow);
        }

        private DataTable LoadInvoiceDetails(int saleId)
        {
            // جلب تفاصيل الفاتورة مع معلومات الوحدة والنوع
            const string sql = @"
                SELECT
                    sd.SALEDETAILID,
                    sd.PRODUCTID,
                    sd.UNITID,
                    p.PRODUCTNAME                                           AS ""المنتج"",
                    CASE WHEN COALESCE(sd.IS_DISCOUNTED,0)=0 THEN 'عادي'
                         WHEN COALESCE(f.ADJ_COUNT,1)=1       THEN 'مخفض'
                         ELSE 'مخفض ' || (f.ADJ_COUNT - 1)
                    END                                                     AS ""النوع"",
                    sd.QUANTITY                                             AS ""RAWQTY"",
                    COALESCE(pu.CONVERSIONFACTOR,1)                        AS ""FACTOR"",
                    COALESCE(pu.UNITNAME,'')                               AS ""UNITNAME"",
                    sd.UNITPRICE                                            AS ""سعر الوحدة"",
                    sd.TOTALPRICE                                           AS ""الإجمالي"",
                    COALESCE(sd.UNITCOST,0)                               AS ""RAWCOST"",
                    COALESCE(sd.BATCHNUMBER,'')                           AS ""رقم الدفعة"",
                    COALESCE(CAST(sd.EXPIRYDATE AS VARCHAR(12)),'')       AS ""تاريخ الانتهاء""
                FROM SALEDETAILS sd
                INNER JOIN PRODUCTS p ON sd.PRODUCTID = p.PRODUCTID
                LEFT  JOIN PRODUCTUNITS pu ON sd.UNITID = pu.UNITID
                LEFT  JOIN INVENTORYFIFOLAYERS f ON sd.LAYERID = f.LAYERID
                WHERE sd.SALEID = @SaleId
                ORDER BY sd.SALEDETAILID";

            DataTable raw;
            using (var conn = DatabaseConnection.GetConnection())
            {
                conn.Open();
                var cmd = new FbCommand(sql, conn);
                cmd.Parameters.AddWithValue("@SaleId", saleId);
                raw = new DataTable();
                new FbDataAdapter(cmd).Fill(raw);
            }

            // بناء جدول العرض النهائي
            var dt = new DataTable();
            dt.Columns.Add("المنتج",        typeof(string));
            dt.Columns.Add("النوع",          typeof(string));
            dt.Columns.Add("الكمية",         typeof(string));  // ذكي: 2 كرتون + 3 باكت
            dt.Columns.Add("سعر الوحدة",    typeof(decimal));
            dt.Columns.Add("تكلفة الوحدة",  typeof(decimal));  // بالوحدة المحددة
            dt.Columns.Add("الإجمالي",       typeof(decimal));
            dt.Columns.Add("رقم الدفعة",    typeof(string));
            dt.Columns.Add("تاريخ الانتهاء",typeof(string));
            // أعمدة مخفية للأزرار
            dt.Columns.Add("_SALEID",        typeof(int));
            dt.Columns.Add("_PRODUCTID",     typeof(int));

            foreach (DataRow r in raw.Rows)
            {
                int    productId = Convert.ToInt32(r["PRODUCTID"]);
                int?   unitId    = r["UNITID"] == DBNull.Value ? (int?)null : Convert.ToInt32(r["UNITID"]);
                decimal rawQty   = Convert.ToDecimal(r["RAWQTY"]);
                decimal factor   = Convert.ToDecimal(r["FACTOR"]);
                string unitName  = r["UNITNAME"].ToString();
                decimal rawCost  = Convert.ToDecimal(r["RAWCOST"]);

                // الكمية الذكية: تجلب كل وحدات المنتج وتعرض 2 كرتون + 3 باكت + 1 قطعة
                string smartQty = GridHelper.GetSmartQtyDisplay(productId, rawQty);

                // تكلفة الوحدة بالوحدة المحددة (rawCost هو بالوحدة الأساسية)
                decimal unitCost = factor > 0 ? Math.Round(rawCost * factor, 2) : rawCost;

                dt.Rows.Add(
                    r["المنتج"],
                    r["النوع"],
                    smartQty,
                    r["سعر الوحدة"],
                    unitCost,
                    r["الإجمالي"],
                    r["رقم الدفعة"],
                    r["تاريخ الانتهاء"],
                    saleId,
                    productId
                );
            }
            return dt;
        }

        /// <summary>يحوّل الكمية الخام إلى نص ذكي: 2 كرتون + 3 باكت</summary>
        private string BuildSmartQty(decimal rawQty, decimal factor, string unitName, int productId)
        {
            // إذا كانت الكمية بالوحدة المحددة مباشرة
            if (factor <= 1) return $"{AccountingFormatHelper.FormatAmount(rawQty)} {unitName}".Trim();

            // نحوّل للوحدة المحددة
            decimal inUnit = factor > 0 ? rawQty / factor : rawQty;
            decimal whole  = Math.Floor(inUnit);
            decimal remain = rawQty - whole * factor;

            string result = $"{AccountingFormatHelper.FormatAmount(whole)} {unitName}".Trim();
            if (remain > 0.001m)
                result += $" + {AccountingFormatHelper.FormatAmount(remain)}";
            return result;
        }

        private void FormatDetailsGrid()
        {
            if (_dgvDetails.Columns.Count == 0) return;
            GridHelper.ApplyStyle(_dgvDetails, 26);

            // إخفاء الأعمدة الداخلية
            foreach (var h in new[] { "_SALEID", "_PRODUCTID" })
                if (_dgvDetails.Columns.Contains(h)) _dgvDetails.Columns[h].Visible = false;

            // تنسيق المبالغ
            GridHelper.ApplySmartFormat(_dgvDetails, "سعر الوحدة", "تكلفة الوحدة", "الإجمالي");

            // النصوص في المنتصف لكل الأعمدة
            foreach (DataGridViewColumn col in _dgvDetails.Columns)
                col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            // تلوين عمود النوع
            foreach (DataGridViewRow row in _dgvDetails.Rows)
            {
                if (!_dgvDetails.Columns.Contains("النوع")) break;
                string type = row.Cells["النوع"].Value?.ToString() ?? "";
                if (type.Contains("مخفض"))
                {
                    row.Cells["النوع"].Style.BackColor = Color.FromArgb(255, 243, 205);
                    row.Cells["النوع"].Style.ForeColor = Color.DarkOrange;
                }
            }
        }

        private void dgvResults_DiscountCellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;
            if (dgvResults.Columns[e.ColumnIndex].Name != "colDiscounts") return;
            int saleId = Convert.ToInt32(dgvResults.Rows[e.RowIndex].Cells["SALEID"].Value);
            string invNum = dgvResults.Rows[e.RowIndex].Cells["INVOICENUMBER"].Value?.ToString() ?? "";
            ShowDiscountVouchers(saleId, invNum);
        }

        private void dgvResults_PaymentCellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;
            if (dgvResults.Columns[e.ColumnIndex].Name != "colPayments") return;
            int saleId = Convert.ToInt32(dgvResults.Rows[e.RowIndex].Cells["SALEID"].Value);
            string invNum = dgvResults.Rows[e.RowIndex].Cells["INVOICENUMBER"].Value?.ToString() ?? "";
            ShowPaymentVouchers(saleId, invNum);
        }

        private void ShowPaymentVouchers(int saleId, string invNum = "")
        {
            const string sql = @"
                SELECT pv.VOUCHERNUMBER                                               AS ""رقم السند"",
                       COALESCE(CAST(CAST(pv.VOUCHERDATE AS DATE) AS VARCHAR(12)),'') AS ""التاريخ"",
                       pvd.PAIDAMOUNT                                                 AS ""المبلغ المدفوع"",
                       COALESCE(pv.PAYMENTMETHOD,'')                                 AS ""طريقة الدفع"",
                       COALESCE(pv.NOTES,'')                                         AS ""ملاحظات""
                FROM PAYMENTVOUCHERDETAILS pvd
                INNER JOIN PAYMENTVOUCHERS pv ON pv.VOUCHERID = pvd.VOUCHERID
                WHERE pvd.SALEINVOICEID = @ID
                ORDER BY pv.VOUCHERDATE";
            ShowSubWindow(sql, saleId, $"💵 سندات السداد — فاتورة {invNum}");
        }

        private void ShowDiscountVouchers(int saleId, string invNum = "")
        {
            const string sql = @"
                SELECT md.VOUCHERNUMBER                                               AS ""رقم السند"",
                       COALESCE(CAST(CAST(md.CREATEDAT AS DATE) AS VARCHAR(12)),'')  AS ""التاريخ"",
                       COALESCE(p.PRODUCTNAME,'')                                    AS ""المنتج"",
                       md.AMOUNT                                                      AS ""مبلغ الخصم"",
                       COALESCE(md.CUSTOMER_DISCOUNT,0)                             AS ""خصم العميل"",
                       COALESCE(md.SUPPLIER_DISCOUNT,0)                             AS ""خصم المورد"",
                       COALESCE(md.NOTES,'')                                         AS ""ملاحظات""
                FROM MARKETDISCOUNTS md
                LEFT JOIN PRODUCTS p ON md.PRODUCTID = p.PRODUCTID
                WHERE md.SALEID = @ID
                ORDER BY md.CREATEDAT";
            ShowSubWindow(sql, saleId, $"🏷 سندات الخصومات — فاتورة {invNum}");
        }

        private void ShowSubWindow(string sql, int id, string title)
        {
            try
            {
                DataTable dt;
                using (var conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    var cmd = new FbCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@ID", id);
                    dt = new DataTable();
                    new FbDataAdapter(cmd).Fill(dt);
                }

                if (dt.Rows.Count == 0)
                {
                    MessageBox.Show("لا توجد سجلات.", title, MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                var frm = new Form
                {
                    Text            = title,
                    Width           = 860,
                    Height          = 380,
                    StartPosition   = FormStartPosition.CenterParent,
                    RightToLeft     = RightToLeft.Yes,
                    RightToLeftLayout = true,
                    FormBorderStyle = FormBorderStyle.FixedDialog,
                    MaximizeBox     = false
                };
                var dgv = new DataGridView
                {
                    Dock                  = DockStyle.Fill,
                    DataSource            = dt,
                    ReadOnly              = true,
                    AllowUserToAddRows    = false,
                    SelectionMode         = DataGridViewSelectionMode.FullRowSelect,
                    AutoSizeColumnsMode   = DataGridViewAutoSizeColumnsMode.Fill,
                    RowHeadersVisible     = false,
                    DefaultCellStyle      = { Alignment = DataGridViewContentAlignment.MiddleCenter }
                };
                GridHelper.ApplyStyle(dgv);
                GridHelper.AutoFormat(dgv);
                frm.Controls.Add(dgv);
                frm.ShowDialog(this);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ── Returns Expand ───────────────────────────────────────────────────

        private void CollapseReturns()
        {
            _returnsPanel.Visible    = false;
            _expandedReturnSaleId    = -1;
            if (dgvResults.Columns.Contains("colExpandReturn"))
                foreach (DataGridViewRow row in dgvResults.Rows)
                    row.Cells["colExpandReturn"].Value = "↩";
        }

        private DataTable LoadSaleReturnsForInvoice(int saleId)
        {
            const string sql = @"
                SELECT sr.RETURNNUMBER                                  AS ""رقم المرتجع"",
                       COALESCE(CAST(CAST(sr.RETURNDATE AS DATE) AS VARCHAR(12)),'') AS ""تاريخ الإرجاع"",
                       p.PRODUCTNAME                                    AS ""المنتج"",
                       COALESCE(pu.UNITNAME,'')                         AS ""الوحدة"",
                       sri.RETURNQUANTITY                               AS ""الكمية"",
                       sri.UNITPRICE                                    AS ""سعر الوحدة"",
                       sri.TOTALPRICE                                   AS ""الإجمالي"",
                       COALESCE(sr.REASON,'')                          AS ""السبب""
                FROM SALERETURNS sr
                INNER JOIN SALERETURNITEMS sri ON sri.RETURNID = sr.RETURNID
                INNER JOIN PRODUCTS p ON sri.PRODUCTID = p.PRODUCTID
                LEFT  JOIN PRODUCTUNITS pu ON sri.UNITID = pu.UNITID
                WHERE sr.SALEID = @ID ORDER BY sr.RETURNDATE, sri.RETURNITEMID";
            using (var conn = DatabaseConnection.GetConnection())
            {
                conn.Open();
                var cmd = new FbCommand(sql, conn);
                cmd.Parameters.AddWithValue("@ID", saleId);
                var dt = new DataTable();
                new FbDataAdapter(cmd).Fill(dt);
                return dt;
            }
        }

        // ── أحداث الأزرار ────────────────────────────────────────────────────
        private void btnSearch_Click(object sender, EventArgs e) { pagination.CurrentPage = 1; LoadAllRecords(); }

        private void btnReset_Click(object sender, EventArgs e)
        {
            txtSearch.Clear();
            cmbCustomer.SelectedIndex      = 0;
            cmbSupplier.SelectedIndex      = 0;
            cmbPaymentStatus.SelectedIndex = 0;
            dtpFromDate.Checked = false;
            dtpToDate.Checked   = false;
            pagination.CurrentPage = 1;
            LoadAllRecords();
        }

        private void btnViewDetails_Click(object sender, EventArgs e)
        {
            if (dgvResults.SelectedRows.Count == 0) { MessageBox.Show("الرجاء اختيار فاتورة", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            int saleId = Convert.ToInt32(dgvResults.SelectedRows[0].Cells["SALEID"].Value);
            string invNum = dgvResults.SelectedRows[0].Cells["INVOICENUMBER"].Value?.ToString() ?? "";
            new InvoiceDetailsForm("مبيعات", saleId, invNum).ShowDialog();
        }

        private void btnRegisterPayment_Click(object sender, EventArgs e)
        {
            if (dgvResults.SelectedRows.Count == 0) { MessageBox.Show("الرجاء اختيار فاتورة", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            decimal remaining = Convert.ToDecimal(dgvResults.SelectedRows[0].Cells["REMAININGAMOUNT"].Value);
            if (remaining <= 0) { MessageBox.Show("هذه الفاتورة مسددة بالكامل", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Information); return; }
            int saleId = Convert.ToInt32(dgvResults.SelectedRows[0].Cells["SALEID"].Value);
            int? custId = dgvResults.Columns.Contains("CUSTOMERID") && dgvResults.SelectedRows[0].Cells["CUSTOMERID"].Value != DBNull.Value
                ? (int?)Convert.ToInt32(dgvResults.SelectedRows[0].Cells["CUSTOMERID"].Value) : null;
            new CustomerPaymentForm(custId, saleId).ShowDialog();
            LoadAllRecords();
        }

        private void btnReturn_Click(object sender, EventArgs e)
        {
            if (dgvResults.SelectedRows.Count == 0) { MessageBox.Show("الرجاء اختيار فاتورة", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            new SaleReturnsForm().ShowDialog();
            LoadAllRecords();
        }

        /// <summary>طباعة جميع النتائج الظاهرة عبر HTML في المتصفح.</summary>
        private void btnPrint_Click(object sender, EventArgs e)
        {
            if (fullResultsTable == null || fullResultsTable.Rows.Count == 0)
            { MessageBox.Show("لا توجد نتائج للطباعة", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            try
            {
                // الأعمدة المرئية فقط مع عناوينها العربية
                var colMap = new System.Collections.Generic.Dictionary<string, string>
                {
                    {"INVOICENUMBER","رقم الفاتورة"}, {"INVOICEDATE","التاريخ"},
                    {"CUSTOMERNAME","العميل"}, {"SUPPLIERNAME","الشركة"},
                    {"TOTALAMOUNT","الإجمالي"}, {"DISCOUNTAMOUNT","الخصم"},
                    {"RETURNAMOUNT","المرتجع"}, {"NETAMOUNT","الصافي"},
                    {"PAIDAMOUNT","المدفوع"}, {"REMAININGAMOUNT","المتبقي"},
                    {"PAYMENTTYPE","طريقة الدفع"}, {"PAYMENTSTATUS","الحالة"}
                };

                string tempFile = System.IO.Path.Combine(
                    System.IO.Path.GetTempPath(), $"SalesReport_{DateTime.Now:yyyyMMddHHmmss}.html");

                var sb = new System.Text.StringBuilder();
                sb.AppendLine("<!DOCTYPE html><html dir='rtl'><head><meta charset='utf-8'>");
                sb.AppendLine("<style>body{font-family:Tahoma;font-size:11px;direction:rtl;}");
                sb.AppendLine("h2{text-align:center;color:#2c3e50;margin:4px 0;}");
                sb.AppendLine("p{text-align:center;color:#666;margin:2px 0;}");
                sb.AppendLine("table{width:100%;border-collapse:collapse;margin-top:8px;}");
                sb.AppendLine("th{background:#2c3e50;color:white;padding:5px;border:1px solid #ccc;text-align:center;}");
                sb.AppendLine("td{padding:4px 6px;border:1px solid #ddd;text-align:right;}");
                sb.AppendLine("tr:nth-child(even){background:#f5f5f5;}");
                sb.AppendLine(".paid{color:green;font-weight:bold;} .pending{color:red;} .partial{color:orange;}");
                sb.AppendLine("@media print{@page{margin:1cm;size:A4 landscape;}}");
                sb.AppendLine("</style></head><body>");
                sb.AppendLine($"<h2>فواتير المبيعات</h2>");
                sb.AppendLine($"<p>تاريخ الطباعة: {DateTime.Now:yyyy/MM/dd HH:mm} | عدد الفواتير: {fullResultsTable.Rows.Count}</p>");
                sb.AppendLine("<table><thead><tr>");
                foreach (var kv in colMap)
                    if (fullResultsTable.Columns.Contains(kv.Key))
                        sb.AppendLine($"<th>{kv.Value}</th>");
                sb.AppendLine("</tr></thead><tbody>");

                foreach (DataRow row in fullResultsTable.Rows)
                {
                    string status = row["PAYMENTSTATUS"]?.ToString() ?? "";
                    string cls = status == "مسددة" ? "paid" : status == "معلقة" ? "pending" : "partial";
                    sb.AppendLine("<tr>");
                    foreach (var kv in colMap)
                    {
                        if (!fullResultsTable.Columns.Contains(kv.Key)) continue;
                        object val = row[kv.Key];
                        string display = val == DBNull.Value ? "" :
                            (val is decimal d) ? d.ToString("N2") :
                            (val is DateTime dt) ? dt.ToString("yyyy/MM/dd") :
                            val.ToString();
                        string cellCls = kv.Key == "PAYMENTSTATUS" ? $" class='{cls}'" : "";
                        sb.AppendLine($"<td{cellCls}>{display}</td>");
                    }
                    sb.AppendLine("</tr>");
                }
                sb.AppendLine("</tbody></table>");
                sb.AppendLine("<script>window.onload=function(){window.print();}</script>");
                sb.AppendLine("</body></html>");

                System.IO.File.WriteAllText(tempFile, sb.ToString(), System.Text.Encoding.UTF8);
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(tempFile) { UseShellExecute = true });
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في الطباعة: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnExport_Click(object sender, EventArgs e)
        {
            if (fullResultsTable == null || fullResultsTable.Rows.Count == 0)
            { MessageBox.Show("لا توجد بيانات للتصدير", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            var dlg = new SaveFileDialog { Filter = "CSV files (*.csv)|*.csv", Title = "تصدير فواتير المبيعات" };
            if (dlg.ShowDialog() == DialogResult.OK)
                if (ExcelExporter.ExportToCSV(fullResultsTable, dlg.FileName))
                    UIHelper.ShowSuccess("تم التصدير بنجاح.");
        }

        private void cmbPageSize_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbPageSize.SelectedItem != null)
            { pagination.PageSize = Convert.ToInt32(cmbPageSize.SelectedItem); pagination.CurrentPage = 1; DisplayCurrentPage(); }
        }

        private void btnFirstPage_Click(object sender, EventArgs e)    { pagination.FirstPage();    ApplyPagination(); }
        private void btnPreviousPage_Click(object sender, EventArgs e)  { pagination.PreviousPage(); ApplyPagination(); }
        private void btnNextPage_Click(object sender, EventArgs e)      { pagination.NextPage();     ApplyPagination(); }
        private void btnLastPage_Click(object sender, EventArgs e)      { pagination.LastPage();     ApplyPagination(); }
        private void dgvResults_CellDoubleClick(object sender, DataGridViewCellEventArgs e) { if (e.RowIndex >= 0) btnViewDetails_Click(sender, e); }
        private void btnClose_Click(object sender, EventArgs e) { this.Close(); }
        private void lblSummary_Click(object sender, EventArgs e) { }
    }
}
