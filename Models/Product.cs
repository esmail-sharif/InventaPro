using System;

namespace InventaPro.Models
{
    public class Product
    {
        public int ProductID { get; set; }
        public string InternalCode { get; set; }
        public string SupplierCode { get; set; }
        public string Barcode { get; set; }
        public string ProductName { get; set; }
        public string GenericName { get; set; }
        public int? CategoryID { get; set; }
        public string CategoryName { get; set; }
        public string UnitOfMeasure { get; set; }
        public decimal MinimumStock { get; set; }
        public decimal ProfitMargin { get; set; }
        public decimal CurrentStock { get; set; }
        public int Cartons { get; set; }  // المستوى 1 (الوحدة الأكبر)
        public int Packs { get; set; }    // المستوى 2 (الوحدة الوسطى)
        public int Pieces { get; set; }   // المستوى 3 (الوحدة الأصغر)
        public string StockDisplay { get; set; }  // عرض نصي للمخزون
        public string Unit1Name { get; set; }  // اسم الوحدة المستوى 1
        public string Unit2Name { get; set; }  // اسم الوحدة المستوى 2
        public string Unit3Name { get; set; }  // اسم الوحدة المستوى 3
        public int UnitsCount { get; set; }  // عدد الوحدات المتاحة
        public int PricesCount { get; set; }  // عدد الأسعار المحددة
        public bool IsComplete { get; set; }  // هل المنتج مكتمل البيانات
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
        public int? CreatedBy { get; set; }
        /// <summary>معرف المورد صاحب المنتج (لمبيعات الموردين).</summary>
        public int? SupplierID { get; set; }
        /// <summary>اسم المورد (للعرض).</summary>
        public string SupplierName { get; set; }
        /// <summary>هل المنتج عليه خصم مورد (بضاعة مخفضة).</summary>
        public bool HasSupplierDiscount { get; set; }
        /// <summary>عدد مرات التخفيض (0=عادي، 1=مخفض، 2=مخفض 1...)</summary>
        public int AdjCount { get; set; }
        /// <summary>تاريخ الانتهاء للدفعة (يُستخدم في العرض).</summary>
        public DateTime? ExpiryDate { get; set; }

        /// <summary>معرف فريد للتمييز بين الصنف العادي والمخفض في القوائم (ProductID + "_" + AdjCount).</summary>
        public string UniqueKey => $"{ProductID}_{AdjCount}";
    }

    public class Category
    {
        public int CategoryID { get; set; }
        public string CategoryName { get; set; }
        public string Description { get; set; }
        public bool IsActive { get; set; }
    }

    public class Supplier
    {
        public int SupplierID { get; set; }
        public string SupplierName { get; set; }
        public string ContactPerson { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public string Address { get; set; }
        public int LastSaleInvoiceNumber { get; set; }
        public string InvoicePrefix { get; set; }
        public bool IsActive { get; set; }
    }
}
