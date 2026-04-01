using System;

namespace InventaPro.Models
{
    public class InvoiceTemplate
    {
        public int TemplateID { get; set; }
        public string TemplateName { get; set; }
        public string TemplateType { get; set; }
        public string HeaderHTML { get; set; }
        public string BodyHTML { get; set; }
        public string FooterHTML { get; set; }
        public string LogoPath { get; set; }
        public bool IsDefault { get; set; }
        public DateTime CreatedAt { get; set; }
        
        public bool IsSaleTemplate => TemplateType == "Sale";
        public bool IsPurchaseTemplate => TemplateType == "Purchase";
        public bool IsQuotationTemplate => TemplateType == "Quotation";
    }
}
