using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model.Entities
{
    public class Shipping
    {
        public string ShippingDate { get; set; }
        public string PONumber { get; set; }
        public int ClientID { get; set; }
        public string ClientName { get; set; }
        public string MezzaItemNumber { get; set; }
        public string GTIN { get; set; }
        public string ProductName { get; set; }
        public string PackDate { get; set; }
        public string OldestBBD { get; set; }
        public string Unit { get; set; }
        public decimal TotalNetWeight { get; set; }
        public string BatchNo { get; set; }
    }
}
