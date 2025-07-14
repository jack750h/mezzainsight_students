using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model.Entities
{
    public class ProductionGoods
    {
        public int BatchNumber { get; set; }
        public string SerialNo { get; set; }
        public int ProductID { get; set; }
        public string ProductName { get; set; }
        public string Unit { get; set; }
        public decimal NetWgt { get; set; }
        public DateTime DateTime { get; set; }
    }
}
