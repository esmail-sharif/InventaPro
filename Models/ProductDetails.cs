using System;
using System.Collections.Generic;

namespace InventaPro.Models
{
    /// <summary>
    /// نموذج شامل لتفاصيل المنتج مع الوحدات والأسعار
    /// </summary>
    public class ProductDetails
    {
        public Product Product { get; set; }
        public List<ProductUnitDetails> Units { get; set; }
        public List<ProductPriceDetails> Prices { get; set; }

        public ProductDetails()
        {
            Units = new List<ProductUnitDetails>();
            Prices = new List<ProductPriceDetails>();
        }

        /// <summary>
        /// هل المنتج مكتمل البيانات (له وحدات وأسعار)
        /// </summary>
        public bool IsComplete => Units.Count > 0 && Prices.Count > 0;

        /// <summary>
        /// عدد فئات الأسعار المكتملة
        /// </summary>
        public int CompletePriceCategories
        {
            get
            {
                var categories = new HashSet<string>();
                foreach (var price in Prices)
                {
                    categories.Add(price.CategoryName);
                }
                return categories.Count;
            }
        }
    }

    /// <summary>
    /// تفاصيل وحدة المنتج
    /// </summary>
    public class ProductUnitDetails
    {
        public int UnitID { get; set; }
        public string UnitName { get; set; }
        public decimal ConversionFactor { get; set; }
        public bool IsBaseUnit { get; set; }
        public int PricesCount { get; set; }
        public decimal StockInUnit { get; set; }

        /// <summary>
        /// هل الوحدة مكتملة الأسعار
        /// </summary>
        public bool HasCompletePrices => PricesCount >= 3; // 3 فئات أسعار

        /// <summary>
        /// عرض المخزون بالوحدة
        /// </summary>
        public string StockDisplay => $"{StockInUnit:N2} {UnitName}";
    }

    /// <summary>
    /// تفاصيل سعر المنتج
    /// </summary>
    public class ProductPriceDetails
    {
        public string UnitName { get; set; }
        public string CategoryName { get; set; }
        public decimal PurchasePrice { get; set; }
        public decimal SalePrice { get; set; }
        public decimal MinSalePrice { get; set; }
        public decimal ProfitAmount { get; set; }
        public decimal ProfitPercentage { get; set; }

        /// <summary>
        /// عرض السعر مع الوحدة والفئة
        /// </summary>
        public string PriceDisplay => $"{SalePrice:N2} ريال / {UnitName} ({CategoryName})";

        /// <summary>
        /// عرض الربح
        /// </summary>
        public string ProfitDisplay => $"{ProfitAmount:N2} ({ProfitPercentage:N1}%)";

        /// <summary>
        /// هل السعر مربح
        /// </summary>
        public bool IsProfitable => ProfitAmount > 0;
    }
}