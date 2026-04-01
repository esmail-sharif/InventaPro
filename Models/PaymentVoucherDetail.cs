namespace InventaPro.Models
{
    public class PaymentVoucherDetail
    {
        public int DetailID { get; set; }
        public int VoucherID { get; set; }
        
        // ربط بالفاتورة (بيع أو شراء)
        public int? SaleInvoiceID { get; set; }
        public int? PurchaseInvoiceID { get; set; }
        public string InvoiceNumber { get; set; }
        
        // معلومات المبلغ
        public decimal InvoiceTotalAmount { get; set; }
        public decimal PreviousPaidAmount { get; set; }
        public decimal PaidAmount { get; set; }
        public decimal RemainingAmount { get; set; }
        
        public string Notes { get; set; }
    }
}
