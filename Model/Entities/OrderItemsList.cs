using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model.Entities
{
    public class OrderItemsList
    {
        [DisplayName("Order Item ID")]
        public int OrderItemID { get; set; }
        public int OrderID { get; set; }
        [Required(ErrorMessage = "A product is required.")]
        [DisplayName("Product ID")]
        public int ProductID { get; set; }
        [DisplayName("Product Name")]
        public string ProductName { get; set; }
        [Required(ErrorMessage = "Quantity is required.")]
        [Range(1, int.MaxValue)]
        [DisplayName("Quantity")]
        public int? Quantity { get; set; }
        [Required(ErrorMessage = "A unit is required.")]
        [DisplayName("Case or Pallet?")]
        public string CaseOrPallet { get; set; }
    }
}
