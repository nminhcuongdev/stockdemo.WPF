using System;

namespace SataStockManagement.Models
{
    public class StockOut
    {
        public int StockOutId { get; set; }
        public string StockOutCode { get; set; }
        public int ProductId { get; set; }
        public Product Product { get; set; }
        public int LocationId { get; set; }
        public Location Location { get; set; }
        public int Quantity { get; set; }
        public string QrCode { get; set; }
        public int CreatedBy { get; set; }
        public UserInfo User { get; set; }
        public DateTime CreatedDate { get; set; }
    }
}