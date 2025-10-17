using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class Consumption
    {
        public int ConsumptionID {  get; set; }

        public string BatchNumber { get; set; }

        public int ProductID { get; set; }

        public string ProductName { get; set; }

        public string PalletNumber { get; set; }

        public string UnitQuantity { get; set; }

        public int Unit { get; set; }

        public string UnitName { get; set; }

        public string DateTime { get; set; }

        public Boolean ReturnStatus { get; set; }

        public string RecvLotNo { get; set; }

        public string SupplierName { get; set; }

        public string SupLot { get; set; }
    }
}
