using System;

namespace SataStockManagement.Models
{
    public class DeliveryOrder
    {
        public int DeliveryOrderId { get; set; }
        public int ProductId { get; set; }
        public string PoNumber { get; set; }
        public DateTime DeliveryDate { get; set; }
        public int Quantity { get; set; }
        public string QrCode { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public string Status { get; set; }
        public Product Product { get; set; }
    }
}
