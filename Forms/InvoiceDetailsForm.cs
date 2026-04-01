using System;
using System.Collections.Generic;
using System.Data;
using FirebirdSql.Data.FirebirdClient;
using System.Windows.Forms;
using InventaPro.DAL;
using InventaPro.Helpers;

namespace InventaPro.Forms
{
    public partial class InvoiceDetailsForm : Form
    {
        private readonly string recordType;
        private readonly int    recordID;
        private readonly string recordNumber;

        public InvoiceDetailsForm(string type, int id, string number)
        {
            InitializeComponent();
            recordType   = type;
            recordID     = id;
            recordNumber = number;
        }

        private void InvoiceDetailsForm_Load(object sender, EventArgs e)
        {
            this.Text      = $"تفاصيل {recordType} — {recordNumber}";
            lblTitle.Text  = $"فاتورة {recordType}  |  {recordNumber}";
            LoadDetails();
            FormSmartHelper.SetTabOrderRightToLeft(this);
        }

        private void LoadDetails()
        {
            try
            {
                using (var conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    if (recordType == "مبيعات")         LoadSaleDetails(conn);
                    else if (recordType == "مشتريات")   LoadPurchaseDetails(conn);
                    else                                 LoadVoucherDetails(conn);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadSaleDetails(FbConnection conn)
        {
            using (var cmd = new FbCommand(@"
                SELECT si.INVOICENUMBER, si.INVOICEDATE,
                       COALESCE(c.CUSTOMERNAME,'') AS CUSTOMERNAME,
                       COALESCE(c.PHONE,'') AS PHONE,
                       COALESCE(sup.SUPPLIERNAME,'') AS SUPPLIERNAME,
                       si.TOTALAMOUNT,
                       COALESCE(si.DISCOUNTAMOUNT,0) AS DISCOUNTAMOUNT,
                       COALESCE((SELECT SUM(r.TOTALAMOUNT) FROM SALERETURNS r WHERE r.SALEID=si.SALEID),0) AS RETURNAMOUNT,
                       si.PAIDAMOUNT,
                       COALESCE(si.PAYMENTTYPE,'') AS PAYMENTTYPE,
                       COALESCE(si.NOTES,'') AS NOTES
                FROM SALEINVOICES si
                LEFT JOIN CUSTOMERS c   ON si.CUSTOMERID = c.CUSTOMERID
                LEFT JOIN SUPPLIERS sup ON si.SUPPLIERID = sup.SUPPLIERID
                WHERE si.SALEID = @ID", conn))
            {
                cmd.Parameters.AddWithValue("@ID", recordID);
                using (var r = cmd.ExecuteReader())
                {
                    if (r.Read())
                    {
                        decimal total     = r.GetDecimal(r.GetOrdinal("TOTALAMOUNT"));
                        decimal disc      = r.GetDecimal(r.GetOrdinal("DISCOUNTAMOUNT"));
                        decimal ret       = r.GetDecimal(r.GetOrdinal("RETURNAMOUNT"));
                        decimal paid      = r.GetDecimal(r.GetOrdinal("PAIDAMOUNT"));
                        decimal net       = total - disc - ret;
                        decimal remaining = net - paid;

                        lblInvoiceInfo.Text =
                            $"العميل: {r["CUSTOMERNAME"]}   |   الشركة: {r["SUPPLIERNAME"]}   |   " +
                            $"التاريخ: {Convert.ToDateTime(r["INVOICEDATE"]):yyyy/MM/dd}   |   " +
                            $"الإجمالي: {AccountingFormatHelper.FormatAmount(total)}   الخصم: {AccountingFormatHelper.FormatAmount(disc)}   المرتجع: {AccountingFormatHelper.FormatAmount(ret)}   " +
                            $"الصافي: {AccountingFormatHelper.FormatAmount(net)}   المدفوع: {AccountingFormatHelper.FormatAmount(paid)}   المتبقي: {AccountingFormatHelper.FormatAmount(remaining)}";

                        lblSummary.Text =
                            $"الإجمالي: {AccountingFormatHelper.FormatAmount(total)}  |  الخصم: {AccountingFormatHelper.FormatAmount(disc)}  |  المرتجع: {AccountingFormatHelper.FormatAmount(ret)}  |  " +
                            $"الصافي: {AccountingFormatHelper.FormatAmount(net)}  |  المدفوع: {AccountingFormatHelper.FormatAmount(paid)}  |  المتبقي: {AccountingFormatHelper.FormatAmount(remaining)}";
                    }
                }
            }

            // تبويب 1 — بنود الفاتورة (أسماء إنجليزية + تعيين عناوين عربية لاحقاً)
            FillGrid(dgvDetails, conn, @"
                SELECT p.PRODUCTNAME,
                       COALESCE(u.UNITNAME,'') AS UNITNAME,
                       sd.QUANTITY,
                       sd.UNITPRICE,
                       sd.TOTALPRICE,
                       COALESCE(sd.UNITCOST,0) AS UNITCOST,
                       CASE
                           WHEN COALESCE(sd.IS_DISCOUNTED,0) = 0 THEN 'عادي'
                           WHEN COALESCE(sd.ADJ_COUNT,1) <= 1    THEN 'مخفض'
                           ELSE 'مخفض ' || CAST(COALESCE(sd.ADJ_COUNT,1) - 1 AS VARCHAR(5))
                       END AS STOCKTYPE,
                       COALESCE(
                           CAST(sd.EXPIRYDATE AS VARCHAR(10)),
                           (SELECT FIRST 1 CAST(COALESCE(f2.EXPIRYDATE, pd2.EXPIRYDATE) AS VARCHAR(10))
                            FROM INVENTORYFIFOLAYERS f2
                            LEFT JOIN PURCHASEDETAILS pd2 ON pd2.PURCHASEDETAILID = f2.REFERENCEDETAILID
                            WHERE f2.PRODUCTID = sd.PRODUCTID
                              AND f2.REFERENCETYPE = 'Purchase'
                            ORDER BY f2.LAYERDATE, f2.LAYERID),
                           ''
                       ) AS EXPIRYDATE
                FROM SALEDETAILS sd
                INNER JOIN PRODUCTS p ON sd.PRODUCTID = p.PRODUCTID
                LEFT  JOIN PRODUCTUNITS u ON sd.UNITID = u.UNITID
                WHERE sd.SALEID = @ID ORDER BY sd.SALEDETAILID");
            RenameColumns(dgvDetails, new[] {
                ("PRODUCTNAME","المنتج"), ("UNITNAME","الوحدة"), ("QUANTITY","الكمية"),
                ("UNITPRICE","السعر"), ("TOTALPRICE","الإجمالي"), ("UNITCOST","التكلفة"),
                ("STOCKTYPE","النوع"), ("EXPIRYDATE","تاريخ الانتهاء")
            });
            // دمج الكمية والوحدة في عمود واحد
            MergeQtyUnit(dgvDetails, "QUANTITY", "UNITNAME");

            // تبويب 2 — سندات القبض
            FillGrid(dgvReceipts, conn, @"
                SELECT pv.VOUCHERNUMBER,
                       pv.VOUCHERDATE,
                       pv.TOTALAMOUNT,
                       COALESCE(pv.PAYMENTMETHOD,'') AS PAYMENTMETHOD,
                       COALESCE(pv.NOTES,'') AS NOTES
                FROM PAYMENTVOUCHERS pv
                INNER JOIN PAYMENTVOUCHERDETAILS pvd ON pvd.VOUCHERID = pv.VOUCHERID
                WHERE pvd.SALEINVOICEID = @ID AND pv.VOUCHERTYPE = 'قبض'
                ORDER BY pv.VOUCHERDATE DESC");
            RenameColumns(dgvReceipts, new[] {
                ("VOUCHERNUMBER","رقم السند"), ("VOUCHERDATE","التاريخ"),
                ("TOTALAMOUNT","المبلغ"), ("PAYMENTMETHOD","طريقة الدفع"), ("NOTES","ملاحظات")
            });

            // تبويب 3 — سندات الخصم
            FillGrid(dgvDiscounts, conn, @"
                SELECT md.VOUCHERNUMBER,
                       md.CREATEDAT,
                       COALESCE(p.PRODUCTNAME,'') AS PRODUCTNAME,
                       md.QTY,
                       COALESCE(md.CUSTOMER_DISCOUNT,0) AS CUSTOMER_DISCOUNT,
                       COALESCE(md.SUPPLIER_DISCOUNT,0) AS SUPPLIER_DISCOUNT,
                       md.AMOUNT,
                       COALESCE(md.NOTES,'') AS NOTES
                FROM MARKETDISCOUNTS md
                LEFT JOIN PRODUCTS p ON md.PRODUCTID = p.PRODUCTID
                WHERE md.SALEID = @ID ORDER BY md.CREATEDAT DESC");
            RenameColumns(dgvDiscounts, new[] {
                ("VOUCHERNUMBER","رقم السند"), ("CREATEDAT","التاريخ"), ("PRODUCTNAME","المنتج"),
                ("QTY","الكمية"), ("CUSTOMER_DISCOUNT","خصم العميل"),
                ("SUPPLIER_DISCOUNT","خصم الشركة"), ("AMOUNT","المبلغ"), ("NOTES","ملاحظات")
            });

            // تبويب 4 — سندات المرتجع مع تفاصيل المنتجات
            FillGrid(dgvReturns, conn, @"
                SELECT sr.RETURNNUMBER,
                       sr.RETURNDATE,
                       sr.TOTALAMOUNT,
                       COALESCE(sr.REASON,'') AS REASON,
                       p.PRODUCTNAME,
                       COALESCE(u.UNITNAME,'') AS UNITNAME,
                       sri.RETURNQUANTITY,
                       sri.UNITPRICE,
                       sri.TOTALPRICE,
                       CASE WHEN COALESCE(sd.IS_DISCOUNTED,0)=1 THEN 'مخفض' ELSE 'عادي' END AS STOCKTYPE
                FROM SALERETURNS sr
                INNER JOIN SALERETURNITEMS sri ON sri.RETURNID = sr.RETURNID
                INNER JOIN PRODUCTS p ON sri.PRODUCTID = p.PRODUCTID
                LEFT  JOIN SALEDETAILS sd ON sri.SALEDETAILID = sd.SALEDETAILID
                LEFT  JOIN PRODUCTUNITS u ON sd.UNITID = u.UNITID
                WHERE sr.SALEID = @ID
                ORDER BY sr.RETURNDATE DESC, sri.RETURNITEMID");
            RenameColumns(dgvReturns, new[] {
                ("RETURNNUMBER","رقم المرتجع"), ("RETURNDATE","التاريخ"),
                ("TOTALAMOUNT","إجمالي المرتجع"), ("REASON","السبب"),
                ("PRODUCTNAME","المنتج"), ("UNITNAME","الوحدة"),
                ("RETURNQUANTITY","الكمية"), ("UNITPRICE","السعر"),
                ("TOTALPRICE","الإجمالي"), ("STOCKTYPE","النوع")
            });

            UpdateTabCount(tabReceipts,  "💵 سندات القبض",   dgvReceipts.RowCount);
            UpdateTabCount(tabDiscounts, "🏷️ سندات الخصم",   dgvDiscounts.RowCount);
            UpdateTabCount(tabReturns,   "↩️ سندات المرتجع", dgvReturns.RowCount);

            FormatMoney(dgvDetails,   "السعر", "الإجمالي", "التكلفة");
            FormatMoney(dgvReceipts,  "المبلغ");
            FormatMoney(dgvDiscounts, "خصم العميل", "خصم الشركة", "المبلغ");
            FormatMoney(dgvReturns, "إجمالي المرتجع", "السعر", "الإجمالي");
        }

        private void LoadPurchaseDetails(FbConnection conn)
        {
            using (var cmd = new FbCommand(@"
                SELECT pi.INVOICENUMBER, pi.INVOICEDATE,
                       COALESCE(s.SUPPLIERNAME,'') AS SUPPLIERNAME,
                       pi.TOTALAMOUNT, pi.PAIDAMOUNT,
                       (pi.TOTALAMOUNT - pi.PAIDAMOUNT) AS REMAININGAMOUNT,
                       COALESCE(pi.PAYMENTTYPE,'') AS PAYMENTTYPE
                FROM PURCHASEINVOICES pi
                LEFT JOIN SUPPLIERS s ON pi.SUPPLIERID = s.SUPPLIERID
                WHERE pi.PURCHASEID = @ID", conn))
            {
                cmd.Parameters.AddWithValue("@ID", recordID);
                using (var r = cmd.ExecuteReader())
                {
                    if (r.Read())
                    {
                        decimal total = r.GetDecimal(r.GetOrdinal("TOTALAMOUNT"));
                        decimal paid  = r.GetDecimal(r.GetOrdinal("PAIDAMOUNT"));
                        lblInvoiceInfo.Text =
                            $"الشركة: {r["SUPPLIERNAME"]}   |   التاريخ: {Convert.ToDateTime(r["INVOICEDATE"]):yyyy/MM/dd}   |   " +
                            $"الإجمالي: {total:N2}   المدفوع: {paid:N2}   المتبقي: {total-paid:N2}";
                        lblSummary.Text = lblInvoiceInfo.Text;
                    }
                }
            }

            FillGrid(dgvDetails, conn, @"
                SELECT p.PRODUCTNAME,
                       COALESCE(u.UNITNAME,'') AS UNITNAME,
                       pd.QUANTITY, pd.UNITPRICE, pd.TOTALPRICE
                FROM PURCHASEDETAILS pd
                INNER JOIN PRODUCTS p ON pd.PRODUCTID = p.PRODUCTID
                LEFT  JOIN PRODUCTUNITS u ON pd.UNITID = u.UNITID
                WHERE pd.PURCHASEID = @ID");
            RenameColumns(dgvDetails, new[] {
                ("PRODUCTNAME","المنتج"), ("UNITNAME","الوحدة"), ("QUANTITY","الكمية"),
                ("UNITPRICE","السعر"), ("TOTALPRICE","الإجمالي")
            });
            MergeQtyUnit(dgvDetails, "QUANTITY", "UNITNAME");

            tabReceipts.Text  = "💵 سندات الصرف";
            tabDiscounts.Text = "🏷️ مرتجعات الشراء";
            tabReturns.Parent = null;

            FillGrid(dgvReceipts, conn, @"
                SELECT pv.VOUCHERNUMBER, pv.VOUCHERDATE,
                       pv.TOTALAMOUNT, COALESCE(pv.PAYMENTMETHOD,'') AS PAYMENTMETHOD
                FROM PAYMENTVOUCHERS pv
                INNER JOIN PAYMENTVOUCHERDETAILS pvd ON pvd.VOUCHERID = pv.VOUCHERID
                WHERE pvd.PURCHASEINVOICEID = @ID AND pv.VOUCHERTYPE = 'صرف'
                ORDER BY pv.VOUCHERDATE DESC");
            RenameColumns(dgvReceipts, new[] {
                ("VOUCHERNUMBER","رقم السند"), ("VOUCHERDATE","التاريخ"),
                ("TOTALAMOUNT","المبلغ"), ("PAYMENTMETHOD","طريقة الدفع")
            });

            FillGrid(dgvDiscounts, conn, @"
                SELECT pr.RETURNNUMBER, pr.RETURNDATE,
                       pr.TOTALRETURNAMOUNT, COALESCE(pr.RETURNREASON,'') AS RETURNREASON
                FROM PURCHASERETURNS pr WHERE pr.PURCHASEID = @ID ORDER BY pr.RETURNDATE DESC");
            RenameColumns(dgvDiscounts, new[] {
                ("RETURNNUMBER","رقم المرتجع"), ("RETURNDATE","التاريخ"),
                ("TOTALRETURNAMOUNT","القيمة"), ("RETURNREASON","السبب")
            });

            FormatMoney(dgvDetails,   "السعر", "الإجمالي");
            FormatMoney(dgvReceipts,  "المبلغ");
            FormatMoney(dgvDiscounts, "القيمة");
        }

        private void LoadVoucherDetails(FbConnection conn)
        {
            using (var cmd = new FbCommand(@"
                SELECT pv.VOUCHERNUMBER, pv.VOUCHERDATE, pv.VOUCHERTYPE,
                       COALESCE(pv.PARTYNAME,'') AS PARTYNAME,
                       pv.TOTALAMOUNT, COALESCE(pv.PAYMENTMETHOD,'') AS PAYMENTMETHOD,
                       COALESCE(pv.NOTES,'') AS NOTES
                FROM PAYMENTVOUCHERS pv WHERE pv.VOUCHERID = @ID", conn))
            {
                cmd.Parameters.AddWithValue("@ID", recordID);
                using (var r = cmd.ExecuteReader())
                {
                    if (r.Read())
                    {
                        lblInvoiceInfo.Text =
                            $"الطرف: {r["PARTYNAME"]}   |   التاريخ: {Convert.ToDateTime(r["VOUCHERDATE"]):yyyy/MM/dd}   |   " +
                            $"المبلغ: {r.GetDecimal(r.GetOrdinal("TOTALAMOUNT")):N2}   |   طريقة الدفع: {r["PAYMENTMETHOD"]}";
                        lblSummary.Text = lblInvoiceInfo.Text;
                    }
                }
            }

            FillGrid(dgvDetails, conn, @"
                SELECT pvd.INVOICENUMBER,
                       pvd.INVOICETOTALAMOUNT,
                       pvd.PREVIOUSPAIDAMOUNT,
                       pvd.PAIDAMOUNT,
                       pvd.REMAININGAMOUNT
                FROM PAYMENTVOUCHERDETAILS pvd WHERE pvd.VOUCHERID = @ID");
            RenameColumns(dgvDetails, new[] {
                ("INVOICENUMBER","رقم الفاتورة"), ("INVOICETOTALAMOUNT","إجمالي الفاتورة"),
                ("PREVIOUSPAIDAMOUNT","مدفوع سابقاً"), ("PAIDAMOUNT","المدفوع الآن"),
                ("REMAININGAMOUNT","المتبقي")
            });

            tabReceipts.Parent  = null;
            tabDiscounts.Parent = null;
            tabReturns.Parent   = null;

            FormatMoney(dgvDetails, "إجمالي الفاتورة", "مدفوع سابقاً", "المدفوع الآن", "المتبقي");
        }

        private void FillGrid(DataGridView dgv, FbConnection conn, string sql)
        {
            var adapter = new FbDataAdapter(sql, conn);
            adapter.SelectCommand.Parameters.AddWithValue("@ID", recordID);
            var dt = new DataTable();
            adapter.Fill(dt);
            dgv.DataSource = dt;
        }

        private void RenameColumns(DataGridView dgv, (string eng, string ar)[] map)
        {
            foreach (var (eng, ar) in map)
                if (dgv.Columns.Contains(eng))
                    dgv.Columns[eng].HeaderText = ar;
        }

        /// <summary>يدمج عمود الكمية والوحدة في عمود واحد: "2 كرتون + 3 باكت + 1 قطعة"</summary>
        private void MergeQtyUnit(DataGridView dgv, string qtyCol, string unitCol)
        {
            if (!dgv.Columns.Contains(qtyCol)) return;
            if (dgv.Columns.Contains(unitCol)) dgv.Columns[unitCol].Visible = false;
            dgv.Columns[qtyCol].HeaderText = "الكمية";
            dgv.Columns[qtyCol].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            // cache وحدات المنتجات
            var cache = new Dictionary<int, List<(string, decimal)>>();

            foreach (DataGridViewRow row in dgv.Rows)
            {
                try
                {
                    if (row.Cells[qtyCol].Value == null || row.Cells[qtyCol].Value == DBNull.Value) continue;
                    decimal qty = Convert.ToDecimal(row.Cells[qtyCol].Value);

                    // محاولة جلب PRODUCTID
                    int pid = 0;
                    foreach (DataGridViewColumn col in dgv.Columns)
                        if (col.Name.ToUpperInvariant().Contains("PRODUCTID") && row.Cells[col.Name].Value != null)
                        { int.TryParse(row.Cells[col.Name].Value.ToString(), out pid); break; }

                    if (pid > 0)
                    {
                        if (!cache.ContainsKey(pid))
                            cache[pid] = GridHelper.GetProductUnits(pid);
                        row.Cells[qtyCol].Value = GridHelper.BuildSmartQty(qty, cache[pid]);
                    }
                    else
                    {
                        string unit = dgv.Columns.Contains(unitCol) && row.Cells[unitCol].Value != null
                            ? row.Cells[unitCol].Value.ToString() : "";
                        row.Cells[qtyCol].Value = $"{AccountingFormatHelper.FormatAmount(qty)} {unit}".Trim();
                    }
                }
                catch { }
            }
        }

        private void FormatMoney(DataGridView dgv, params string[] cols)
        {
            foreach (string col in cols)
                if (dgv.Columns.Contains(col))
                {
                    dgv.Columns[col].DefaultCellStyle.Format    = "N2";
                    dgv.Columns[col].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                }
        }

        private void UpdateTabCount(TabPage tab, string baseText, int count)
        {
            tab.Text = count > 0 ? $"{baseText} ({count})" : baseText;
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            try
            {
                if (recordType == "مبيعات")       new InvoicePrinter().PrintSaleInvoice(recordID);
                else if (recordType == "مشتريات") new InvoicePrinter().PrintPurchaseInvoice(recordID);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في الطباعة: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClose_Click(object sender, EventArgs e) => this.Close();

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.Escape) { this.Close(); return true; }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        // backward compat
        private static object GetReaderValue(System.Data.IDataRecord r, string name)
        {
            try { return r[name] ?? DBNull.Value; }
            catch { try { return r[name.ToUpperInvariant()] ?? DBNull.Value; } catch { return DBNull.Value; } }
        }
        private void FormatDetailsGrid() { }
    }
}
