using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class InventoryLocation: BaseEntity
    {
        [Display(Name = "Location ID")]
        [Range(0, double.MaxValue, ErrorMessage = "Location ID must be a positive number.")]
        public int? LocationID { get; set; }

        [Display(Name = "Location Description")]
        [StringLength(255, ErrorMessage = "The Location Description cannot exceed 255 characters.")]
        public string LocationDescription { get; set; }
    }
}