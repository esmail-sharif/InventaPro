using System;
using System.Collections.Generic;
using System.Data;
using FirebirdSql.Data.FirebirdClient;
using InventaPro.DAL;

namespace InventaPro.Helpers
{
    /// <summary>
    /// نظام التنبيهات الذكية
    /// </summary>
    public class SmartAlerts
    {
        /// <summary>
        /// نموذج التنبيه
        /// </summary>
        public class Alert
        {
            public string Type { get; set; } // نوع التنبيه
            public string Title { get; set; } // العنوان
            public string Message { get; set; } // الرسالة
            public string Severity { get; set; } // الخطورة: عالي، متوسط، منخفض
            public DateTime CreatedAt { get; set; } // وقت الإنشاء
            public object Data { get; set; } // بيانات إضافية
        }

        /// <summary>
        /// الحصول على جميع التنبيهات
        /// </summary>
        public static List<Alert> GetAllAlerts()
        {
            List<Alert> alerts = new List<Alert>();

            alerts.AddRange(GetOutOfStockAlerts());
            alerts.AddRange(GetLowStockAlerts());
            alerts.AddRange(GetOverdueInvoicesAlerts());
            alerts.AddRange(GetExpiringProductsAlerts());
            alerts.AddRange(GetHighDebtCustomersAlerts());
            alerts.AddRange(GetHighDebtSuppliersAlerts());
            alerts.AddRange(GetInactiveProductsAlerts());
            alerts.AddRange(GetBackupReminderAlerts());

            return alerts;
        }

        /// <summary>
        /// تنبيهات المنتجات النافذة
        /// </summary>
        public static List<Alert> GetOutOfStockAlerts()
        {
            List<Alert> alerts = new List<Alert>();

            try
            {
                using (var conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    string query = @"
                        SELECT 
                            P.PRODUCTID,
                            P.INTERNALCODE,
                            P.PRODUCTNAME,
                            COALESCE((SELECT SUM(ST.QUANTITY) FROM STOCKTRANSACTIONS ST WHERE ST.PRODUCTID = P.PRODUCTID), 0) AS CURRENTSTOCK
                        FROM PRODUCTS P
                        WHERE P.ISACTIVE = 1 
                          AND COALESCE((SELECT SUM(ST.QUANTITY) FROM STOCKTRANSACTIONS ST WHERE ST.PRODUCTID = P.PRODUCTID), 0) <= 0
                        ORDER BY P.PRODUCTNAME";

                    using (var cmd = new FbCommand(query, conn))
                    {
                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                alerts.Add(new Alert
                                {
                                    Type = "OutOfStock",
                                    Title = "منتج نفذ من المخزون",
                                    Message = $"المنتج '{reader["PRODUCTNAME"]}' (كود: {reader["INTERNALCODE"]}) نفذ من المخزون",
                                    Severity = "عالي",
                                    CreatedAt = DateTime.Now,
                                    Data = new
                                    {
                                        ProductID = reader["PRODUCTID"],
                                        ProductName = reader["PRODUCTNAME"],
                                        CurrentStock = reader["CURRENTSTOCK"]
                                    }
                                });
                            }
                        }
                    }
                }
            }
            catch
            {
                // تجاهل الأخطاء
            }

            return alerts;
        }

        /// <summary>
        /// تنبيهات المنتجات المنخفضة
        /// </summary>
        public static List<Alert> GetLowStockAlerts()
        {
            List<Alert> alerts = new List<Alert>();

            try
            {
                using (var conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    string query = @"
                        SELECT 
                            P.PRODUCTID,
                            P.INTERNALCODE,
                            P.PRODUCTNAME,
                            COALESCE((SELECT SUM(ST.QUANTITY) FROM STOCKTRANSACTIONS ST WHERE ST.PRODUCTID = P.PRODUCTID), 0) AS CURRENTSTOCK,
                            P.MINIMUMSTOCK
                        FROM PRODUCTS P
                        WHERE P.ISACTIVE = 1 
                          AND COALESCE((SELECT SUM(ST.QUANTITY) FROM STOCKTRANSACTIONS ST WHERE ST.PRODUCTID = P.PRODUCTID), 0) > 0
                          AND COALESCE((SELECT SUM(ST.QUANTITY) FROM STOCKTRANSACTIONS ST WHERE ST.PRODUCTID = P.PRODUCTID), 0) <= P.MINIMUMSTOCK
                        ORDER BY 4 ASC";

                    using (var cmd = new FbCommand(query, conn))
                    {
                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                alerts.Add(new Alert
                                {
                                    Type = "LowStock",
                                    Title = "منتج قارب على الانتهاء",
                                    Message = $"المنتج '{reader["PRODUCTNAME"]}' (كود: {reader["INTERNALCODE"]}) " +
                                             $"الكمية الحالية: {reader["CURRENTSTOCK"]} - الحد الأدنى: {reader["MINIMUMSTOCK"]}",
                                    Severity = "متوسط",
                                    CreatedAt = DateTime.Now,
                                    Data = new
                                    {
                                        ProductID = reader["PRODUCTID"],
                                        ProductName = reader["PRODUCTNAME"],
                                        CurrentStock = reader["CURRENTSTOCK"],
                                        MinimumStock = reader["MINIMUMSTOCK"]
                                    }
                                });
                            }
                        }
                    }
                }
            }
            catch
            {
                // تجاهل الأخطاء
            }

            return alerts;
        }

        /// <summary>
        /// تنبيهات الفواتير المتأخرة
        /// </summary>
        public static List<Alert> GetOverdueInvoicesAlerts()
        {
            List<Alert> alerts = new List<Alert>();

            try
            {
                using (var conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    
                    // فواتير البيع المتأخرة (متوافق Firebird: DATEDIFF و SALEINVOICES)
                    string salesQuery = @"
                        SELECT 
                            S.SALEID,
                            S.INVOICENUMBER,
                            COALESCE(C.CUSTOMERNAME, 'نقدي') AS CUSTOMERNAME,
                            (S.TOTALAMOUNT - COALESCE(S.PAIDAMOUNT, 0)) AS REMAININGAMOUNT,
                            S.INVOICEDATE,
                            DATEDIFF(DAY, CAST(S.INVOICEDATE AS DATE), CURRENT_DATE) AS DAYSOVERDUE
                        FROM SALEINVOICES S
                        LEFT JOIN CUSTOMERS C ON S.CUSTOMERID = C.CUSTOMERID
                        WHERE (S.TOTALAMOUNT - COALESCE(S.PAIDAMOUNT, 0)) > 0
                          AND COALESCE(S.PAYMENTTYPE, '') = 'آجل'
                          AND DATEDIFF(DAY, CAST(S.INVOICEDATE AS DATE), CURRENT_DATE) > 30
                        ORDER BY DAYSOVERDUE DESC";

                    using (var cmd = new FbCommand(salesQuery, conn))
                    {
                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                int daysOverdue = Convert.ToInt32(reader["DAYSOVERDUE"]);
                                string customerName = reader["CUSTOMERNAME"]?.ToString() ?? "نقدي";
                                decimal remaining = Convert.ToDecimal(reader["REMAININGAMOUNT"]);

                                alerts.Add(new Alert
                                {
                                    Type = "OverdueSale",
                                    Title = "فاتورة بيع متأخرة",
                                    Message = $"فاتورة رقم {reader["INVOICENUMBER"]} للعميل '{customerName}' " +
                                             $"متأخرة {daysOverdue} يوم - المبلغ المتبقي: {remaining:N2} ريال",
                                    Severity = daysOverdue > 60 ? "عالي" : "متوسط",
                                    CreatedAt = DateTime.Now,
                                    Data = new
                                    {
                                        SaleID = reader["SALEID"],
                                        InvoiceNumber = reader["INVOICENUMBER"],
                                        CustomerName = customerName,
                                        RemainingAmount = remaining,
                                        DaysOverdue = daysOverdue
                                    }
                                });
                            }
                        }
                    }
                }
            }
            catch
            {
                // تجاهل الأخطاء
            }

            return alerts;
        }

        /// <summary>
        /// تنبيهات المنتجات قاربة الانتهاء
        /// </summary>
        public static List<Alert> GetExpiringProductsAlerts()
        {
            List<Alert> alerts = new List<Alert>();

            try
            {
                using (var conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    string query = @"
                        SELECT 
                            PD.PURCHASEDETAILID,
                            P.PRODUCTNAME,
                            PD.QUANTITY,
                            PD.EXPIRYDATE,
                            DATEDIFF(DAY, CURRENT_DATE, CAST(PD.EXPIRYDATE AS DATE)) AS DAYSUNTILEXPIRY
                        FROM PURCHASEDETAILS PD
                        INNER JOIN PRODUCTS P ON PD.PRODUCTID = P.PRODUCTID
                        WHERE PD.EXPIRYDATE IS NOT NULL
                          AND CAST(PD.EXPIRYDATE AS DATE) >= CURRENT_DATE
                          AND DATEDIFF(DAY, CURRENT_DATE, CAST(PD.EXPIRYDATE AS DATE)) <= 30
                        ORDER BY PD.EXPIRYDATE ASC";

                    using (var cmd = new FbCommand(query, conn))
                    {
                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                int daysUntilExpiry = Convert.ToInt32(reader["DAYSUNTILEXPIRY"]);
                                DateTime expiryDate = Convert.ToDateTime(reader["EXPIRYDATE"]);

                                alerts.Add(new Alert
                                {
                                    Type = "ExpiringProduct",
                                    Title = "منتج قارب تاريخ الانتهاء",
                                    Message = $"المنتج '{reader["PRODUCTNAME"]}' سينتهي بعد {daysUntilExpiry} يوم " +
                                             $"(تاريخ الانتهاء: {expiryDate:yyyy-MM-dd})",
                                    Severity = daysUntilExpiry <= 7 ? "عالي" : "متوسط",
                                    CreatedAt = DateTime.Now,
                                    Data = new
                                    {
                                        ProductName = reader["PRODUCTNAME"],
                                        Quantity = reader["QUANTITY"],
                                        ExpiryDate = expiryDate,
                                        DaysUntilExpiry = daysUntilExpiry
                                    }
                                });
                            }
                        }
                    }
                }
            }
            catch
            {
                // تجاهل الأخطاء
            }

            return alerts;
        }

        /// <summary>
        /// تنبيهات العملاء ذوي الديون العالية
        /// </summary>
        public static List<Alert> GetHighDebtCustomersAlerts()
        {
            List<Alert> alerts = new List<Alert>();

            try
            {
                using (var conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    string query = @"
                        SELECT 
                            C.CUSTOMERID,
                            C.CUSTOMERNAME,
                            SUM(S.TOTALAMOUNT - COALESCE(S.PAIDAMOUNT, 0)) AS TOTALDEBT,
                            COUNT(S.SALEID) AS INVOICECOUNT
                        FROM CUSTOMERS C
                        INNER JOIN SALEINVOICES S ON C.CUSTOMERID = S.CUSTOMERID
                        WHERE (S.TOTALAMOUNT - COALESCE(S.PAIDAMOUNT, 0)) > 0
                        GROUP BY C.CUSTOMERID, C.CUSTOMERNAME
                        HAVING SUM(S.TOTALAMOUNT - COALESCE(S.PAIDAMOUNT, 0)) > 10000
                        ORDER BY TOTALDEBT DESC";

                    using (var cmd = new FbCommand(query, conn))
                    {
                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                decimal totalDebt = Convert.ToDecimal(reader["TOTALDEBT"]);

                                alerts.Add(new Alert
                                {
                                    Type = "HighDebtCustomer",
                                    Title = "عميل بديون عالية",
                                    Message = $"العميل '{reader["CUSTOMERNAME"]}' لديه ديون بقيمة {totalDebt:N2} ريال " +
                                             $"على {reader["INVOICECOUNT"]} فاتورة",
                                    Severity = totalDebt > 50000 ? "عالي" : "متوسط",
                                    CreatedAt = DateTime.Now,
                                    Data = new
                                    {
                                        CustomerID = reader["CUSTOMERID"],
                                        CustomerName = reader["CUSTOMERNAME"],
                                        TotalDebt = totalDebt,
                                        InvoiceCount = reader["INVOICECOUNT"]
                                    }
                                });
                            }
                        }
                    }
                }
            }
            catch
            {
                // تجاهل الأخطاء
            }

            return alerts;
        }

        /// <summary>
        /// تنبيهات الموردين ذوي المستحقات العالية
        /// </summary>
        public static List<Alert> GetHighDebtSuppliersAlerts()
        {
            List<Alert> alerts = new List<Alert>();

            try
            {
                using (var conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    string query = @"
                        SELECT 
                            SUP.SUPPLIERID,
                            SUP.SUPPLIERNAME,
                            SUM(P.TOTALAMOUNT - COALESCE(P.PAIDAMOUNT, 0)) AS TOTALDEBT,
                            COUNT(P.PURCHASEID) AS INVOICECOUNT
                        FROM SUPPLIERS SUP
                        INNER JOIN PURCHASEINVOICES P ON SUP.SUPPLIERID = P.SUPPLIERID
                        WHERE (P.TOTALAMOUNT - COALESCE(P.PAIDAMOUNT, 0)) > 0
                        GROUP BY SUP.SUPPLIERID, SUP.SUPPLIERNAME
                        HAVING SUM(P.TOTALAMOUNT - COALESCE(P.PAIDAMOUNT, 0)) > 10000
                        ORDER BY TOTALDEBT DESC";

                    using (var cmd = new FbCommand(query, conn))
                    {
                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                decimal totalDebt = Convert.ToDecimal(reader["TOTALDEBT"]);

                                alerts.Add(new Alert
                                {
                                    Type = "HighDebtSupplier",
                                    Title = "مورد بمستحقات عالية",
                                    Message = $"المورد '{reader["SUPPLIERNAME"]}' لديه مستحقات بقيمة {totalDebt:N2} ريال " +
                                             $"على {reader["INVOICECOUNT"]} فاتورة توريد",
                                    Severity = totalDebt > 50000 ? "عالي" : "متوسط",
                                    CreatedAt = DateTime.Now,
                                    Data = new
                                    {
                                        SupplierID = reader["SUPPLIERID"],
                                        SupplierName = reader["SUPPLIERNAME"],
                                        TotalDebt = totalDebt,
                                        InvoiceCount = reader["INVOICECOUNT"]
                                    }
                                });
                            }
                        }
                    }
                }
            }
            catch
            {
                // تجاهل الأخطاء
            }

            return alerts;
        }

        /// <summary>
        /// تنبيهات المنتجات غير النشطة
        /// </summary>
        public static List<Alert> GetInactiveProductsAlerts()
        {
            List<Alert> alerts = new List<Alert>();

            try
            {
                using (var conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    string query = @"
                        SELECT 
                            P.PRODUCTID,
                            P.INTERNALCODE,
                            P.PRODUCTNAME,
                            COALESCE((SELECT SUM(ST.QUANTITY) FROM STOCKTRANSACTIONS ST WHERE ST.PRODUCTID = P.PRODUCTID), 0) AS CURRENTSTOCK,
                            COALESCE(LastSale.LASTSALEDATE, P.CREATEDAT) AS LASTACTIVITY
                        FROM PRODUCTS P
                        LEFT JOIN (
                            SELECT 
                                SD.PRODUCTID,
                                MAX(CAST(S.INVOICEDATE AS DATE)) AS LASTSALEDATE
                            FROM SALEDETAILS SD
                            INNER JOIN SALEINVOICES S ON SD.SALEID = S.SALEID
                            GROUP BY SD.PRODUCTID
                        ) LastSale ON P.PRODUCTID = LastSale.PRODUCTID
                        WHERE P.ISACTIVE = 1
                          AND COALESCE((SELECT SUM(ST.QUANTITY) FROM STOCKTRANSACTIONS ST WHERE ST.PRODUCTID = P.PRODUCTID), 0) > 0
                          AND (CURRENT_DATE - CAST(COALESCE(LastSale.LASTSALEDATE, P.CREATEDAT) AS DATE)) > 90
                        ORDER BY LASTACTIVITY ASC";

                    using (var cmd = new FbCommand(query, conn))
                    {
                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                object la = reader["LASTACTIVITY"] ?? reader["LastActivity"];
                                DateTime lastActivity = la != null && la != DBNull.Value ? Convert.ToDateTime(la) : DateTime.MinValue;
                                int daysSinceActivity = (DateTime.Now - lastActivity).Days;
                                object pn = reader["PRODUCTNAME"] ?? reader["ProductName"];
                                object ic = reader["INTERNALCODE"] ?? reader["InternalCode"];
                                object cs = reader["CURRENTSTOCK"] ?? reader["CurrentStock"];

                                alerts.Add(new Alert
                                {
                                    Type = "InactiveProduct",
                                    Title = "منتج راكد",
                                    Message = $"المنتج '{pn}' (كود: {ic}) " +
                                             $"لم يتم بيعه منذ {daysSinceActivity} يوم - الكمية المتوفرة: {cs}",
                                    Severity = "منخفض",
                                    CreatedAt = DateTime.Now,
                                    Data = new
                                    {
                                        ProductID = reader["PRODUCTID"] ?? reader["ProductID"],
                                        ProductName = pn,
                                        CurrentStock = cs,
                                        DaysSinceActivity = daysSinceActivity
                                    }
                                });
                            }
                        }
                    }
                }
            }
            catch
            {
                // تجاهل الأخطاء
            }

            return alerts;
        }

        /// <summary>
        /// الحصول على عدد التنبيهات حسب الخطورة
        /// </summary>
        public static Dictionary<string, int> GetAlertCountsBySeverity()
        {
            var alerts = GetAllAlerts();
            var counts = new Dictionary<string, int>
            {
                { "عالي", 0 },
                { "متوسط", 0 },
                { "منخفض", 0 }
            };

            foreach (var alert in alerts)
            {
                if (counts.ContainsKey(alert.Severity))
                {
                    counts[alert.Severity]++;
                }
            }

            return counts;
        }

        /// <summary>
        /// الحصول على ملخص التنبيهات
        /// </summary>
        public static string GetAlertsSummary()
        {
            var alerts = GetAllAlerts();
            var counts = GetAlertCountsBySeverity();

            if (alerts.Count == 0)
            {
                return "✅ لا توجد تنبيهات - كل شيء على ما يرام";
            }

            return $"⚠️ لديك {alerts.Count} تنبيه: " +
                   $"عالي ({counts["عالي"]}) | " +
                   $"متوسط ({counts["متوسط"]}) | " +
                   $"منخفض ({counts["منخفض"]})";
        }

        /// <summary>
        /// تنبيه تذكير بالنسخ الاحتياطي عند الحاجة
        /// </summary>
        public static List<Alert> GetBackupReminderAlerts()
        {
            var alerts = new List<Alert>();
            try
            {
                if (BackupManager.ShouldRemindBackup())
                {
                    DateTime? last = BackupManager.GetLastBackupDate();
                    int days = last.HasValue ? (DateTime.Now - last.Value).Days : int.MaxValue;
                    string msg = last.HasValue
                        ? $"آخر نسخة احتياطية منذ {days} يوم. يُنصح بإنشاء نسخة جديدة."
                        : "لا توجد أي نسخة احتياطية. يُنصح بإنشاء نسخة الآن.";
                    alerts.Add(new Alert
                    {
                        Type = "BackupReminder",
                        Title = "تذكير النسخ الاحتياطي",
                        Message = msg,
                        Severity = days >= 30 || !last.HasValue ? "متوسط" : "منخفض",
                        CreatedAt = DateTime.Now,
                        Data = new { LastBackupDate = last }
                    });
                }
            }
            catch
            {
                // تجاهل الأخطاء
            }
            return alerts;
        }
    }
}
