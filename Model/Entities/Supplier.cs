using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class Supplier : BaseEntity
    {
        [Display(Name = "Supplier ID")]
        public int SupplierID { get; set; }

        [Display(Name = "Supplier Name")]
        [Required(ErrorMessage = "Please enter the Supplier Name.")]
        [StringLength(255, ErrorMessage = "The Supplier Name cannot exceed 50 characters.")]
        public string SupplierName { get; set; }

        [Display(Name = "Supplier Address")]
        public string SupplierAddress { get; set; }

        [Display(Name = "Supplier Phone")]
        [RegularExpression(@"^\(\d{3}\) \d{3}-\d{4}$", ErrorMessage = "Enter a valid phone number in format (123) 456-7890.")]
        public string SupplierPhone { get; set; }

        [Display(Name = "Supplier Email")]
        [EmailAddress(ErrorMessage = "Please enter a valid email address.")]
        public string SupplierEmail { get; set; }

        public bool Enabled { get; set; }
    }
}