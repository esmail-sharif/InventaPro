using System;

namespace InventaPro.Models
{
    public class RecurringInvoice
    {
        public int RecurringID { get; set; }
        public int CustomerID { get; set; }
        public string Frequency { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public DateTime? LastGenerated { get; set; }
        public DateTime? NextGeneration { get; set; }
        public bool IsActive { get; set; } = true;
        public string TemplateData { get; set; }
        public string CustomerName { get; set; }
        
        public bool IsDaily => Frequency == "Daily";
        public bool IsWeekly => Frequency == "Weekly";
        public bool IsMonthly => Frequency == "Monthly";
        public bool IsYearly => Frequency == "Yearly";
        
        public bool IsDueForGeneration => 
            IsActive && 
            NextGeneration.HasValue && 
            NextGeneration.Value <= DateTime.Now;
    }
}
