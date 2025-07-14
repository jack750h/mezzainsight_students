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
        public decimal StandardAmt { get; set; }
        public decimal UsedAmt { get; set; }
        public decimal Yield { get; set; }
        public decimal UsedCost { get; set; }
        public DateTime DateTime { get; set; }
    }
}
