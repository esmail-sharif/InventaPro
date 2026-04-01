namespace InventaPro.Models
{
    public class DashboardStats
    {
        public int LowStockCount { get; set; }
        public int NearExpiryCount { get; set; }
        public decimal TotalPendingPayments { get; set; }
        public decimal TodaySales { get; set; }
        public decimal TodayPurchases { get; set; }
        public decimal TodayNetProfit { get; set; }
        public int TotalProducts { get; set; }
    }
}
