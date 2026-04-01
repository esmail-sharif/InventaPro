using System;

namespace InventaPro.Models
{
    public class PaymentInvoice
    {
        public int PaymentID { get; set; }
        public string PaymentNumber { get; set; }
        public DateTime PaymentDate { get; set; }
        
        // نوع الحساب: Customer أو Supplier
        public string AccountType { get; set; }
        public int AccountID { get; set; }
        public string AccountName { get; set; }
        
        // الفاتورة الأصلية
        public string OriginalInvoiceType { get; set; } // Sale أو Purchase
        public int OriginalInvoiceID { get; set; }
        public string OriginalInvoiceNumber { get; set; }
        
        // معلومات الدفع
        public decimal Amount { get; set; }
        public string PaymentMethod { get; set; }
        
        // معلومات إضافية
        public string ReferenceNumber { get; set; }
        public string BankName { get; set; }
        public DateTime? CheckDate { get; set; }
        
        public string Notes { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
        public int? CreatedBy { get; set; }
        public string CreatedByName { get; set; }
    }
}
