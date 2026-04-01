using System;

namespace InventaPro.Models
{
    public class PurchaseOrder
    {
        public int OrderID { get; set; }
        public string OrderNumber { get; set; }
        public int SupplierID { get; set; }
        public DateTime OrderDate { get; set; }
        public DateTime? ExpectedDelivery { get; set; }
        public decimal TotalAmount { get; set; }
        public string Status { get; set; } = "Pending";
        public int? ConvertedToPurchaseID { get; set; }
        public string Notes { get; set; }
        public string SupplierName { get; set; }
        
        public bool IsPending => Status == "Pending";
        public bool IsApproved => Status == "Approved";
        public bool IsReceived => Status == "Received";
        public bool IsCancelled => Status == "Cancelled";
        
        public int DaysUntilDelivery => 
            ExpectedDelivery.HasValue ? 
            (ExpectedDelivery.Value - DateTime.Now).Days : 0;
    }
}
