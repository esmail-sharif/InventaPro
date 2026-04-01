using System;
using System.Collections.Generic;

namespace InventaPro.Models
{
    public class ProductEditData
    {
        public int ProductID { get; set; }
        public string InternalCode { get; set; }
        public string ProductName { get; set; }
        public int? CategoryID { get; set; }
        public decimal MinimumStock { get; set; }
        public decimal ProfitMargin { get; set; }
        public bool IsActive { get; set; }
        
        public List<ProductUnitEditData> Units { get; set; } = new List<ProductUnitEditData>();
        public List<ProductPriceEditData> Prices { get; set; } = new List<ProductPriceEditData>();
    }

    public class ProductUnitEditData
    {
        public int UnitID { get; set; }
        public string UnitName { get; set; }
        public decimal ConversionFactor { get; set; }
        public bool IsBaseUnit { get; set; }
        public int DisplayOrder { get; set; }
    }

    public class ProductPriceEditData
    {
        public int UnitID { get; set; }
        public string UnitName { get; set; }
        public int PriceCategoryID { get; set; }
        public string CategoryName { get; set; }
        public string CategoryNameArabic { get; set; }
        public decimal PurchasePrice { get; set; }
        public decimal SalePrice { get; set; }
    }
}