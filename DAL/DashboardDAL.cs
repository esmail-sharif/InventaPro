using System;
using FirebirdSql.Data.FirebirdClient;
using InventaPro.Models;

namespace InventaPro.DAL
{
    public class DashboardDAL
    {
        public DashboardStats GetDashboardStats()
        {
            using (FbConnection conn = FirebirdConnection.GetConnection())
            {
                conn.Open();
                
                string query = @"
                    SELECT 
                        (SELECT COUNT(DISTINCT p.PRODUCTID) 
                         FROM PRODUCTS p
                         WHERE p.ISACTIVE = 1 
                           AND (SELECT COALESCE(SUM(st.QUANTITY), 0) FROM STOCKTRANSACTIONS st WHERE st.PRODUCTID = p.PRODUCTID) <= COALESCE(p.MINIMUMSTOCK, 10)) AS LOWSTOCKCOUNT,
                        
                        (SELECT COUNT(*) 
                         FROM PURCHASEDETAILS 
                         WHERE EXPIRYDATE IS NOT NULL 
                           AND (EXPIRYDATE - CURRENT_DATE) <= 30 
                           AND (EXPIRYDATE - CURRENT_DATE) > 0) AS NEAREXPIRYCOUNT,
                        
                        (SELECT COALESCE(SUM(TOTALAMOUNT - DISCOUNTAMOUNT - PAIDAMOUNT), 0) 
                         FROM SALEINVOICES 
                         WHERE (TOTALAMOUNT - DISCOUNTAMOUNT) > PAIDAMOUNT AND ISACTIVE = 1) AS TOTALPENDINGPAYMENTS,
                        
                        (SELECT COALESCE(SUM(TOTALAMOUNT - DISCOUNTAMOUNT), 0) 
                         FROM SALEINVOICES 
                         WHERE CAST(INVOICEDATE AS DATE) = CURRENT_DATE AND ISACTIVE = 1) AS TODAYSALES,
                        
                        (SELECT COALESCE(SUM(TOTALAMOUNT), 0) 
                         FROM PURCHASEINVOICES 
                         WHERE CAST(INVOICEDATE AS DATE) = CURRENT_DATE AND ISACTIVE = 1) AS TODAYPURCHASES,
                        
                        (SELECT 
                            COALESCE((SELECT SUM(TOTALAMOUNT - DISCOUNTAMOUNT) FROM SALEINVOICES WHERE CAST(INVOICEDATE AS DATE) = CURRENT_DATE AND ISACTIVE = 1), 0) -
                            COALESCE((SELECT SUM(TOTALAMOUNT) FROM SALERETURNS WHERE CAST(RETURNDATE AS DATE) = CURRENT_DATE), 0) -
                            (COALESCE((SELECT SUM(TOTALAMOUNT) FROM PURCHASEINVOICES WHERE CAST(INVOICEDATE AS DATE) = CURRENT_DATE AND ISACTIVE = 1), 0) -
                             COALESCE((SELECT SUM(TOTALRETURNAMOUNT) FROM PURCHASERETURNS WHERE CAST(RETURNDATE AS DATE) = CURRENT_DATE), 0))
                         FROM RDB$DATABASE) AS TODAYNETPROFIT,
                        
                        (SELECT COUNT(*) FROM PRODUCTS WHERE ISACTIVE = 1) AS TOTALPRODUCTS
                    FROM RDB$DATABASE";
                
                using (FbCommand cmd = new FbCommand(query, conn))
                {
                    using (FbDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new DashboardStats
                            {
                                LowStockCount = Convert.ToInt32(reader["LOWSTOCKCOUNT"]),
                                NearExpiryCount = Convert.ToInt32(reader["NEAREXPIRYCOUNT"]),
                                TotalPendingPayments = Convert.ToDecimal(reader["TOTALPENDINGPAYMENTS"]),
                                TodaySales = Convert.ToDecimal(reader["TODAYSALES"]),
                                TodayPurchases = Convert.ToDecimal(reader["TODAYPURCHASES"]),
                                TodayNetProfit = Convert.ToDecimal(reader["TODAYNETPROFIT"]),
                                TotalProducts = Convert.ToInt32(reader["TOTALPRODUCTS"])
                            };
                        }
                    }
                }
            }
            return new DashboardStats();
        }
    }
}
