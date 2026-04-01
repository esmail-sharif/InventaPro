using System;

namespace InventaPro.Models
{
    public class PaymentVoucher
    {
        public int VoucherID { get; set; }
        public string VoucherNumber { get; set; }
        public string VoucherType { get; set; } // 'قبض' أو 'صرف'
        public DateTime VoucherDate { get; set; }
        
        // معلومات الطرف
        public int? CustomerID { get; set; }
        public int? SupplierID { get; set; }
        public string PartyName { get; set; }
        
        // معلومات المبلغ
        public decimal TotalAmount { get; set; }
        public string PaymentMethod { get; set; } // 'نقدي', 'شيك', 'تحويل بنكي', 'بطاقة'
        
        // معلومات إضافية
        public string CheckNumber { get; set; }
        public DateTime? CheckDate { get; set; }
        public string BankName { get; set; }
        public string TransferReference { get; set; }
        
        public string Notes { get; set; }
        public string Status { get; set; }
        public bool IsActive { get; set; }
        
        public DateTime CreatedAt { get; set; }
        public int CreatedBy { get; set; }
    }
}
