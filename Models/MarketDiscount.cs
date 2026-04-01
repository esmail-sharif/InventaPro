using System;

namespace InventaPro.Models
{
    /// <summary>
    /// خصم على البضاعة في السوق: يُطبَّق على العميل (يُخصم من مديونيته) ويُسجّل على المورد (يُخصم من رصيدنا مع المورد).
    /// القيد: مدين 2110 (الموردين)، دائن 1140 (عملاء).
    /// </summary>
    public class MarketDiscount
    {
        public int MarketDiscountID { get; set; }
        public string VoucherNumber { get; set; }
        public int CustomerID { get; set; }
        public int SupplierID { get; set; }
        public int? ProductID { get; set; }
        public int? UnitID { get; set; }
        public int? LayerID { get; set; }
        public int? SaleID { get; set; }
        /// <summary>Step 4 — ربط الخصم ببند البيع المحدد (SaleDetail) لدقة COGS.</summary>
        public int? SaleDetailID { get; set; }
        public decimal? Quantity { get; set; }
        public decimal? OldPurchasePrice { get; set; }
        public decimal? NewPurchasePrice { get; set; }
        public decimal? OldSalePrice { get; set; }
        public decimal? NewSalePrice { get; set; }
        public decimal? NewRPrice { get; set; }
        public decimal? NewWPrice { get; set; }
        public decimal? NewWWPrice { get; set; }
        public decimal? CustomerDiscountAmount { get; set; }
        public decimal? SupplierDiscountAmount { get; set; }
        public decimal Amount { get; set; }
        public int? TransactionID { get; set; }
        public string BatchNumber { get; set; }
        public DateTime? ExpiryDate { get; set; }
        public DateTime? PurchaseDate { get; set; }
        public string StockType { get; set; }
        public string Notes { get; set; }
        public DateTime CreatedAt { get; set; }
        public int? CreatedBy { get; set; }
        public int AdjustmentNumber { get; set; }
        public int? PriceCategoryID { get; set; }
    }
}
