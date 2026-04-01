namespace InventaPro.Models
{
    public class StorageLocation
    {
        public int LocationID { get; set; }
        public string LocationCode { get; set; }
        public string LocationName { get; set; }
        public string LocationType { get; set; }
        public int? ParentLocationID { get; set; }
        public decimal? Capacity { get; set; }
        public string ParentLocationName { get; set; }
        
        public string FullPath
        {
            get
            {
                if (!string.IsNullOrEmpty(ParentLocationName))
                    return $"{ParentLocationName} > {LocationName}";
                return LocationName;
            }
        }
    }
}
