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
    public partial class ReceiptVoucherSearchForm : Form
    {
        private DataTable _receipts, _returns, _discounts;
        private PaginationHelper pagination = new PaginationHelper();
        private System.Windows.Forms.Timer _timer;

        public ReceiptVoucherSearchForm()
        {
            InitializeComponent();
            dgvResults = dgvReceipts; // compat alias
            _timer = new System.Windows.Forms.Timer { Interval = 400 };
            _timer.Tick += (s, e) => { _timer.Stop(); LoadAll(); };
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.Escape) { this.Close(); return true; }
            if (keyData == Keys.F5)     { LoadAll(); return true; }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        private void ReceiptVoucherSearchForm_Load(object sender, EventArgs e)
        {
            if (this.DesignMode) return;
            InitializeFilters();
            InitializePagination();
            LoadAll();
            FormSmartHelper.SetTabOrderRightToLeft(this);
        }

        private void InitializeFilters()
        {
            cmbPaymentMethod.Items.Clear();
            cmbPaymentMethod.Items.AddRange(new object[] { "الكل","نقدي","شيك","تحويل بنكي","بنك" });
            cmbPaymentMethod.SelectedIndex = 0;

            LoadCombo(cmbCustomer, "SELECT 0 AS ID,'الكل' AS NM FROM RDB$DATABASE UNION ALL SELECT CUSTOMERID,CUSTOMERNAME FROM CUSTOMERS WHERE ISACTIVE=1 ORDER BY 1", "NM","ID");
            LoadCombo(cmbSupplier, "SELECT 0 AS ID,'الكل' AS NM FROM RDB$DATABASE UNION ALL SELECT SUPPLIERID,SUPPLIERNAME FROM SUPPLIERS WHERE ISACTIVE=1 ORDER BY 1", "NM","ID");

            txtSearch.TextChanged                  += OnFilter;
            cmbCustomer.SelectedIndexChanged       += OnFilter;
            cmbSupplier.SelectedIndexChanged       += OnFilter;
            cmbPaymentMethod.SelectedIndexChanged  += OnFilter;
            dtpFromDate.ValueChanged               += OnFilter;
            dtpToDate.ValueChanged                 += OnFilter;
            dtpFromDate.CloseUp                    += OnFilter;
            dtpToDate.CloseUp                      += OnFilter;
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
            }
            catch { }
        }

        private void InitializePagination()
        {
            cmbPageSize.Items.AddRange(new object[] { 25,50,100,200 });
            cmbPageSize.SelectedItem = 50;
        }

        private void OnFilter(object sender, EventArgs e) { _timer.Stop(); _timer.Start(); }

        // ── فلاتر مشتركة ─────────────────────────────────────────────────────
        private string SearchText  => txtSearch.Text.Trim();
        private int?   CustomerId  => GetId(cmbCustomer);
        private int?   SupplierId  => GetId(cmbSupplier);
        private string PayMethod   => cmbPaymentMethod.SelectedItem?.ToString() ?? "الكل";
        private DateTime? FromDate => dtpFromDate.Checked ? dtpFromDate.Value : (DateTime?)null;
        private DateTime? ToDate   => dtpToDate.Checked   ? dtpToDate.Value   : (DateTime?)null;

        private int? GetId(ComboBox cmb)
        {
            if (cmb.SelectedValue == null) return null;
            int v = Convert.ToInt32(cmb.SelectedValue);
            return v > 0 ? (int?)v : null;
        }

        // ── تحميل الكل ───────────────────────────────────────────────────────
        private void LoadAll()
        {
            try
            {
                using (var conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    _receipts  = LoadReceipts(conn);
                    _returns   = LoadReturns(conn);
                    _discounts = LoadDiscounts(conn);
                }
                UpdateTabCounts();
                RefreshCurrentTab();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ── سندات القبض ──────────────────────────────────────────────────────
        private DataTable LoadReceipts(FbConnection conn)
        {
            var conds = new List<string>();
            var parms = new List<FbParameter>();

            string sql = @"
                SELECT pv.VOUCHERID, pv.VOUCHERNUMBER, pv.VOUCHERDATE,
                       COALESCE(c.CUSTOMERNAME,'') AS CUSTOMERNAME,
                       COALESCE(sup.SUPPLIERNAME,'') AS SUPPLIERNAME,
                       pv.TOTALAMOUNT,
                       COALESCE(pv.PAYMENTMETHOD,'') AS PAYMENTMETHOD,
                       COALESCE(si.INVOICENUMBER,'') AS INVOICENUMBER,
                       COALESCE(pv.NOTES,'') AS NOTES
                FROM PAYMENTVOUCHERS pv
                LEFT JOIN CUSTOMERS c   ON pv.CUSTOMERID = c.CUSTOMERID
                LEFT JOIN SUPPLIERS sup ON pv.SUPPLIERID = sup.SUPPLIERID
                LEFT JOIN PAYMENTVOUCHERDETAILS pvd ON pvd.VOUCHERID = pv.VOUCHERID
                LEFT JOIN SALEINVOICES si ON pvd.SALEINVOICEID = si.SALEID
                WHERE pv.VOUCHERTYPE = 'قبض'";

            AddFilters(conds, parms, "pv.VOUCHERDATE", "c.CUSTOMERNAME", "sup.SUPPLIERNAME", "pv.PAYMENTMETHOD", "pv.VOUCHERNUMBER");
            if (conds.Count > 0) sql += " AND " + string.Join(" AND ", conds);
            sql += " ORDER BY pv.VOUCHERDATE DESC, pv.VOUCHERID DESC";

            return Fill(conn, sql, parms);
        }

        // ── المرتجعات ────────────────────────────────────────────────────────
        private DataTable LoadReturns(FbConnection conn)
        {
            var conds = new List<string>();
            var parms = new List<FbParameter>();

            string sql = @"
                SELECT sr.RETURNID, sr.RETURNNUMBER, sr.RETURNDATE,
                       COALESCE(c.CUSTOMERNAME,'') AS CUSTOMERNAME,
                       COALESCE(sup.SUPPLIERNAME,'') AS SUPPLIERNAME,
                       si.INVOICENUMBER,
                       sr.TOTALAMOUNT,
                       COALESCE(sr.REASON,'') AS REASON,
                       p.PRODUCTNAME,
                       COALESCE(u.UNITNAME,'') AS UNITNAME,
                       sri.RETURNQUANTITY,
                       sri.UNITPRICE,
                       sri.TOTALPRICE,
                       CASE WHEN COALESCE(sd.IS_DISCOUNTED,0)=1 THEN 'مخفض' ELSE 'عادي' END AS STOCKTYPE
                FROM SALERETURNS sr
                INNER JOIN SALEINVOICES si  ON sr.SALEID = si.SALEID
                LEFT  JOIN CUSTOMERS c      ON si.CUSTOMERID = c.CUSTOMERID
                LEFT  JOIN SUPPLIERS sup    ON si.SUPPLIERID = sup.SUPPLIERID
                INNER JOIN SALERETURNITEMS sri ON sri.RETURNID = sr.RETURNID
                INNER JOIN PRODUCTS p       ON sri.PRODUCTID = p.PRODUCTID
                LEFT  JOIN SALEDETAILS sd   ON sri.SALEDETAILID = sd.SALEDETAILID
                LEFT  JOIN PRODUCTUNITS u   ON sd.UNITID = u.UNITID
                WHERE 1=1";

            AddFilters(conds, parms, "sr.RETURNDATE", "c.CUSTOMERNAME", "sup.SUPPLIERNAME", null, "sr.RETURNNUMBER");
            if (conds.Count > 0) sql += " AND " + string.Join(" AND ", conds);
            sql += " ORDER BY sr.RETURNDATE DESC, sri.RETURNITEMID";

            return Fill(conn, sql, parms);
        }

        // ── التخفيضات ────────────────────────────────────────────────────────
        private DataTable LoadDiscounts(FbConnection conn)
        {
            var conds = new List<string>();
            var parms = new List<FbParameter>();

            string sql = @"
                SELECT md.MARKETDISCOUNTID, md.VOUCHERNUMBER, md.CREATEDAT,
                       COALESCE(c.CUSTOMERNAME,'') AS CUSTOMERNAME,
                       COALESCE(sup.SUPPLIERNAME,'') AS SUPPLIERNAME,
                       si.INVOICENUMBER,
                       COALESCE(p.PRODUCTNAME,'') AS PRODUCTNAME,
                       md.QTY,
                       COALESCE(md.CUSTOMER_DISCOUNT,0) AS CUSTOMER_DISCOUNT,
                       COALESCE(md.SUPPLIER_DISCOUNT,0) AS SUPPLIER_DISCOUNT,
                       md.AMOUNT,
                       CASE WHEN EXISTS(
                           SELECT 1 FROM SALEDETAILS sd2
                           WHERE sd2.SALEID=md.SALEID AND sd2.PRODUCTID=md.PRODUCTID
                             AND COALESCE(sd2.IS_DISCOUNTED,0)=1
                       ) THEN 'مخفض' ELSE 'عادي' END AS STOCKTYPE,
                       COALESCE(md.NOTES,'') AS NOTES
                FROM MARKETDISCOUNTS md
                LEFT JOIN CUSTOMERS c   ON md.CUSTOMERID = c.CUSTOMERID
                LEFT JOIN SUPPLIERS sup ON md.SUPPLIERID = sup.SUPPLIERID
                LEFT JOIN SALEINVOICES si ON md.SALEID = si.SALEID
                LEFT JOIN PRODUCTS p    ON md.PRODUCTID = p.PRODUCTID
                WHERE 1=1";

            AddFilters(conds, parms, "md.CREATEDAT", "c.CUSTOMERNAME", "sup.SUPPLIERNAME", null, "md.VOUCHERNUMBER");
            if (conds.Count > 0) sql += " AND " + string.Join(" AND ", conds);
            sql += " ORDER BY md.CREATEDAT DESC";

            return Fill(conn, sql, parms);
        }

        private void AddFilters(List<string> conds, List<FbParameter> parms,
            string dateCol, string custCol, string suppCol, string methodCol, string numCol)
        {
            if (!string.IsNullOrEmpty(SearchText))
            {
                conds.Add($"({numCol} LIKE @S OR {custCol} LIKE @S)");
                parms.Add(new FbParameter("@S", "%" + SearchText + "%"));
            }
            if (CustomerId.HasValue)
            {
                // custCol = "c.CUSTOMERNAME" → نستخدم "c.CUSTOMERID"
                string custIdCol = custCol.Replace("CUSTOMERNAME", "CUSTOMERID");
                conds.Add($"{custIdCol} = @CID");
                parms.Add(new FbParameter("@CID", CustomerId.Value));
            }
            if (SupplierId.HasValue)
            {
                conds.Add("sup.SUPPLIERID = @SID");
                parms.Add(new FbParameter("@SID", SupplierId.Value));
            }
            if (methodCol != null && PayMethod != "الكل")
            {
                conds.Add($"{methodCol} = @PM");
                parms.Add(new FbParameter("@PM", PayMethod));
            }
            if (FromDate.HasValue) { conds.Add($"{dateCol} >= @FD"); parms.Add(new FbParameter("@FD", FromDate.Value)); }
            if (ToDate.HasValue)   { conds.Add($"{dateCol} <= @TD"); parms.Add(new FbParameter("@TD", ToDate.Value)); }
        }

        private DataTable Fill(FbConnection conn, string sql, List<FbParameter> parms)
        {
            var cmd = new FbCommand(sql, conn);
            cmd.Parameters.AddRange(parms.ToArray());
            var dt = new DataTable();
            new FbDataAdapter(cmd).Fill(dt);
            return dt;
        }

        // ── عرض ──────────────────────────────────────────────────────────────
        private void UpdateTabCounts()
        {
            tabReceipts.Text  = $"💵 سندات القبض ({_receipts?.Rows.Count ?? 0})";
            tabReturns.Text   = $"↩️ المرتجعات ({_returns?.Rows.Count ?? 0})";
            tabDiscounts.Text = $"🏷️ التخفيضات ({_discounts?.Rows.Count ?? 0})";
        }

        private void RefreshCurrentTab()
        {
            pagination.CurrentPage = 1;
            switch (tabControl.SelectedIndex)
            {
                case 0: BindGrid(dgvReceipts,  _receipts,  GetReceiptsHeaders());  break;
                case 1: BindGrid(dgvReturns,   _returns,   GetReturnsHeaders());   break;
                case 2: BindGrid(dgvDiscounts, _discounts, GetDiscountsHeaders()); break;
            }
            UpdateSummary();
        }

        private void BindGrid(DataGridView dgv, DataTable dt, Dictionary<string,string> headers)
        {
            dgv.DataSource = null;
            if (dt == null) return;
            var page = pagination.GetPage(dt);
            dgv.DataSource = page;

            // ── تنسيق موحد ───────────────────────────────────────────────────
            GridHelper.ApplyStyle(dgv);

            // تسمية الأعمدة
            foreach (var kv in headers)
                if (dgv.Columns.Contains(kv.Key)) dgv.Columns[kv.Key].HeaderText = kv.Value;

            // إخفاء أعمدة ID
            foreach (DataGridViewColumn col in dgv.Columns)
                if (col.Name.EndsWith("ID") && col.Name != "INVOICENUMBER") col.Visible = false;

            // النصوص في المنتصف لكل الأعمدة
            foreach (DataGridViewColumn col in dgv.Columns)
                col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            // أعمدة النص الطويل → يمين
            foreach (var n in new[] { "CUSTOMERNAME","SUPPLIERNAME","PRODUCTNAME","NOTES","REASON","INVOICENUMBER" })
                if (dgv.Columns.Contains(n))
                    dgv.Columns[n].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;

            FormatMoney(dgv);
            // عرض تلقائي
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            foreach (DataGridViewColumn col in dgv.Columns)
                if (col.Visible) col.MinimumWidth = col.Name.Contains("NAME") ? 140 : 80;
            UpdatePaginationInfo();
        }

        private Dictionary<string,string> GetReceiptsHeaders() => new Dictionary<string,string> {
            {"VOUCHERNUMBER","رقم السند"}, {"VOUCHERDATE","التاريخ"}, {"CUSTOMERNAME","العميل"},
            {"SUPPLIERNAME","الشركة"}, {"TOTALAMOUNT","المبلغ"}, {"PAYMENTMETHOD","طريقة الدفع"},
            {"INVOICENUMBER","رقم الفاتورة"}, {"NOTES","ملاحظات"}
        };
        private Dictionary<string,string> GetReturnsHeaders() => new Dictionary<string,string> {
            {"RETURNNUMBER","رقم المرتجع"}, {"RETURNDATE","التاريخ"}, {"CUSTOMERNAME","العميل"},
            {"SUPPLIERNAME","الشركة"}, {"INVOICENUMBER","رقم الفاتورة"}, {"TOTALAMOUNT","إجمالي المرتجع"},
            {"REASON","السبب"}, {"PRODUCTNAME","المنتج"}, {"UNITNAME","الوحدة"},
            {"RETURNQUANTITY","الكمية"}, {"UNITPRICE","السعر"}, {"TOTALPRICE","الإجمالي"}, {"STOCKTYPE","النوع"}
        };
        private Dictionary<string,string> GetDiscountsHeaders() => new Dictionary<string,string> {
            {"VOUCHERNUMBER","رقم السند"}, {"CREATEDAT","التاريخ"}, {"CUSTOMERNAME","العميل"},
            {"SUPPLIERNAME","الشركة"}, {"INVOICENUMBER","رقم الفاتورة"}, {"PRODUCTNAME","المنتج"},
            {"QTY","الكمية"}, {"CUSTOMER_DISCOUNT","خصم العميل"}, {"SUPPLIER_DISCOUNT","خصم الشركة"},
            {"AMOUNT","المبلغ"}, {"STOCKTYPE","النوع"}, {"NOTES","ملاحظات"}
        };

        private void FormatMoney(DataGridView dgv)
        {
            foreach (DataGridViewColumn col in dgv.Columns)
            {
                string n = col.Name;
                if (n.Contains("AMOUNT") || n.Contains("PRICE") || n.Contains("DISCOUNT") ||
                    n == "TOTALAMOUNT" || n == "QTY" || n.Contains("QUANTITY"))
                {
                    col.DefaultCellStyle.Format         = AccountingFormatHelper.SmartFormat;
                    col.DefaultCellStyle.FormatProvider = AccountingFormatHelper.DisplayCulture;
                    col.DefaultCellStyle.Alignment      = DataGridViewContentAlignment.MiddleCenter;
                    col.DefaultCellStyle.NullValue       = "0";
                }
                if (n.Contains("DATE") || n == "CREATEDAT")
                {
                    col.DefaultCellStyle.Format    = "yyyy/MM/dd";
                    col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                }
            }
        }

        private void UpdateSummary()
        {
            DataTable dt = tabControl.SelectedIndex == 0 ? _receipts : tabControl.SelectedIndex == 1 ? _returns : _discounts;
            if (dt == null || dt.Rows.Count == 0) { lblSummary.Text = "لا توجد نتائج"; return; }
            string amtCol = tabControl.SelectedIndex == 0 ? "TOTALAMOUNT" : tabControl.SelectedIndex == 1 ? "TOTALAMOUNT" : "AMOUNT";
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
        private void tabControl_SelectedIndexChanged(object sender, EventArgs e) => RefreshCurrentTab();
        private void btnSearch_Click(object sender, EventArgs e) => LoadAll();
        private void btnReset_Click(object sender, EventArgs e)
        {
            txtSearch.Clear();
            cmbCustomer.SelectedIndex = 0; cmbSupplier.SelectedIndex = 0;
            cmbPaymentMethod.SelectedIndex = 0;
            dtpFromDate.Checked = false; dtpToDate.Checked = false;
            LoadAll();
        }

        private void btnViewDetails_Click(object sender, EventArgs e)
        {
            // فتح تفاصيل الفاتورة المرتبطة
            DataGridView dgv = tabControl.SelectedIndex == 0 ? dgvReceipts : tabControl.SelectedIndex == 1 ? dgvReturns : dgvDiscounts;
            if (dgv.SelectedRows.Count == 0) { MessageBox.Show("الرجاء اختيار سجل", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            string invNum = dgv.SelectedRows[0].Cells["INVOICENUMBER"]?.Value?.ToString() ?? "";
            if (string.IsNullOrEmpty(invNum)) { MessageBox.Show("لا توجد فاتورة مرتبطة", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Information); return; }
            try
            {
                int saleId = 0;
                using (var conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    var cmd = new FbCommand("SELECT SALEID FROM SALEINVOICES WHERE INVOICENUMBER=@N", conn);
                    cmd.Parameters.AddWithValue("@N", invNum);
                    object o = cmd.ExecuteScalar();
                    if (o != null && o != DBNull.Value) saleId = Convert.ToInt32(o);
                }
                if (saleId > 0) new InvoiceDetailsForm("مبيعات", saleId, invNum).ShowDialog();
            }
            catch (Exception ex) { MessageBox.Show(ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            DataTable dt = tabControl.SelectedIndex == 0 ? _receipts : tabControl.SelectedIndex == 1 ? _returns : _discounts;
            Dictionary<string,string> headers = tabControl.SelectedIndex == 0 ? GetReceiptsHeaders() : tabControl.SelectedIndex == 1 ? GetReturnsHeaders() : GetDiscountsHeaders();
            string title = tabControl.SelectedTab?.Text ?? "تقرير";
            if (dt == null || dt.Rows.Count == 0) { MessageBox.Show("لا توجد نتائج للطباعة", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            try
            {
                string tempFile = System.IO.Path.Combine(System.IO.Path.GetTempPath(), $"Report_{DateTime.Now:yyyyMMddHHmmss}.html");
                var sb = new System.Text.StringBuilder();
                sb.AppendLine("<!DOCTYPE html><html dir='rtl'><head><meta charset='utf-8'>");
                sb.AppendLine("<style>body{font-family:Tahoma;font-size:11px;}h2{text-align:center;color:#2c3e50;}");
                sb.AppendLine("table{width:100%;border-collapse:collapse;}th{background:#2c3e50;color:white;padding:5px;border:1px solid #ccc;}");
                sb.AppendLine("td{padding:4px 6px;border:1px solid #ddd;}tr:nth-child(even){background:#f5f5f5;}");
                sb.AppendLine("@media print{@page{margin:1cm;size:A4 landscape;}}</style></head><body>");
                sb.AppendLine($"<h2>{title}</h2><p style='text-align:center;color:#666'>تاريخ الطباعة: {DateTime.Now:yyyy/MM/dd HH:mm} | عدد السجلات: {dt.Rows.Count}</p><table><thead><tr>");
                foreach (var kv in headers)
                    if (dt.Columns.Contains(kv.Key)) sb.AppendLine($"<th>{kv.Value}</th>");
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
                System.IO.File.WriteAllText(tempFile, sb.ToString(), System.Text.Encoding.UTF8);
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(tempFile) { UseShellExecute = true });
            }
            catch (Exception ex) { MessageBox.Show($"خطأ: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void btnExport_Click(object sender, EventArgs e)
        {
            DataTable dt = tabControl.SelectedIndex == 0 ? _receipts : tabControl.SelectedIndex == 1 ? _returns : _discounts;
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
        private void pnlPagination_Paint(object sender, PaintEventArgs e) { }
        private void pnlSearch_Paint(object sender, PaintEventArgs e) { }

        // compat
        private void ApplyPagination() => RefreshCurrentTab();
        private void LoadAllRecords() => LoadAll();
        private void DisplayCurrentPage() => RefreshCurrentTab();
        private void UpdatePaginationInfo(bool x) => UpdatePaginationInfo();
        private void FormatDataGrid() { }
    }
}
