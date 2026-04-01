using System;

namespace InventaPro.Models
{
    public class ProductUnit
    {
        public int UnitID { get; set; }
        public int ProductID { get; set; }
        public string UnitName { get; set; }
        public string UnitNameEn { get; set; }
        public decimal BaseQuantity { get; set; }
        public bool IsBaseUnit { get; set; }
        public string Barcode { get; set; }
        public decimal? PurchasePrice { get; set; }
        public decimal SalePrice { get; set; }
        public decimal? MinSalePrice { get; set; }
        public bool IsActive { get; set; }
        public int DisplayOrder { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }

        // للعرض في ComboBox
        public string DisplayText => $"{UnitName} ({BaseQuantity} وحدة أساسية)";
    }
}
