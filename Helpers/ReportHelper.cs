using System;
using System.Data;
using System.Linq;
using FirebirdSql.Data.FirebirdClient;
using System.Windows.Forms;
using InventaPro.DAL;

namespace InventaPro.Helpers
{
    /// <summary>
    /// مساعد التقارير
    /// يوفر دوال مساعدة لإنشاء وتصدير التقارير
    /// </summary>
    public static class ReportHelper
    {
        /// <summary>
        /// تقرير المبيعات حسب الفترة
        /// </summary>
        public static DataTable GetSalesReport(DateTime startDate, DateTime endDate)
        {
            try
            {
                using (var conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    
                    string query = @"
                        SELECT 
                            SI.InvoiceNumber AS INVOICENUMBER_AR,
                            SI.InvoiceDate AS INVOICEDATE_AR,
                            C.CustomerName AS CUSTOMERNAME_AR,
                            COALESCE(SI.TotalAmount, 0) AS TOTALAMOUNT_AR,
                            COALESCE(SI.DiscountAmount, 0) AS DISCOUNTAMOUNT_AR,
                            (COALESCE(SI.TotalAmount, 0) - COALESCE(SI.DiscountAmount, 0)) AS NET_AR,
                            COALESCE(SI.PaidAmount, 0) AS PAIDAMOUNT_AR,
                            (COALESCE(SI.TotalAmount, 0) - COALESCE(SI.DiscountAmount, 0) - COALESCE(SI.PaidAmount, 0)) AS REMAINING_AR,
                            COALESCE((SELECT SUM(SR2.TOTALAMOUNT) FROM SALERETURNS SR2 WHERE SR2.SALEID = SI.SALEID), 0) AS RETURNEDAMOUNT_AR,
                            (COALESCE(SI.TotalAmount, 0) - COALESCE(SI.DiscountAmount, 0) - COALESCE((SELECT SUM(SR2.TOTALAMOUNT) FROM SALERETURNS SR2 WHERE SR2.SALEID = SI.SALEID), 0)) AS NETAFTERRETURN_AR,
                            SI.PaymentType AS PAYMENTTYPE_AR,
                            SI.Status AS STATUS_AR
                        FROM SALEINVOICES SI
                        LEFT JOIN CUSTOMERS C ON SI.CUSTOMERID = C.CUSTOMERID
                        WHERE CAST(SI.InvoiceDate AS DATE) BETWEEN @StartDate AND @EndDate
                        ORDER BY SI.InvoiceDate DESC";
                    
                    using (var cmd = new FbCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@StartDate", startDate.Date);
                        cmd.Parameters.AddWithValue("@EndDate", endDate.Date);
                        
                        using (var adapter = new FbDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            adapter.Fill(dt);
                            return dt;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في إنشاء تقرير المبيعات:\n{ex.Message}", "خطأ",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }
        }

        /// <summary>
        /// تقرير المشتريات حسب الفترة
        /// </summary>
        public static DataTable GetPurchasesReport(DateTime startDate, DateTime endDate)
        {
            try
            {
                using (var conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    
                    string query = @"
                        SELECT 
                            PI.InvoiceNumber AS INVOICENUMBER_AR,
                            PI.InvoiceDate AS INVOICEDATE_AR,
                            S.SupplierName AS SUPPLIERNAME_AR,
                            COALESCE(PI.TotalAmount, 0) AS TOTALAMOUNT_AR,
                            PI.PaymentType AS PAYMENTTYPE_AR,
                            PI.Status AS STATUS_AR
                        FROM PURCHASEINVOICES PI
                        LEFT JOIN SUPPLIERS S ON PI.SUPPLIERID = S.SUPPLIERID
                        WHERE CAST(PI.InvoiceDate AS DATE) BETWEEN @StartDate AND @EndDate
                        ORDER BY PI.InvoiceDate DESC";
                    
                    using (var cmd = new FbCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@StartDate", startDate.Date);
                        cmd.Parameters.AddWithValue("@EndDate", endDate.Date);
                        
                        using (var adapter = new FbDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            adapter.Fill(dt);
                            return dt;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في إنشاء تقرير المشتريات:\n{ex.Message}", "خطأ",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }
        }

        /// <summary>
        /// تقرير الأرباح حسب الفترة — يُحسب الربح من المبالغ المحصلة من العملاء فقط (لا يشمل المبالغ الآجلة).
        /// </summary>
        public static DataTable GetProfitReport(DateTime startDate, DateTime endDate)
        {
            try
            {
                using (var conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    string query = @"
                        SELECT 
                            P.PRODUCTID,
                            P.PRODUCTNAME AS PRODUCTNAME_AR,
                            SD.QUANTITY,
                            SD.TOTALPRICE,
                            (SD.QUANTITY * COALESCE(SD.UNITCOST, PU.PURCHASEPRICE, 0)) AS ROWCOST,
                            SI.PAIDAMOUNT,
                            (SI.TOTALAMOUNT - COALESCE(SI.DISCOUNTAMOUNT, 0)) AS NETAMOUNT
                        FROM SALEDETAILS SD
                        INNER JOIN SALEINVOICES SI ON SD.SALEID = SI.SALEID
                        INNER JOIN PRODUCTS P ON SD.PRODUCTID = P.PRODUCTID
                        LEFT JOIN PRODUCTUNITS PU ON SD.PRODUCTID = PU.PRODUCTID AND ((SD.UNITID IS NOT NULL AND SD.UNITID = PU.UNITID) OR (SD.UNITID IS NULL AND PU.ISBASEUNIT = 1))
                        WHERE CAST(SI.INVOICEDATE AS DATE) BETWEEN @StartDate AND @EndDate";
                    DataTable raw = new DataTable();
                    using (var cmd = new FbCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@StartDate", startDate.Date);
                        cmd.Parameters.AddWithValue("@EndDate", endDate.Date);
                        using (var adapter = new FbDataAdapter(cmd))
                            adapter.Fill(raw);
                    }
                    if (raw.Rows.Count == 0)
                        return new DataTable();
                    var byProduct = raw.AsEnumerable()
                        .GroupBy(r => new { Pid = r.Field<int>("PRODUCTID"), Name = r.Field<string>("PRODUCTNAME_AR") });
                    DataTable dt = new DataTable();
                    dt.Columns.Add("PRODUCTNAME_AR", typeof(string));
                    dt.Columns.Add("QUANTITY_AR", typeof(decimal));
                    dt.Columns.Add("TOTALSALES_AR", typeof(decimal));
                    dt.Columns.Add("COST_AR", typeof(decimal));
                    dt.Columns.Add("PROFIT_AR", typeof(decimal));
                    dt.Columns.Add("PROFITPERCENT_AR", typeof(decimal));
                    foreach (var grp in byProduct)
                    {
                        decimal qty = 0, salesCollected = 0, costCollected = 0;
                        foreach (var r in grp)
                        {
                            decimal net = r["NETAMOUNT"] != DBNull.Value && Convert.ToDecimal(r["NETAMOUNT"]) != 0
                                ? Convert.ToDecimal(r["NETAMOUNT"]) : 1;
                            decimal ratio = Convert.ToDecimal(r["PAIDAMOUNT"] ?? 0) / net;
                            decimal rowSales = Convert.ToDecimal(r["TOTALPRICE"]);
                            decimal rowCost = r["ROWCOST"] != DBNull.Value ? Convert.ToDecimal(r["ROWCOST"]) : 0;
                            qty += Convert.ToDecimal(r["QUANTITY"]);
                            salesCollected += rowSales * ratio;
                            costCollected += rowCost * ratio;
                        }
                        decimal profit = salesCollected - costCollected;
                        dt.Rows.Add(grp.Key.Name, qty, salesCollected, costCollected, profit,
                            salesCollected != 0 ? Math.Round((profit / salesCollected) * 100m, 2) : 0m);
                    }
                    dt.DefaultView.Sort = "PROFIT_AR DESC";
                    return dt.DefaultView.ToTable();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في إنشاء تقرير الأرباح:\n{ex.Message}", "خطأ",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }
        }

        /// <summary>
        /// تقرير المخزون الحالي
        /// </summary>
        public static DataTable GetInventoryReport()
        {
            try
            {
                using (var conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    
                    // استعلام محسّن لفصل المخزون العادي عن المخفض في التقارير
                    string query = @"
                        SELECT 
                            P.INTERNALCODE AS CODE_AR,
                            (P.PRODUCTNAME || CASE WHEN S.IS_DISCOUNTED = 1 THEN ' (مخفض)' ELSE '' END) AS PRODUCTNAME_AR,
                            C.CATEGORYNAME AS CATEGORYNAME_AR,
                            S.QTY AS CURRENTSTOCK_AR,
                            P.MINIMUMSTOCK AS MINIMUMSTOCK_AR,
                            CASE 
                                WHEN S.QTY <= P.MINIMUMSTOCK THEN 'نعم'
                                ELSE 'لا'
                            END AS BELOWMINIMUM_AR,
                            PU.PURCHASEPRICE AS PURCHASEPRICE_AR,
                            PU.SALEPRICE AS SALEPRICE_AR,
                            S.STOCKVALUE AS STOCKVALUE_AR
                        FROM PRODUCTS P
                        INNER JOIN (
                            -- المخزون العادي
                            SELECT 
                                p2.PRODUCTID,
                                0 AS IS_DISCOUNTED,
                                SUM(f.REMAININGQTY) AS QTY,
                                SUM(f.REMAININGQTY * f.UNITCOST) AS STOCKVALUE
                            FROM PRODUCTS p2
                            INNER JOIN INVENTORYFIFOLAYERS f ON p2.PRODUCTID = f.PRODUCTID AND COALESCE(f.SALEPRICE_OVERRIDE, 0) = 0 AND COALESCE(f.ISARCHIVED, 0) = 0
                            WHERE p2.ISACTIVE = 1
                            GROUP BY p2.PRODUCTID
                            
                            UNION ALL
                            
                            -- المخزون المخفض
                            SELECT 
                                p3.PRODUCTID,
                                1 AS IS_DISCOUNTED,
                                SUM(f.REMAININGQTY) AS QTY,
                                SUM(f.REMAININGQTY * f.UNITCOST) AS STOCKVALUE
                            FROM PRODUCTS p3
                            INNER JOIN INVENTORYFIFOLAYERS f ON p3.PRODUCTID = f.PRODUCTID AND COALESCE(f.SALEPRICE_OVERRIDE, 0) > 0 AND COALESCE(f.ISARCHIVED, 0) = 0
                            WHERE p3.ISACTIVE = 1
                            GROUP BY p3.PRODUCTID
                        ) S ON P.PRODUCTID = S.PRODUCTID
                        LEFT JOIN CATEGORIES C ON P.CATEGORYID = C.CATEGORYID
                        LEFT JOIN PRODUCTUNITS PU ON P.PRODUCTID = PU.PRODUCTID AND PU.ISBASEUNIT = 1
                        WHERE P.ISACTIVE = 1
                        ORDER BY P.PRODUCTNAME, S.IS_DISCOUNTED";
                    
                    using (var cmd = new FbCommand(query, conn))
                    using (var adapter = new FbDataAdapter(cmd))
                    {
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);
                        return dt;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في إنشاء تقرير المخزون:\n{ex.Message}", "خطأ",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }
        }

        /// <summary>
        /// تقرير المنتجات الأكثر مبيعاً
        /// </summary>
        public static DataTable GetTopSellingProducts(DateTime startDate, DateTime endDate, int topCount = 10)
        {
            try
            {
                using (var conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    
                    int top = Math.Max(1, Math.Min(topCount, 100));
                    string query = $@"
                        SELECT FIRST {top}
                            P.PRODUCTNAME AS PRODUCTNAME_AR,
                            (SUM(SD.QUANTITY) - COALESCE((
                                SELECT SUM(SRI.RETURNQUANTITY)
                                FROM SALERETURNITEMS SRI
                                INNER JOIN SALERETURNS SR ON SRI.RETURNID = SR.RETURNID
                                INNER JOIN SALEINVOICES SI2 ON SR.SALEID = SI2.SALEID
                                WHERE SRI.PRODUCTID = P.PRODUCTID
                                  AND CAST(SI2.INVOICEDATE AS DATE) BETWEEN @StartDate AND @EndDate
                            ), 0)) AS QUANTITY_AR,
                            SUM(SD.QUANTITY) AS SOLD_QTY_AR,
                            COALESCE((
                                SELECT SUM(SRI.RETURNQUANTITY)
                                FROM SALERETURNITEMS SRI
                                INNER JOIN SALERETURNS SR ON SRI.RETURNID = SR.RETURNID
                                INNER JOIN SALEINVOICES SI2 ON SR.SALEID = SI2.SALEID
                                WHERE SRI.PRODUCTID = P.PRODUCTID
                                  AND CAST(SI2.INVOICEDATE AS DATE) BETWEEN @StartDate AND @EndDate
                            ), 0) AS RETURNED_QTY_AR,
                            SUM(COALESCE(SD.TOTALPRICE, 0)) AS TOTALSALES_AR,
                            COUNT(DISTINCT SD.SALEID) AS INVOICECOUNT_AR
                        FROM SALEDETAILS SD
                        INNER JOIN PRODUCTS P ON SD.PRODUCTID = P.PRODUCTID
                        INNER JOIN SALEINVOICES SI ON SD.SALEID = SI.SALEID
                        WHERE CAST(SI.INVOICEDATE AS DATE) BETWEEN @StartDate AND @EndDate
                          AND COALESCE(SI.ISACTIVE, 1) = 1
                        GROUP BY P.PRODUCTID, P.PRODUCTNAME
                        ORDER BY SUM(SD.QUANTITY) DESC";

                    using (var cmd = new FbCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@StartDate", startDate.Date);
                        cmd.Parameters.AddWithValue("@EndDate", endDate.Date);
                        using (var adapter = new FbDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            adapter.Fill(dt);
                            return dt;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في إنشاء تقرير المنتجات الأكثر مبيعاً:\n{ex.Message}", "خطأ",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }
        }

        /// <summary>
        /// تقرير العملاء الأكثر شراءً
        /// </summary>
        public static DataTable GetTopCustomers(DateTime startDate, DateTime endDate, int topCount = 10)
        {
            try
            {
                using (var conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    
                    int top = Math.Max(1, Math.Min(topCount, 100));
                    string query = $@"
                        SELECT FIRST {top}
                            C.CUSTOMERNAME AS CUSTOMERNAME_AR,
                            C.PHONE AS PHONE_AR,
                            COUNT(SI.SALEID) AS INVOICECOUNT_AR,
                            SUM(COALESCE(SI.TOTALAMOUNT, 0) - COALESCE(SI.DISCOUNTAMOUNT, 0)) AS TOTALPURCHASES_AR,
                            COALESCE((
                                SELECT SUM(SR.TOTALAMOUNT)
                                FROM SALERETURNS SR
                                INNER JOIN SALEINVOICES SI3 ON SR.SALEID = SI3.SALEID
                                WHERE SI3.CUSTOMERID = C.CUSTOMERID
                                  AND CAST(SI3.INVOICEDATE AS DATE) BETWEEN @StartDate AND @EndDate
                            ), 0) AS RETURNEDAMOUNT_AR,
                            COALESCE((
                                SELECT SUM(md.AMOUNT)
                                FROM MARKETDISCOUNTS md
                                WHERE md.CUSTOMERID = C.CUSTOMERID
                                  AND CAST(md.CREATEDAT AS DATE) BETWEEN @StartDate AND @EndDate
                            ), 0) AS MARKETDISCOUNT_AR,
                            SUM(COALESCE(SI.PAIDAMOUNT, 0)) AS PAID_AR
                        FROM CUSTOMERS C
                        INNER JOIN SALEINVOICES SI ON C.CUSTOMERID = SI.CUSTOMERID
                        WHERE C.ISACTIVE = 1
                          AND CAST(SI.INVOICEDATE AS DATE) BETWEEN @StartDate AND @EndDate
                          AND COALESCE(SI.ISACTIVE, 1) = 1
                        GROUP BY C.CUSTOMERID, C.CUSTOMERNAME, C.PHONE
                        ORDER BY SUM(SI.TOTALAMOUNT) DESC";

                    using (var cmd = new FbCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@StartDate", startDate.Date);
                        cmd.Parameters.AddWithValue("@EndDate", endDate.Date);
                        using (var adapter = new FbDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            adapter.Fill(dt);
                            // حساب الصافي والمتبقي في C# بعد جلب البيانات لضمان الدقة
                            dt.Columns.Add("NETPURCHASES_AR", typeof(decimal));
                            dt.Columns.Add("REMAINING_AR", typeof(decimal));
                            foreach (DataRow r in dt.Rows)
                            {
                                decimal total   = Convert.ToDecimal(r["TOTALPURCHASES_AR"] ?? 0);
                                decimal returned = Convert.ToDecimal(r["RETURNEDAMOUNT_AR"] ?? 0);
                                decimal mktDisc  = Convert.ToDecimal(r["MARKETDISCOUNT_AR"] ?? 0);
                                decimal paid     = Convert.ToDecimal(r["PAID_AR"] ?? 0);
                                decimal net = total - returned - mktDisc;
                                r["NETPURCHASES_AR"] = net;
                                r["REMAINING_AR"]    = net - paid;
                            }
                            return dt;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في إنشاء تقرير العملاء:\n{ex.Message}", "خطأ",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }
        }

        public static DataTable GetPricingHistoryReport(DateTime startDate, DateTime endDate, int? productId = null)
        {
            try
            {
                using (var conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    string query = @"
                        SELECT 
                            p.INTERNALCODE AS CODE_AR,
                            p.PRODUCTNAME AS PRODUCTNAME_AR,
                            pu.UNITNAME AS UNITNAME_AR,
                            COALESCE(pc.CATEGORYNAMEARABIC, pc.CATEGORYNAME) AS PRICECATEGORY_AR,
                            pph.SALEPRICE AS SALEPRICE_AR,
                            pph.EFFECTIVEDATE AS EFFECTIVEDATE_AR,
                            pph.ISACTIVE AS ISACTIVE_AR
                        FROM PRODUCTPRICINGHISTORY pph
                        LEFT JOIN PRODUCTS p ON pph.PRODUCTID = p.PRODUCTID
                        LEFT JOIN PRODUCTUNITS pu ON pph.UNITID = pu.UNITID
                        LEFT JOIN PRICECATEGORIES pc ON pph.PRICECATEGORYID = pc.CATEGORYID
                        WHERE CAST(pph.EFFECTIVEDATE AS DATE) BETWEEN @StartDate AND @EndDate
                        {PRODUCT_FILTER}
                        ORDER BY pph.EFFECTIVEDATE DESC, p.PRODUCTNAME";
                    if (productId.HasValue)
                        query = query.Replace("{PRODUCT_FILTER}", "AND pph.PRODUCTID = @ProductID");
                    else
                        query = query.Replace("{PRODUCT_FILTER}", "");
                    using (var cmd = new FbCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@StartDate", startDate.Date);
                        cmd.Parameters.AddWithValue("@EndDate", endDate.Date);
                        if (productId.HasValue) cmd.Parameters.AddWithValue("@ProductID", productId.Value);
                        using (var adapter = new FbDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            adapter.Fill(dt);
                            return dt;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في إنشاء تقرير سجل الأسعار:\n{ex.Message}", "خطأ",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }
        }

        /// <summary>
        /// تقرير إيرادات إضافية من دفعات الشركات (عمولات/خصم نقدي) — من SUPPLIERPAYMENTPROFIT.
        /// ملاحظة محاسبية: هذه ليست ربحاً تشغيلياً من البيع؛ إنما إيراد آخر (عمولة أو خصم من الشركة). للمعالجة المحاسبية الرسمية يُفضّل تسجيلها بقيد (مثلاً إيراد عمولات أو تخفيض تكلفة).
        /// </summary>
        public static DataTable GetSupplierPaymentProfitReport(DateTime startDate, DateTime endDate)
        {
            try
            {
                using (var conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    string query = @"
                        SELECT 
                            S.SUPPLIERNAME AS SUPPLIERNAME_AR,
                            SP.PAYMENTDATE AS PAYMENTDATE_AR,
                            SP.PAYMENTAMOUNT AS PAYMENTAMOUNT_AR,
                            SP.PROFITPERCENTAGE AS PROFITPERCENTAGE_AR,
                            SP.PROFITAMOUNT AS PROFITAMOUNT_AR,
                            SP.NOTES AS NOTES_AR
                        FROM SUPPLIERPAYMENTPROFIT SP
                        INNER JOIN SUPPLIERS S ON SP.SUPPLIERID = S.SUPPLIERID
                        WHERE CAST(SP.PAYMENTDATE AS DATE) BETWEEN @StartDate AND @EndDate
                        ORDER BY SP.PAYMENTDATE DESC";
                    using (var cmd = new FbCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@StartDate", startDate.Date);
                        cmd.Parameters.AddWithValue("@EndDate", endDate.Date);
                        using (var adapter = new FbDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            adapter.Fill(dt);
                            return dt;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في إنشاء تقرير أرباح دفعات الشركات:\n{ex.Message}", "خطأ",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }
        }
        
        public static DataTable GetMarketDiscountsReport(DateTime startDate, DateTime endDate)
        {
            try
            {
                using (var conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    string query = @"
                        SELECT 
                            md.MARKETDISCOUNTID AS DISCOUNTID_AR,
                            md.CREATEDAT AS CREATEDAT_AR,
                            COALESCE(c.CUSTOMERNAME, '') AS CUSTOMERNAME_AR,
                            COALESCE(s.SUPPLIERNAME, '') AS SUPPLIERNAME_AR,
                            COALESCE(p.PRODUCTNAME, '') AS PRODUCTNAME_AR,
                            md.QTY AS QTY_AR,
                            md.AMOUNT AS AMOUNT_AR,
                            COALESCE(md.CUSTOMER_DISCOUNT, 0) AS CUSTOMER_DISCOUNT_AR,
                            COALESCE(md.SUPPLIER_DISCOUNT, 0) AS SUPPLIER_DISCOUNT_AR,
                            md.NOTES AS NOTES_AR
                        FROM MARKETDISCOUNTS md
                        LEFT JOIN CUSTOMERS c ON md.CUSTOMERID = c.CUSTOMERID
                        LEFT JOIN SUPPLIERS s ON md.SUPPLIERID = s.SUPPLIERID
                        LEFT JOIN PRODUCTS p ON md.PRODUCTID = p.PRODUCTID
                        WHERE CAST(md.CREATEDAT AS DATE) BETWEEN @StartDate AND @EndDate
                        ORDER BY md.CREATEDAT DESC, md.MARKETDISCOUNTID DESC";
                    using (var cmd = new FbCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@StartDate", startDate.Date);
                        cmd.Parameters.AddWithValue("@EndDate", endDate.Date);
                        using (var adapter = new FbDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            adapter.Fill(dt);
                            return dt;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في إنشاء تقرير خصومات السوق:\n{ex.Message}", "خطأ",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }
        }

        /// <summary>
        /// تقرير مرتجعات المبيعات مع تفاصيل العميل والمورد والمنتج
        /// </summary>
        public static DataTable GetSaleReturnsReport(DateTime startDate, DateTime endDate, string searchTerm = "")
        {
            try
            {
                using (var conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    string query = @"
                        SELECT 
                            SR.RETURNNUMBER AS RETURNNUMBER_AR,
                            SR.RETURNDATE AS RETURNDATE_AR,
                            COALESCE(C.CUSTOMERNAME, 'عميل نقدي') AS CUSTOMERNAME_AR,
                            SI.INVOICENUMBER AS SALEINVOICENUMBER_AR,
                            COALESCE(S.SUPPLIERNAME, 'غير محدد') AS SUPPLIERNAME_AR,
                            P.PRODUCTNAME AS PRODUCTNAME_AR,
                            SRI.RETURNQUANTITY AS QUANTITY_AR,
                            SRI.UNITPRICE AS UNITPRICE_AR,
                            SRI.TOTALPRICE AS TOTALPRICE_AR
                        FROM SALERETURNITEMS SRI
                        INNER JOIN SALERETURNS SR ON SRI.RETURNID = SR.RETURNID
                        INNER JOIN SALEINVOICES SI ON SR.SALEID = SI.SALEID
                        INNER JOIN PRODUCTS P ON SRI.PRODUCTID = P.PRODUCTID
                        LEFT JOIN CUSTOMERS C ON SI.CUSTOMERID = C.CUSTOMERID
                        LEFT JOIN SUPPLIERS S ON SI.SUPPLIERID = S.SUPPLIERID
                        WHERE CAST(SR.RETURNDATE AS DATE) BETWEEN @StartDate AND @EndDate";

                    if (!string.IsNullOrWhiteSpace(searchTerm))
                    {
                        query += @" AND (
                            SR.RETURNNUMBER LIKE @Search OR 
                            C.CUSTOMERNAME LIKE @Search OR 
                            SI.INVOICENUMBER LIKE @Search OR 
                            S.SUPPLIERNAME LIKE @Search OR 
                            P.PRODUCTNAME LIKE @Search
                        )";
                    }

                    query += " ORDER BY SR.RETURNDATE DESC, SR.RETURNID DESC";

                    using (var cmd = new FbCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@StartDate", startDate.Date);
                        cmd.Parameters.AddWithValue("@EndDate", endDate.Date);
                        if (!string.IsNullOrWhiteSpace(searchTerm))
                            cmd.Parameters.AddWithValue("@Search", "%" + searchTerm + "%");

                        using (var adapter = new FbDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            adapter.Fill(dt);
                            return dt;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في إنشاء تقرير مرتجعات المبيعات:\n{ex.Message}", "خطأ",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }
        }

        /// <summary>
        /// تقرير خصومات الشركات (خصم السوق) مع كافة التفاصيل
        /// </summary>
        public static DataTable GetSupplierDiscountsReport(DateTime startDate, DateTime endDate, string searchTerm = "")
        {
            try
            {
                using (var conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    string query = @"
                        SELECT 
                            COALESCE(md.VOUCHERNUMBER, CAST(md.MARKETDISCOUNTID AS VARCHAR(50))) AS VOUCHERNUMBER_AR,
                            md.CREATEDAT AS CREATEDAT_AR,
                            COALESCE(s.SUPPLIERNAME, 'غير محدد') AS SUPPLIERNAME_AR,
                            COALESCE(p.PRODUCTNAME, 'غير محدد') AS PRODUCTNAME_AR,
                            md.QTY AS QTY_AR,
                            md.SUPPLIER_DISCOUNT AS SUPPLIER_DISCOUNT_AR,
                            md.AMOUNT AS TOTAL_AMOUNT_AR,
                            COALESCE(c.CUSTOMERNAME, 'غير محدد') AS CUSTOMERNAME_AR
                        FROM MARKETDISCOUNTS md
                        LEFT JOIN SUPPLIERS s ON md.SUPPLIERID = s.SUPPLIERID
                        LEFT JOIN PRODUCTS p ON md.PRODUCTID = p.PRODUCTID
                        LEFT JOIN CUSTOMERS c ON md.CUSTOMERID = c.CUSTOMERID
                        WHERE CAST(md.CREATEDAT AS DATE) BETWEEN @StartDate AND @EndDate";

                    if (!string.IsNullOrWhiteSpace(searchTerm))
                    {
                        query += @" AND (
                            md.VOUCHERNUMBER LIKE @Search OR 
                            s.SUPPLIERNAME LIKE @Search OR 
                            p.PRODUCTNAME LIKE @Search OR
                            c.CUSTOMERNAME LIKE @Search
                        )";
                    }

                    query += " ORDER BY md.CREATEDAT DESC, md.MARKETDISCOUNTID DESC";

                    using (var cmd = new FbCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@StartDate", startDate.Date);
                        cmd.Parameters.AddWithValue("@EndDate", endDate.Date);
                        if (!string.IsNullOrWhiteSpace(searchTerm))
                            cmd.Parameters.AddWithValue("@Search", "%" + searchTerm + "%");

                        using (var adapter = new FbDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            adapter.Fill(dt);
                            return dt;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في إنشاء تقرير خصومات الشركات:\n{ex.Message}", "خطأ",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }
        }

        public static DataTable GetArchivedBatchesReport(bool includeActive = true)
        {
            try
            {
                using (var conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    string filter = includeActive ? "" : "WHERE COALESCE(f.ISARCHIVED, 0) = 1";
                    string query = $@"
                        SELECT 
                            f.LAYERID AS LAYERID_AR,
                            COALESCE(pr.PRODUCTNAME, '') AS PRODUCTNAME_AR,
                            f.LAYERDATE AS LAYERDATE_AR,
                            f.QUANTITY AS QUANTITY_AR,
                            f.REMAININGQTY AS REMAININGQTY_AR,
                            f.UNITCOST AS UNITCOST_AR,
                            COALESCE(f.ISARCHIVED, 0) AS ISARCHIVED_AR,
                            CASE
                                WHEN COALESCE(f.SALEPRICE_OVERRIDE, 0) > 0 THEN 'نعم'
                                ELSE 'لا'
                            END AS ISDISCOUNTED_AR,
                            CASE
                                WHEN COALESCE(f.R_PRICE_OVERRIDE, 0) > 0 THEN 'مرتجع مبيعات'
                                WHEN COALESCE(f.SALEPRICE_OVERRIDE, 0) > 0 THEN 'تخفيض شركة'
                                ELSE 'عادي'
                            END AS LAYERTYPE_AR
                        FROM INVENTORYFIFOLAYERS f
                        LEFT JOIN PRODUCTS pr ON pr.PRODUCTID = f.PRODUCTID
                        {filter}
                        ORDER BY f.LAYERDATE DESC, f.LAYERID DESC";
                    using (var cmd = new FbCommand(query, conn))
                    using (var adapter = new FbDataAdapter(cmd))
                    {
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);
                        return dt;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في إنشاء تقرير الدفعات المؤرشفة:\n{ex.Message}", "خطأ",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }
        }

        public static DataTable GetOwnerDrawSummaryReport(DateTime startDate, DateTime endDate)
        {
            try
            {
                using (var conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    decimal totalProfit = 0m;
                    var profitDt = GetProfitReport(startDate, endDate);
                    if (profitDt != null && profitDt.Rows.Count > 0 && profitDt.Columns.Contains("PROFIT_AR"))
                    {
                        foreach (DataRow r in profitDt.Rows)
                            totalProfit += Convert.ToDecimal(r["PROFIT_AR"] ?? 0);
                    }
                    int drawingsAccountID = 0;
                    using (var accCmd = new FbCommand("SELECT ACCOUNTID FROM CHARTOFACCOUNTS WHERE ACCOUNTCODE = @Code", conn))
                    {
                        accCmd.Parameters.AddWithValue("@Code", "3200");
                        object o = accCmd.ExecuteScalar();
                        if (o != null && o != DBNull.Value)
                            drawingsAccountID = Convert.ToInt32(o);
                    }
                    decimal totalDrawings = 0m;
                    if (drawingsAccountID > 0)
                    {
                        string sumQuery = @"
                            SELECT COALESCE(SUM(je.DEBITAMOUNT), 0)
                            FROM JOURNALENTRIES je
                            INNER JOIN ACCOUNTINGTRANSACTIONS tx ON tx.TRANSACTIONID = je.TRANSACTIONID
                            WHERE je.ACCOUNTID = @Acc AND CAST(tx.TRANSACTIONDATE AS DATE) BETWEEN @Start AND @End";
                        using (var cmd = new FbCommand(sumQuery, conn))
                        {
                            cmd.Parameters.AddWithValue("@Acc", drawingsAccountID);
                            cmd.Parameters.AddWithValue("@Start", startDate.Date);
                            cmd.Parameters.AddWithValue("@End", endDate.Date);
                            object o = cmd.ExecuteScalar();
                            if (o != null && o != DBNull.Value)
                                totalDrawings = Convert.ToDecimal(o);
                        }
                    }
                    decimal remaining = totalProfit - totalDrawings;
                    DataTable dt = new DataTable();
                    dt.Columns.Add("NET_PROFIT_AR", typeof(decimal));
                    dt.Columns.Add("TOTAL_DRAWINGS_AR", typeof(decimal));
                    dt.Columns.Add("REMAINING_AR", typeof(decimal));
                    dt.Rows.Add(totalProfit, totalDrawings, remaining);
                    return dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في إنشاء تقرير Owner Draw:\n{ex.Message}", "خطأ",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }
        }

        public static DataTable GetSupplierDiscountSummaryBySupplier(DateTime startDate, DateTime endDate)
        {
            try
            {
                using (var conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    string query = @"
                        SELECT 
                            COALESCE(s.SUPPLIERNAME, '') AS SUPPLIERNAME_AR,
                            COUNT(md.MARKETDISCOUNTID) AS RECORDCOUNT_AR,
                            SUM(COALESCE(md.SUPPLIER_DISCOUNT, 0)) AS SUPPLIER_DISCOUNT_AR,
                            SUM(COALESCE(md.CUSTOMER_DISCOUNT, 0)) AS CUSTOMER_DISCOUNT_AR,
                            SUM(COALESCE(md.AMOUNT, 0)) AS AMOUNT_AR
                        FROM MARKETDISCOUNTS md
                        LEFT JOIN SUPPLIERS s ON md.SUPPLIERID = s.SUPPLIERID
                        WHERE CAST(md.CREATEDAT AS DATE) BETWEEN @StartDate AND @EndDate
                        GROUP BY s.SUPPLIERNAME
                        ORDER BY s.SUPPLIERNAME";
                    using (var cmd = new FbCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@StartDate", startDate.Date);
                        cmd.Parameters.AddWithValue("@EndDate", endDate.Date);
                        using (var adapter = new FbDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            adapter.Fill(dt);
                            return dt;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في إنشاء ملخص خصم الشركات (حسب الشركة):\n{ex.Message}", "خطأ",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }
        }

        public static DataTable GetSupplierDiscountSummaryByCustomer(DateTime startDate, DateTime endDate)
        {
            try
            {
                using (var conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    string query = @"
                        SELECT 
                            COALESCE(c.CUSTOMERNAME, '') AS CUSTOMERNAME_AR,
                            COUNT(md.MARKETDISCOUNTID) AS RECORDCOUNT_AR,
                            SUM(COALESCE(md.CUSTOMER_DISCOUNT, 0)) AS CUSTOMER_DISCOUNT_AR,
                            SUM(COALESCE(md.SUPPLIER_DISCOUNT, 0)) AS SUPPLIER_DISCOUNT_AR,
                            SUM(COALESCE(md.AMOUNT, 0)) AS AMOUNT_AR
                        FROM MARKETDISCOUNTS md
                        LEFT JOIN CUSTOMERS c ON md.CUSTOMERID = c.CUSTOMERID
                        WHERE CAST(md.CREATEDAT AS DATE) BETWEEN @StartDate AND @EndDate
                        GROUP BY c.CUSTOMERNAME
                        ORDER BY c.CUSTOMERNAME";
                    using (var cmd = new FbCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@StartDate", startDate.Date);
                        cmd.Parameters.AddWithValue("@EndDate", endDate.Date);
                        using (var adapter = new FbDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            adapter.Fill(dt);
                            return dt;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في إنشاء ملخص خصم الشركات (حسب العميل):\n{ex.Message}", "خطأ",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }
        }

        public static DataTable GetSupplierDiscountSummaryByProduct(DateTime startDate, DateTime endDate)
        {
            try
            {
                using (var conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    string query = @"
                        SELECT 
                            COALESCE(p.PRODUCTNAME, '') AS PRODUCTNAME_AR,
                            COUNT(md.MARKETDISCOUNTID) AS RECORDCOUNT_AR,
                            SUM(COALESCE(md.SUPPLIER_DISCOUNT, 0)) AS SUPPLIER_DISCOUNT_AR,
                            SUM(COALESCE(md.CUSTOMER_DISCOUNT, 0)) AS CUSTOMER_DISCOUNT_AR,
                            SUM(COALESCE(md.AMOUNT, 0)) AS AMOUNT_AR
                        FROM MARKETDISCOUNTS md
                        LEFT JOIN PRODUCTS p ON md.PRODUCTID = p.PRODUCTID
                        WHERE CAST(md.CREATEDAT AS DATE) BETWEEN @StartDate AND @EndDate
                        GROUP BY p.PRODUCTNAME
                        ORDER BY p.PRODUCTNAME";
                    using (var cmd = new FbCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@StartDate", startDate.Date);
                        cmd.Parameters.AddWithValue("@EndDate", endDate.Date);
                        using (var adapter = new FbDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            adapter.Fill(dt);
                            return dt;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في إنشاء ملخص خصم الشركات (حسب المنتج):\n{ex.Message}", "خطأ",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }
        }

        public static DataTable GetBatchRebateSummaryBySupplier(DateTime startDate, DateTime endDate)
        {
            try
            {
                using (var conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    string query = @"
                        SELECT 
                            COALESCE(s.SUPPLIERNAME, '') AS SUPPLIERNAME_AR,
                            COALESCE(p.PRODUCTNAME, '') AS PRODUCTNAME_AR,
                            bc.ADJUSTMENTID AS VOUCHERID_AR,
                            bc.CREATEDAT AS CREATEDAT_AR,
                            f.QUANTITY AS QUANTITY_AR,
                            COALESCE(bc.INVENTORYIMPACT, 0) AS INVENTORY_IMPACT_AR,
                            COALESCE(bc.COGSIMPACT, 0) AS COGS_IMPACT_AR
                        FROM BATCHCOSTADJUSTMENTS bc
                        LEFT JOIN SUPPLIERS s ON bc.SUPPLIERID = s.SUPPLIERID
                        INNER JOIN INVENTORYFIFOLAYERS f ON f.LAYERID = bc.LAYERID
                        LEFT JOIN PRODUCTS p ON p.PRODUCTID = f.PRODUCTID
                        WHERE CAST(bc.CREATEDAT AS DATE) BETWEEN @StartDate AND @EndDate
                        ORDER BY s.SUPPLIERNAME, bc.CREATEDAT DESC";
                    using (var cmd = new FbCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@StartDate", startDate.Date);
                        cmd.Parameters.AddWithValue("@EndDate", endDate.Date);
                        using (var adapter = new FbDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            adapter.Fill(dt);
                            return dt;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في إنشاء ملخص البونصة (حسب الشركة):\n{ex.Message}", "خطأ",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }
        }

        public static DataTable GetBatchRebateSummaryByProduct(DateTime startDate, DateTime endDate)
        {
            try
            {
                using (var conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    string query = @"
                        SELECT 
                            COALESCE(p.PRODUCTNAME, '') AS PRODUCTNAME_AR,
                            COUNT(bc.ADJUSTMENTID) AS ADJCOUNT_AR,
                            SUM(COALESCE(bc.INVENTORYIMPACT, 0)) AS INVENTORY_IMPACT_AR,
                            SUM(COALESCE(bc.COGSIMPACT, 0)) AS COGS_IMPACT_AR
                        FROM BATCHCOSTADJUSTMENTS bc
                        INNER JOIN INVENTORYFIFOLAYERS f ON f.LAYERID = bc.LAYERID
                        LEFT JOIN PRODUCTS p ON p.PRODUCTID = f.PRODUCTID
                        WHERE CAST(bc.CREATEDAT AS DATE) BETWEEN @StartDate AND @EndDate
                        GROUP BY p.PRODUCTNAME
                        ORDER BY p.PRODUCTNAME";
                    using (var cmd = new FbCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@StartDate", startDate.Date);
                        cmd.Parameters.AddWithValue("@EndDate", endDate.Date);
                        using (var adapter = new FbDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            adapter.Fill(dt);
                            return dt;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في إنشاء ملخص البونصة (حسب المنتج):\n{ex.Message}", "خطأ",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }
        }

        public static DataTable GetPurchaseReturnsReport(DateTime startDate, DateTime endDate)
        {
            try
            {
                using (var conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    string query = @"
                        SELECT 
                            PR.RETURNNUMBER AS RETURNNUMBER_AR,
                            PR.RETURNDATE AS RETURNDATE_AR,
                            S.SUPPLIERNAME AS SUPPLIERNAME_AR,
                            COALESCE(P.PRODUCTNAME, '') AS PRODUCTNAME_AR,
                            PR.TOTALRETURNAMOUNT AS TOTALAMOUNT_AR,
                            PR.RETURNREASON AS REASON_AR
                        FROM PURCHASERETURNS PR
                        LEFT JOIN SUPPLIERS S ON PR.SUPPLIERID = S.SUPPLIERID
                        LEFT JOIN PURCHASEINVOICES PI ON PR.PURCHASEID = PI.PURCHASEID
                        LEFT JOIN PURCHASERETURNITEMS PRI ON PR.RETURNID = PRI.RETURNID
                        LEFT JOIN PRODUCTS P ON PRI.PRODUCTID = P.PRODUCTID
                        WHERE CAST(PR.RETURNDATE AS DATE) BETWEEN @StartDate AND @EndDate
                        ORDER BY PR.RETURNDATE DESC";
                    using (var cmd = new FbCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@StartDate", startDate.Date);
                        cmd.Parameters.AddWithValue("@EndDate", endDate.Date);
                        using (var adapter = new FbDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            adapter.Fill(dt);
                            return dt;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في إنشاء تقرير مرتجع المشتريات:\n{ex.Message}", "خطأ",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }
        }

        /// <summary>
        /// تصدير تقرير بجميع الصيغ
        /// </summary>
        public static void ExportReport(DataTable report, string reportName)
        {
            try
            {
                var exportDialog = new Form
                {
                    Text = "تصدير التقرير",
                    Size = new System.Drawing.Size(400, 200),
                    StartPosition = FormStartPosition.CenterParent,
                    FormBorderStyle = FormBorderStyle.FixedDialog,
                    MaximizeBox = false,
                    MinimizeBox = false,
                    RightToLeft = RightToLeft.Yes,
                    RightToLeftLayout = true
                };

                var lblTitle = new Label
                {
                    Text = "اختر صيغة التصدير:",
                    Location = new System.Drawing.Point(20, 20),
                    Size = new System.Drawing.Size(350, 30),
                    Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold)
                };

                var btnExcel = new Button
                {
                    Text = "Excel (CSV)",
                    Location = new System.Drawing.Point(20, 60),
                    Size = new System.Drawing.Size(160, 40),
                    BackColor = System.Drawing.Color.FromArgb(46, 204, 113),
                    ForeColor = System.Drawing.Color.White,
                    FlatStyle = FlatStyle.Flat
                };
                btnExcel.Click += (s, e) =>
                {
                    ExcelExporter.ExportWithDialog(report, reportName);
                    exportDialog.Close();
                };

                var btnHTML = new Button
                {
                    Text = "HTML",
                    Location = new System.Drawing.Point(200, 60),
                    Size = new System.Drawing.Size(160, 40),
                    BackColor = System.Drawing.Color.FromArgb(52, 152, 219),
                    ForeColor = System.Drawing.Color.White,
                    FlatStyle = FlatStyle.Flat
                };
                btnHTML.Click += (s, e) =>
                {
                    HTMLExporter.ExportWithDialog(report, reportName);
                    exportDialog.Close();
                };

                var btnCancel = new Button
                {
                    Text = "إلغاء",
                    Location = new System.Drawing.Point(20, 110),
                    Size = new System.Drawing.Size(340, 35),
                    BackColor = System.Drawing.Color.FromArgb(149, 165, 166),
                    ForeColor = System.Drawing.Color.White,
                    FlatStyle = FlatStyle.Flat
                };
                btnCancel.Click += (s, e) => exportDialog.Close();

                exportDialog.Controls.Add(lblTitle);
                exportDialog.Controls.Add(btnExcel);
                exportDialog.Controls.Add(btnHTML);
                exportDialog.Controls.Add(btnCancel);

                exportDialog.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في التصدير:\n{ex.Message}", "خطأ",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
