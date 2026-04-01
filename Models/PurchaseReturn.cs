using System;

namespace InventaPro.Models
{
    public class PurchaseReturn
    {
        public int ReturnID { get; set; }
        public string ReturnNumber { get; set; }
        public int? PurchaseID { get; set; }
        public int? SupplierID { get; set; }
        public DateTime ReturnDate { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal RefundAmount { get; set; }
        public string RefundMethod { get; set; }
        public string Reason { get; set; }
        public string Notes { get; set; }
        public string Status { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
        public int CreatedBy { get; set; }
        
        // للعرض فقط
        public string SupplierName { get; set; }
        public string PurchaseInvoiceNumber { get; set; }
    }
}
