using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model.DTOs
{
    public class BatchIngredientDTO
    {
        public int GroupID { get; set; }
        [DisplayName("Ingredient Name")]
        public string GroupName { get; set; }
        [DisplayName("Quantity per Unit")]
        public decimal Quantity { get; set; }
        [DisplayName("Amount Needed")]
        public decimal AmtNeeded { get; set; }
        [DisplayName("Amount in Inventory")]
        public decimal AmtInInventory { get; set; }
        public int UnitID { get; set; }
        [DisplayName("Unit")]
        public string UnitName { get; set; }
    }
}
