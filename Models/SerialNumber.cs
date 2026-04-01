namespace InventaPro.Models
{
    public class SerialNumber
    {
        public int SerialID { get; set; }
        public int ProductID { get; set; }
        public string SerialNumberValue { get; set; }
        public int? BatchID { get; set; }
        public string Status { get; set; } = "Available";
        public int? SaleID { get; set; }
        public string ProductName { get; set; }
        public string BatchNumber { get; set; }
        
        public bool IsAvailable => Status == "Available";
        public bool IsSold => Status == "Sold";
        public bool IsReturned => Status == "Returned";
    }
}
