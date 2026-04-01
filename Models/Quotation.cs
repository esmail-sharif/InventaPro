using System;

namespace InventaPro.Models
{
    public class Quotation
    {
        public int QuotationID { get; set; }
        public string QuotationNumber { get; set; }
        public int CustomerID { get; set; }
        public DateTime QuotationDate { get; set; }
        public DateTime ValidUntil { get; set; }
        public decimal TotalAmount { get; set; }
        public string Status { get; set; } = "Pending";
        public int? ConvertedToSaleID { get; set; }
        public string Notes { get; set; }
        public string CustomerName { get; set; }
        
        public bool IsPending => Status == "Pending";
        public bool IsAccepted => Status == "Accepted";
        public bool IsRejected => Status == "Rejected";
        public bool IsConverted => Status == "Converted";
        public bool IsExpired => ValidUntil < DateTime.Now && Status == "Pending";
        
        public int DaysUntilExpiry => (ValidUntil - DateTime.Now).Days;
    }
}
