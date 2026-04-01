using System;

namespace InventaPro.Helpers
{
    /// <summary>
    /// كلاس يمثل وحدة منتج مع معلوماتها
    /// </summary>
    public class ProductUnitItem
    {
        public int UnitID { get; set; }
        public string UnitName { get; set; }
        public string UnitNameEnglish { get; set; }
        public decimal SalePrice { get; set; }
        public decimal PurchasePrice { get; set; }
        public decimal MinSalePrice { get; set; }
        public decimal ConversionFactor { get; set; }
        public bool IsBaseUnit { get; set; }
        
        /// <summary>
        /// عرض اسم الوحدة في ComboBox
        /// </summary>
        public override string ToString()
        {
            return UnitName;
        }
        
        /// <summary>
        /// عرض الوحدة مع السعر
        /// </summary>
        public string ToStringWithPrice()
        {
            return $"{UnitName} - {SalePrice:N2} ريال";
        }
        
        /// <summary>
        /// تحويل الكمية من هذه الوحدة إلى الوحدة الأساسية
        /// </summary>
        public decimal ToBaseUnit(decimal quantity)
        {
            return quantity * ConversionFactor;
        }
        
        /// <summary>
        /// تحويل الكمية من الوحدة الأساسية إلى هذه الوحدة
        /// </summary>
        public decimal FromBaseUnit(decimal baseQuantity)
        {
            if (ConversionFactor == 0)
                return 0;
            return baseQuantity / ConversionFactor;
        }
    }
}
