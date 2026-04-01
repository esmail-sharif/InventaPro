using System;

namespace InventaPro.Models
{
    /// <summary>
    /// تعديل تكلفة دفعة (طبقة FIFO). Workflow: Draft → PendingApproval → Approved → Posted / Reversed
    /// </summary>
    public class BatchCostAdjustment
    {
        public int AdjustmentID { get; set; }
        public int LayerID { get; set; }
        public int SupplierID { get; set; }
        public decimal OldCost { get; set; }
        public decimal NewCost { get; set; }
        public decimal Difference { get; set; }
        public decimal SoldQty { get; set; }
        public decimal RemainingQty { get; set; }
        public decimal InventoryImpact { get; set; }
        public decimal CogsImpact { get; set; }
        /// <summary>سعر البيع القديم (قبل التعديل).</summary>
        public decimal OldSalePrice { get; set; }
        /// <summary>سعر البيع الجديد (اختياري) — عند الترحيل يُحدَّث سعر البيع للمنتج.</summary>
        public decimal? NewSalePrice { get; set; }
        public decimal? NewWWPrice { get; set; }
        public decimal? NewWPrice { get; set; }
        public decimal? NewRPrice { get; set; }
        /// <summary>نطاق تطبيق سعر البيع: "BatchOnly" لتطبيقه على الدفعة المحددة فقط، أو "All" لتطبيقه على كل الدفعات (جميع وحدات المنتج).</summary>
        public string ApplySalePriceScope { get; set; }
        public string Status { get; set; }
        public int? ApprovedBy { get; set; }
        public DateTime? ApprovedAt { get; set; }
        public int? TransactionID { get; set; }
        public int? CreatedBy { get; set; }
        public DateTime CreatedAt { get; set; }
        public int AdjustmentNumber { get; set; }
        public string VoucherNumber { get; set; }
    }

    /// <summary>
    /// بيانات طبقة FIFO لعرضها في شاشة تعديل التكلفة (مع اسم المنتج والمورد إن وُجد).
    /// </summary>
    public class FifoLayerInfo
    {
        public int LayerID { get; set; }
        public int ProductID { get; set; }
        public string ProductName { get; set; }
        public decimal Quantity { get; set; }
        public decimal RemainingQty { get; set; }
        public decimal UnitCost { get; set; }
        public string ReferenceType { get; set; }
        public int ReferenceID { get; set; }
        public int IsArchived { get; set; }
        public decimal SalePriceOverride { get; set; }
        public decimal RPriceOverride { get; set; }
        public decimal WPriceOverride { get; set; }
        public decimal WWPriceOverride { get; set; }
        public int? SupplierID { get; set; }
        public string SupplierName { get; set; }
        /// <summary>معامل التحويل لوحدة الشراء (كرتون/باكت) مقارنةً بالوحدة الأساسية. 1 إذا كانت وحدة واحدة.</summary>
        public decimal PurchaseUnitFactor { get; set; } = 1m;

        // الحقول الجديدة لنموذج تعديل التكلفة
        public string BatchNumber { get; set; }
        public DateTime? LayerDate { get; set; }
        public DateTime? ExpiryDate { get; set; }
        public string ExpiryDateDisplay => ExpiryDate.HasValue ? ExpiryDate.Value.ToString("yyyy-MM-dd") : "";
        public string LayerDateDisplay => LayerDate.HasValue ? LayerDate.Value.ToString("yyyy-MM-dd") : "";
        public int AdjustmentCount { get; set; }
    }

    /// <summary>
    /// معلومات سعر الوحدة للمنتج (تُستخدم في تعديل تكلفة الدفعات).
    /// </summary>
    public class ProductUnitPriceInfo
    {
        public int UnitID { get; set; }
        public string UnitName { get; set; }
        public string CategoryNameArabic { get; set; }
        public int CategoryID { get; set; }
        public decimal SalePrice { get; set; }
        public decimal NewSalePrice { get; set; }
    }

    /// <summary>آخر تسعيرة مُرحَّلة من تعديل تكلفة دفعة (خصم مورد) لنسخ منطق التسعير عند خصم السوق للعميل.</summary>
    public class SupplierDiscountPricingMirror
    {
        public decimal OldCost { get; set; }
        public decimal NewCost { get; set; }
        public decimal OldSalePrice { get; set; }
        public decimal? NewSalePrice { get; set; }
        public decimal? NewRPrice { get; set; }
        public decimal? NewWPrice { get; set; }
        public decimal? NewWWPrice { get; set; }
    }
}
