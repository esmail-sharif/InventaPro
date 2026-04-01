using System;
using System.Collections.Generic;

namespace InventaPro.Models
{
    public class SaleInvoice
    {
        public int SaleID { get; set; }
        public int? CustomerID { get; set; }
        public string CustomerName { get; set; }
        public string InvoiceNumber { get; set; }
        public DateTime InvoiceDate { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal DiscountAmount { get; set; }
        public decimal NetAmount { get; set; }
        public decimal PaidAmount { get; set; }
        public DateTime? DueDate { get; set; }
        public string PaymentType { get; set; }
        public int ReturnAllowedDays { get; set; }
        public int? PriceCategoryID { get; set; } // فئة السعر على مستوى الفاتورة
        public decimal TotalCost { get; set; } // إجمالي تكلفة الشراء (رأس المال)
        public decimal TotalProfit { get; set; } // إجمالي الربح
        public string Notes { get; set; }
        public string Status { get; set; }
        public DateTime CreatedAt { get; set; }
        public int? CreatedBy { get; set; }
        
        /// <summary>معرف المورد صاحب الفاتورة (لمبيعات الموردين).</summary>
        public int? SupplierID { get; set; }
        /// <summary>اسم المورد (للعرض في الفاتورة).</summary>
        public string SupplierName { get; set; }
        /// <summary>هاتف المورد (للعرض في الفاتورة).</summary>
        public string SupplierPhone { get; set; }
        /// <summary>عنوان المورد (للعرض في الفاتورة).</summary>
        public string SupplierAddress { get; set; }
        /// <summary>رقم الفاتورة الخاص بالمورد.</summary>
        public string SupplierInvoiceNumber { get; set; }

        public List<SaleDetail> Details { get; set; }
    }

    public class SaleDetail
    {
        public int SaleDetailID { get; set; }
        public int SaleID { get; set; }
        public int ProductID { get; set; }
        public string ProductName { get; set; }
        public decimal Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal TotalPrice { get; set; }
        public int? UnitID { get; set; }
        public int? PriceCategoryID { get; set; } // فئة السعر لكل منتج
        public string PriceCategoryName { get; set; } // اسم فئة السعر للعرض
        public decimal PurchasePrice { get; set; } // سعر الشراء للمنتج (لحساب الربح)
        public decimal TotalCost { get; set; } // إجمالي التكلفة = Quantity × PurchasePrice
        public decimal Profit { get; set; } // الربح = TotalPrice - TotalCost
        /// <summary>مصدر استهلاك الكمية عند البيع: 0=تلقائي، 1=مخفّض، 2=عادي، >2=رقم التخفيض المحدد.</summary>
        public int ConsumePreference { get; set; }
        public string BatchNumber { get; set; }
        public DateTime? ExpiryDate { get; set; }
        public string ExpiryDateDisplay => ExpiryDate.HasValue ? ExpiryDate.Value.ToString("yyyy-MM-dd") : "";
        public int AdjustmentCount { get; set; }

        // New Snapshot Fields
        public int? LayerID { get; set; }
        public decimal UnitCost { get; set; }
        public int? MarketDiscountID { get; set; }
        public bool IsDiscounted { get; set; }
    }

    public class Customer
    {
        public int CustomerID { get; set; }
        public string CustomerName { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public string Address { get; set; }
        public decimal CreditLimit { get; set; }
        public bool IsActive { get; set; }
    }
}
