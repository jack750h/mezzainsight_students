using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model.Entities
{
    public class ConsumptionGoods
    {
        public int BatchNumber { get; set; }
        public string PalletNumber { get; set; }
        public int ProductID { get; set; }
        public string ProductName { get; set; }
        public string Unit { get; set; }
        public decimal UnitQuantity { get; set; }
        public DateTime ScannedDateTime { get; set; }
        public string ReturnStatus { get; set; }

        public string SupplierLot { get; set; }
    }
}
