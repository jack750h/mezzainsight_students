using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;

namespace Model.Entities
{
    public class ProductionDelta
    {
        public int ProductID { get; set; }
        public string ProductName { get; set; }
        public decimal WeightDelta { get; set; }
    }
}
