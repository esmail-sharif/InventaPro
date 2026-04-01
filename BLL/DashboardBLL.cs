using InventaPro.Models;
using InventaPro.DAL;

namespace InventaPro.BLL
{
    public class DashboardBLL
    {
        private DashboardDAL dashboardDAL = new DashboardDAL();

        public DashboardStats GetDashboardStats()
        {
            return dashboardDAL.GetDashboardStats();
        }

        public string GetAlertMessage(DashboardStats stats)
        {
            if (stats.LowStockCount > 0)
                return $"تنبيه: {stats.LowStockCount} منتج بحاجة إلى إعادة طلب";
            
            if (stats.NearExpiryCount > 0)
                return $"تنبيه: {stats.NearExpiryCount} منتج قارب على الانتهاء";
            
            return "لا توجد تنبيهات";
        }
    }
}
