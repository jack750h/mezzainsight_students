using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model.Entities
{
    public class ShortFall
    {
        public int GroupID { get; set; }
        public string GroupName { get; set; }
        public decimal TotalAmountNeeded { get; set; }
        public string Unit { get; set; }
        public decimal TotalInventory { get; set; }
        public decimal Difference { get; set; }
    }
}
