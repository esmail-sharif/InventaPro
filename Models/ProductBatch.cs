using System;

namespace InventaPro.Models
{
    public class ProductBatch
    {
        public int BatchID { get; set; }
        public int ProductID { get; set; }
        public string BatchNumber { get; set; }
        public DateTime? ManufactureDate { get; set; }
        public DateTime? ExpiryDate { get; set; }
        public decimal Quantity { get; set; }
        public int? SupplierID { get; set; }
        public int? PurchaseID { get; set; }
        public string ProductName { get; set; }
        public string SupplierName { get; set; }
        
        public int DaysUntilExpiry
        {
            get
            {
                if (ExpiryDate.HasValue)
                    return (ExpiryDate.Value - DateTime.Now).Days;
                return int.MaxValue;
            }
        }
        
        public bool IsExpired => ExpiryDate.HasValue && ExpiryDate.Value < DateTime.Now;
        public bool IsNearExpiry => DaysUntilExpiry <= 30 && DaysUntilExpiry > 0;
    }
}
