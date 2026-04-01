using System;
using System.Collections.Generic;

namespace InventaPro.Models
{
    public class PurchaseInvoice
    {
        public int PurchaseID { get; set; }
        public int SupplierID { get; set; }
        public string SupplierName { get; set; }
        public string InvoiceNumber { get; set; }
        public string SupplierInvoiceNumber { get; set; } // رقم فاتورة المورد
        public DateTime InvoiceDate { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal PaidAmount { get; set; }
        public DateTime? DueDate { get; set; }
        public string PaymentType { get; set; }
        public string Notes { get; set; }
        public string Status { get; set; }
        public DateTime CreatedAt { get; set; }
        public int? CreatedBy { get; set; }
        
        public List<PurchaseDetail> Details { get; set; }
    }

    public class PurchaseDetail
    {
        public int PurchaseDetailID { get; set; }
        public int PurchaseID { get; set; }
        public int ProductID { get; set; }
        public string ProductName { get; set; }
        public decimal Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal TotalPrice { get; set; }
        public DateTime? ProductionDate { get; set; }
        public DateTime? ExpiryDate { get; set; }
        public string BatchNumber { get; set; }
        public int? UnitID { get; set; }
        public int AdjustmentCount { get; set; }
    }
}
