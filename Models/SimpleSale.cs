using System;

namespace InventaPro.Models
{
    /// <summary>
    /// نموذج بسيط للمبيعات للاستخدام مع Repository Pattern
    /// </summary>
    public class Sale
    {
        public int SaleID { get; set; }
        public string InvoiceNumber { get; set; }
        public int ProductID { get; set; }
        public string ProductName { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal TotalPrice { get; set; }
        public DateTime SaleDate { get; set; }
        public string CustomerName { get; set; }
        public string PaymentMethod { get; set; }
        public string Notes { get; set; }
    }
}
