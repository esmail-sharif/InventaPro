using System;

namespace InventaPro.Models
{
    /// <summary>فترة محاسبية لقفل الفترات (Period Locking)</summary>
    public class AccountingPeriod
    {
        public int PeriodID { get; set; }
        public string PeriodName { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string Status { get; set; }
        public bool AllowAdminOverride { get; set; }
        public DateTime? CreatedAt { get; set; }
        public int? CreatedBy { get; set; }
        public DateTime? ClosedAt { get; set; }
        public int? ClosedBy { get; set; }
    }
}
