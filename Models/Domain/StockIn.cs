using System;

namespace SataStockManagement.Models
{
    public class StockIn
    {
        public int StockInId { get; set; }
        public string StockInCode { get; set; }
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