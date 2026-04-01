using System;
using System.Collections.Generic;

namespace InventaPro.Models
{
    public class InventoryCount
    {
        public int CountID { get; set; }
        public string CountNumber { get; set; }
        public DateTime CountDate { get; set; }
        public string Status { get; set; }
        public string Notes { get; set; }
        public decimal TotalDifference { get; set; }
        public int? CreatedBy { get; set; }
        public int? CompletedBy { get; set; }
        public DateTime? CompletedAt { get; set; }
        public DateTime CreatedAt { get; set; }

        // Navigation
        public List<InventoryCountDetail> Details { get; set; }
    }

    public class InventoryCountDetail
    {
        public int CountDetailID { get; set; }
        public int CountID { get; set; }
        public int ProductID { get; set; }
        public int? UnitID { get; set; }
        public decimal SystemQuantity { get; set; }
        public decimal ActualQuantity { get; set; }
        public decimal Difference { get; set; }
        public decimal? UnitCost { get; set; }
        public decimal? DifferenceValue { get; set; }
        public string Reason { get; set; }
        public string Notes { get; set; }

        // للعرض
        public string ProductName { get; set; }
        public string UnitName { get; set; }
    }
}
