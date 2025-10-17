using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace Model.Entities
{
    public class YieldReportItem3
    {
        public string InputOutput { get; set; }
        public int ProductID { get; set; }
        public string Description { get; set; }
        public decimal StandardYield { get; set; }
        public decimal CostPerKG { get; set; }
        public decimal ActualKG { get; set; }
        public decimal ActualYield { get; set; }
        public decimal VarianceYield { get; set; }
        public decimal ActualKGVariance { get; set; }
        public decimal CostVariance { get; set; }

    }
}
