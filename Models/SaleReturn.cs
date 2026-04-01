using System;
using System.Collections.Generic;

namespace InventaPro.Models
{
    public class SaleReturn
    {
        public int ReturnID { get; set; }
        public string ReturnNumber { get; set; }
        public int? SaleID { get; set; }
        public int? CustomerID { get; set; }
        public DateTime ReturnDate { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal RefundAmount { get; set; }
        public string RefundMethod { get; set; }
        public string Reason { get; set; }
        public string Notes { get; set; }
        public string Status { get; set; }
        public int? CreatedBy { get; set; }
        public DateTime CreatedAt { get; set; }

        // Navigation properties
        public List<SaleReturnDetail> Details { get; set; }
    }

    public class SaleReturnDetail
    {
        public int ReturnDetailID { get; set; }
        public int ReturnID { get; set; }
        public int? SaleDetailID { get; set; }
        public int ProductID { get; set; }
        public int? UnitID { get; set; }
        public decimal Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal TotalPrice { get; set; }
        public string BatchNumber { get; set; }
        public string Notes { get; set; }

        // Snapshot fields for accurate COGS reversal
        public int? LayerID { get; set; }
        public decimal UnitCost { get; set; }

        // للعرض
        public string ProductName { get; set; }
        public string UnitName { get; set; }
    }
}
