using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SataStockManagement.Models.Request
{
    public class DeliveryOrderImportItem
    {
        public string ProductCode { get; set; }
        public string PoNumber { get; set; }
        public DateTime DeliveryDate { get; set; }
        public int Quantity { get; set; }
    }
}
