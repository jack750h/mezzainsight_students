using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model.DTOs
{
    public class BatchIngredientDTO
    {
        public int GroupID { get; set; }
        public string GroupName { get; set; }
        public decimal Quantity { get; set; }
        public decimal AmtNeeded { get; set; }
        public int UnitID { get; set; }
        public string UnitName { get; set; }
    }
}
