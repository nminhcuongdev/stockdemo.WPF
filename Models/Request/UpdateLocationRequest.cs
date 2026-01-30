namespace SataStockManagement.Models
{
    public class UpdateLocationRequest
    {
        public string LocationCode { get; set; }
        public string LocationName { get; set; }
        public bool IsActive { get; set; }
    }
}
