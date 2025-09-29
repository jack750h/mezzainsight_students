using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace Model.Entities
{
    public class YieldReportItem2
    {
        public int BatchNumber { get; set; }
        public int ProductID { get; set; }
        public string RecipeName { get; set; }
        public int RecipeQty { get; set; }
        public int GroupID { get; set; }
        public string GroupName { get; set; }
        public decimal StandardKG { get; set; }
        public decimal ActualKG { get; set; }
        public decimal VarianceKG { get; set; }
        public decimal StdYield { get; set; }
        public decimal ActualYield { get; set; }
        public decimal VarianceYield { get; set; }
        public decimal StdCostPerKG { get; set; }
        public decimal ActualCostPerKG { get; set; }
        public decimal VarianceCostPerKG { get; set; }
        public decimal StdCost { get; set; }
        public decimal ActualCost { get; set; }
        public decimal VarianceCost { get; set; }
        public string Unit { get; set; }
    }
}
