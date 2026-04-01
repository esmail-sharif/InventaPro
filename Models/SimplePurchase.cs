using System;

namespace InventaPro.Models
{
    /// <summary>
    /// نموذج بسيط للمشتريات للاستخدام مع Repository Pattern
    /// </summary>
    public class Purchase
    {
        public int PurchaseID { get; set; }
        public int ProductID { get; set; }
        public string ProductName { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal TotalPrice { get; set; }
        public DateTime PurchaseDate { get; set; }
        public string Supplier { get; set; }
        public string InvoiceNumber { get; set; }
        public string Notes { get; set; }
    }
}
