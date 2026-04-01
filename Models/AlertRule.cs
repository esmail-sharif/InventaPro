namespace InventaPro.Models
{
    public class AlertRule
    {
        public int RuleID { get; set; }
        public string RuleName { get; set; }
        public string AlertType { get; set; }
        public decimal? Threshold { get; set; }
        public string NotificationMethod { get; set; }
        public string Recipients { get; set; }
        public bool IsActive { get; set; } = true;
        
        public bool IsLowStockAlert => AlertType == "LowStock";
        public bool IsExpiryAlert => AlertType == "Expiry";
        public bool IsHighValueAlert => AlertType == "HighValue";
    }
}
