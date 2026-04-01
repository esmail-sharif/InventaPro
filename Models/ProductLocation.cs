using System;

namespace InventaPro.Models
{
    public class ProductLocation
    {
        public int ProductLocationID { get; set; }
        public int ProductID { get; set; }
        public int LocationID { get; set; }
        public decimal Quantity { get; set; }
        public DateTime LastUpdated { get; set; }
        public string ProductName { get; set; }
        public string LocationName { get; set; }
        public string LocationCode { get; set; }
    }
}
