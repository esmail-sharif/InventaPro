using System;
using System.Data;
using System.Windows.Forms;
using FirebirdSql.Data.FirebirdClient;
using InventaPro.BLL;
using InventaPro.DAL;
using InventaPro.Helpers;

namespace InventaPro.Forms
{
    public partial class ReportsForm : Form
    {
        private ProductBLL productBLL = new ProductBLL();
        private SaleBLL saleBLL = new SaleBLL();
        private PurchaseBLL purchaseBLL = new PurchaseBLL();
        private DataTable currentReport = null;
        private DataTable _fullReport = null; // النسخة الكاملة للبحث المحلي
        private string lastReportKey = null;

        public ReportsForm()
        {
            InitializeComponent();
        }

        private void ReportsForm_Load(object sender, EventArgs e)
        {
            dtpFrom.Value = DateTime.Now.AddMonths(-1);
            dtpTo.Value = DateTime.Now;
            dgvReport.DataError += (s, ev) => { ev.ThrowException = false; };
        }

        private void btnPricingHistory_Click(object sender, EventArgs e)
        {
            try
            {
                lastReportKey = "pricingHistory";
                ValidateReportDates();
                currentReport = ReportHelper.GetPricingHistoryReport(dtpFrom.Value, dtpTo.Value);
                if (currentReport != null && currentReport.Rows.Count > 0)
                {
                    dgvReport.DataSource = null;
                    BindReport(currentReport);
                    UIHelper.ApplyAlternatingColors(dgvReport);
                    SetArabicHeadersPricingHistory(currentReport);
                    lblReportTitle.Text = $"سجل أسعار البيع — من {dtpFrom.Value:yyyy-MM-dd} إلى {dtpTo.Value:yyyy-MM-dd}";
                    UIHelper.ShowSuccess($"تم تحميل {currentReport.Rows.Count} سجل");
                }
                else
                {
                    UIHelper.ShowWarning("لا توجد إدخالات في سجل الأسعار ضمن الفترة المحددة");
                }
            }
            catch (Exception ex)
            {
                UIHelper.ShowError($"خطأ: {ex.Message}");
            }
        }

        private void btnSupplierPaymentProfit_Click(object sender, EventArgs e)
        {
            try
            {
                lastReportKey = "supplierPaymentProfit";
                ValidateReportDates();
                currentReport = ReportHelper.GetSupplierPaymentProfitReport(dtpFrom.Value, dtpTo.Value);
                if (currentReport != null && currentReport.Rows.Count > 0)
                {
                    BindReport(currentReport);
                    UIHelper.ApplyAlternatingColors(dgvReport);
                    SetArabicHeadersSupplierPaymentProfit(currentReport);
                    decimal totalProfit = 0;
                    if (currentReport.Columns.Contains("PROFITAMOUNT_AR"))
                        foreach (DataRow row in currentReport.Rows)
                            totalProfit += Convert.ToDecimal(row["PROFITAMOUNT_AR"] ?? 0);
                    lblReportTitle.Text = $"تقرير إيرادات إضافية من دفعات الشركات (عمولات/خصم) - الإجمالي: {totalProfit:N2} ريال";
                    UIHelper.ShowSuccess($"تم تحميل {currentReport.Rows.Count} سجل");
                }
                else
                    UIHelper.ShowWarning("لا توجد بيانات في الفترة المحددة");
            }
            catch (Exception ex)
            {
                UIHelper.ShowError($"خطأ: {ex.Message}");
            }
        }
        
        private void btnMarketDiscounts_Click(object sender, EventArgs e)
        {
            try
            {
                lastReportKey = "marketDiscounts";
                ValidateReportDates();
                currentReport = ReportHelper.GetMarketDiscountsReport(dtpFrom.Value, dtpTo.Value);
                if (currentReport != null && currentReport.Rows.Count > 0)
                {
                    BindReport(currentReport);
                    UIHelper.ApplyAlternatingColors(dgvReport);
                    SetArabicHeadersMarketDiscounts(currentReport);
                    decimal total = 0;
                    if (currentReport.Columns.Contains("AMOUNT_AR"))
                        foreach (DataRow row in currentReport.Rows)
                            total += Convert.ToDecimal(row["AMOUNT_AR"] ?? 0);
                    lblReportTitle.Text = $"تقرير خصومات السوق - الإجمالي: {total:N2} ريال";
                    UIHelper.ShowSuccess($"تم تحميل {currentReport.Rows.Count} سجل");
                }
                else
                {
                    UIHelper.ShowWarning("لا توجد بيانات في الفترة المحددة");
                }
            }
            catch (Exception ex)
            {
                UIHelper.ShowError($"خطأ: {ex.Message}");
            }
        }

        private void btnSaleReturnsReport_Click(object sender, EventArgs e)
        {
            try
            {
                lastReportKey = "saleReturns";
                ValidateReportDates();
                string search = txtSearch.Text.Trim();
                currentReport = ReportHelper.GetSaleReturnsReport(dtpFrom.Value, dtpTo.Value, search);
                
                if (currentReport != null)
                {
                    BindReport(currentReport);
                    UIHelper.ApplyAlternatingColors(dgvReport);
                    SetArabicHeadersSaleReturns(currentReport);
                    
                    decimal totalQty = 0;
                    decimal totalAmount = 0;
                    if (currentReport.Columns.Contains("QUANTITY_AR"))
                        foreach (DataRow row in currentReport.Rows) totalQty += Convert.ToDecimal(row["QUANTITY_AR"] ?? 0);
                    if (currentReport.Columns.Contains("TOTALPRICE_AR"))
                        foreach (DataRow row in currentReport.Rows) totalAmount += Convert.ToDecimal(row["TOTALPRICE_AR"] ?? 0);

                    lblReportTitle.Text = $"تقرير مرتجع المبيعات - إجمالي الكمية: {totalQty:N2} | إجمالي القيمة: {totalAmount:N2} ريال";
                    UIHelper.ShowSuccess($"تم تحميل {currentReport.Rows.Count} سجل");
                }
            }
            catch (Exception ex)
            {
                UIHelper.ShowError($"خطأ: {ex.Message}");
            }
        }

        private void SetArabicHeadersSaleReturns(DataTable dt)
        {
            if (dgvReport.Columns.Contains("RETURNNUMBER_AR")) dgvReport.Columns["RETURNNUMBER_AR"].HeaderText = "رقم المرتجع";
            if (dgvReport.Columns.Contains("RETURNDATE_AR")) dgvReport.Columns["RETURNDATE_AR"].HeaderText = "تاريخ المرتجع";
            if (dgvReport.Columns.Contains("CUSTOMERNAME_AR")) dgvReport.Columns["CUSTOMERNAME_AR"].HeaderText = "العميل";
            if (dgvReport.Columns.Contains("SALEINVOICENUMBER_AR")) dgvReport.Columns["SALEINVOICENUMBER_AR"].HeaderText = "رقم الفاتورة";
            if (dgvReport.Columns.Contains("SUPPLIERNAME_AR")) dgvReport.Columns["SUPPLIERNAME_AR"].HeaderText = "الشركة";
            if (dgvReport.Columns.Contains("PRODUCTNAME_AR")) dgvReport.Columns["PRODUCTNAME_AR"].HeaderText = "المنتج";
            if (dgvReport.Columns.Contains("QUANTITY_AR")) dgvReport.Columns["QUANTITY_AR"].HeaderText = "الكمية";
            if (dgvReport.Columns.Contains("UNITPRICE_AR")) dgvReport.Columns["UNITPRICE_AR"].HeaderText = "سعر الوحدة";
            if (dgvReport.Columns.Contains("TOTALPRICE_AR")) dgvReport.Columns["TOTALPRICE_AR"].HeaderText = "الإجمالي";
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            ApplyLocalSearch(txtSearch.Text.Trim());
        }

        /// <summary>
        /// فلترة محلية على البيانات المحملة بدون إعادة استعلام
        /// </summary>
        private void ApplyLocalSearch(string term)
        {
            if (_fullReport == null) return;

            if (string.IsNullOrEmpty(term))
            {
                currentReport = _fullReport;
                dgvReport.DataSource = _fullReport;
                return;
            }

            // بناء شرط RowFilter على جميع أعمدة النص
            var conditions = new System.Collections.Generic.List<string>();
            foreach (DataColumn col in _fullReport.Columns)
            {
                if (col.DataType == typeof(string))
                    conditions.Add($"[{col.ColumnName}] LIKE '%{term.Replace("'", "''")}%'");
            }

            if (conditions.Count == 0) return;

            try
            {
                var view = _fullReport.DefaultView;
                view.RowFilter = string.Join(" OR ", conditions);
                currentReport = view.ToTable();
                dgvReport.DataSource = currentReport;
            }
            catch { /* تجاهل أخطاء RowFilter */ }
        }

        /// <summary>
        /// تعيين التقرير وحفظ نسخة كاملة للبحث المحلي
        /// </summary>
        private void BindReport(DataTable dt)
        {
            _fullReport = dt;
            currentReport = dt;
            dgvReport.DataSource = dt;
            GridHelper.FullFormat(dgvReport);
            // إعادة تطبيق البحث إن كان هناك نص
            if (!string.IsNullOrEmpty(txtSearch.Text.Trim()))
                ApplyLocalSearch(txtSearch.Text.Trim());
        }

        private void btnArchivedBatches_Click(object sender, EventArgs e)
        {
            try
            {
                lastReportKey = "archivedBatches";
                currentReport = ReportHelper.GetArchivedBatchesReport(true);
                if (currentReport != null && currentReport.Rows.Count > 0)
                {
                    BindReport(currentReport);
                    UIHelper.ApplyAlternatingColors(dgvReport);
                    SetArabicHeadersArchivedBatches(currentReport);
                    int archivedCount = 0;
                    foreach (DataRow row in currentReport.Rows)
                        if (row.Table.Columns.Contains("ISARCHIVED_AR") && Convert.ToInt16(row["ISARCHIVED_AR"] ?? 0) == 1)
                            archivedCount++;
                    lblReportTitle.Text = $"تقرير الدفعات — مؤرشفة: {archivedCount} | نشطة: {currentReport.Rows.Count - archivedCount}";
                    UIHelper.ShowSuccess($"تم تحميل {currentReport.Rows.Count} دفعة");
                }
                else
                {
                    UIHelper.ShowWarning("لا توجد دفعات");
                }
            }
            catch (Exception ex)
            {
                UIHelper.ShowError($"خطأ: {ex.Message}");
            }
        }

        private void SetArabicHeadersArchivedBatches(DataTable dt)
        {
            if (dt.Columns.Contains("LAYERID_AR")) dgvReport.Columns["LAYERID_AR"].HeaderText = "رقم الطبقة";
            if (dt.Columns.Contains("PRODUCTNAME_AR")) dgvReport.Columns["PRODUCTNAME_AR"].HeaderText = "المنتج";
            if (dt.Columns.Contains("LAYERDATE_AR"))
            {
                dgvReport.Columns["LAYERDATE_AR"].HeaderText = "تاريخ الدفعة";
                dgvReport.Columns["LAYERDATE_AR"].DefaultCellStyle.Format = "yyyy-MM-dd";
            }
            if (dt.Columns.Contains("QUANTITY_AR")) dgvReport.Columns["QUANTITY_AR"].HeaderText = "الكمية الأصلية";
            if (dt.Columns.Contains("REMAININGQTY_AR")) dgvReport.Columns["REMAININGQTY_AR"].HeaderText = "المتبقي";
            if (dt.Columns.Contains("UNITCOST_AR")) dgvReport.Columns["UNITCOST_AR"].HeaderText = "تكلفة الوحدة";
            if (dt.Columns.Contains("ISARCHIVED_AR")) dgvReport.Columns["ISARCHIVED_AR"].HeaderText = "مؤرشف";
            if (dt.Columns.Contains("ISDISCOUNTED_AR")) dgvReport.Columns["ISDISCOUNTED_AR"].HeaderText = "مخفض";
            if (dt.Columns.Contains("LAYERTYPE_AR")) dgvReport.Columns["LAYERTYPE_AR"].HeaderText = "نوع الدفعة";
        }

        private void btnRebateSummarySupplier_Click(object sender, EventArgs e)
        {
            try
            {
                ValidateReportDates();
                currentReport = ReportHelper.GetBatchRebateSummaryBySupplier(dtpFrom.Value, dtpTo.Value);
                if (currentReport != null && currentReport.Rows.Count > 0)
                {
                    BindReport(currentReport);
                    UIHelper.ApplyAlternatingColors(dgvReport);
                    if (currentReport.Columns.Contains("SUPPLIERNAME_AR")) dgvReport.Columns["SUPPLIERNAME_AR"].HeaderText = "الشركة";
                    if (currentReport.Columns.Contains("PRODUCTNAME_AR")) dgvReport.Columns["PRODUCTNAME_AR"].HeaderText = "المنتج";
                    if (currentReport.Columns.Contains("VOUCHERID_AR")) dgvReport.Columns["VOUCHERID_AR"].HeaderText = "رقم سند الخصم";
                    if (currentReport.Columns.Contains("CREATEDAT_AR"))
                    {
                        dgvReport.Columns["CREATEDAT_AR"].HeaderText = "التاريخ";
                        dgvReport.Columns["CREATEDAT_AR"].DefaultCellStyle.Format = "yyyy-MM-dd";
                    }
                    if (currentReport.Columns.Contains("QUANTITY_AR")) dgvReport.Columns["QUANTITY_AR"].HeaderText = "العدد";
                    if (currentReport.Columns.Contains("INVENTORY_IMPACT_AR")) dgvReport.Columns["INVENTORY_IMPACT_AR"].HeaderText = "تأثير المخزون";
                    if (currentReport.Columns.Contains("COGS_IMPACT_AR")) dgvReport.Columns["COGS_IMPACT_AR"].HeaderText = "تأثير تكلفة المبيعات";
                    decimal totalInv = 0, totalCogs = 0;
                    foreach (System.Data.DataRow r in currentReport.Rows)
                    {
                        totalInv += Convert.ToDecimal(r["INVENTORY_IMPACT_AR"] ?? 0);
                        totalCogs += Convert.ToDecimal(r["COGS_IMPACT_AR"] ?? 0);
                    }
                    lblReportTitle.Text = $"ملخص البونصة (حسب الشركة) — تأثير المخزون: {totalInv:N2} | تأثير تكلفة المبيعات: {totalCogs:N2}";
                    UIHelper.ShowSuccess($"تم تحميل {currentReport.Rows.Count} سجل");
                    lastReportKey = "rebateSummarySupplier";
                }
                else UIHelper.ShowWarning("لا توجد بيانات في الفترة المحددة");
            }
            catch (Exception ex) { UIHelper.ShowError($"خطأ: {ex.Message}"); }
        }

        private void btnRebateSummaryProduct_Click(object sender, EventArgs e)
        {
            try
            {
                ValidateReportDates();
                currentReport = ReportHelper.GetBatchRebateSummaryByProduct(dtpFrom.Value, dtpTo.Value);
                if (currentReport != null && currentReport.Rows.Count > 0)
                {
                    BindReport(currentReport);
                    UIHelper.ApplyAlternatingColors(dgvReport);
                    if (currentReport.Columns.Contains("PRODUCTNAME_AR")) dgvReport.Columns["PRODUCTNAME_AR"].HeaderText = "المنتج";
                    if (currentReport.Columns.Contains("ADJCOUNT_AR")) dgvReport.Columns["ADJCOUNT_AR"].HeaderText = "عدد التعديلات";
                    if (currentReport.Columns.Contains("INVENTORY_IMPACT_AR")) dgvReport.Columns["INVENTORY_IMPACT_AR"].HeaderText = "تأثير المخزون";
                    if (currentReport.Columns.Contains("COGS_IMPACT_AR")) dgvReport.Columns["COGS_IMPACT_AR"].HeaderText = "تأثير تكلفة المبيعات";
                    decimal totalInv = 0, totalCogs = 0;
                    foreach (System.Data.DataRow r in currentReport.Rows)
                    {
                        totalInv += Convert.ToDecimal(r["INVENTORY_IMPACT_AR"] ?? 0);
                        totalCogs += Convert.ToDecimal(r["COGS_IMPACT_AR"] ?? 0);
                    }
                    lblReportTitle.Text = $"ملخص البونصة (حسب المنتج) — تأثير المخزون: {totalInv:N2} | تأثير تكلفة المبيعات: {totalCogs:N2}";
                    UIHelper.ShowSuccess($"تم تحميل {currentReport.Rows.Count} صف تجميعي");
                    lastReportKey = "rebateSummaryProduct";
                }
                else UIHelper.ShowWarning("لا توجد بيانات في الفترة المحددة");
            }
            catch (Exception ex) { UIHelper.ShowError($"خطأ: {ex.Message}"); }
        }
        private void btnOwnerDraw_Click(object sender, EventArgs e)
        {
            try
            {
                lastReportKey = "ownerDraw";
                ValidateReportDates();
                currentReport = ReportHelper.GetOwnerDrawSummaryReport(dtpFrom.Value, dtpTo.Value);
                if (currentReport != null && currentReport.Rows.Count > 0)
                {
                    BindReport(currentReport);
                    UIHelper.ApplyAlternatingColors(dgvReport);
                    SetArabicHeadersOwnerDraw(currentReport);
                    decimal net = 0, draw = 0, rem = 0;
                    if (currentReport.Columns.Contains("NET_PROFIT_AR"))
                        net = Convert.ToDecimal(currentReport.Rows[0]["NET_PROFIT_AR"] ?? 0);
                    if (currentReport.Columns.Contains("TOTAL_DRAWINGS_AR"))
                        draw = Convert.ToDecimal(currentReport.Rows[0]["TOTAL_DRAWINGS_AR"] ?? 0);
                    if (currentReport.Columns.Contains("REMAINING_AR"))
                        rem = Convert.ToDecimal(currentReport.Rows[0]["REMAINING_AR"] ?? 0);
                    lblReportTitle.Text = $"Owner Draw — الربح الصافي: {net:N2} | المسحوبات: {draw:N2} | المتبقي: {rem:N2}";
                    UIHelper.ShowSuccess("تم حساب الملخص");
                }
                else
                {
                    UIHelper.ShowWarning("لا توجد بيانات ضمن الفترة المحددة");
                }
            }
            catch (Exception ex)
            {
                UIHelper.ShowError($"خطأ: {ex.Message}");
            }
        }

        private void SetArabicHeadersOwnerDraw(DataTable dt)
        {
            if (dgvReport.Columns.Contains("NET_PROFIT_AR")) dgvReport.Columns["NET_PROFIT_AR"].HeaderText = "الربح الصافي";
            if (dgvReport.Columns.Contains("TOTAL_DRAWINGS_AR")) dgvReport.Columns["TOTAL_DRAWINGS_AR"].HeaderText = "إجمالي المسحوبات";
            if (dgvReport.Columns.Contains("REMAINING_AR")) dgvReport.Columns["REMAINING_AR"].HeaderText = "المتبقي";
        }

        private void btnSupplierDiscountBySupplier_Click(object sender, EventArgs e)
        {
            try
            {
                lastReportKey = "supplierDiscountSupplier";
                ValidateReportDates();
                currentReport = ReportHelper.GetSupplierDiscountSummaryBySupplier(dtpFrom.Value, dtpTo.Value);
                if (currentReport != null && currentReport.Rows.Count > 0)
                {
                    BindReport(currentReport);
                    UIHelper.ApplyAlternatingColors(dgvReport);
                    SetArabicHeadersSupplierDiscountSummary(currentReport, "supplier");
                    decimal total = 0;
                    if (currentReport.Columns.Contains("SUPPLIER_DISCOUNT_AR"))
                        foreach (DataRow r in currentReport.Rows) total += Convert.ToDecimal(r["SUPPLIER_DISCOUNT_AR"] ?? 0);
                    lblReportTitle.Text = $"ملخص خصم الشركات (حسب الشركة) — إجمالي خصم الشركة: {total:N2}";
                    UIHelper.ShowSuccess($"تم تحميل {currentReport.Rows.Count} صف تجميعي");
                }
                else UIHelper.ShowWarning("لا توجد بيانات في الفترة المحددة");
            }
            catch (Exception ex) { UIHelper.ShowError($"خطأ: {ex.Message}"); }
        }

        private void btnSupplierDiscountByCustomer_Click(object sender, EventArgs e)
        {
            try
            {
                lastReportKey = "supplierDiscountCustomer";
                ValidateReportDates();
                currentReport = ReportHelper.GetSupplierDiscountSummaryByCustomer(dtpFrom.Value, dtpTo.Value);
                if (currentReport != null && currentReport.Rows.Count > 0)
                {
                    BindReport(currentReport);
                    UIHelper.ApplyAlternatingColors(dgvReport);
                    SetArabicHeadersSupplierDiscountSummary(currentReport, "customer");
                    decimal total = 0;
                    if (currentReport.Columns.Contains("CUSTOMER_DISCOUNT_AR"))
                        foreach (DataRow r in currentReport.Rows) total += Convert.ToDecimal(r["CUSTOMER_DISCOUNT_AR"] ?? 0);
                    lblReportTitle.Text = $"ملخص خصم الشركات (حسب العميل) — إجمالي خصم العميل: {total:N2}";
                    UIHelper.ShowSuccess($"تم تحميل {currentReport.Rows.Count} صف تجميعي");
                }
                else UIHelper.ShowWarning("لا توجد بيانات في الفترة المحددة");
            }
            catch (Exception ex) { UIHelper.ShowError($"خطأ: {ex.Message}"); }
        }

        private void btnSupplierDiscountByProduct_Click(object sender, EventArgs e)
        {
            try
            {
                lastReportKey = "supplierDiscountProduct";
                ValidateReportDates();
                currentReport = ReportHelper.GetSupplierDiscountSummaryByProduct(dtpFrom.Value, dtpTo.Value);
                if (currentReport != null && currentReport.Rows.Count > 0)
                {
                    BindReport(currentReport);
                    UIHelper.ApplyAlternatingColors(dgvReport);
                    SetArabicHeadersSupplierDiscountSummary(currentReport, "product");
                    decimal total = 0;
                    if (currentReport.Columns.Contains("SUPPLIER_DISCOUNT_AR"))
                        foreach (DataRow r in currentReport.Rows) total += Convert.ToDecimal(r["SUPPLIER_DISCOUNT_AR"] ?? 0);
                    lblReportTitle.Text = $"ملخص خصم الشركات (حسب المنتج) — إجمالي خصم الشركة: {total:N2}";
                    UIHelper.ShowSuccess($"تم تحميل {currentReport.Rows.Count} صف تجميعي");
                }
                else UIHelper.ShowWarning("لا توجد بيانات في الفترة المحددة");
            }
            catch (Exception ex) { UIHelper.ShowError($"خطأ: {ex.Message}"); }
        }

        private void btnDetailedSupplierDiscounts_Click(object sender, EventArgs e)
        {
            try
            {
                lastReportKey = "detailedSupplierDiscounts";
                ValidateReportDates();
                string search = txtSearch.Text.Trim();
                currentReport = ReportHelper.GetSupplierDiscountsReport(dtpFrom.Value, dtpTo.Value, search);
                
                if (currentReport != null)
                {
                    BindReport(currentReport);
                    UIHelper.ApplyAlternatingColors(dgvReport);
                    SetArabicHeadersDetailedSupplierDiscounts(currentReport);
                    
                    decimal totalAmount = 0;
                    if (currentReport.Columns.Contains("TOTAL_AMOUNT_AR"))
                        foreach (DataRow row in currentReport.Rows) totalAmount += Convert.ToDecimal(row["TOTAL_AMOUNT_AR"] ?? 0);

                    lblReportTitle.Text = $"تقرير خصومات الشركات التفصيلي - إجمالي المبالغ: {totalAmount:N2} ريال";
                    UIHelper.ShowSuccess($"تم تحميل {currentReport.Rows.Count} سجل");
                }
            }
            catch (Exception ex)
            {
                UIHelper.ShowError($"خطأ: {ex.Message}");
            }
        }

        private void SetArabicHeadersDetailedSupplierDiscounts(DataTable dt)
        {
            if (dgvReport.Columns.Contains("VOUCHERNUMBER_AR")) dgvReport.Columns["VOUCHERNUMBER_AR"].HeaderText = "رقم السند";
            if (dgvReport.Columns.Contains("CREATEDAT_AR")) dgvReport.Columns["CREATEDAT_AR"].HeaderText = "التاريخ";
            if (dgvReport.Columns.Contains("SUPPLIERNAME_AR")) dgvReport.Columns["SUPPLIERNAME_AR"].HeaderText = "الشركة";
            if (dgvReport.Columns.Contains("PRODUCTNAME_AR")) dgvReport.Columns["PRODUCTNAME_AR"].HeaderText = "المنتج";
            if (dgvReport.Columns.Contains("QTY_AR")) dgvReport.Columns["QTY_AR"].HeaderText = "الكمية";
            if (dgvReport.Columns.Contains("SUPPLIER_DISCOUNT_AR")) dgvReport.Columns["SUPPLIER_DISCOUNT_AR"].HeaderText = "خصم الشركة (للوحدة)";
            if (dgvReport.Columns.Contains("TOTAL_AMOUNT_AR")) dgvReport.Columns["TOTAL_AMOUNT_AR"].HeaderText = "إجمالي الخصم";
            if (dgvReport.Columns.Contains("CUSTOMERNAME_AR")) dgvReport.Columns["CUSTOMERNAME_AR"].HeaderText = "العميل";
        }

        private void SetArabicHeadersSupplierDiscountSummary(DataTable dt, string mode)
        {
            if (mode == "supplier" && dt.Columns.Contains("SUPPLIERNAME_AR"))
                dgvReport.Columns["SUPPLIERNAME_AR"].HeaderText = "الشركة";
            if (mode == "customer" && dt.Columns.Contains("CUSTOMERNAME_AR"))
                dgvReport.Columns["CUSTOMERNAME_AR"].HeaderText = "العميل";
            if (mode == "product" && dt.Columns.Contains("PRODUCTNAME_AR"))
                dgvReport.Columns["PRODUCTNAME_AR"].HeaderText = "المنتج";
            if (dt.Columns.Contains("RECORDCOUNT_AR"))
                dgvReport.Columns["RECORDCOUNT_AR"].HeaderText = "عدد السجلات";
            if (dt.Columns.Contains("SUPPLIER_DISCOUNT_AR"))
                dgvReport.Columns["SUPPLIER_DISCOUNT_AR"].HeaderText = "خصم الشركة";
            if (dt.Columns.Contains("CUSTOMER_DISCOUNT_AR"))
                dgvReport.Columns["CUSTOMER_DISCOUNT_AR"].HeaderText = "خصم العميل";
            if (dt.Columns.Contains("AMOUNT_AR"))
                dgvReport.Columns["AMOUNT_AR"].HeaderText = "المبلغ الإجمالي";
        }

        private void btnMarketDiscountsManage_Click(object sender, EventArgs e)
        {
            using (var f = new MarketDiscountForm())
                f.ShowDialog(this);
        }

        private void btnDiscountedBatches_Click(object sender, EventArgs e)
        {
            using (var f = new DiscountedBatchesForm())
                f.ShowDialog(this);
        }

        private void btnSupplierRebate_Click(object sender, EventArgs e)
        {
            using (var f = new SupplierRebateForm())
                f.ShowDialog(this);
        }

        private void btnSystemLogs_Click(object sender, EventArgs e)
        {
            using (var f = new SystemLogsForm())
                f.ShowDialog(this);
        }

        private void btnPricingManagement_Click(object sender, EventArgs e)
        {
            using (var f = new PricingHistoryForm())
                f.ShowDialog(this);
        }

        private void btnDrawings_Click(object sender, EventArgs e)
        {
            using (var f = new DrawingsForm())
                f.ShowDialog(this);
        }

        private void btnRefreshReport_Click(object sender, EventArgs e)
        {
            RefreshCurrentReport();
        }

        private void RefreshCurrentReport()
        {
            switch (lastReportKey)
            {
                case "pricingHistory": btnPricingHistory_Click(null, null); break;
                case "supplierPaymentProfit": btnSupplierPaymentProfit_Click(null, null); break;
                case "marketDiscounts": btnMarketDiscounts_Click(null, null); break;
                case "saleReturns": btnSaleReturnsReport_Click(null, null); break;
                case "detailedSupplierDiscounts": btnDetailedSupplierDiscounts_Click(null, null); break;
                case "sales": btnSalesReport_Click(null, null); break;
                case "purchases": btnPurchasesReport_Click(null, null); break;
                case "purchaseReturns": btnPurchaseReturnsReport_Click(null, null); break;
                case "profit": btnProfitReport_Click(null, null); break;
                case "inventory": btnInventoryReport_Click(null, null); break;
                case "topProducts": btnTopProductsReport_Click(null, null); break;
                case "topCustomers": btnTopCustomersReport_Click(null, null); break;
                case "archivedBatches": btnArchivedBatches_Click(null, null); break;
                case "ownerDraw": btnOwnerDraw_Click(null, null); break;
                case "supplierDiscountSupplier": btnSupplierDiscountBySupplier_Click(null, null); break;
                case "supplierDiscountCustomer": btnSupplierDiscountByCustomer_Click(null, null); break;
                case "supplierDiscountProduct": btnSupplierDiscountByProduct_Click(null, null); break;
                case "rebateSummarySupplier": btnRebateSummarySupplier_Click(null, null); break;
                case "rebateSummaryProduct": btnRebateSummaryProduct_Click(null, null); break;
                default:
                    UIHelper.ShowWarning("اختر تقريراً أولاً ثم اضغط تحديث.");
                    break;
            }
        }

        private void SetArabicHeadersSupplierPaymentProfit(DataTable dt)
        {
            if (dgvReport.Columns.Contains("SUPPLIERNAME_AR")) dgvReport.Columns["SUPPLIERNAME_AR"].HeaderText = "الشركة";
            if (dgvReport.Columns.Contains("PAYMENTDATE_AR")) dgvReport.Columns["PAYMENTDATE_AR"].HeaderText = "تاريخ الدفع";
            if (dgvReport.Columns.Contains("PAYMENTAMOUNT_AR")) dgvReport.Columns["PAYMENTAMOUNT_AR"].HeaderText = "مبلغ الدفع (ريال)";
            if (dgvReport.Columns.Contains("PROFITPERCENTAGE_AR")) dgvReport.Columns["PROFITPERCENTAGE_AR"].HeaderText = "نسبة الربح %";
            if (dgvReport.Columns.Contains("PROFITAMOUNT_AR")) dgvReport.Columns["PROFITAMOUNT_AR"].HeaderText = "مبلغ الربح (ريال)";
            if (dgvReport.Columns.Contains("NOTES_AR")) dgvReport.Columns["NOTES_AR"].HeaderText = "ملاحظات";
        }

        private void btnProductsReport_Click(object sender, EventArgs e)
        {
            try
            {
                lastReportKey = "inventory";
                currentReport = ReportHelper.GetInventoryReport();
                if (currentReport != null && currentReport.Rows.Count > 0)
                {
                    BindReport(currentReport);
                    UIHelper.ApplyAlternatingColors(dgvReport);
                    SetArabicHeadersInventory(currentReport);
                    lblReportTitle.Text = "تقرير المنتجات والمخزون";
                    UIHelper.ShowSuccess($"تم تحميل {currentReport.Rows.Count} منتج");
                }
                else
                    UIHelper.ShowWarning("لا توجد منتجات");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnLowStockReport_Click(object sender, EventArgs e)
        {
            try
            {
                var products = productBLL.GetLowStockProducts();
                dgvReport.DataSource = products;
                ConfigureLowStockGrid();
                lblReportTitle.Text = "تقرير المنتجات منخفضة المخزون";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSalesReport_Click(object sender, EventArgs e)
        {
            try
            {
                lastReportKey = "sales";
                ValidateReportDates();
                currentReport = ReportHelper.GetSalesReport(dtpFrom.Value, dtpTo.Value);
                if (currentReport != null && currentReport.Rows.Count > 0)
                {
                    BindReport(currentReport);
                    UIHelper.ApplyAlternatingColors(dgvReport);
                    SetArabicHeadersSales(currentReport);
                    decimal total = 0;
                    if (currentReport.Columns.Contains("NETAFTERRETURN_AR"))
                        foreach (DataRow row in currentReport.Rows)
                            total += Convert.ToDecimal(row["NETAFTERRETURN_AR"] ?? 0);
                    else if (currentReport.Columns.Contains("NET_AR"))
                        foreach (DataRow row in currentReport.Rows)
                            total += Convert.ToDecimal(row["NET_AR"] ?? 0);
                    lblReportTitle.Text = $"تقرير المبيعات - الصافي بعد المرتجعات: {total:N2} ريال";
                    UIHelper.ShowSuccess($"تم تحميل {currentReport.Rows.Count} فاتورة");
                }
                else
                    UIHelper.ShowWarning("لا توجد بيانات في الفترة المحددة");
            }
            catch (Exception ex)
            {
                UIHelper.ShowError($"خطأ: {ex.Message}");
            }
        }

        private void btnPurchasesReport_Click(object sender, EventArgs e)
        {
            try
            {
                lastReportKey = "purchases";
                ValidateReportDates();
                currentReport = ReportHelper.GetPurchasesReport(dtpFrom.Value, dtpTo.Value);
                if (currentReport != null && currentReport.Rows.Count > 0)
                {
                    BindReport(currentReport);
                    UIHelper.ApplyAlternatingColors(dgvReport);
                    SetArabicHeadersPurchases(currentReport);
                    decimal total = 0;
                    string totalCol = currentReport.Columns.Contains("TOTALAMOUNT_AR") ? "TOTALAMOUNT_AR" : null;
                    if (totalCol != null)
                        foreach (DataRow row in currentReport.Rows)
                            total += Convert.ToDecimal(row[totalCol] ?? 0);
                    lblReportTitle.Text = $"تقرير التوريد - الإجمالي: {total:N2} ريال";
                    UIHelper.ShowSuccess($"تم تحميل {currentReport.Rows.Count} فاتورة");
                }
                else
                    UIHelper.ShowWarning("لا توجد بيانات في الفترة المحددة");
            }
            catch (Exception ex)
            {
                UIHelper.ShowError($"خطأ: {ex.Message}");
            }
        }

        private void btnPurchaseReturnsReport_Click(object sender, EventArgs e)
        {
            try
            {
                lastReportKey = "purchaseReturns";
                ValidateReportDates();
                currentReport = ReportHelper.GetPurchaseReturnsReport(dtpFrom.Value, dtpTo.Value);
                if (currentReport != null && currentReport.Rows.Count > 0)
                {
                    BindReport(currentReport);
                    UIHelper.ApplyAlternatingColors(dgvReport);
                    SetArabicHeadersPurchaseReturns(currentReport);
                    decimal total = 0;
                    if (currentReport.Columns.Contains("TOTALAMOUNT_AR"))
                        foreach (DataRow row in currentReport.Rows)
                            total += Convert.ToDecimal(row["TOTALAMOUNT_AR"] ?? 0);
                    lblReportTitle.Text = $"تقرير مرتجع المشتريات - الإجمالي: {total:N2} ريال";
                    UIHelper.ShowSuccess($"تم تحميل {currentReport.Rows.Count} مستند مرتجع");
                }
                else
                    UIHelper.ShowWarning("لا توجد بيانات في الفترة المحددة");
            }
            catch (Exception ex)
            {
                UIHelper.ShowError($"خطأ: {ex.Message}");
            }
        }

        private void SetArabicHeadersPurchaseReturns(DataTable dt)
        {
            if (dt.Columns.Contains("RETURNNUMBER_AR")) dgvReport.Columns["RETURNNUMBER_AR"].HeaderText = "رقم المرتجع";
            if (dt.Columns.Contains("RETURNDATE_AR"))
            {
                dgvReport.Columns["RETURNDATE_AR"].HeaderText = "التاريخ";
                dgvReport.Columns["RETURNDATE_AR"].DefaultCellStyle.Format = "yyyy-MM-dd";
            }
            if (dt.Columns.Contains("SUPPLIERNAME_AR")) dgvReport.Columns["SUPPLIERNAME_AR"].HeaderText = "الشركة";
            if (dt.Columns.Contains("PRODUCTNAME_AR")) dgvReport.Columns["PRODUCTNAME_AR"].HeaderText = "المنتج";
            if (dt.Columns.Contains("TOTALAMOUNT_AR")) dgvReport.Columns["TOTALAMOUNT_AR"].HeaderText = "المبلغ";
            if (dt.Columns.Contains("REASON_AR")) dgvReport.Columns["REASON_AR"].HeaderText = "السبب";
            // إخفاء عمود الفاتورة الأصلية إن وُجد
            if (dgvReport.Columns.Contains("ORIGINALINVOICE_AR")) dgvReport.Columns["ORIGINALINVOICE_AR"].Visible = false;
        }

        private void btnProfitReport_Click(object sender, EventArgs e)
        {
            try
            {
                lastReportKey = "profit";
                ValidateReportDates();
                currentReport = ReportHelper.GetProfitReport(dtpFrom.Value, dtpTo.Value);
                if (currentReport != null && currentReport.Rows.Count > 0)
                {
                    BindReport(currentReport);
                    UIHelper.ApplyAlternatingColors(dgvReport);
                    SetArabicHeadersProfit(currentReport);
                    decimal totalProfit = 0;
                    string profitCol = currentReport.Columns.Contains("PROFIT_AR") ? "PROFIT_AR" : null;
                    if (profitCol != null)
                        foreach (DataRow row in currentReport.Rows)
                            totalProfit += Convert.ToDecimal(row[profitCol] ?? 0);
                    lblReportTitle.Text = $"تقرير الأرباح (من المبالغ المحصلة من العملاء فقط) - إجمالي الربح: {totalProfit:N2} ريال";
                    UIHelper.ShowSuccess($"تم تحليل {currentReport.Rows.Count} منتج");
                }
                else
                    UIHelper.ShowWarning("لا توجد بيانات في الفترة المحددة");
            }
            catch (Exception ex)
            {
                UIHelper.ShowError($"خطأ: {ex.Message}");
            }
        }

        private void btnInventoryReport_Click(object sender, EventArgs e)
        {
            try
            {
                lastReportKey = "inventory";
                currentReport = ReportHelper.GetInventoryReport();
                if (currentReport != null && currentReport.Rows.Count > 0)
                {
                    BindReport(currentReport);
                    UIHelper.ApplyAlternatingColors(dgvReport);
                    SetArabicHeadersInventory(currentReport);
                    decimal totalValue = 0;
                    int lowStockCount = 0;
                    string valueCol = currentReport.Columns.Contains("STOCKVALUE_AR") ? "STOCKVALUE_AR" : null;
                    string belowCol = currentReport.Columns.Contains("BELOWMINIMUM_AR") ? "BELOWMINIMUM_AR" : null;
                    if (valueCol != null || belowCol != null)
                        foreach (DataRow row in currentReport.Rows)
                        {
                            if (valueCol != null) totalValue += Convert.ToDecimal(row[valueCol] ?? 0);
                            if (belowCol != null && (row[belowCol]?.ToString() == "نعم")) lowStockCount++;
                        }
                    lblReportTitle.Text = $"تقرير المخزون - القيمة: {totalValue:N2} ريال | تحت الحد: {lowStockCount}";
                    UIHelper.ShowSuccess($"تم تحميل {currentReport.Rows.Count} منتج");
                }
                else
                    UIHelper.ShowWarning("لا توجد منتجات في المخزون");
            }
            catch (Exception ex)
            {
                UIHelper.ShowError($"خطأ: {ex.Message}");
            }
        }

        private void btnTopProductsReport_Click(object sender, EventArgs e)
        {
            try
            {
                lastReportKey = "topProducts";
                ValidateReportDates();
                currentReport = ReportHelper.GetTopSellingProducts(dtpFrom.Value, dtpTo.Value, 10);
                if (currentReport != null && currentReport.Rows.Count > 0)
                {
                    BindReport(currentReport);
                    UIHelper.ApplyAlternatingColors(dgvReport);
                    SetArabicHeadersTopProducts(currentReport);
                    lblReportTitle.Text = $"المنتجات الأكثر مبيعاً - أفضل {currentReport.Rows.Count} منتج";
                    UIHelper.ShowSuccess($"تم تحميل أفضل {currentReport.Rows.Count} منتج");
                }
                else
                    UIHelper.ShowWarning("لا توجد بيانات مبيعات");
            }
            catch (Exception ex)
            {
                UIHelper.ShowError($"خطأ: {ex.Message}");
            }
        }

        private void btnTopCustomersReport_Click(object sender, EventArgs e)
        {
            try
            {
                lastReportKey = "topCustomers";
                ValidateReportDates();
                currentReport = ReportHelper.GetTopCustomers(dtpFrom.Value, dtpTo.Value, 10);
                if (currentReport != null && currentReport.Rows.Count > 0)
                {
                    BindReport(currentReport);
                    UIHelper.ApplyAlternatingColors(dgvReport);
                    SetArabicHeadersTopCustomers(currentReport);
                    decimal totalNet = 0, totalRemaining = 0;
                    foreach (DataRow r in currentReport.Rows)
                    {
                        totalNet       += Convert.ToDecimal(r["NETPURCHASES_AR"] ?? 0);
                        totalRemaining += Convert.ToDecimal(r["REMAINING_AR"] ?? 0);
                    }
                    lblReportTitle.Text = $"العملاء الأكثر شراءً - الصافي: {totalNet:N2} | المتبقي: {totalRemaining:N2} ريال";
                    UIHelper.ShowSuccess($"تم تحميل أفضل {currentReport.Rows.Count} عميل");
                }
                else
                    UIHelper.ShowWarning("لا توجد بيانات عملاء");
            }
            catch (Exception ex)
            {
                UIHelper.ShowError($"خطأ: {ex.Message}");
            }
        }

        /// <summary>
        /// يُعيد البيانات المعروضة حالياً (نتيجة البحث إن وُجد، وإلا التقرير الكامل).
        /// </summary>
        private DataTable GetCurrentDisplayedData()
        {
            // إذا كان هناك بحث نشط، نُعيد currentReport (المفلترة)
            // وإلا نُعيد _fullReport (الكاملة)
            if (!string.IsNullOrEmpty(txtSearch.Text.Trim()) && currentReport != null)
                return currentReport;
            return _fullReport ?? currentReport;
        }

        private void btnExport_Click(object sender, EventArgs e)
        {
            try
            {
                var data = GetCurrentDisplayedData();
                if (data == null || data.Rows.Count == 0)
                { UIHelper.ShowWarning("لا توجد بيانات للتصدير. قم بإنشاء تقرير أولاً."); return; }
                string title = lblReportTitle.Text + (string.IsNullOrEmpty(txtSearch.Text.Trim()) ? "" : $" — بحث: {txtSearch.Text.Trim()}");
                ReportHelper.ExportReport(data, title);
            }
            catch (Exception ex) { UIHelper.ShowError($"خطأ في التصدير: {ex.Message}"); }
        }

        private void btnExportExcel_Click(object sender, EventArgs e)
        {
            try
            {
                var data = GetCurrentDisplayedData();
                if (data == null || data.Rows.Count == 0)
                { UIHelper.ShowWarning("لا توجد بيانات للتصدير. قم بإنشاء تقرير أولاً."); return; }
                string title = lblReportTitle.Text + (string.IsNullOrEmpty(txtSearch.Text.Trim()) ? "" : $" — بحث: {txtSearch.Text.Trim()}");
                ExcelExporter.ExportWithDialog(data, title);
            }
            catch (Exception ex) { UIHelper.ShowError($"خطأ في التصدير: {ex.Message}"); }
        }

        private void btnExportHTML_Click(object sender, EventArgs e)
        {
            try
            {
                var data = GetCurrentDisplayedData();
                if (data == null || data.Rows.Count == 0)
                { UIHelper.ShowWarning("لا توجد بيانات للتصدير. قم بإنشاء تقرير أولاً."); return; }
                string title = lblReportTitle.Text + (string.IsNullOrEmpty(txtSearch.Text.Trim()) ? "" : $" — بحث: {txtSearch.Text.Trim()}");
                HTMLExporter.ExportWithDialog(data, title);
            }
            catch (Exception ex) { UIHelper.ShowError($"خطأ في التصدير: {ex.Message}"); }
        }

        private void btnPrintReport_Click(object sender, EventArgs e)
        {
            try
            {
                var data = GetCurrentDisplayedData();
                if (data == null || data.Rows.Count == 0)
                { UIHelper.ShowWarning("لا توجد بيانات للطباعة. قم بإنشاء تقرير أولاً."); return; }

                string title = lblReportTitle.Text + (string.IsNullOrEmpty(txtSearch.Text.Trim()) ? "" : $" — بحث: {txtSearch.Text.Trim()}");

                // اختيار: طباعة أم إرسال واتساب
                using (var dlg = new Form
                {
                    Text = "اختر العملية", Size = new System.Drawing.Size(340, 160),
                    StartPosition = FormStartPosition.CenterParent,
                    FormBorderStyle = FormBorderStyle.FixedDialog,
                    MaximizeBox = false, MinimizeBox = false,
                    RightToLeft = RightToLeft.Yes, RightToLeftLayout = true
                })
                {
                    var btnPrint = new Button { Text = "🖨️ طباعة", Left = 20, Top = 40, Width = 130, Height = 40,
                        BackColor = System.Drawing.Color.FromArgb(44,62,80), ForeColor = System.Drawing.Color.White, FlatStyle = FlatStyle.Flat };
                    var btnWA = new Button { Text = "💬 إرسال واتساب", Left = 170, Top = 40, Width = 140, Height = 40,
                        BackColor = System.Drawing.Color.FromArgb(37,211,102), ForeColor = System.Drawing.Color.White, FlatStyle = FlatStyle.Flat };

                    btnPrint.Click += (s2, e2) => { dlg.Tag = "print"; dlg.Close(); };
                    btnWA.Click    += (s2, e2) => { dlg.Tag = "wa";    dlg.Close(); };
                    dlg.Controls.AddRange(new System.Windows.Forms.Control[] { btnPrint, btnWA });
                    dlg.ShowDialog(this);

                    if (dlg.Tag?.ToString() == "print")
                    {
                        if (lastReportKey == "marketDiscounts" && dgvReport.SelectedRows.Count > 0)
                        {
                            try { int id = Convert.ToInt32(dgvReport.SelectedRows[0].Cells["DISCOUNTID_AR"].Value); new VoucherPrinter().PrintDiscountVoucher(id); return; }
                            catch { }
                        }
                        PrintDataAsHtml(data, title);
                    }
                    else if (dlg.Tag?.ToString() == "wa")
                    {
                        SendToWhatsApp(data, title);
                    }
                }
            }
            catch (Exception ex) { UIHelper.ShowError($"خطأ: {ex.Message}"); }
        }

        /// <summary>
        /// طباعة DataTable عبر تصديره HTML مؤقت وفتحه في المتصفح.
        /// </summary>
        private void PrintDataAsHtml(DataTable data, string title)
        {
            try
            {
                string tempFile = System.IO.Path.Combine(System.IO.Path.GetTempPath(), $"report_{DateTime.Now:yyyyMMddHHmmss}.html");

                var sb = new System.Text.StringBuilder();
                sb.AppendLine("<!DOCTYPE html><html dir='rtl'><head><meta charset='utf-8'>");
                sb.AppendLine("<style>body{font-family:Tahoma,Arial;font-size:12px;direction:rtl;}");
                sb.AppendLine("h2{text-align:center;color:#2c3e50;}");
                sb.AppendLine("table{width:100%;border-collapse:collapse;margin-top:10px;}");
                sb.AppendLine("th{background:#2c3e50;color:white;padding:6px;border:1px solid #ccc;text-align:center;}");
                sb.AppendLine("td{padding:5px;border:1px solid #ccc;text-align:right;}");
                sb.AppendLine("tr:nth-child(even){background:#f2f2f2;}");
                sb.AppendLine("@media print{@page{margin:1cm;}}");
                sb.AppendLine("</style></head><body>");
                sb.AppendLine($"<h2>{HtmlEncode(title)}</h2>");
                sb.AppendLine($"<p style='text-align:center;color:#666;'>تاريخ الطباعة: {DateTime.Now:yyyy/MM/dd HH:mm} | عدد السجلات: {data.Rows.Count}</p>");
                sb.AppendLine("<table><thead><tr>");

                foreach (DataColumn col in data.Columns)
                    sb.AppendLine($"<th>{HtmlEncode(col.Caption ?? col.ColumnName)}</th>");

                sb.AppendLine("</tr></thead><tbody>");
                foreach (DataRow row in data.Rows)
                {
                    sb.AppendLine("<tr>");
                    foreach (DataColumn col in data.Columns)
                        sb.AppendLine($"<td>{HtmlEncode(row[col]?.ToString() ?? "")}</td>");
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
                UIHelper.ShowError($"خطأ في الطباعة: {ex.Message}");
            }
        }

        /// <summary>
        /// إرسال التقرير إلى واتساب عبر تصديره PDF/HTML ثم فتح واتساب ويب.
        /// </summary>
        private void SendToWhatsApp(DataTable data, string title)
        {
            try
            {
                // 1. مسار PDF مؤقت
                string pdfPath = System.IO.Path.Combine(
                    System.IO.Path.GetTempPath(),
                    $"InventaPro_{DateTime.Now:yyyyMMdd_HHmmss}.pdf");

                // 2. DataGridView مؤقت من DataTable لاستخدامه مع PDFExporter
                var tempGrid = new DataGridView { DataSource = data, AutoGenerateColumns = true, Visible = false };
                foreach (DataGridViewColumn col in tempGrid.Columns)
                {
                    var dc = data.Columns[col.DataPropertyName ?? col.Name];
                    if (dc != null && !string.IsNullOrEmpty(dc.Caption))
                        col.HeaderText = dc.Caption;
                }

                // 3. توليد PDF عبر Microsoft Print to PDF
                var exporter = new PDFExporter();
                bool saved = exporter.SaveAsPDF(
                    tempGrid, title, pdfPath,
                    $"تاريخ التصدير: {DateTime.Now:yyyy/MM/dd HH:mm} | عدد السجلات: {data.Rows.Count}");
                tempGrid.Dispose();

                if (!saved || !System.IO.File.Exists(pdfPath))
                {
                    UIHelper.ShowError("فشل توليد PDF. تأكد من تثبيت 'Microsoft Print to PDF'.");
                    return;
                }

                // 4. فتح مجلد الملف لتسهيل الإرفاق
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(
                    "explorer.exe", $"/select,\"{pdfPath}\"") { UseShellExecute = true });

                // 5. فتح واتساب ويب مع رسالة تحتوي ملخص التقرير
                string summary = $"📊 {title}\n📅 {DateTime.Now:yyyy/MM/dd HH:mm}\n📋 عدد السجلات: {data.Rows.Count}\n📎 {System.IO.Path.GetFileName(pdfPath)}";
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(
                    $"https://web.whatsapp.com/send?text={Uri.EscapeDataString(summary)}")
                { UseShellExecute = true });

                // 6. تعليمات للمستخدم
                MessageBox.Show(
                    $"✅ تم توليد ملف PDF وفتح واتساب ويب.\n\n" +
                    $"لإرسال الملف:\n" +
                    $"1. اختر المحادثة في واتساب ويب\n" +
                    $"2. اضغط أيقونة المرفقات 📎\n" +
                    $"3. اختر الملف من المجلد الذي فُتح تلقائياً\n\n" +
                    $"مسار الملف:\n{pdfPath}",
                    "إرسال إلى واتساب", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                UIHelper.ShowError($"خطأ في الإرسال: {ex.Message}");
            }
        }


        private void ConfigureProductsGrid()
        {
            if (dgvReport.Columns.Contains("ProductID"))
                dgvReport.Columns["ProductID"].Visible = false;
            if (dgvReport.Columns.Contains("CategoryID"))
                dgvReport.Columns["CategoryID"].Visible = false;
            if (dgvReport.Columns.Contains("CreatedBy"))
                dgvReport.Columns["CreatedBy"].Visible = false;
            if (dgvReport.Columns.Contains("CreatedAt"))
                dgvReport.Columns["CreatedAt"].Visible = false;
            
            if (dgvReport.Columns.Contains("InternalCode"))
                dgvReport.Columns["InternalCode"].HeaderText = "الكود";
            if (dgvReport.Columns.Contains("ProductName"))
                dgvReport.Columns["ProductName"].HeaderText = "اسم المنتج";
            if (dgvReport.Columns.Contains("CategoryName"))
                dgvReport.Columns["CategoryName"].HeaderText = "الفئة";
            if (dgvReport.Columns.Contains("CurrentStock"))
                dgvReport.Columns["CurrentStock"].HeaderText = "المخزون";
            if (dgvReport.Columns.Contains("MinimumStock"))
                dgvReport.Columns["MinimumStock"].HeaderText = "الحد الأدنى";
        }

        private void ConfigureLowStockGrid()
        {
            GridHelper.ApplyStyle(dgvReport);
            // إخفاء كل الأعمدة أولاً ثم إظهار المطلوبة فقط
            foreach (DataGridViewColumn col in dgvReport.Columns)
                col.Visible = false;

            GridHelper.SetColumn(dgvReport, "ProductID",    "",              visible: false);
            GridHelper.SetColumn(dgvReport, "InternalCode", "الكود",         80,  true);
            GridHelper.SetColumn(dgvReport, "ProductName",  "اسم المنتج",   220,  true);
            GridHelper.SetColumn(dgvReport, "SupplierName", "الشركة",        150, true);
            GridHelper.SetColumn(dgvReport, "CategoryName", "الفئة",         120, true);
            GridHelper.SetColumn(dgvReport, "CurrentStock", "المخزون الحالي",110, true);
            GridHelper.SetColumn(dgvReport, "MinimumStock", "الحد الأدنى",   110, true);
            GridHelper.SetColumn(dgvReport, "StockDisplay", "التفاصيل",      180, true);
            GridHelper.ApplySmartFormat(dgvReport, "CurrentStock", "MinimumStock");
        }

        private void ConfigureSalesGrid()
        {
            if (dgvReport.Columns.Contains("SaleID"))
                dgvReport.Columns["SaleID"].Visible = false;
            if (dgvReport.Columns.Contains("CustomerID"))
                dgvReport.Columns["CustomerID"].Visible = false;
            if (dgvReport.Columns.Contains("CreatedBy"))
                dgvReport.Columns["CreatedBy"].Visible = false;
            
            if (dgvReport.Columns.Contains("InvoiceNumber"))
                dgvReport.Columns["InvoiceNumber"].HeaderText = "رقم الفاتورة";
            if (dgvReport.Columns.Contains("CustomerName"))
                dgvReport.Columns["CustomerName"].HeaderText = "العميل";
            if (dgvReport.Columns.Contains("InvoiceDate"))
                dgvReport.Columns["InvoiceDate"].HeaderText = "التاريخ";
            if (dgvReport.Columns.Contains("TotalAmount"))
                dgvReport.Columns["TotalAmount"].HeaderText = "الإجمالي";
            if (dgvReport.Columns.Contains("DiscountAmount"))
                dgvReport.Columns["DiscountAmount"].HeaderText = "الخصم";
            if (dgvReport.Columns.Contains("NetAmount"))
                dgvReport.Columns["NetAmount"].HeaderText = "الصافي";
        }

        private void ConfigurePurchasesGrid()
        {
            if (dgvReport.Columns.Contains("PurchaseID"))
                dgvReport.Columns["PurchaseID"].Visible = false;
            if (dgvReport.Columns.Contains("SupplierID"))
                dgvReport.Columns["SupplierID"].Visible = false;
            if (dgvReport.Columns.Contains("CreatedBy"))
                dgvReport.Columns["CreatedBy"].Visible = false;
            
            if (dgvReport.Columns.Contains("InvoiceNumber"))
                dgvReport.Columns["InvoiceNumber"].HeaderText = "رقم الفاتورة";
            if (dgvReport.Columns.Contains("SupplierName"))
                dgvReport.Columns["SupplierName"].HeaderText = "الشركة";
            if (dgvReport.Columns.Contains("InvoiceDate"))
                dgvReport.Columns["InvoiceDate"].HeaderText = "التاريخ";
            if (dgvReport.Columns.Contains("TotalAmount"))
                dgvReport.Columns["TotalAmount"].HeaderText = "الإجمالي";
            if (dgvReport.Columns.Contains("PaidAmount"))
                dgvReport.Columns["PaidAmount"].HeaderText = "المدفوع";
        }

        private void ValidateReportDates()
        {
            if (dtpFrom.Value.Date > dtpTo.Value.Date)
            {
                var t = dtpFrom.Value;
                dtpFrom.Value = dtpTo.Value;
                dtpTo.Value = t;
            }
        }

        private void SetArabicHeadersSales(DataTable dt)
        {
            if (dgvReport.Columns.Contains("INVOICENUMBER_AR")) dgvReport.Columns["INVOICENUMBER_AR"].HeaderText = "رقم الفاتورة";
            if (dgvReport.Columns.Contains("INVOICEDATE_AR"))
            {
                dgvReport.Columns["INVOICEDATE_AR"].HeaderText = "التاريخ";
                dgvReport.Columns["INVOICEDATE_AR"].DefaultCellStyle.Format = "yyyy-MM-dd";
            }
            if (dgvReport.Columns.Contains("CUSTOMERNAME_AR")) dgvReport.Columns["CUSTOMERNAME_AR"].HeaderText = "العميل";
            if (dgvReport.Columns.Contains("TOTALAMOUNT_AR")) dgvReport.Columns["TOTALAMOUNT_AR"].HeaderText = "الإجمالي";
            if (dgvReport.Columns.Contains("DISCOUNTAMOUNT_AR")) dgvReport.Columns["DISCOUNTAMOUNT_AR"].HeaderText = "الخصم";
            if (dgvReport.Columns.Contains("NET_AR")) dgvReport.Columns["NET_AR"].HeaderText = "الصافي";
            if (dgvReport.Columns.Contains("PAIDAMOUNT_AR")) dgvReport.Columns["PAIDAMOUNT_AR"].HeaderText = "المدفوع";
            if (dgvReport.Columns.Contains("REMAINING_AR")) dgvReport.Columns["REMAINING_AR"].HeaderText = "المتبقي";
            if (dgvReport.Columns.Contains("RETURNEDAMOUNT_AR")) dgvReport.Columns["RETURNEDAMOUNT_AR"].HeaderText = "المرتجع";
            if (dgvReport.Columns.Contains("NETAFTERRETURN_AR")) dgvReport.Columns["NETAFTERRETURN_AR"].HeaderText = "الصافي بعد المرتجع";
            if (dgvReport.Columns.Contains("PAYMENTTYPE_AR")) dgvReport.Columns["PAYMENTTYPE_AR"].HeaderText = "طريقة الدفع";
            if (dgvReport.Columns.Contains("STATUS_AR")) dgvReport.Columns["STATUS_AR"].HeaderText = "الحالة";
        }

        private void SetArabicHeadersPurchases(DataTable dt)
        {
            if (dgvReport.Columns.Contains("INVOICENUMBER_AR")) dgvReport.Columns["INVOICENUMBER_AR"].HeaderText = "رقم الفاتورة";
            if (dgvReport.Columns.Contains("INVOICEDATE_AR")) dgvReport.Columns["INVOICEDATE_AR"].HeaderText = "التاريخ";
            if (dgvReport.Columns.Contains("SUPPLIERNAME_AR")) dgvReport.Columns["SUPPLIERNAME_AR"].HeaderText = "الشركة";
            if (dgvReport.Columns.Contains("TOTALAMOUNT_AR")) dgvReport.Columns["TOTALAMOUNT_AR"].HeaderText = "الإجمالي";
            if (dgvReport.Columns.Contains("PAYMENTTYPE_AR")) dgvReport.Columns["PAYMENTTYPE_AR"].HeaderText = "طريقة الدفع";
            if (dgvReport.Columns.Contains("STATUS_AR")) dgvReport.Columns["STATUS_AR"].HeaderText = "الحالة";
            // إخفاء الأعمدة القديمة إن وُجدت
            if (dgvReport.Columns.Contains("PAIDAMOUNT_AR")) dgvReport.Columns["PAIDAMOUNT_AR"].Visible = false;
            if (dgvReport.Columns.Contains("REMAINING_AR")) dgvReport.Columns["REMAINING_AR"].Visible = false;
        }

        private void SetArabicHeadersProfit(DataTable dt)
        {
            if (dgvReport.Columns.Contains("PRODUCTNAME_AR")) dgvReport.Columns["PRODUCTNAME_AR"].HeaderText = "المنتج";
            if (dgvReport.Columns.Contains("QUANTITY_AR")) dgvReport.Columns["QUANTITY_AR"].HeaderText = "الكمية";
            if (dgvReport.Columns.Contains("TOTALSALES_AR")) dgvReport.Columns["TOTALSALES_AR"].HeaderText = "المبيعات";
            if (dgvReport.Columns.Contains("COST_AR")) dgvReport.Columns["COST_AR"].HeaderText = "التكلفة";
            if (dgvReport.Columns.Contains("PROFIT_AR")) dgvReport.Columns["PROFIT_AR"].HeaderText = "الربح";
            if (dgvReport.Columns.Contains("PROFITPERCENT_AR")) dgvReport.Columns["PROFITPERCENT_AR"].HeaderText = "نسبة الربح %";
        }

        private void SetArabicHeadersInventory(DataTable dt)
        {
            GridHelper.ApplyStyle(dgvReport);
            // إخفاء كل الأعمدة ثم إظهار المطلوبة
            foreach (DataGridViewColumn col in dgvReport.Columns)
                col.Visible = false;

            GridHelper.SetColumn(dgvReport, "CODE_AR",         "الكود",         90,  true);
            GridHelper.SetColumn(dgvReport, "PRODUCTNAME_AR",  "المنتج",        220, true);
            GridHelper.SetColumn(dgvReport, "CATEGORYNAME_AR", "الفئة",         120, true);
            GridHelper.SetColumn(dgvReport, "CURRENTSTOCK_AR", "المخزون",       110, true);
            GridHelper.SetColumn(dgvReport, "MINIMUMSTOCK_AR", "الحد الأدنى",   110, true);
            GridHelper.SetColumn(dgvReport, "BELOWMINIMUM_AR", "تحت الحد",       90, true, DataGridViewContentAlignment.MiddleCenter);
            GridHelper.SetColumn(dgvReport, "PURCHASEPRICE_AR","سعر الشراء",    110, true);
            GridHelper.SetColumn(dgvReport, "SALEPRICE_AR",    "سعر البيع",     110, true);
            GridHelper.SetColumn(dgvReport, "STOCKVALUE_AR",   "قيمة المخزون",  120, true);
            GridHelper.ApplySmartFormat(dgvReport, "CURRENTSTOCK_AR","MINIMUMSTOCK_AR","PURCHASEPRICE_AR","SALEPRICE_AR","STOCKVALUE_AR");
        }

        private void SetArabicHeadersPricingHistory(DataTable dt)
        {
            if (dgvReport.Columns.Contains("CODE_AR")) dgvReport.Columns["CODE_AR"].HeaderText = "الكود";
            if (dgvReport.Columns.Contains("PRODUCTNAME_AR")) dgvReport.Columns["PRODUCTNAME_AR"].HeaderText = "المنتج";
            if (dgvReport.Columns.Contains("UNITNAME_AR")) dgvReport.Columns["UNITNAME_AR"].HeaderText = "الوحدة";
            if (dgvReport.Columns.Contains("PRICECATEGORY_AR")) dgvReport.Columns["PRICECATEGORY_AR"].HeaderText = "فئة السعر";
            if (dgvReport.Columns.Contains("SALEPRICE_AR")) 
            {
                dgvReport.Columns["SALEPRICE_AR"].HeaderText = "سعر البيع";
                dgvReport.Columns["SALEPRICE_AR"].DefaultCellStyle.Format = "N2";
            }
            if (dgvReport.Columns.Contains("EFFECTIVEDATE_AR"))
            {
                dgvReport.Columns["EFFECTIVEDATE_AR"].HeaderText = "تاريخ السريان";
                dgvReport.Columns["EFFECTIVEDATE_AR"].DefaultCellStyle.Format = "yyyy-MM-dd";
            }
            if (dgvReport.Columns.Contains("ISACTIVE_AR")) dgvReport.Columns["ISACTIVE_AR"].HeaderText = "نشط";
        }

        private void SetArabicHeadersTopProducts(DataTable dt)
        {
            if (dgvReport.Columns.Contains("PRODUCTNAME_AR")) dgvReport.Columns["PRODUCTNAME_AR"].HeaderText = "المنتج";
            if (dgvReport.Columns.Contains("QUANTITY_AR")) dgvReport.Columns["QUANTITY_AR"].HeaderText = "الكمية الصافية";
            if (dgvReport.Columns.Contains("SOLD_QTY_AR")) dgvReport.Columns["SOLD_QTY_AR"].HeaderText = "الكمية المباعة";
            if (dgvReport.Columns.Contains("RETURNED_QTY_AR")) dgvReport.Columns["RETURNED_QTY_AR"].HeaderText = "الكمية المرتجعة";
            if (dgvReport.Columns.Contains("TOTALSALES_AR")) dgvReport.Columns["TOTALSALES_AR"].HeaderText = "المبيعات (ريال)";
            if (dgvReport.Columns.Contains("INVOICECOUNT_AR")) dgvReport.Columns["INVOICECOUNT_AR"].HeaderText = "عدد الفواتير";
        }

        private void SetArabicHeadersTopCustomers(DataTable dt)
        {
            if (dgvReport.Columns.Contains("CUSTOMERNAME_AR")) dgvReport.Columns["CUSTOMERNAME_AR"].HeaderText = "العميل";
            if (dgvReport.Columns.Contains("PHONE_AR")) dgvReport.Columns["PHONE_AR"].HeaderText = "الهاتف";
            if (dgvReport.Columns.Contains("INVOICECOUNT_AR")) dgvReport.Columns["INVOICECOUNT_AR"].HeaderText = "عدد الفواتير";
            if (dgvReport.Columns.Contains("TOTALPURCHASES_AR")) dgvReport.Columns["TOTALPURCHASES_AR"].HeaderText = "إجمالي المشتريات";
            if (dgvReport.Columns.Contains("RETURNEDAMOUNT_AR")) dgvReport.Columns["RETURNEDAMOUNT_AR"].HeaderText = "المرتجعات";
            if (dgvReport.Columns.Contains("MARKETDISCOUNT_AR")) dgvReport.Columns["MARKETDISCOUNT_AR"].HeaderText = "خصومات السوق";
            if (dgvReport.Columns.Contains("NETPURCHASES_AR")) dgvReport.Columns["NETPURCHASES_AR"].HeaderText = "الصافي";
            if (dgvReport.Columns.Contains("PAID_AR")) dgvReport.Columns["PAID_AR"].HeaderText = "المدفوع";
            if (dgvReport.Columns.Contains("REMAINING_AR")) dgvReport.Columns["REMAINING_AR"].HeaderText = "المتبقي";
        }
        
        private void SetArabicHeadersMarketDiscounts(DataTable dt)
        {
            if (dgvReport.Columns.Contains("DISCOUNTID_AR")) dgvReport.Columns["DISCOUNTID_AR"].HeaderText = "رقم السند";
            if (dgvReport.Columns.Contains("CREATEDAT_AR"))
            {
                dgvReport.Columns["CREATEDAT_AR"].HeaderText = "التاريخ";
                dgvReport.Columns["CREATEDAT_AR"].DefaultCellStyle.Format = "yyyy-MM-dd";
            }
            if (dgvReport.Columns.Contains("CUSTOMERNAME_AR")) dgvReport.Columns["CUSTOMERNAME_AR"].HeaderText = "العميل";
            if (dgvReport.Columns.Contains("SUPPLIERNAME_AR")) dgvReport.Columns["SUPPLIERNAME_AR"].HeaderText = "الشركة";
            if (dgvReport.Columns.Contains("PRODUCTNAME_AR")) dgvReport.Columns["PRODUCTNAME_AR"].HeaderText = "المنتج";
            if (dgvReport.Columns.Contains("QTY_AR")) dgvReport.Columns["QTY_AR"].HeaderText = "الكمية";
            if (dgvReport.Columns.Contains("AMOUNT_AR")) dgvReport.Columns["AMOUNT_AR"].HeaderText = "المبلغ";
            if (dgvReport.Columns.Contains("CUSTOMER_DISCOUNT_AR")) dgvReport.Columns["CUSTOMER_DISCOUNT_AR"].HeaderText = "خصم العميل";
            if (dgvReport.Columns.Contains("SUPPLIER_DISCOUNT_AR")) dgvReport.Columns["SUPPLIER_DISCOUNT_AR"].HeaderText = "خصم الشركة";
            if (dgvReport.Columns.Contains("NOTES_AR")) dgvReport.Columns["NOTES_AR"].HeaderText = "ملاحظات";
        }

        private void panelReport_Paint(object sender, PaintEventArgs e) { }

        private static string HtmlEncode(string s)
        {
            if (string.IsNullOrEmpty(s)) return "";
            return s.Replace("&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("\"", "&quot;");
        }
    }
}
