using System;

namespace SataStockManagement.Models
{
    public class Stock
    {
        public int StockId { get; set; }
        public int ProductId { get; set; }
        public int LocationId { get; set; }
        public int Quantity { get; set; }
        public string QrCode { get; set; }
        public DateTime LastUpdated { get; set; }
        public Product Product { get; set; }
        public Location Location { get; set; }
    }
}