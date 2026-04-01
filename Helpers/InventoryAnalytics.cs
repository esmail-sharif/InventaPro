using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace InventaPro.Helpers
{
    public class InventoryAnalytics
    {
        // حساب معدل الدوران
        public static decimal CalculateTurnoverRate(decimal costOfGoodsSold, decimal averageInventory)
        {
            if (averageInventory == 0) return 0;
            return costOfGoodsSold / averageInventory;
        }
        
        // حساب نقطة إعادة الطلب
        public static decimal CalculateReorderPoint(decimal averageDailySales, int leadTimeDays, decimal safetyStock)
        {
            return (averageDailySales * leadTimeDays) + safetyStock;
        }
        
        // تحليل المنتجات الراكدة
        public static DataTable GetSlowMovingProducts(DataTable salesData, int daysThreshold = 90)
        {
            var result = new DataTable();
            result.Columns.Add("ProductID", typeof(int));
            result.Columns.Add("ProductName", typeof(string));
            result.Columns.Add("DaysSinceLastSale", typeof(int));
            result.Columns.Add("CurrentStock", typeof(decimal));
            result.Columns.Add("Status", typeof(string));
            
            // هنا يمكن إضافة المنطق الفعلي
            return result;
        }
        
        // تحليل المنتجات الأكثر مبيعاً
        public static DataTable GetTopSellingProducts(DataTable salesData, int topCount = 10)
        {
            var result = new DataTable();
            result.Columns.Add("Rank", typeof(int));
            result.Columns.Add("ProductName", typeof(string));
            result.Columns.Add("TotalQuantity", typeof(decimal));
            result.Columns.Add("TotalRevenue", typeof(decimal));
            result.Columns.Add("TurnoverRate", typeof(decimal));
            
            return result;
        }
        
        // توقع الطلب
        public static decimal ForecastDemand(List<decimal> historicalSales, int periodsAhead = 1)
        {
            if (historicalSales == null || historicalSales.Count == 0)
                return 0;
            
            // متوسط متحرك بسيط
            decimal average = historicalSales.Average();
            
            // يمكن تحسينه باستخدام خوارزميات أكثر تعقيداً
            return average;
        }
        
        // تحليل قيمة المخزون
        public static Dictionary<string, decimal> AnalyzeInventoryValue(DataTable inventoryData)
        {
            var analysis = new Dictionary<string, decimal>
            {
                ["TotalValue"] = 0,
                ["AverageValue"] = 0,
                ["HighestValue"] = 0,
                ["LowestValue"] = 0
            };
            
            if (inventoryData == null || inventoryData.Rows.Count == 0)
                return analysis;
            
            // حساب القيم
            // يمكن إضافة المنطق الفعلي هنا
            
            return analysis;
        }
        
        // تحليل ABC (تصنيف المنتجات حسب الأهمية)
        public static DataTable PerformABCAnalysis(DataTable salesData)
        {
            var result = new DataTable();
            result.Columns.Add("ProductName", typeof(string));
            result.Columns.Add("Revenue", typeof(decimal));
            result.Columns.Add("RevenuePercentage", typeof(decimal));
            result.Columns.Add("CumulativePercentage", typeof(decimal));
            result.Columns.Add("Category", typeof(string)); // A, B, or C
            
            // A: 80% من الإيرادات (أهم المنتجات)
            // B: 15% من الإيرادات
            // C: 5% من الإيرادات
            
            return result;
        }
    }
}
