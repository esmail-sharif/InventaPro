using System;
using System.Data;
using System.Linq;
using System.Collections.Generic;
using System.Windows.Forms;
using FirebirdSql.Data.FirebirdClient;
using InventaPro.DAL;
using InventaPro.Helpers;

namespace InventaPro.Forms
{
    public partial class PurchaseInvoiceSearchForm : Form
    {
        private DataTable _invoices, _payments, _returns, _discounts;
        private PaginationHelper pagination = new PaginationHelper();
        private System.Windows.Forms.Timer _timer;

        // ── Inline Details Panel ─────────────────────────────────────────────
        private Panel        _detailsPanel;
        private DataGridView _dgvDetails;
        private Label        _lblDetailsHeader;
        private int          _expandedId       = -1;
        private int          _expandedTabIndex = -1;

        public PurchaseInvoiceSearchForm()
        {
            InitializeComponent();
            dgvResults = dgvInvoices;
            _timer = new System.Windows.Forms.Timer { Interval = 400 };
            _timer.Tick += (s, e) => { _timer.Stop(); LoadAll(); };
            BuildDetailsPanel();
        }

        private void PurchaseInvoiceSearchForm_Load(object sender, EventArgs e)
        {
            if (this.DesignMode) return;
            InitializeFilters();
            InitializePagination();
            LoadAll();
            FormSmartHelper.SetTabOrderRightToLeft(this);
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.Enter && !(ActiveControl is DataGridView))
            {
                SelectNextControl(ActiveControl, true, true, true, true);
                return true;
            }
            if (keyData == Keys.Escape) { this.Close(); return true; }
            if (keyData == Keys.F5)     { LoadAll(); return true; }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        private void InitializeFilters()
        {
            cmbDiscountType.Items.AddRange(new object[] { "الكل","خصم مخزن","خصم سوق" });
            cmbDiscountType.SelectedIndex = 0;

            LoadCombo(cmbSupplier,
                "SELECT 0 AS ID,'الكل' AS NM FROM RDB$DATABASE UNION ALL SELECT SUPPLIERID,SUPPLIERNAME FROM SUPPLIERS WHERE ISACTIVE=1 ORDER BY 1",
                "NM","ID");

            LoadProductsCombo();

            txtSearch.TextChanged                 += OnFilter;
            cmbSupplier.SelectedIndexChanged      += OnFilter;
            cmbSupplier.TextChanged               += OnFilter;
            cmbSupplier.SelectedIndexChanged      += (s,e) => LoadProductsCombo();
            cmbDiscountType.SelectedIndexChanged  += OnFilter;
            cmbProduct.SelectedIndexChanged       += OnFilter;
            cmbProduct.TextChanged                += OnFilter;
            dtpFromDate.ValueChanged              += OnFilter;
            dtpToDate.ValueChanged                += OnFilter;
            dtpFromDate.CloseUp                   += OnFilter;
            dtpToDate.CloseUp                     += OnFilter;
        }

        private void LoadProductsCombo()
        {
            try
            {
                int? sid = SupplierId;
                string sql = sid.HasValue
                    ? $"SELECT 0 AS ID,'الكل' AS NM FROM RDB$DATABASE UNION ALL SELECT PRODUCTID,PRODUCTNAME FROM PRODUCTS WHERE ISACTIVE=1 AND SUPPLIERID={sid.Value} ORDER BY 1"
                    : "SELECT 0 AS ID,'الكل' AS NM FROM RDB$DATABASE UNION ALL SELECT PRODUCTID,PRODUCTNAME FROM PRODUCTS WHERE ISACTIVE=1 ORDER BY PRODUCTNAME";
                LoadCombo(cmbProduct, sql, "NM","ID");
            }
            catch { }
        }

        private void LoadCombo(ComboBox cmb, string sql, string display, string value)
        {
            try
            {
                using (var conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    var dt = new DataTable();
                    new FbDataAdapter(sql, conn).Fill(dt);
                    cmb.DataSource = dt; cmb.DisplayMember = display; cmb.ValueMember = value;
                    cmb.SelectedIndex = 0;
                }
                // AutoComplete للبحث بالكتابة
                cmb.AutoCompleteMode   = AutoCompleteMode.None;
                cmb.DropDownStyle       = ComboBoxStyle.DropDown;
                cmb.AutoCompleteMode   = AutoCompleteMode.SuggestAppend;
                cmb.AutoCompleteSource = AutoCompleteSource.ListItems;
            }
            catch { }
        }

        private void InitializePagination()
        {
            cmbPageSize.Items.AddRange(new object[] { 25,50,100,200 });
            cmbPageSize.SelectedItem = 50;
        }

        private void OnFilter(object sender, EventArgs e) { _timer.Stop(); _timer.Start(); }

        private string SearchText  => txtSearch.Text.Trim();
        private int?   SupplierId  => GetId(cmbSupplier);
        private int?   ProductId   => GetId(cmbProduct);
        private string DiscType    => cmbDiscountType.SelectedItem?.ToString() ?? "الكل";
        private DateTime? FromDate => dtpFromDate.Checked ? dtpFromDate.Value : (DateTime?)null;
        private DateTime? ToDate   => dtpToDate.Checked   ? dtpToDate.Value   : (DateTime?)null;

        private int? GetId(ComboBox cmb)
        {
            if (cmb.SelectedValue == null) return null;
            int v = Convert.ToInt32(cmb.SelectedValue);
            return v > 0 ? (int?)v : null;
        }

        private void LoadAll()
        {
            using (var conn = DatabaseConnection.GetConnection())
            {
                conn.Open();
                _invoices  = SafeLoad(() => LoadInvoices(conn));
                _payments  = SafeLoad(() => LoadPayments(conn));
                _returns   = SafeLoad(() => LoadReturns(conn));
                _discounts = SafeLoad(() => LoadDiscounts(conn));
            }
            UpdateTabCounts();
            RefreshCurrentTab();
        }

        private DataTable SafeLoad(Func<DataTable> loader)
        {
            try { return loader(); }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"خطأ في التحميل: {ex.Message}");
                return new DataTable();
            }
        }

        // ── 1. فواتير التوريد ────────────────────────────────────────────────
        private DataTable LoadInvoices(FbConnection conn)
        {
            var c = new List<string>(); var p = new List<FbParameter>();
            string sql = @"
                SELECT pi.PURCHASEID, pi.INVOICENUMBER, pi.INVOICEDATE,
                       s.SUPPLIERNAME,
                       COALESCE(pi.SUPPLIERINVOICENUMBER,'') AS SUPPLIERINVOICENUMBER,
                       pi.TOTALAMOUNT
                FROM PURCHASEINVOICES pi
                INNER JOIN SUPPLIERS s ON pi.SUPPLIERID = s.SUPPLIERID
                WHERE 1=1";
            AddCommon(c, p, "pi.INVOICEDATE", "pi.SUPPLIERID", "pi.INVOICENUMBER");
            if (c.Count > 0) sql += " AND " + string.Join(" AND ", c);
            sql += " ORDER BY pi.INVOICEDATE DESC";
            return Fill(conn, sql, p);
        }

        // ── 2. سندات الدفع ───────────────────────────────────────────────────
        private DataTable LoadPayments(FbConnection conn)
        {
            var c = new List<string>(); var p = new List<FbParameter>();
            string sql = @"
                SELECT pv.VOUCHERID, pv.VOUCHERNUMBER, pv.VOUCHERDATE,
                       s.SUPPLIERNAME,
                       COALESCE((SELECT FIRST 1 pi2.SUPPLIERINVOICENUMBER
                                 FROM PAYMENTVOUCHERDETAILS pvd2
                                 INNER JOIN PURCHASEINVOICES pi2 ON pvd2.PURCHASEINVOICEID = pi2.PURCHASEID
                                 WHERE pvd2.VOUCHERID = pv.VOUCHERID
                                   AND pi2.SUPPLIERINVOICENUMBER IS NOT NULL),'') AS SUPPLIERINVOICENUMBER,
                       pv.TOTALAMOUNT,
                       COALESCE(pv.PAYMENTMETHOD,'') AS PAYMENTMETHOD,
                       COALESCE((SELECT FIRST 1 spp.PROFITPERCENTAGE
                                 FROM SUPPLIERPAYMENTPROFIT spp
                                 WHERE spp.SUPPLIERID = pv.SUPPLIERID
                                   AND CAST(spp.PAYMENTDATE AS DATE) = CAST(pv.VOUCHERDATE AS DATE)
                                 ORDER BY spp.PAYMENTPROFITID DESC), 0) AS PROFITPCT,
                       COALESCE((SELECT FIRST 1 spp.PROFITAMOUNT
                                 FROM SUPPLIERPAYMENTPROFIT spp
                                 WHERE spp.SUPPLIERID = pv.SUPPLIERID
                                   AND CAST(spp.PAYMENTDATE AS DATE) = CAST(pv.VOUCHERDATE AS DATE)
                                 ORDER BY spp.PAYMENTPROFITID DESC), 0) AS PROFITAMOUNT,
                       COALESCE(pv.NOTES,'') AS NOTES
                FROM PAYMENTVOUCHERS pv
                INNER JOIN SUPPLIERS s ON pv.SUPPLIERID = s.SUPPLIERID
                WHERE pv.VOUCHERTYPE IN ('صرف','دفع','سند صرف','Payment')";
            AddCommon(c, p, "pv.VOUCHERDATE", "pv.SUPPLIERID", "pv.VOUCHERNUMBER");
            if (c.Count > 0) sql += " AND " + string.Join(" AND ", c);
            sql += " ORDER BY pv.VOUCHERDATE DESC";
            return Fill(conn, sql, p);
        }

        // ── 3. المرتجعات ─────────────────────────────────────────────────────
        private DataTable LoadReturns(FbConnection conn)
        {
            var c = new List<string>(); var p = new List<FbParameter>();
            string sql = @"
                SELECT pr.RETURNID, pr.RETURNNUMBER, pr.RETURNDATE,
                       s.SUPPLIERNAME,
                       COALESCE(pr.SUPPLIERRECEIPTNO, '') AS SUPPLIERRECEIPTNO,
                       pr.TOTALRETURNAMOUNT,
                       COALESCE(pr.RETURNREASON,'') AS RETURNREASON,
                       COALESCE(pr.NOTES,'') AS NOTES
                FROM PURCHASERETURNS pr
                INNER JOIN SUPPLIERS s ON pr.SUPPLIERID = s.SUPPLIERID
                WHERE 1=1";
            AddCommon(c, p, "pr.RETURNDATE", "pr.SUPPLIERID", "pr.RETURNNUMBER");
            
            // إذا تم اختيار منتج معين، نفلتر المرتجعات التي تحتوي على هذا المنتج
            if (ProductId.HasValue) 
            { 
                sql += " AND EXISTS (SELECT 1 FROM PURCHASERETURNITEMS pri WHERE pri.RETURNID = pr.RETURNID AND pri.PRODUCTID = @PID)";
                p.Add(new FbParameter("@PID", ProductId.Value)); 
            }

            if (c.Count > 0) sql += " AND " + string.Join(" AND ", c);
            sql += " ORDER BY pr.RETURNDATE DESC";
            return Fill(conn, sql, p);
        }

        // ── 4. التخفيضات ─────────────────────────────────────────────────────
        private DataTable LoadDiscounts(FbConnection conn)
        {
            if (DiscType == "خصم مخزن") return LoadStockDiscounts(conn, new List<string>(), new List<FbParameter>());
            if (DiscType == "خصم سوق")  return LoadMarketDiscounts(conn, new List<string>(), new List<FbParameter>());

            // الكل: دمج النوعين بنفس الأعمدة
            var dt1 = SafeLoad(() => LoadStockDiscounts(conn, new List<string>(), new List<FbParameter>()));
            var dt2 = SafeLoad(() => LoadMarketDiscounts(conn, new List<string>(), new List<FbParameter>()));
            var merged = dt2.Clone(); // dt2 يحتوي SALEINVOICENUMBER
            if (!merged.Columns.Contains("SALEINVOICENUMBER"))
                merged.Columns.Add("SALEINVOICENUMBER", typeof(string));
            foreach (DataRow r in dt1.Rows)
            {
                var nr = merged.NewRow();
                foreach (DataColumn col in merged.Columns)
                    if (dt1.Columns.Contains(col.ColumnName)) nr[col.ColumnName] = r[col.ColumnName];
                merged.Rows.Add(nr);
            }
            foreach (DataRow r in dt2.Rows)
            {
                var nr = merged.NewRow();
                foreach (DataColumn col in merged.Columns)
                    if (dt2.Columns.Contains(col.ColumnName)) nr[col.ColumnName] = r[col.ColumnName];
                merged.Rows.Add(nr);
            }
            return merged;
        }

        private DataTable LoadStockDiscounts(FbConnection conn, List<string> c, List<FbParameter> p)
        {
            string sql = @"
                SELECT bca.ADJUSTMENTID,
                       COALESCE(bca.VOUCHERNUMBER, 'BCA-' || bca.ADJUSTMENTID) AS VOUCHERNUMBER,
                       bca.CREATEDAT AS DISCOUNTDATE,
                       s.SUPPLIERNAME,
                       pr.PRODUCTNAME,
                       bca.REMAININGQTY AS QTY,
                       COALESCE((SELECT FIRST 1 u.UNITNAME
                                 FROM PURCHASEDETAILS pd
                                 INNER JOIN PRODUCTUNITS u ON pd.UNITID = u.UNITID
                                 WHERE pd.PURCHASEID = f.REFERENCEID
                                   AND pd.PRODUCTID = f.PRODUCTID), '') AS UNITNAME_AR,
                       CAST('خصم مخزن' AS VARCHAR(20)) AS DISCOUNTTYPE,
                       CASE WHEN COALESCE(f.SALEPRICE_OVERRIDE,0)>0 THEN 'مخفض' ELSE 'عادي' END AS STOCKTYPE_AR,
                       ABS(bca.INVENTORYIMPACT) AS DISCOUNTAMOUNT,
                       CAST('' AS VARCHAR(200)) AS NOTES,
                       CAST('' AS VARCHAR(50)) AS SALEINVOICENUMBER
                FROM BATCHCOSTADJUSTMENTS bca
                INNER JOIN INVENTORYFIFOLAYERS f ON bca.LAYERID = f.LAYERID
                INNER JOIN PRODUCTS pr ON f.PRODUCTID = pr.PRODUCTID
                INNER JOIN SUPPLIERS s ON bca.SUPPLIERID = s.SUPPLIERID
                WHERE bca.STATUS = 'Posted'";
            AddCommon(c, p, "bca.CREATEDAT", "bca.SUPPLIERID", "s.SUPPLIERNAME");
            if (ProductId.HasValue) { c.Add("f.PRODUCTID = @PID"); p.Add(new FbParameter("@PID", ProductId.Value)); }
            if (c.Count > 0) sql += " AND " + string.Join(" AND ", c);
            sql += " ORDER BY bca.CREATEDAT DESC";
            return Fill(conn, sql, p);
        }

        private DataTable LoadMarketDiscounts(FbConnection conn, List<string> c, List<FbParameter> p)
        {
            string sql = @"
                SELECT md.MARKETDISCOUNTID AS ADJUSTMENTID,
                       COALESCE(md.VOUCHERNUMBER,'') AS VOUCHERNUMBER,
                       md.CREATEDAT AS DISCOUNTDATE,
                       s.SUPPLIERNAME,
                       COALESCE(pr.PRODUCTNAME,'') AS PRODUCTNAME,
                       md.QTY,
                       COALESCE(u.UNITNAME,'') AS UNITNAME_AR,
                       CAST('خصم سوق' AS VARCHAR(20)) AS DISCOUNTTYPE,
                       CASE WHEN EXISTS(
                           SELECT 1 FROM SALEDETAILS sd2
                           WHERE sd2.SALEID = md.SALEID AND sd2.PRODUCTID = md.PRODUCTID
                             AND COALESCE(sd2.IS_DISCOUNTED,0) = 1
                       ) THEN 'مخفض' ELSE 'عادي' END AS STOCKTYPE_AR,
                       md.AMOUNT AS DISCOUNTAMOUNT,
                       COALESCE(md.NOTES,'') AS NOTES,
                       COALESCE(si.INVOICENUMBER,'') AS SALEINVOICENUMBER
                FROM MARKETDISCOUNTS md
                INNER JOIN SUPPLIERS s ON md.SUPPLIERID = s.SUPPLIERID
                LEFT  JOIN PRODUCTS pr ON md.PRODUCTID = pr.PRODUCTID
                LEFT  JOIN PRODUCTUNITS u ON md.UNITID = u.UNITID
                LEFT  JOIN SALEINVOICES si ON md.SALEID = si.SALEID
                WHERE 1=1";
            AddCommon(c, p, "md.CREATEDAT", "md.SUPPLIERID", "md.VOUCHERNUMBER");
            if (ProductId.HasValue) { c.Add("md.PRODUCTID = @PID"); p.Add(new FbParameter("@PID", ProductId.Value)); }
            if (c.Count > 0) sql += " AND " + string.Join(" AND ", c);
            sql += " ORDER BY md.CREATEDAT DESC";
            return Fill(conn, sql, p);
        }

        private void AddCommon(List<string> c, List<FbParameter> p, string dateCol, string suppIdCol, string numCol)
        {
            if (!string.IsNullOrEmpty(SearchText))
            {
                // نبحث في رقم السند واسم الشركة
                string suppNameCol = suppIdCol.Replace("SUPPLIERID", "SUPPLIERNAME")
                                              .Replace("pi.","s.").Replace("pv.","s.")
                                              .Replace("pr.","s.").Replace("bca.","s.")
                                              .Replace("md.","s.");
                if (numCol != suppNameCol && !numCol.Contains("SUPPLIERNAME"))
                    c.Add($"({numCol} LIKE @S OR s.SUPPLIERNAME LIKE @S)");
                else
                    c.Add("s.SUPPLIERNAME LIKE @S");
                p.Add(new FbParameter("@S", "%" + SearchText + "%"));
            }
            if (SupplierId.HasValue) { c.Add($"{suppIdCol} = @SID"); p.Add(new FbParameter("@SID", SupplierId.Value)); }
            if (FromDate.HasValue)   { c.Add($"{dateCol} >= @FD");   p.Add(new FbParameter("@FD", FromDate.Value)); }
            if (ToDate.HasValue)     { c.Add($"{dateCol} <= @TD");   p.Add(new FbParameter("@TD", ToDate.Value)); }
        }

        private DataTable Fill(FbConnection conn, string sql, List<FbParameter> p)
        {
            var cmd = new FbCommand(sql, conn);
            cmd.Parameters.AddRange(p.ToArray());
            var dt = new DataTable();
            new FbDataAdapter(cmd).Fill(dt);
            return dt;
        }

        // ── Inline Details Panel ─────────────────────────────────────────────

        private void BuildDetailsPanel()
        {
            _lblDetailsHeader = new Label
            {
                Dock      = DockStyle.Top,
                Height    = 26,
                BackColor = System.Drawing.Color.FromArgb(41, 128, 185),
                ForeColor = System.Drawing.Color.White,
                Font      = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Bold),
                TextAlign = System.Drawing.ContentAlignment.MiddleRight,
                Padding   = new Padding(0, 0, 8, 0),
                Text      = "التفاصيل"
            };
            var btnX = new Button
            {
                Text = "✕", Size = new System.Drawing.Size(24, 24),
                FlatStyle = FlatStyle.Flat,
                BackColor = System.Drawing.Color.FromArgb(231, 76, 60),
                ForeColor = System.Drawing.Color.White, Cursor = Cursors.Hand
            };
            btnX.FlatAppearance.BorderSize = 0;
            btnX.Click += (s, e) => CollapseDetails();
            _lblDetailsHeader.Controls.Add(btnX);
            _lblDetailsHeader.Resize += (s, e) =>
                btnX.Location = new System.Drawing.Point(4, (_lblDetailsHeader.Height - btnX.Height) / 2);

            _dgvDetails = new DataGridView
            {
                Dock = DockStyle.Fill, AllowUserToAddRows = false,
                AllowUserToDeleteRows = false, ReadOnly = true,
                RowHeadersVisible = false, BackgroundColor = System.Drawing.Color.White,
                BorderStyle = BorderStyle.None,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                Font = new System.Drawing.Font("Segoe UI", 8.5f)
            };

            _detailsPanel = new Panel
            {
                Visible = false, Height = 180, Dock = DockStyle.Bottom,
                BackColor = System.Drawing.Color.White, BorderStyle = BorderStyle.FixedSingle
            };
            _detailsPanel.Controls.Add(_dgvDetails);
            _detailsPanel.Controls.Add(_lblDetailsHeader);
            this.Controls.Add(_detailsPanel);
            pnlActions.BringToFront();
            pnlPagination.BringToFront();
        }

        private void AttachExpandButton(DataGridView dgv)
        {
            if (dgv.Columns.Contains("colExpand")) return;
            var col = new DataGridViewButtonColumn
            {
                Name = "colExpand", HeaderText = "", Text = "▼",
                UseColumnTextForButtonValue = true, Width = 36, FlatStyle = FlatStyle.Flat,
                DefaultCellStyle = {
                    BackColor = System.Drawing.Color.FromArgb(52, 152, 219),
                    ForeColor = System.Drawing.Color.White,
                    Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Bold)
                }
            };
            dgv.Columns.Insert(0, col);
            dgv.CellClick += Dgv_CellClick;
        }

        private void Dgv_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;
            var dgv = (DataGridView)sender;
            if (dgv.Columns[e.ColumnIndex].Name != "colExpand") return;

            int tabIdx = tabControl.SelectedIndex;
            string idCol = tabIdx == 0 ? "PURCHASEID" : tabIdx == 2 ? "RETURNID" : null;
            if (idCol == null || !dgv.Columns.Contains(idCol)) return;

            int id = Convert.ToInt32(dgv.Rows[e.RowIndex].Cells[idCol].Value);
            string label = dgv.Rows[e.RowIndex].Cells.Count > 1
                ? dgv.Rows[e.RowIndex].Cells[1].Value?.ToString() ?? ""
                : id.ToString();

            if (_expandedId == id && _expandedTabIndex == tabIdx && _detailsPanel.Visible)
            { CollapseDetails(); return; }

            _expandedId = id; _expandedTabIndex = tabIdx;
            _lblDetailsHeader.Text = tabIdx == 0
                ? $"  تفاصيل فاتورة التوريد: {label}"
                : $"  تفاصيل سند المرتجع: {label}";

            _dgvDetails.DataSource = tabIdx == 0
                ? LoadPurchaseDetails(id)
                : LoadPurchaseReturnDetails(id);
            FormatDetailsGrid();
            UpdateExpandButtons(dgv, e.RowIndex);
            _detailsPanel.Visible = true;
            _detailsPanel.BringToFront();
            pnlActions.BringToFront();
            pnlPagination.BringToFront();
        }

        private void CollapseDetails()
        {
            _detailsPanel.Visible = false;
            _expandedId = -1; _expandedTabIndex = -1;
            foreach (var dgv in new[] { dgvInvoices, dgvReturns })
                foreach (DataGridViewRow row in dgv.Rows)
                    if (dgv.Columns.Contains("colExpand"))
                        row.Cells["colExpand"].Value = "▼";
        }

        private void UpdateExpandButtons(DataGridView dgv, int expandedRow)
        {
            foreach (DataGridViewRow row in dgv.Rows)
                if (dgv.Columns.Contains("colExpand"))
                    row.Cells["colExpand"].Value = row.Index == expandedRow ? "▲" : "▼";
        }

        // تفاصيل فاتورة التوريد
        private DataTable LoadPurchaseDetails(int purchaseId)
        {
            string sql = @"
                SELECT pd.PRODUCTID,
                       p.PRODUCTNAME                                     AS ""المنتج"",
                       pd.QUANTITY                                       AS ""الكمية"",
                       COALESCE(pu.UNITNAME,'')                          AS ""UNITNAME"",
                       pd.UNITPRICE                                      AS ""سعر الوحدة"",
                       pd.TOTALPRICE                                     AS ""الإجمالي"",
                       COALESCE(pd.BATCHNUMBER,'')                      AS ""رقم الدفعة"",
                       COALESCE(CAST(pd.EXPIRYDATE AS VARCHAR(12)),'')  AS ""تاريخ الانتهاء""
                FROM PURCHASEDETAILS pd
                INNER JOIN PRODUCTS p ON pd.PRODUCTID = p.PRODUCTID
                LEFT  JOIN PRODUCTUNITS pu ON pd.UNITID = pu.UNITID
                WHERE pd.PURCHASEID = @ID
                ORDER BY pd.PURCHASEDETAILID";
            var dt = FillDetails(sql, purchaseId);
            GridHelper.ApplySmartQtyDisplay(dt, "الكمية", "PRODUCTID", "UNITNAME");
            return dt;
        }

        // تفاصيل سند مرتجع المشتريات
        private DataTable LoadPurchaseReturnDetails(int returnId)
        {
            string sql = @"
                SELECT pri.PRODUCTID,
                       p.PRODUCTNAME                                     AS ""المنتج"",
                       pri.RETURNQUANTITY                                AS ""الكمية المرتجعة"",
                       COALESCE(pu.UNITNAME,'')                          AS ""UNITNAME"",
                       pri.UNITPRICE                                     AS ""سعر الوحدة"",
                       pri.TOTALPRICE                                    AS ""الإجمالي"",
                       COALESCE(pri.BATCHNUMBER,'')                     AS ""رقم الدفعة"",
                       COALESCE(CAST(pri.EXPIRYDATE AS VARCHAR(12)),'') AS ""تاريخ الانتهاء"",
                       COALESCE(pri.STOCKTYPE,'')                       AS ""نوع المخزون""
                FROM PURCHASERETURNITEMS pri
                INNER JOIN PRODUCTS p ON pri.PRODUCTID = p.PRODUCTID
                LEFT  JOIN PRODUCTUNITS pu ON pri.UNITID = pu.UNITID
                WHERE pri.RETURNID = @ID
                ORDER BY pri.RETURNITEMID";
            var dt = FillDetails(sql, returnId);
            GridHelper.ApplySmartQtyDisplay(dt, "الكمية المرتجعة", "PRODUCTID", "UNITNAME");
            return dt;
        }

        private DataTable FillDetails(string sql, int id)
        {
            using (var conn = DatabaseConnection.GetConnection())
            {
                conn.Open();
                var cmd = new FbCommand(sql, conn);
                cmd.Parameters.AddWithValue("@ID", id);
                var dt = new DataTable();
                new FbDataAdapter(cmd).Fill(dt);
                return dt;
            }
        }

        private void FormatDetailsGrid()
        {
            if (_dgvDetails.Columns.Count == 0) return;
            var numericCols = new[] { "الكمية", "الكمية المرتجعة", "سعر الوحدة", "الإجمالي" };
            foreach (DataGridViewColumn col in _dgvDetails.Columns)
            {
                col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                if (Array.IndexOf(numericCols, col.HeaderText) >= 0)
                    col.DefaultCellStyle.Format = "N3";
            }
        }

        // ── عرض ──────────────────────────────────────────────────────────────
        private void UpdateTabCounts()
        {
            tabInvoices.Text  = $"📦 فواتير التوريد ({_invoices?.Rows.Count ?? 0})";
            tabPayments.Text  = $"💵 سندات الدفع ({_payments?.Rows.Count ?? 0})";
            tabReturns.Text   = $"↩️ المرتجعات ({_returns?.Rows.Count ?? 0})";
            tabDiscounts.Text = $"🏷️ التخفيضات ({_discounts?.Rows.Count ?? 0})";
        }

        private void RefreshCurrentTab()
        {
            pagination.CurrentPage = 1;
            switch (tabControl.SelectedIndex)
            {
                case 0: BindGrid(dgvInvoices,  _invoices,  InvoiceHeaders());  break;
                case 1: BindGrid(dgvPayments,  _payments,  PaymentHeaders());  break;
                case 2: BindGrid(dgvReturns,   _returns,   ReturnHeaders());   break;
                case 3: BindGrid(dgvDiscounts, _discounts, DiscountHeaders()); break;
            }
            UpdateSummary();
        }

        private void BindGrid(DataGridView dgv, DataTable dt, Dictionary<string,string> headers)
        {
            CollapseDetails();
            dgv.DataSource = null;
            if (dt == null) return;
            dgv.DataSource = pagination.GetPage(dt);
            GridHelper.ApplyStyle(dgv);
            // إضافة زر التوسع لفواتير التوريد والمرتجعات فقط
            if (dgv == dgvInvoices || dgv == dgvReturns)
                AttachExpandButton(dgv);
            foreach (var kv in headers)
                if (dgv.Columns.Contains(kv.Key)) dgv.Columns[kv.Key].HeaderText = kv.Value;
            foreach (DataGridViewColumn col in dgv.Columns)
                if (col.Name.EndsWith("ID") && col.Name != "SUPPLIERINVOICENUMBER" && col.Name != "colExpand") col.Visible = false;
            FormatMoney(dgv);
            // نصوص وسط + عرض تلقائي
            foreach (DataGridViewColumn col in dgv.Columns)
                if (col.Visible) col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            foreach (DataGridViewColumn col in dgv.Columns)
                if (col.Visible) col.MinimumWidth = col.Name.Contains("NAME") ? 140 : 80;
            UpdatePaginationInfo();
        }

        private Dictionary<string,string> InvoiceHeaders() => new Dictionary<string,string> {
            {"INVOICENUMBER","رقم الفاتورة"}, {"INVOICEDATE","التاريخ"}, {"SUPPLIERNAME","الشركة"},
            {"SUPPLIERINVOICENUMBER","رقم سند الشركة"}, {"TOTALAMOUNT","المبلغ"}
        };
        private Dictionary<string,string> PaymentHeaders() => new Dictionary<string,string> {
            {"VOUCHERNUMBER","رقم السند"}, {"VOUCHERDATE","التاريخ"}, {"SUPPLIERNAME","الشركة"},
            {"SUPPLIERINVOICENUMBER","رقم سند الشركة"}, {"TOTALAMOUNT","المبلغ المدفوع"},
            {"PAYMENTMETHOD","طريقة الدفع"}, {"PROFITPCT","نسبة الربح %"},
            {"PROFITAMOUNT","مبلغ الربح"}, {"NOTES","ملاحظات"}
        };
        private Dictionary<string,string> ReturnHeaders() => new Dictionary<string,string> {
            {"RETURNNUMBER","رقم السند"}, {"RETURNDATE","التاريخ"}, {"SUPPLIERNAME","اسم الشركة"},
            {"SUPPLIERRECEIPTNO","رقم سند الشركة"}, {"TOTALRETURNAMOUNT","إجمالي المرتجع"},
            {"RETURNREASON","سبب الإرجاع"}, {"NOTES","الملاحظات"}
        };
        private Dictionary<string,string> DiscountHeaders() => new Dictionary<string,string> {
            {"VOUCHERNUMBER","رقم السند"}, {"DISCOUNTDATE","التاريخ"}, {"SUPPLIERNAME","الشركة"},
            {"PRODUCTNAME","المنتج"}, {"QTY","الكمية"}, {"UNITNAME_AR","الوحدة"},
            {"DISCOUNTTYPE","نوع الخصم"}, {"STOCKTYPE_AR","النوع (مخفض/عادي)"},
            {"DISCOUNTAMOUNT","مبلغ الخصم"}, {"SALEINVOICENUMBER","رقم فاتورة البيع"},
            {"NOTES","ملاحظات"}
        };

        private void FormatMoney(DataGridView dgv)
        {
            foreach (DataGridViewColumn col in dgv.Columns)
            {
                if (col.Name.Contains("AMOUNT") || col.Name.Contains("PRICE"))
                { col.DefaultCellStyle.Format = "N2"; col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight; }
                if (col.Name.Contains("DATE")) col.DefaultCellStyle.Format = "yyyy/MM/dd";
            }
        }

        private void UpdateSummary()
        {
            DataTable dt = tabControl.SelectedIndex == 0 ? _invoices : tabControl.SelectedIndex == 1 ? _payments : tabControl.SelectedIndex == 2 ? _returns : _discounts;
            if (dt == null || dt.Rows.Count == 0) { lblSummary.Text = "لا توجد نتائج"; return; }
            string amtCol = tabControl.SelectedIndex == 0 ? "TOTALAMOUNT" : tabControl.SelectedIndex == 1 ? "TOTALAMOUNT" : tabControl.SelectedIndex == 2 ? "TOTALPRICE" : "DISCOUNTAMOUNT";
            if (!dt.Columns.Contains(amtCol)) { lblSummary.Text = $"عدد السجلات: {dt.Rows.Count}"; return; }
            decimal total = dt.AsEnumerable().Sum(r => r.Field<decimal>(amtCol));
            lblSummary.Text = $"عدد السجلات: {dt.Rows.Count:N0}  |  الإجمالي: {total:N2}";
        }

        private void UpdatePaginationInfo()
        {
            lblPageInfo.Text = pagination.GetPageInfo();
            btnFirstPage.Enabled    = pagination.HasPreviousPage;
            btnPreviousPage.Enabled = pagination.HasPreviousPage;
            btnNextPage.Enabled     = pagination.HasNextPage;
            btnLastPage.Enabled     = pagination.HasNextPage;
        }

        // ── أحداث ────────────────────────────────────────────────────────────
        private void tabControl_SelectedIndexChanged(object sender, EventArgs e)
        {
            // إظهار فلتر المنتج فقط في المرتجعات (2) والتخفيضات (3)
            bool showProduct  = tabControl.SelectedIndex == 2 || tabControl.SelectedIndex == 3;
            bool showDiscount = tabControl.SelectedIndex == 3;

            lblProduct.Visible      = showProduct;
            cmbProduct.Visible      = showProduct;
            lblDiscountType.Visible = showDiscount;
            cmbDiscountType.Visible = showDiscount;

            RefreshCurrentTab();
        }
        private void btnSearch_Click(object sender, EventArgs e) => LoadAll();
        private void btnReset_Click(object sender, EventArgs e)
        {
            txtSearch.Clear(); cmbSupplier.SelectedIndex = 0;
            if (cmbProduct.Items.Count > 0)  cmbProduct.SelectedIndex = 0;
            if (cmbDiscountType.Items.Count > 0) cmbDiscountType.SelectedIndex = 0;
            dtpFromDate.Checked = false; dtpToDate.Checked = false;
            LoadAll();
        }

        private void btnViewDetails_Click(object sender, EventArgs e)
        {
            if (tabControl.SelectedIndex == 0) // فواتير التوريد
            {
                if (dgvInvoices.SelectedRows.Count == 0) { MessageBox.Show("الرجاء اختيار فاتورة", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
                int id = Convert.ToInt32(dgvInvoices.SelectedRows[0].Cells["PURCHASEID"].Value);
                string num = dgvInvoices.SelectedRows[0].Cells["INVOICENUMBER"].Value?.ToString() ?? "";
                new IndependentDetailsForm("فاتورة توريد", id, num).ShowDialog();
            }
            else if (tabControl.SelectedIndex == 2) // المرتجعات
            {
                if (dgvReturns.SelectedRows.Count == 0) { MessageBox.Show("الرجاء اختيار سند مرتجع", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
                int id = Convert.ToInt32(dgvReturns.SelectedRows[0].Cells["RETURNID"].Value);
                string num = dgvReturns.SelectedRows[0].Cells["RETURNNUMBER"].Value?.ToString() ?? "";
                new IndependentDetailsForm("سند مرتجع", id, num).ShowDialog();
            }
            else
            {
                MessageBox.Show("التفاصيل متاحة فقط لفواتير التوريد وسندات المرتجع", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnRegisterPayment_Click(object sender, EventArgs e)
        {
            if (dgvInvoices.SelectedRows.Count == 0)
            { MessageBox.Show("الرجاء اختيار فاتورة من قسم الفواتير", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            int purchaseId = Convert.ToInt32(dgvInvoices.SelectedRows[0].Cells["PURCHASEID"].Value);
            // جلب SUPPLIERID و TOTALAMOUNT من الفاتورة لتعبئة نموذج الدفع
            try
            {
                int? suppId = null; decimal? amount = null;
                using (var conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    using (var cmd = new FbCommand("SELECT SUPPLIERID, TOTALAMOUNT, PAIDAMOUNT FROM PURCHASEINVOICES WHERE PURCHASEID=@ID", conn))
                    {
                        cmd.Parameters.AddWithValue("@ID", purchaseId);
                        using (var r = cmd.ExecuteReader())
                        {
                            if (r.Read())
                            {
                                suppId = r.GetInt32(0);
                                decimal total = r.GetDecimal(1);
                                decimal paid  = r.GetDecimal(2);
                                amount = total - paid;
                            }
                        }
                    }
                }
                new SupplierPaymentVouchersForm(suppId, amount > 0 ? amount : null).ShowDialog();
            }
            catch { new SupplierPaymentVouchersForm().ShowDialog(); }
            LoadAll();
        }

        private void btnReturn_Click(object sender, EventArgs e)
        {
            int? purchaseId = null;
            if (dgvInvoices.SelectedRows.Count > 0)
                purchaseId = Convert.ToInt32(dgvInvoices.SelectedRows[0].Cells["PURCHASEID"].Value);
            new PurchaseReturnsForm(purchaseId).ShowDialog();
            LoadAll();
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            DataTable dt = tabControl.SelectedIndex == 0 ? _invoices : tabControl.SelectedIndex == 1 ? _payments : tabControl.SelectedIndex == 2 ? _returns : _discounts;
            Dictionary<string,string> headers = tabControl.SelectedIndex == 0 ? InvoiceHeaders() : tabControl.SelectedIndex == 1 ? PaymentHeaders() : tabControl.SelectedIndex == 2 ? ReturnHeaders() : DiscountHeaders();
            string title = tabControl.SelectedTab?.Text ?? "تقرير";
            if (dt == null || dt.Rows.Count == 0) { MessageBox.Show("لا توجد نتائج للطباعة", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            try
            {
                string f = System.IO.Path.Combine(System.IO.Path.GetTempPath(), $"PurchReport_{DateTime.Now:yyyyMMddHHmmss}.html");
                var sb = new System.Text.StringBuilder();
                sb.AppendLine("<!DOCTYPE html><html dir='rtl'><head><meta charset='utf-8'>");
                sb.AppendLine("<style>body{font-family:Tahoma;font-size:11px;}h2{text-align:center;color:#2c3e50;}");
                sb.AppendLine("table{width:100%;border-collapse:collapse;}th{background:#2c3e50;color:white;padding:5px;border:1px solid #ccc;}");
                sb.AppendLine("td{padding:4px 6px;border:1px solid #ddd;}tr:nth-child(even){background:#f5f5f5;}");
                sb.AppendLine("@media print{@page{margin:1cm;size:A4 landscape;}}</style></head><body>");
                sb.AppendLine($"<h2>{title}</h2><p style='text-align:center;color:#666'>تاريخ الطباعة: {DateTime.Now:yyyy/MM/dd HH:mm} | عدد السجلات: {dt.Rows.Count}</p><table><thead><tr>");
                foreach (var kv in headers) if (dt.Columns.Contains(kv.Key)) sb.AppendLine($"<th>{kv.Value}</th>");
                sb.AppendLine("</tr></thead><tbody>");
                foreach (DataRow row in dt.Rows)
                {
                    sb.AppendLine("<tr>");
                    foreach (var kv in headers)
                    {
                        if (!dt.Columns.Contains(kv.Key)) continue;
                        object v = row[kv.Key];
                        string d = v == DBNull.Value ? "" : v is decimal dec ? dec.ToString("N2") : v is DateTime dt2 ? dt2.ToString("yyyy/MM/dd") : v.ToString();
                        sb.AppendLine($"<td>{d}</td>");
                    }
                    sb.AppendLine("</tr>");
                }
                sb.AppendLine("</tbody></table><script>window.onload=function(){window.print();}</script></body></html>");
                System.IO.File.WriteAllText(f, sb.ToString(), System.Text.Encoding.UTF8);
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(f) { UseShellExecute = true });
            }
            catch (Exception ex) { MessageBox.Show($"خطأ: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void btnExport_Click(object sender, EventArgs e)
        {
            DataTable dt = tabControl.SelectedIndex == 0 ? _invoices : tabControl.SelectedIndex == 1 ? _payments : tabControl.SelectedIndex == 2 ? _returns : _discounts;
            if (dt == null || dt.Rows.Count == 0) { MessageBox.Show("لا توجد بيانات", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            var dlg = new SaveFileDialog { Filter = "CSV|*.csv", Title = "تصدير" };
            if (dlg.ShowDialog() == DialogResult.OK) ExcelExporter.ExportToCSV(dt, dlg.FileName);
        }

        private void cmbPageSize_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbPageSize.SelectedItem != null) { pagination.PageSize = Convert.ToInt32(cmbPageSize.SelectedItem); RefreshCurrentTab(); }
        }
        private void btnFirstPage_Click(object sender, EventArgs e)    { pagination.FirstPage();    RefreshCurrentTab(); }
        private void btnPreviousPage_Click(object sender, EventArgs e)  { pagination.PreviousPage(); RefreshCurrentTab(); }
        private void btnNextPage_Click(object sender, EventArgs e)      { pagination.NextPage();     RefreshCurrentTab(); }
        private void btnLastPage_Click(object sender, EventArgs e)      { pagination.LastPage();     RefreshCurrentTab(); }
        private void btnClose_Click(object sender, EventArgs e) => this.Close();
        private void dgvResults_CellDoubleClick(object sender, DataGridViewCellEventArgs e) { if (e.RowIndex >= 0) btnViewDetails_Click(sender, e); }
        private void dgvReturns_CellDoubleClick(object sender, DataGridViewCellEventArgs e) { if (e.RowIndex >= 0) btnViewDetails_Click(sender, e); }
        private void dgvInvoices_CellDoubleClick(object sender, DataGridViewCellEventArgs e) { if (e.RowIndex >= 0) btnViewDetails_Click(sender, e); }

        // compat stubs
        private void ApplyPagination() => RefreshCurrentTab();
        private void LoadAllRecords() => LoadAll();
        private void DisplayCurrentPage() => RefreshCurrentTab();
        private void FormatDataGrid() { }
        private void UpdatePaginationInfo(bool x) => UpdatePaginationInfo();
        private void pnlPagination_Paint(object sender, System.Windows.Forms.PaintEventArgs e) { }
        private void pnlSearch_Paint(object sender, System.Windows.Forms.PaintEventArgs e) { }
    }
}
