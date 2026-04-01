using System;

namespace InventaPro.Models
{
    public class OnlinePayment
    {
        public int PaymentID { get; set; }
        public int InvoiceID { get; set; }
        public string Gateway { get; set; }
        public string TransactionID { get; set; }
        public decimal Amount { get; set; }
        public string Currency { get; set; } = "SAR";
        public string Status { get; set; }
        public DateTime PaymentDate { get; set; }
        public string ResponseData { get; set; }
        
        public bool IsPending => Status == "Pending";
        public bool IsSuccess => Status == "Success";
        public bool IsFailed => Status == "Failed";
        public bool IsRefunded => Status == "Refunded";
        
        public bool IsStripe => Gateway == "Stripe";
        public bool IsPayPal => Gateway == "PayPal";
    }
}
