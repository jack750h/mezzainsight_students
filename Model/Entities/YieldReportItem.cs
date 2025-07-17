using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace Model.Entities
{
    public class YieldReportItem
    {
        public int BatchNumber { get; set; }
        public int ProductID { get; set; }
        public string RecipeName { get; set; }
        public int RecipeQty { get; set; }
        public int GroupID { get; set; }
        public string GroupName { get; set; }
        public decimal AmountNeeded { get; set; }
        public decimal AmountUsed { get; set; }
        public decimal Yield { get; set; }
        public string Unit { get; set; }
    }
}
