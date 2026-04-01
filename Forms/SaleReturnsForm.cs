using System;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Collections.Generic;
using FirebirdSql.Data.FirebirdClient;
using System.Windows.Forms;
using InventaPro.DAL;
using InventaPro.BLL;
using InventaPro.Helpers;

namespace InventaPro.Forms
{
    public partial class SaleReturnsForm : Form
    {
        private int? selectedSaleID = null;
        private int? selectedSupplierID = null;
        private DataTable saleItemsTable;

        // ── Inline Details Panel ─────────────────────────────────────────────
        private Panel        _detailsPanel;
        private DataGridView _dgvDetails;
        private Label        _lblDetailsHeader;
        private int          _expandedSaleId = -1;

        public SaleReturnsForm()
        {
            InitializeComponent();
            BuildDetailsPanel();
        }

        private void SaleReturnsForm_Load(object sender, EventArgs e)
        {
            InventaPro.Helpers.DatabaseUpdater.EnsureDataIntegrityConstraints();
            LoadCustomersFilter();
            LoadSuppliersFilter();
            LoadReturnReasons();
            dtpReturnDate.Value = DateTime.Now;
            LoadSales(null, null);
            InventaPro.Helpers.FormSmartHelper.SetTabOrderRightToLeft(this);
        }

        private void LoadCustomersFilter()
        {
            try
            {
                if (cmbCustomerFilter == null) return;
                using (var conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    var adapter = new FbDataAdapter("SELECT CUSTOMERID, CUSTOMERNAME FROM CUSTOMERS WHERE ISACTIVE = 1 ORDER BY CUSTOMERNAME", conn);
                    var dt = new DataTable();
                    adapter.Fill(dt);
                    var rowAll = dt.NewRow();
                    rowAll["CUSTOMERID"] = 0;
                    rowAll["CUSTOMERNAME"] = "الكل";
                    dt.Rows.InsertAt(rowAll, 0);
                    cmbCustomerFilter.DataSource    = dt;
                    cmbCustomerFilter.DisplayMember = "CUSTOMERNAME";
                    cmbCustomerFilter.ValueMember   = "CUSTOMERID";
                }
                cmbCustomerFilter.SelectedIndexChanged += (s, ev) =>
                    LoadSales(GetSelectedCustomerId(), selectedSupplierID);
                cmbCustomerFilter.TextChanged += (s, ev) =>
                {
                    // بحث فوري عند الكتابة
                    if (cmbCustomerFilter.SelectedIndex < 0 || cmbCustomerFilter.Text != (cmbCustomerFilter.SelectedItem as DataRowView)?["CUSTOMERNAME"]?.ToString())
                        LoadSales(null, selectedSupplierID);
                };
            }
            catch (Exception ex)
            {
                MessageBox.Show("خطأ في تحميل العملاء: " + ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private int? GetSelectedCustomerId()
        {
            if (cmbCustomerFilter?.SelectedValue == null || cmbCustomerFilter.SelectedValue == DBNull.Value) return null;
            if (int.TryParse(cmbCustomerFilter.SelectedValue.ToString(), out int id) && id != 0) return id;
            return null;
        }

        private int? GetSelectedSupplierId()
        {
            if (cmbSupplierFilter?.SelectedValue == null || cmbSupplierFilter.SelectedValue == DBNull.Value) return null;
            if (int.TryParse(cmbSupplierFilter.SelectedValue.ToString(), out int id) && id != 0) return id;
            return null;
        }

        private void LoadSuppliersFilter()
        {
            try
            {
                if (cmbSupplierFilter == null) return;
                using (var conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    var adapter = new FbDataAdapter("SELECT SUPPLIERID, SUPPLIERNAME FROM SUPPLIERS WHERE ISACTIVE = 1 ORDER BY SUPPLIERNAME", conn);
                    var dt = new DataTable();
                    adapter.Fill(dt);
                    var rowAll = dt.NewRow();
                    rowAll["SUPPLIERID"] = 0;
                    rowAll["SUPPLIERNAME"] = "الكل";
                    dt.Rows.InsertAt(rowAll, 0);
                    cmbSupplierFilter.DataSource = dt;
                    cmbSupplierFilter.DisplayMember = "SUPPLIERNAME";
                    cmbSupplierFilter.ValueMember = "SUPPLIERID";
                }
                cmbSupplierFilter.SelectedIndexChanged += (s, ev) =>
                {
                    selectedSupplierID = GetSelectedSupplierId();
                    LoadSales(GetSelectedCustomerId(), selectedSupplierID);
                };
            }
            catch (Exception ex)
            {
                MessageBox.Show("خطأ في تحميل الشركات: " + ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ── Inline Details Panel ─────────────────────────────────────────────

        private void BuildDetailsPanel()
        {
            _lblDetailsHeader = new Label
            {
                Dock = DockStyle.Top, Height = 26,
                BackColor = System.Drawing.Color.FromArgb(41, 128, 185),
                ForeColor = System.Drawing.Color.White,
                Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Bold),
                TextAlign = System.Drawing.ContentAlignment.MiddleRight,
                Padding = new Padding(0, 0, 8, 0), Text = "تفاصيل الفاتورة"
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
            btnSave.Parent?.BringToFront();
        }

        private void AttachExpandButtonToSales()
        {
            if (dgvSales.Columns.Contains("colExpand")) return;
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
            dgvSales.Columns.Insert(0, col);
        }

        private void dgvSales_ExpandClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;
            if (dgvSales.Columns[e.ColumnIndex].Name != "colExpand") return;

            int saleId = Convert.ToInt32(dgvSales.Rows[e.RowIndex].Cells["SALEID"].Value);
            string invNum = dgvSales.Rows[e.RowIndex].Cells["INVOICENUMBER"].Value?.ToString() ?? "";

            if (_expandedSaleId == saleId && _detailsPanel.Visible)
            { CollapseDetails(); return; }

            _expandedSaleId = saleId;
            _lblDetailsHeader.Text = $"  تفاصيل الفاتورة: {invNum}";
            _dgvDetails.DataSource = LoadSaleDetailsForView(saleId);
            FormatDetailsGrid();
            UpdateExpandButtons(e.RowIndex);
            _detailsPanel.Visible = true;
            _detailsPanel.BringToFront();
        }

        private void CollapseDetails()
        {
            _detailsPanel.Visible = false;
            _expandedSaleId = -1;
            foreach (DataGridViewRow row in dgvSales.Rows)
                if (dgvSales.Columns.Contains("colExpand"))
                    row.Cells["colExpand"].Value = "▼";
        }

        private void UpdateExpandButtons(int expandedRow)
        {
            foreach (DataGridViewRow row in dgvSales.Rows)
                if (dgvSales.Columns.Contains("colExpand"))
                    row.Cells["colExpand"].Value = row.Index == expandedRow ? "▲" : "▼";
        }

        private DataTable LoadSaleDetailsForView(int saleId)
        {
            string sql = @"
                SELECT p.PRODUCTNAME                                     AS ""المنتج"",
                       COALESCE(pu.UNITNAME,'')                          AS ""الوحدة"",
                       sd.QUANTITY                                       AS ""الكمية"",
                       sd.UNITPRICE                                      AS ""سعر الوحدة"",
                       sd.TOTALPRICE                                     AS ""الإجمالي"",
                       COALESCE(sd.UNITCOST,0)                          AS ""التكلفة"",
                       (sd.UNITPRICE - COALESCE(sd.UNITCOST,0))         AS ""الربح/وحدة"",
                       COALESCE(sd.BATCHNUMBER,'')                      AS ""رقم الدفعة"",
                       COALESCE(CAST(sd.EXPIRYDATE AS VARCHAR(12)),'')  AS ""تاريخ الانتهاء""
                FROM SALEDETAILS sd
                INNER JOIN PRODUCTS p ON sd.PRODUCTID = p.PRODUCTID
                LEFT  JOIN PRODUCTUNITS pu ON sd.UNITID = pu.UNITID
                WHERE sd.SALEID = @ID
                ORDER BY sd.SALEDETAILID";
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

        private void FormatDetailsGrid()
        {
            if (_dgvDetails.Columns.Count == 0) return;
            var numericCols = new[] { "الكمية", "سعر الوحدة", "الإجمالي", "التكلفة", "الربح/وحدة" };
            foreach (DataGridViewColumn col in _dgvDetails.Columns)
            {
                col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                if (Array.IndexOf(numericCols, col.HeaderText) >= 0)
                    col.DefaultCellStyle.Format = "N3";
            }
            foreach (DataGridViewRow row in _dgvDetails.Rows)
            {
                if (!_dgvDetails.Columns.Contains("الربح/وحدة")) break;
                var cell = row.Cells["الربح/وحدة"];
                if (cell.Value == null || cell.Value == DBNull.Value) continue;
                decimal profit = Convert.ToDecimal(cell.Value);
                cell.Style.ForeColor = profit >= 0
                    ? System.Drawing.Color.FromArgb(39, 174, 96)
                    : System.Drawing.Color.FromArgb(231, 76, 60);
            }
        }

        private void txtInvoiceSearch_TextChanged(object sender, EventArgs e)
        {
            LoadSales(GetSelectedCustomerId(), selectedSupplierID);
        }

        private void LoadSales(int? customerId, int? supplierId)
        {
            try
            {
                using (var conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    string query = @"
                        SELECT 
                            S.SALEID,
                            S.INVOICENUMBER,
                            S.SUPPLIERINVOICENUMBER,
                            S.INVOICEDATE,
                            C.CUSTOMERNAME,
                            SP.SUPPLIERNAME,
                            S.TOTALAMOUNT,
                            COALESCE(S.DISCOUNTAMOUNT, 0) AS DISCOUNTAMOUNT,
                            (SELECT COALESCE(SUM(R.TOTALAMOUNT), 0) FROM SALERETURNS R WHERE R.SALEID = S.SALEID) AS RETURNAMOUNT,
                            (S.TOTALAMOUNT - COALESCE(S.DISCOUNTAMOUNT, 0) - (SELECT COALESCE(SUM(R.TOTALAMOUNT), 0) FROM SALERETURNS R WHERE R.SALEID = S.SALEID)) AS NETAMOUNT,
                            COALESCE(S.PAIDAMOUNT, 0) AS PAIDAMOUNT,
                            (S.TOTALAMOUNT - COALESCE(S.DISCOUNTAMOUNT, 0) - (SELECT COALESCE(SUM(R.TOTALAMOUNT), 0) FROM SALERETURNS R WHERE R.SALEID = S.SALEID) - COALESCE(S.PAIDAMOUNT, 0)) AS REMAININGAMOUNT
                        FROM SALEINVOICES S
                        LEFT JOIN CUSTOMERS C ON S.CUSTOMERID = C.CUSTOMERID
                        LEFT JOIN SUPPLIERS SP ON S.SUPPLIERID = SP.SUPPLIERID
                        WHERE S.ISACTIVE = 1";

                    string invoiceSearch = txtInvoiceSearch?.Text.Trim() ?? "";
                    bool hasInvoiceSearch = !string.IsNullOrEmpty(invoiceSearch);

                    // إذا كان هناك بحث برقم الفاتورة لا نقيّد بالتاريخ
                    if (!hasInvoiceSearch)
                        query += " AND S.INVOICEDATE >= DATEADD(DAY, -30, CURRENT_DATE)";

                    if (hasInvoiceSearch)
                        query += " AND S.INVOICENUMBER LIKE @InvoiceSearch";
                    if (customerId.HasValue) query += " AND S.CUSTOMERID = @CustomerID";
                    if (supplierId.HasValue) query += " AND S.SUPPLIERID = @SupplierID";

                    query += " ORDER BY S.INVOICEDATE DESC";

                    var cmd = new FbCommand(query, conn);
                    if (hasInvoiceSearch)
                        cmd.Parameters.AddWithValue("@InvoiceSearch", "%" + invoiceSearch + "%");
                    if (customerId.HasValue) cmd.Parameters.AddWithValue("@CustomerID", customerId.Value);
                    if (supplierId.HasValue) cmd.Parameters.AddWithValue("@SupplierID", supplierId.Value);

                    var adapter = new FbDataAdapter(cmd);
                    var dt = new DataTable();
                    adapter.Fill(dt);
                    dgvSales.DataSource = dt;
                    GridHelper.ApplyStyle(dgvSales);
                    GridHelper.SetColumn(dgvSales, "SALEID",               "", visible: false);
                    GridHelper.SetColumn(dgvSales, "INVOICENUMBER",        "رقم الفاتورة",      130);
                    GridHelper.SetColumn(dgvSales, "SUPPLIERINVOICENUMBER","رقم سند الشركة",    130);
                    GridHelper.SetColumn(dgvSales, "INVOICEDATE",          "التاريخ",            110, align: DataGridViewContentAlignment.MiddleCenter);
                    GridHelper.SetColumn(dgvSales, "CUSTOMERNAME",         "العميل",             160);
                    GridHelper.SetColumn(dgvSales, "SUPPLIERNAME",         "الشركة",             150);
                    GridHelper.SetColumn(dgvSales, "TOTALAMOUNT",          "الإجمالي",           110);
                    GridHelper.SetColumn(dgvSales, "DISCOUNTAMOUNT",       "الخصم",               90);
                    GridHelper.SetColumn(dgvSales, "RETURNAMOUNT",         "المرتجع",             90);
                    GridHelper.SetColumn(dgvSales, "NETAMOUNT",            "الصافي",             110);
                    GridHelper.SetColumn(dgvSales, "PAIDAMOUNT",           "المدفوع",            110);
                    GridHelper.SetColumn(dgvSales, "REMAININGAMOUNT",      "المتبقي",            110);
                    GridHelper.ApplySmartFormat(dgvSales, "TOTALAMOUNT","DISCOUNTAMOUNT","RETURNAMOUNT","NETAMOUNT","PAIDAMOUNT","REMAININGAMOUNT");
                    GridHelper.ApplyDateFormat(dgvSales, "INVOICEDATE");
                    AttachExpandButtonToSales();
                    // إزالة الحدث القديم وإعادة ربطه لتجنب التكرار
                    dgvSales.CellClick -= dgvSales_ExpandClick;
                    dgvSales.CellClick += dgvSales_ExpandClick;
                    CollapseDetails();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("خطأ في تحميل الفواتير: " + ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadSaleItems(int saleId)
        {
            try
            {
                using (var conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    string query = @"
                        SELECT 
                            SD.SALEDETAILID,
                            SD.PRODUCTID,
                            P.PRODUCTNAME,
                            SD.QUANTITY AS ORIGINALQUANTITY,
                            SD.UNITID,
                            PU.UNITNAME AS SALE_UNIT_NAME,
                            COALESCE(PU.CONVERSIONFACTOR, 1) AS SALE_UNIT_FACTOR,
                            SD.UNITPRICE,
                            SD.TOTALPRICE,
                            SD.BATCHNUMBER,
                            SD.EXPIRYDATE,
                            CASE WHEN COALESCE(SD.IS_DISCOUNTED,0)=1 THEN 'مخفض' ELSE 'عادي' END AS STOCKTYPE,
                            (SELECT COALESCE(SUM(SRI.RETURNQUANTITY * COALESCE(PU_RET.CONVERSIONFACTOR, 1)), 0) 
                             FROM SALERETURNITEMS SRI 
                             LEFT JOIN PRODUCTUNITS PU_RET ON SRI.UNITID = PU_RET.UNITID
                             WHERE SRI.SALEDETAILID = SD.SALEDETAILID) AS ALREADYRETURNED_BASE,
                            0.0 AS RETURNQUANTITY
                        FROM SALEDETAILS SD
                        INNER JOIN PRODUCTS P ON SD.PRODUCTID = P.PRODUCTID
                        LEFT JOIN PRODUCTUNITS PU ON SD.UNITID = PU.UNITID
                        WHERE SD.SALEID = @SaleID";

                    var cmd = new FbCommand(query, conn);
                    cmd.Parameters.AddWithValue("@SaleID", saleId);
                    
                    saleItemsTable = new DataTable();
                    var adapter = new FbDataAdapter(cmd);
                    adapter.Fill(saleItemsTable);

                    // إضافة أعمدة العرض الذكي
                    if (!saleItemsTable.Columns.Contains("ORIGINALQTY_DISPLAY"))
                        saleItemsTable.Columns.Add("ORIGINALQTY_DISPLAY", typeof(string));
                    if (!saleItemsTable.Columns.Contains("ALREADYRETURNED_DISPLAY"))
                        saleItemsTable.Columns.Add("ALREADYRETURNED_DISPLAY", typeof(string));
                    if (!saleItemsTable.Columns.Contains("AVAILABLE_DISPLAY"))
                        saleItemsTable.Columns.Add("AVAILABLE_DISPLAY", typeof(string));

                    // جلب وحدات كل منتج
                    var productUnitsMap = new System.Collections.Generic.Dictionary<int, System.Collections.Generic.List<UnitInfo>>();
                    foreach (DataRow dr in saleItemsTable.Rows)
                    {
                        int pid = Convert.ToInt32(dr["PRODUCTID"]);
                        if (!productUnitsMap.ContainsKey(pid))
                        {
                            var units = new System.Collections.Generic.List<UnitInfo>();
                            using (var cmdUnit = new FbCommand(
                                "SELECT UNITID, UNITNAME, COALESCE(CONVERSIONFACTOR,1) FROM PRODUCTUNITS WHERE PRODUCTID=@P AND ISACTIVE=1 ORDER BY CONVERSIONFACTOR DESC", conn))
                            {
                                cmdUnit.Parameters.AddWithValue("@P", pid);
                                using (var r = cmdUnit.ExecuteReader())
                                    while (r.Read()) units.Add(new UnitInfo { UnitID = r.GetInt32(0), UnitName = r.GetString(1), Factor = r.GetDecimal(2) });
                            }
                            productUnitsMap[pid] = units;
                        }
                    }

                    foreach (DataRow dr in saleItemsTable.Rows)
                    {
                        int pid = Convert.ToInt32(dr["PRODUCTID"]);
                        decimal origQty     = Convert.ToDecimal(dr["ORIGINALQUANTITY"]);
                        decimal saleFactor  = Convert.ToDecimal(dr["SALE_UNIT_FACTOR"]);
                        string unitName     = dr["SALE_UNIT_NAME"]?.ToString() ?? "";
                        decimal alreadyBase = Convert.ToDecimal(dr["ALREADYRETURNED_BASE"]);
                        var units = productUnitsMap.ContainsKey(pid) ? productUnitsMap[pid] : null;

                        // الكمية المباعة الأصلية بالوحدات الأساسية
                        decimal origBase = origQty * saleFactor;
                        // المتاح للإرجاع (الفرق بالوحدة الأساسية)
                        decimal availableBase = origBase - alreadyBase;

                        // العمود الثاني: الكمية المباعة بعرض ذكي (2 كرتون + 3 باكت)
                        dr["ORIGINALQTY_DISPLAY"] = units != null && units.Count > 0
                            ? BuildSmartQtyDisplay(origBase, units)
                            : $"{AccountingFormatHelper.FormatAmount(origQty)} {unitName}";

                        // العمود الثالث: إجمالي ما تم إرجاعه (عرض ذكي)
                        dr["ALREADYRETURNED_DISPLAY"] = alreadyBase > 0 ? BuildSmartQtyDisplay(alreadyBase, units) : "-";

                        // العمود الجديد: المتاح للإرجاع (عرض ذكي)
                        dr["AVAILABLE_DISPLAY"] = availableBase > 0 ? BuildSmartQtyDisplay(availableBase, units) : "0";
                    }

                    dgvSaleItems.DataSource = saleItemsTable;
                }

                if (dgvSaleItems.Columns.Count > 0)
                {
                    // إخفاء الأعمدة الداخلية
                    dgvSaleItems.Columns["SALEDETAILID"].Visible      = false;
                    dgvSaleItems.Columns["PRODUCTID"].Visible          = false;
                    dgvSaleItems.Columns["UNITID"].Visible             = false;
                    dgvSaleItems.Columns["ORIGINALQUANTITY"].Visible   = false;
                    dgvSaleItems.Columns["SALE_UNIT_FACTOR"].Visible   = false;
                    dgvSaleItems.Columns["ALREADYRETURNED_BASE"].Visible = false;
                    dgvSaleItems.Columns["SALE_UNIT_NAME"].Visible     = false;
                    dgvSaleItems.Columns["UNITPRICE"].Visible          = false;
                    dgvSaleItems.Columns["TOTALPRICE"].Visible         = false;
                    if (dgvSaleItems.Columns.Contains("AVAILABLE_DISPLAY"))
                        dgvSaleItems.Columns["AVAILABLE_DISPLAY"].Visible = true;

                    dgvSaleItems.Columns["PRODUCTNAME"].HeaderText = "اسم المنتج";
                    dgvSaleItems.Columns["PRODUCTNAME"].ReadOnly   = true;
                    dgvSaleItems.Columns["PRODUCTNAME"].Width      = 220;

                    dgvSaleItems.Columns["ORIGINALQTY_DISPLAY"].HeaderText = "الكمية المباعة";
                    dgvSaleItems.Columns["ORIGINALQTY_DISPLAY"].ReadOnly   = true;
                    dgvSaleItems.Columns["ORIGINALQTY_DISPLAY"].Width      = 130;

                    dgvSaleItems.Columns["ALREADYRETURNED_DISPLAY"].HeaderText = "المرتجع السابق";
                    dgvSaleItems.Columns["ALREADYRETURNED_DISPLAY"].ReadOnly   = true;
                    dgvSaleItems.Columns["ALREADYRETURNED_DISPLAY"].Width      = 150;

                    if (dgvSaleItems.Columns.Contains("AVAILABLE_DISPLAY"))
                    {
                        dgvSaleItems.Columns["AVAILABLE_DISPLAY"].HeaderText = "المتاح للإرجاع";
                        dgvSaleItems.Columns["AVAILABLE_DISPLAY"].ReadOnly   = true;
                        dgvSaleItems.Columns["AVAILABLE_DISPLAY"].Width      = 150;
                        dgvSaleItems.Columns["AVAILABLE_DISPLAY"].DefaultCellStyle.ForeColor = Color.Blue;
                    }

                    if (dgvSaleItems.Columns.Contains("EXPIRYDATE"))
                    {
                        dgvSaleItems.Columns["EXPIRYDATE"].HeaderText = "تاريخ الانتهاء";
                        dgvSaleItems.Columns["EXPIRYDATE"].ReadOnly   = true;
                        dgvSaleItems.Columns["EXPIRYDATE"].Width      = 110;
                        dgvSaleItems.Columns["EXPIRYDATE"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                    }
                    if (dgvSaleItems.Columns.Contains("STOCKTYPE"))
                    {
                        dgvSaleItems.Columns["STOCKTYPE"].HeaderText = "النوع";
                        dgvSaleItems.Columns["STOCKTYPE"].ReadOnly   = true;
                        dgvSaleItems.Columns["STOCKTYPE"].Width      = 90;
                        dgvSaleItems.Columns["STOCKTYPE"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                    }

                    dgvSaleItems.Columns["RETURNQUANTITY"].HeaderText = "كمية المرتجع";
                    dgvSaleItems.Columns["RETURNQUANTITY"].ReadOnly   = false;
                    dgvSaleItems.Columns["RETURNQUANTITY"].Width      = 110;

                    if (!dgvSaleItems.Columns.Contains("RETURNUNITID"))
                    {
                        dgvSaleItems.Columns.Add(new DataGridViewComboBoxColumn
                        {
                            Name = "RETURNUNITID",
                            HeaderText = "وحدة الإرجاع",
                            Width = 120,
                            DisplayStyleForCurrentCellOnly = true
                        });
                    }

                    int colCount = dgvSaleItems.Columns.Count;
                    dgvSaleItems.Columns["RETURNQUANTITY"].DisplayIndex = colCount - 2;
                    dgvSaleItems.Columns["RETURNUNITID"].DisplayIndex   = colCount - 1;

                    // تعبئة وحدات الإرجاع
                    using (var conn2 = DatabaseConnection.GetConnection())
                    {
                        conn2.Open();
                        foreach (DataGridViewRow row in dgvSaleItems.Rows)
                        {
                            if (row.IsNewRow) continue;
                            int productID      = Convert.ToInt32(row.Cells["PRODUCTID"].Value);
                            int originalUnitID = Convert.ToInt32(row.Cells["UNITID"].Value);
                            var unitsDt = new DataTable();
                            unitsDt.Columns.Add("UNITID",   typeof(int));
                            unitsDt.Columns.Add("UNITNAME", typeof(string));
                            using (var cmdUnit2 = new FbCommand(
                                "SELECT UNITID, UNITNAME FROM PRODUCTUNITS WHERE PRODUCTID=@P AND ISACTIVE=1 ORDER BY CONVERSIONFACTOR DESC", conn2))
                            {
                                cmdUnit2.Parameters.AddWithValue("@P", productID);
                                using (var reader = cmdUnit2.ExecuteReader())
                                    while (reader.Read()) unitsDt.Rows.Add(reader.GetInt32(0), reader.GetString(1));
                            }
                            if (unitsDt.Rows.Count == 0)
                                unitsDt.Rows.Add(originalUnitID, row.Cells["PRODUCTNAME"].Value?.ToString() ?? "");
                            var cell = row.Cells["RETURNUNITID"] as DataGridViewComboBoxCell;
                            if (cell != null)
                            {
                                cell.DataSource    = unitsDt;
                                cell.DisplayMember = "UNITNAME";
                                cell.ValueMember   = "UNITID";
                                cell.Value         = originalUnitID;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في تحميل منتجات الفاتورة: {ex.Message}", "خطأ",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadReturnReasons()
        {
            cmbReturnReason.Items.Clear();
            cmbReturnReason.Items.Add("منتج تالف");
            cmbReturnReason.Items.Add("منتج منتهي الصلاحية");
            cmbReturnReason.Items.Add("خطأ في الطلب");
            cmbReturnReason.Items.Add("عدم رضا العميل");
            cmbReturnReason.Items.Add("أخرى");
            cmbReturnReason.SelectedIndex = 0;
        }

        private void dgvSales_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                selectedSaleID = Convert.ToInt32(dgvSales.Rows[e.RowIndex].Cells["SALEID"].Value);
                LoadSaleItems(selectedSaleID.Value);
            }
        }


        private void btnSave_Click(object sender, EventArgs e)
        {
            if (selectedSaleID == null)
            {
                MessageBox.Show("الرجاء اختيار فاتورة", "تنبيه",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (saleItemsTable == null || saleItemsTable.Rows.Count == 0)
            {
                MessageBox.Show("لا توجد منتجات للإرجاع", "تنبيه",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // التحقق من وجود كميات مرتجعة
            bool hasReturns = false;

            // بناء cache وحدة الإرجاع من الـ grid أولاً
            var returnUnitValidation = new System.Collections.Generic.Dictionary<int, int>();
            foreach (DataGridViewRow gridRow in dgvSaleItems.Rows)
            {
                if (gridRow.IsNewRow) continue;
                int sdId = Convert.ToInt32(gridRow.Cells["SALEDETAILID"].Value);
                int origUnit = Convert.ToInt32(gridRow.Cells["UNITID"].Value);
                var comboCell = gridRow.Cells["RETURNUNITID"] as DataGridViewComboBoxCell;
                returnUnitValidation[sdId] = (comboCell?.Value != null && comboCell.Value != DBNull.Value)
                    ? Convert.ToInt32(comboCell.Value) : origUnit;
            }

            foreach (DataRow row in saleItemsTable.Rows)
            {
                decimal returnQty    = Convert.ToDecimal(row["RETURNQUANTITY"]);
                decimal originalQty  = Convert.ToDecimal(row["ORIGINALQUANTITY"]);
                decimal saleFactor   = Convert.ToDecimal(row["SALE_UNIT_FACTOR"]);
                decimal alreadyBase  = Convert.ToDecimal(row["ALREADYRETURNED_BASE"]); // أصبحت جاهزة بالوحدة الأساسية من الاستعلام
                decimal origBase     = originalQty * saleFactor;                      // بالوحدة الأساسية
                int saleDetailIDVal  = Convert.ToInt32(row["SALEDETAILID"]);
                int productIDVal     = Convert.ToInt32(row["PRODUCTID"]);
                int origUnitIDVal    = Convert.ToInt32(row["UNITID"]);
                int retUnitIDVal     = returnUnitValidation.ContainsKey(saleDetailIDVal) ? returnUnitValidation[saleDetailIDVal] : origUnitIDVal;

                if (returnQty > 0)
                {
                    // تحويل كمية المرتجع الجديدة للوحدة الأساسية
                    decimal retFactor = 1m;
                    using (var connV = DatabaseConnection.GetConnection())
                    {
                        connV.Open();
                        using (var cmd = new FbCommand("SELECT CONVERSIONFACTOR FROM PRODUCTUNITS WHERE UNITID=@U AND PRODUCTID=@P", connV))
                        {
                            cmd.Parameters.AddWithValue("@U", retUnitIDVal);
                            cmd.Parameters.AddWithValue("@P", productIDVal);
                            object r = cmd.ExecuteScalar();
                            if (r != null && r != DBNull.Value) retFactor = Convert.ToDecimal(r);
                        }
                    }
                    decimal newReturnBase = returnQty * retFactor;
                    decimal maxAllowedBase = origBase - alreadyBase;

                    if (newReturnBase > maxAllowedBase + 0.0001m) // زيادة الدقة
                    {
                        // بناء رسالة واضحة بالوحدات
                        var unitInfos = new List<UnitInfo>();
                        using (var connV = DatabaseConnection.GetConnection())
                        {
                            connV.Open();
                            using (var cmd = new FbCommand("SELECT UNITID, UNITNAME, COALESCE(CONVERSIONFACTOR,1) FROM PRODUCTUNITS WHERE PRODUCTID=@P AND ISACTIVE=1 ORDER BY CONVERSIONFACTOR DESC", connV))
                            {
                                cmd.Parameters.AddWithValue("@P", productIDVal);
                                using (var r = cmd.ExecuteReader())
                                    while (r.Read()) unitInfos.Add(new UnitInfo { UnitID = r.GetInt32(0), UnitName = r.GetString(1), Factor = r.GetDecimal(2) });
                            }
                        }

                        string maxDisplay = BuildSmartQtyDisplay(maxAllowedBase, unitInfos);
                        string reqDisplay = BuildSmartQtyDisplay(newReturnBase, unitInfos);
                        MessageBox.Show(
                            $"كمية المرتجع للمنتج '{row["PRODUCTNAME"]}' أكبر من المسموح به.\n\n" +
                            $"الكمية المباعة أصلاً: {originalQty} {row["SALE_UNIT_NAME"]}\n" +
                            $"الكمية التي تم إرجاعها مسبقاً: {alreadyBase/saleFactor:N2} {row["SALE_UNIT_NAME"]}\n" +
                            $"المتاح للإرجاع حالياً: {maxDisplay}\n" +
                            $"المطلوب إرجاعه الآن: {reqDisplay}",
                            "خطأ في الكمية", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                    hasReturns = true;
                }
            }

            if (!hasReturns)
            {
                MessageBox.Show("الرجاء إدخال كميات المرتجع", "تنبيه",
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
                        // جلب معلومات الفاتورة والعميل والشركة مبكراً لاستخدامها في الطبقات والقيود
                        int? customerID = null;
                        int? invoiceSupplierID = null;
                        string paymentType = "نقدي";
                        string getSaleInfoQuery = "SELECT CUSTOMERID, SUPPLIERID, PAYMENTTYPE FROM SALEINVOICES WHERE SALEID = @SaleID";
                        using (var saleCmd = new FbCommand(getSaleInfoQuery, conn, transaction))
                        {
                            saleCmd.Parameters.AddWithValue("@SaleID", selectedSaleID);
                            using (var reader = saleCmd.ExecuteReader())
                            {
                                if (reader.Read())
                                {
                                    customerID = reader["CUSTOMERID"] != DBNull.Value ? Convert.ToInt32(reader["CUSTOMERID"]) : (int?)null;
                                    invoiceSupplierID = reader["SUPPLIERID"] != DBNull.Value ? Convert.ToInt32(reader["SUPPLIERID"]) : (int?)null;
                                    paymentType = reader["PAYMENTTYPE"]?.ToString() ?? "نقدي";
                                }
                            }
                        }

                        // حساب إجمالي المرتجع وقيمة تكلفة المرتجع (من تكلفة البيع الأصلية - للقيد المحاسبي)
                        decimal totalReturnAmount = 0;
                        decimal totalReturnCost = 0m;
                        // cache التكلفة لكل SALEDETAILID لتجنب استدعاء GetSaleDetailUnitCost مرتين
                        var unitCostCache = new System.Collections.Generic.Dictionary<int, decimal>();
                        // cache وحدة الإرجاع المختارة من الـ grid لكل SALEDETAILID
                        var returnUnitCache = new System.Collections.Generic.Dictionary<int, int>();
                        foreach (DataGridViewRow gridRow in dgvSaleItems.Rows)
                        {
                            if (gridRow.IsNewRow) continue;
                            int sdId = Convert.ToInt32(gridRow.Cells["SALEDETAILID"].Value);
                            int origUnitId = Convert.ToInt32(gridRow.Cells["UNITID"].Value);
                            var comboCell = gridRow.Cells["RETURNUNITID"] as DataGridViewComboBoxCell;
                            returnUnitCache[sdId] = (comboCell?.Value != null && comboCell.Value != DBNull.Value)
                                ? Convert.ToInt32(comboCell.Value) : origUnitId;
                        }
                        foreach (DataRow row in saleItemsTable.Rows)
                        {
                            decimal returnQty = Convert.ToDecimal(row["RETURNQUANTITY"]);
                            if (returnQty > 0)
                            {
                                decimal unitPrice = Convert.ToDecimal(row["UNITPRICE"]);
                                int productID = Convert.ToInt32(row["PRODUCTID"]);
                                int unitID = Convert.ToInt32(row["UNITID"]);           // وحدة البيع الأصلية
                                int saleDetailID = Convert.ToInt32(row["SALEDETAILID"]);
                                // وحدة الإرجاع المختارة (قد تختلف عن وحدة البيع)
                                int returnUnitID = returnUnitCache.ContainsKey(saleDetailID) ? returnUnitCache[saleDetailID] : unitID;

                                // حساب معامل وحدة البيع ومعامل وحدة الإرجاع
                                decimal saleUnitFactor   = 1m;
                                decimal returnUnitFactor = 1m;
                                using (var convCmd = new FbCommand(
                                    "SELECT CONVERSIONFACTOR FROM PRODUCTUNITS WHERE UNITID=@U AND PRODUCTID=@P", conn, transaction))
                                {
                                    convCmd.Parameters.AddWithValue("@U", unitID);
                                    convCmd.Parameters.AddWithValue("@P", productID);
                                    object r = convCmd.ExecuteScalar();
                                    if (r != null && r != DBNull.Value) saleUnitFactor = Convert.ToDecimal(r);
                                }
                                if (returnUnitID != unitID)
                                {
                                    using (var convCmd = new FbCommand(
                                        "SELECT CONVERSIONFACTOR FROM PRODUCTUNITS WHERE UNITID=@U AND PRODUCTID=@P", conn, transaction))
                                    {
                                        convCmd.Parameters.AddWithValue("@U", returnUnitID);
                                        convCmd.Parameters.AddWithValue("@P", productID);
                                        object r = convCmd.ExecuteScalar();
                                        if (r != null && r != DBNull.Value) returnUnitFactor = Convert.ToDecimal(r);
                                    }
                                }
                                else
                                {
                                    returnUnitFactor = saleUnitFactor;
                                }

                                // سعر الوحدة الأساسية = سعر وحدة البيع / معامل وحدة البيع
                                decimal unitPriceInBase = saleUnitFactor > 0 ? unitPrice / saleUnitFactor : unitPrice;
                                // سعر وحدة الإرجاع = سعر الوحدة الأساسية × معامل وحدة الإرجاع
                                decimal returnUnitPrice = unitPriceInBase * returnUnitFactor;

                                totalReturnAmount += returnQty * returnUnitPrice;

                                // الكمية بالوحدة الأساسية
                                decimal quantityInPacks = returnQty * returnUnitFactor;

                                // تكلفة لكل سطر — نحسبها مرة واحدة ونخزّنها
                                decimal unitCost = GetSaleDetailUnitCost(conn, transaction, saleDetailID, productID, unitPrice);
                                unitCostCache[saleDetailID] = unitCost;
                                totalReturnCost += quantityInPacks * unitCost;
                            }
                        }
                        
                        // توليد رقم مرتجع فريد
                        string returnNumber = $"RET-{DateTime.Now:yyyyMMdd}-{DateTime.Now:HHmmssfff}";
                        
                        // إنشاء سجل المرتجع
                        string insertReturnQuery = @"
                            INSERT INTO SALERETURNS (RETURNNUMBER, SALEID, RETURNDATE, TOTALAMOUNT, REASON, NOTES, CREATEDBY)
                            VALUES (@ReturnNumber, @SaleID, @ReturnDate, @TotalAmount, @Reason, @Notes, @CreatedBy)
                            RETURNING RETURNID";

                        var returnCmd = new FbCommand(insertReturnQuery, conn, transaction);
                        returnCmd.Parameters.AddWithValue("@ReturnNumber", returnNumber);
                        returnCmd.Parameters.AddWithValue("@SaleID", selectedSaleID);
                        returnCmd.Parameters.AddWithValue("@ReturnDate", dtpReturnDate.Value);
                        returnCmd.Parameters.AddWithValue("@TotalAmount", totalReturnAmount);
                        returnCmd.Parameters.AddWithValue("@Reason", cmbReturnReason.Text);
                        returnCmd.Parameters.AddWithValue("@Notes", txtNotes.Text);
                        returnCmd.Parameters.AddWithValue("@CreatedBy", SessionManager.CurrentUser.UserID);

                        int returnID = Convert.ToInt32(returnCmd.ExecuteScalar());

                        // إضافة تفاصيل المرتجع وتحديث المخزون
                        foreach (DataRow row in saleItemsTable.Rows)
                        {
                            decimal returnQty = Convert.ToDecimal(row["RETURNQUANTITY"]);
                            if (returnQty > 0)
                            {
                                int saleDetailID = Convert.ToInt32(row["SALEDETAILID"]);
                                int productID    = Convert.ToInt32(row["PRODUCTID"]);
                                int unitID       = Convert.ToInt32(row["UNITID"]);
                                decimal unitPrice = Convert.ToDecimal(row["UNITPRICE"]);
                                int returnUnitID = returnUnitCache.ContainsKey(saleDetailID) ? returnUnitCache[saleDetailID] : unitID;

                                // حساب معاملات التحويل لوحدة البيع ووحدة الإرجاع
                                decimal saleUnitFactor2   = 1m;
                                decimal returnUnitFactor2 = 1m;
                                using (var c = new FbCommand("SELECT CONVERSIONFACTOR FROM PRODUCTUNITS WHERE UNITID=@U AND PRODUCTID=@P", conn, transaction))
                                {
                                    c.Parameters.AddWithValue("@U", unitID);
                                    c.Parameters.AddWithValue("@P", productID);
                                    object r = c.ExecuteScalar();
                                    if (r != null && r != DBNull.Value) saleUnitFactor2 = Convert.ToDecimal(r);
                                }
                                using (var c = new FbCommand("SELECT CONVERSIONFACTOR FROM PRODUCTUNITS WHERE UNITID=@U AND PRODUCTID=@P", conn, transaction))
                                {
                                    c.Parameters.AddWithValue("@U", returnUnitID);
                                    c.Parameters.AddWithValue("@P", productID);
                                    object r = c.ExecuteScalar();
                                    if (r != null && r != DBNull.Value) returnUnitFactor2 = Convert.ToDecimal(r);
                                }

                                // سعر وحدة الإرجاع = (سعر وحدة البيع / معامل وحدة البيع) × معامل وحدة الإرجاع
                                decimal unitPriceInBase2  = saleUnitFactor2 > 0 ? unitPrice / saleUnitFactor2 : unitPrice;
                                decimal returnUnitPrice2  = unitPriceInBase2 * returnUnitFactor2;
                                decimal quantityInPacks   = returnQty * returnUnitFactor2;

                                // Step 1 Refactoring  جلب UNITCOST و LAYERID من SALEDETAILS (Snapshot)
                                decimal returnUnitCostBase = 0m;
                                int returnLayerID = 0;
                                using (var snapCmd = new FbCommand("SELECT COALESCE(UNITCOST,0), LAYERID FROM SALEDETAILS WHERE SALEDETAILID=@Id", conn, transaction))
                                {
                                    snapCmd.Parameters.AddWithValue("@Id", saleDetailID);
                                    using (var snapReader = snapCmd.ExecuteReader())
                                    {
                                        if (snapReader.Read())
                                        {
                                            returnUnitCostBase = snapReader.GetDecimal(0);
                                            if (snapReader[1] != DBNull.Value) returnLayerID = snapReader.GetInt32(1);
                                        }
                                    }
                                }
                                
                                if (returnUnitCostBase <= 0)
                                    returnUnitCostBase = GetSaleDetailUnitCost(conn, transaction, saleDetailID, productID, unitPrice);

                                // إذا لم نجد LayerID في السطر (بيانات قديمة)، نحاول البحث عنه
                                if (returnLayerID <= 0)
                                {
                                    using (var layerCmd = new FbCommand(@"SELECT FIRST 1 f.LAYERID FROM INVENTORYFIFOLAYERS f INNER JOIN SALEDETAILS sd ON sd.PRODUCTID = f.PRODUCTID WHERE sd.SALEDETAILID = @SdId AND (COALESCE(sd.BATCHNUMBER,'') = '' OR f.BATCHNUMBER = sd.BATCHNUMBER) ORDER BY f.LAYERDATE, f.LAYERID", conn, transaction))
                                    {
                                        layerCmd.Parameters.AddWithValue("@SdId", saleDetailID);
                                        object lo = layerCmd.ExecuteScalar();
                                        if (lo != null && lo != DBNull.Value) returnLayerID = Convert.ToInt32(lo);
                                    }
                                }

                                // INSERT SaleReturnItems مع LAYERID + UNITCOST + UNITID (Step 1)
                                string insertItemQuery = @"
                                    INSERT INTO SALERETURNITEMS (RETURNID, SALEDETAILID, PRODUCTID, RETURNQUANTITY, UNITPRICE, TOTALPRICE, UNITID, LAYERID, UNITCOST)
                                    VALUES (@ReturnID, @SaleDetailID, @ProductID, @ReturnQuantity, @UnitPrice, @TotalPrice, @UnitID, @LayerID, @UnitCost)";
                                var itemCmd = new FbCommand(insertItemQuery, conn, transaction);
                                itemCmd.Parameters.AddWithValue("@ReturnID",       returnID);
                                itemCmd.Parameters.AddWithValue("@SaleDetailID",   saleDetailID);
                                itemCmd.Parameters.AddWithValue("@ProductID",      productID);
                                itemCmd.Parameters.AddWithValue("@ReturnQuantity", returnQty);
                                itemCmd.Parameters.AddWithValue("@UnitPrice",      returnUnitPrice2);
                                itemCmd.Parameters.AddWithValue("@TotalPrice",     returnQty * returnUnitPrice2);
                                itemCmd.Parameters.AddWithValue("@UnitID",         returnUnitID);
                                itemCmd.Parameters.AddWithValue("@LayerID",        returnLayerID > 0 ? (object)returnLayerID : DBNull.Value);
                                itemCmd.Parameters.AddWithValue("@UnitCost",       returnUnitCostBase);
                                itemCmd.ExecuteNonQuery();

                                // إضافة حركة مخزون (دخول - مرتجع) بالوحدة الأساسية
                                string insertStockQuery = @"
                                    INSERT INTO STOCKTRANSACTIONS (PRODUCTID, TRANSACTIONTYPE, QUANTITY, REFERENCEID, REFERENCETYPE, TRANSACTIONDATE)
                                    VALUES (@ProductID, 'دخول', @Quantity, @ReturnID, 'SaleReturn', CURRENT_TIMESTAMP)";
                                using (var stockCmd = new FbCommand(insertStockQuery, conn, transaction))
                                {
                                    stockCmd.Parameters.AddWithValue("@ProductID", productID);
                                    stockCmd.Parameters.AddWithValue("@Quantity",  quantityInPacks);
                                    stockCmd.Parameters.AddWithValue("@ReturnID",  returnID);
                                    stockCmd.ExecuteNonQuery();
                                }

                                // إضافة سجل دفتر المخزون
                                decimal returnUnitCost = returnUnitCostBase;


                                decimal returnTotalCost = returnUnitCost * quantityInPacks;
                                string insertLedgerQuery = @"
                                    INSERT INTO INVENTORYLEDGER (PRODUCTID, TRANSACTIONDATE, REFERENCETYPE, REFERENCEID, QTYIN, QTYOUT, UNITCOST, TOTALCOST)
                                    VALUES (@ProductID, CURRENT_DATE, 'SaleReturn', @RefId, @QtyIn, 0, @UnitCost, @TotalCost)";
                                using (var ledgerCmd = new FbCommand(insertLedgerQuery, conn, transaction))
                                {
                                    ledgerCmd.Parameters.AddWithValue("@ProductID", productID);
                                    ledgerCmd.Parameters.AddWithValue("@RefId",     returnID);
                                    ledgerCmd.Parameters.AddWithValue("@QtyIn",     quantityInPacks);
                                    ledgerCmd.Parameters.AddWithValue("@UnitCost",  returnUnitCost > 0 ? (object)returnUnitCost : DBNull.Value);
                                    ledgerCmd.Parameters.AddWithValue("@TotalCost", returnTotalCost > 0 ? (object)returnTotalCost : DBNull.Value);
                                    ledgerCmd.ExecuteNonQuery();
                                }

                                // طبقة FIFO: إعادة البضاعة مع دعم أسعار البيع المخفضة وبيانات الدفعة الأصلية
                                    if (quantityInPacks > 0 && returnUnitCost >= 0)
                                    {
                                        decimal? rOverride = null, wOverride = null, wwOverride = null;
                                        string batchFromSale = "";
                                        DateTime? expiryFromSale = null;
                                        int adjCountFromSale = 0;

                                        // جلب بيانات الدفعة الأصلية من تفاصيل البيع (SALEDETAILS)
                                        // نستخدم SALEDETAILID لضمان جلب بيانات الدفعة الصحيحة التي تم إرجاعها
                                        string qSaleDetails = @"
                                            SELECT BATCHNUMBER, EXPIRYDATE, IS_DISCOUNTED, COALESCE(ADJ_COUNT, 0), MARKETDISCOUNTID
                                            FROM SALEDETAILS 
                                            WHERE SALEDETAILID = @SaleDetailID";
                                        
                                        int? snapshotMdID = null;
                                        using (var cmdS = new FbCommand(qSaleDetails, conn, transaction))
                                        {
                                            cmdS.Parameters.AddWithValue("@SaleDetailID", saleDetailID);
                                            using (var readerS = cmdS.ExecuteReader())
                                            {
                                                if (readerS.Read())
                                                {
                                                    batchFromSale = readerS.IsDBNull(0) ? "" : readerS.GetString(0);
                                                    expiryFromSale = readerS.IsDBNull(1) ? (DateTime?)null : readerS.GetDateTime(1);
                                                    adjCountFromSale = readerS.IsDBNull(3) ? 0 : readerS.GetInt32(3);
                                                    if (readerS[4] != DBNull.Value) snapshotMdID = readerS.GetInt32(4);
                                                }
                                            }
                                        }

                                        // إذا كان البند مخفضاً، جلب أسعار البيع المخفضة من MARKETDISCOUNTS
                                        string qDiscountPrices = snapshotMdID.HasValue 
                                            ? "SELECT NEW_R_PRICE, NEW_W_PRICE, NEW_WW_PRICE FROM MARKETDISCOUNTS WHERE MARKETDISCOUNTID = @MdID"
                                            : @"SELECT FIRST 1 NEW_R_PRICE, NEW_W_PRICE, NEW_WW_PRICE 
                                                FROM MARKETDISCOUNTS 
                                                WHERE SALEID = @SaleID AND PRODUCTID = @ProductID AND NEW_SALE_PRICE = @UnitPrice
                                                ORDER BY MARKETDISCOUNTID DESC";
                                        
                                        using (var cmdP = new FbCommand(qDiscountPrices, conn, transaction))
                                        {
                                            if (snapshotMdID.HasValue)
                                                cmdP.Parameters.AddWithValue("@MdID", snapshotMdID.Value);
                                            else
                                            {
                                                cmdP.Parameters.AddWithValue("@SaleID", selectedSaleID);
                                                cmdP.Parameters.AddWithValue("@ProductID", productID);
                                                cmdP.Parameters.AddWithValue("@UnitPrice", unitPrice);
                                            }

                                            using (var readerP = cmdP.ExecuteReader())
                                            {
                                                if (readerP.Read())
                                                {
                                                    if (readerP["NEW_R_PRICE"] != DBNull.Value) rOverride = Convert.ToDecimal(readerP["NEW_R_PRICE"]);
                                                    if (readerP["NEW_W_PRICE"] != DBNull.Value) wOverride = Convert.ToDecimal(readerP["NEW_W_PRICE"]);
                                                    if (readerP["NEW_WW_PRICE"] != DBNull.Value) wwOverride = Convert.ToDecimal(readerP["NEW_WW_PRICE"]);
                                                }
                                            }
                                        }

                                        var fifoDAL = new InventaPro.DAL.InventoryFIFODAL();
                                        fifoDAL.AddLayer(conn, transaction, productID, "SaleReturn", returnID, null, dtpReturnDate.Value, quantityInPacks, returnUnitCost, rOverride, wOverride, wwOverride, invoiceSupplierID, batchFromSale, expiryFromSale, adjCountFromSale);
                                    }
                            }
                        }

                        // حساب الرصيد المتبقي للعميل من الفاتورة الأصلية (لأغراض العرض والتحقق من الرصيد السالب)
                        string checkBalanceQuery = @"
                            SELECT TOTALAMOUNT, DISCOUNTAMOUNT, PAIDAMOUNT 
                            FROM SALEINVOICES 
                            WHERE SALEID = @SaleID";
                        
                        decimal originalTotalAmount = 0;
                        decimal discountAmount = 0;
                        decimal paidAmount = 0;
                        
                        using (var balanceCmd = new FbCommand(checkBalanceQuery, conn, transaction))
                        {
                            balanceCmd.Parameters.AddWithValue("@SaleID", selectedSaleID);
                            using (var reader = balanceCmd.ExecuteReader())
                            {
                                if (reader.Read())
                                {
                                    originalTotalAmount = Convert.ToDecimal(reader["TOTALAMOUNT"]);
                                    discountAmount = reader["DISCOUNTAMOUNT"] != DBNull.Value ? Convert.ToDecimal(reader["DISCOUNTAMOUNT"]) : 0;
                                    paidAmount = Convert.ToDecimal(reader["PAIDAMOUNT"]);
                                }
                            }
                        }
                        
                        // حساب الصافي والمتبقي الفعلي (بعد المرتجع)
                        decimal netAmountAfterReturn = (originalTotalAmount - totalReturnAmount) - discountAmount;
                        decimal remainingAmount = netAmountAfterReturn - paidAmount;

                        // إنشاء رصيد للعميل إذا كان هناك رصيد سالب (دفع أكثر من المطلوب) — يتطلب جدول CUSTOMERBALANCES
                        int? balanceID = null;
                        if (remainingAmount < 0 && customerID.HasValue)
                        {
                            try
                            {
                                BalanceDAL balanceDAL = new BalanceDAL();
                                balanceID = balanceDAL.CreateCustomerBalance(
                                    customerID.Value,
                                    Math.Abs(remainingAmount),
                                    "SaleReturn",
                                    returnID,
                                    DateTime.Now.AddYears(1) // صلاحية سنة
                                );
                            }
                            catch (Exception balanceEx)
                            {
                                // جدول CUSTOMERBALANCES قد يكون غير موجود — نكمل حفظ المرتجع دون إنشاء رصيد
                                System.Diagnostics.Debug.WriteLine($"لم يتم إنشاء رصيد عميل: {balanceEx.Message}");
                            }
                        }

                        // إنشاء قيد محاسبي للمرتجع (قيد 1: مردود المبيعات، قيد 2: عكس تكلفة المبيعات)
                        AccountingBLL accountingBLL = new AccountingBLL();
                        accountingBLL.PostSaleReturnTransaction(
                            returnID,
                            returnNumber,
                            totalReturnAmount,
                            totalReturnCost,
                            customerID,
                            paymentType,
                            dtpReturnDate.Value,
                            conn,
                            transaction
                        );

                        transaction.Commit();

                        // عرض رسالة توضيحية
                        string message = $"تم حفظ المرتجع بنجاح\n\n";
                        message += $"رقم المرتجع: {returnNumber}\n";
                        message += $"قيمة المرتجع: {totalReturnAmount:N0}\n";
                        message += $"المدفوع سابقاً: {paidAmount:N0}\n";
                        message += $"صافي الفاتورة بعد المرتجع: {netAmountAfterReturn:N0}";

                        MessageBox.Show(message, "تم الحفظ", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        // تنبيه منفصل وواضح إذا أصبح العميل دائناً
                        if (remainingAmount < 0 && customerID.HasValue)
                        {
                            decimal creditAmount = Math.Abs(remainingAmount);
                            string creditMsg =
                                $"⚠️ تنبيه: رصيد دائن للعميل\n\n" +
                                $"العميل دفع {paidAmount:N0} ريال للفاتورة الأصلية،\n" +
                                $"لكن قيمة الفاتورة بعد المرتجع أصبحت {netAmountAfterReturn:N0} ريال.\n\n" +
                                $"الرصيد الدائن المستحق للعميل: {creditAmount:N0} ريال\n\n" +
                                $"يجب تسوية هذا المبلغ بإحدى الطريقتين:\n" +
                                $"  • إصدار سند صرف لرد المبلغ نقداً للعميل\n" +
                                $"  • خصمه من فاتورة بيع قادمة للعميل";

                            MessageBox.Show(creditMsg, "رصيد دائن للعميل — يحتاج تسوية",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }

                        LoadSales(GetSelectedCustomerId(), selectedSupplierID);
                        ClearForm();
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
                MessageBox.Show($"خطأ في حفظ المرتجع: {ex.Message}", "خطأ",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        /// <summary>بناء عرض ذكي للكمية — مثال: "2 كرتون + 3 باكت + 1 قطعة"</summary>
        private string BuildSmartQtyDisplay(decimal qtyInBase, System.Collections.Generic.List<UnitInfo> units)
        {
            if (qtyInBase <= 0) return "-";
            if (units == null || units.Count == 0) return AccountingFormatHelper.FormatAmount(qtyInBase);
            // تحويل UnitInfo لـ (Name, Factor) لاستخدام GridHelper
            var converted = units
                .Where(u => u.Factor > 0)
                .Select(u => (u.UnitName, u.Factor))
                .ToList();
            return GridHelper.BuildSmartQty(qtyInBase, converted);
        }

        private class UnitInfo
        {
            public int UnitID { get; set; }
            public string UnitName { get; set; }
            public decimal Factor { get; set; }
        }

        /// <summary>تكلفة الوحدة لتفصيل البيع: من MARKETDISCOUNTS إن كان مخفضاً، وإلا من SALEDETAILS أو دفتر المخزون.</summary>
        private decimal GetSaleDetailUnitCost(FbConnection conn, FbTransaction transaction, int saleDetailID, int productID, decimal unitPrice)
        {
            // 1. تحقق أولاً إذا كان المنتج مخفضاً (خصم سوق) في هذه الفاتورة وبنفس السعر
            string qDiscount = @"
                SELECT FIRST 1 NEW_PURCHASE_PRICE 
                FROM MARKETDISCOUNTS 
                WHERE SALEID = @SaleID AND PRODUCTID = @ProductID AND NEW_SALE_PRICE = @UnitPrice
                ORDER BY MARKETDISCOUNTID DESC";
            
            try
            {
                using (var cmd = new FbCommand(qDiscount, conn, transaction))
                {
                    cmd.Parameters.AddWithValue("@SaleID", selectedSaleID);
                    cmd.Parameters.AddWithValue("@ProductID", productID);
                    cmd.Parameters.AddWithValue("@UnitPrice", unitPrice);
                    object o = cmd.ExecuteScalar();
                    if (o != null && o != DBNull.Value)
                    {
                        return Convert.ToDecimal(o);
                    }
                }
            }
            catch { }

            // 2. إذا لم يكن مخفضاً، نأخذ التكلفة الأصلية
            string q = "SELECT UNITCOST FROM SALEDETAILS WHERE SALEDETAILID = @Id";
            try
            {
                using (var cmd = new FbCommand(q, conn, transaction))
                {
                    cmd.Parameters.AddWithValue("@Id", saleDetailID);
                    object o = cmd.ExecuteScalar();
                    if (o != null && o != DBNull.Value)
                    {
                        decimal uc = Convert.ToDecimal(o);
                        if (uc > 0) return uc;
                    }
                }
            }
            catch { /* عمود UNITCOST قد يكون غير موجود */ }
            return GetSaleUnitCostForProduct(conn, transaction, selectedSaleID ?? 0, productID);
        }

        /// <summary>تكلفة الوحدة للمنتج عند البيع الأصلي (من دفتر المخزون - للقيد المحاسبي لمرتجع البيع).</summary>
        private decimal GetSaleUnitCostForProduct(FbConnection conn, FbTransaction transaction, int saleID, int productID)
        {
            string q = @"
                SELECT SUM(TOTALCOST), SUM(QTYOUT)
                FROM INVENTORYLEDGER
                WHERE REFERENCETYPE = 'Sale' AND REFERENCEID = @SaleID AND PRODUCTID = @ProductID";
            using (var cmd = new FbCommand(q, conn, transaction))
            {
                cmd.Parameters.AddWithValue("@SaleID", saleID);
                cmd.Parameters.AddWithValue("@ProductID", productID);
                using (var r = cmd.ExecuteReader())
                {
                    if (r.Read() && r[0] != DBNull.Value && r[1] != DBNull.Value)
                    {
                        decimal totalCost = Convert.ToDecimal(r[0]);
                        decimal qtyOut = Convert.ToDecimal(r[1]);
                        if (qtyOut > 0) return Math.Round(totalCost / qtyOut, 4);
                    }
                }
            }
            return 0m;
        }

        /// <summary>الحصول على تكلفة الوحدة للمنتج (سعر الشراء) من PRODUCTUNITS أو آخر شراء</summary>
        private decimal GetUnitCost(FbConnection conn, FbTransaction transaction, int productID, int unitID)
        {
            string q = @"
                SELECT COALESCE(
                    (SELECT NULLIF(PU.PURCHASEPRICE, 0) FROM PRODUCTUNITS PU
                     WHERE PU.PRODUCTID = @ProductID AND (PU.UNITID = @UnitID OR (@UnitID = 0 AND PU.ISBASEUNIT = 1))),
                    (SELECT FIRST 1 PD.UNITPRICE FROM PURCHASEDETAILS PD
                     INNER JOIN PURCHASEINVOICES PI ON PD.PURCHASEID = PI.PURCHASEID
                     WHERE PD.PRODUCTID = @ProductID
                     ORDER BY PI.INVOICEDATE DESC),
                    0) FROM RDB$DATABASE";
            using (var cmd = new FbCommand(q, conn, transaction))
            {
                cmd.Parameters.AddWithValue("@ProductID", productID);
                cmd.Parameters.AddWithValue("@UnitID", unitID);
                object v = cmd.ExecuteScalar();
                return v != null && v != DBNull.Value ? Convert.ToDecimal(v) : 0m;
            }
        }

        private void ClearForm()
        {
            selectedSaleID = null;
            saleItemsTable = null;
            dgvSaleItems.DataSource = null;
            txtNotes.Text = "";
            cmbReturnReason.SelectedIndex = 0;
            dtpReturnDate.Value = DateTime.Now;
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            switch (keyData)
            {
                case Keys.F9:
                    btnSave_Click(null, null);
                    return true;
                case Keys.Escape:
                    this.Close();
                    return true;
                case Keys.Control | Keys.S:
                    btnSave_Click(null, null);
                    return true;
                case Keys.F5:
                    LoadSales(GetSelectedCustomerId(), selectedSupplierID);
                    return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }
    }
}
