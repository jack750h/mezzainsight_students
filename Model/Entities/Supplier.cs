using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class Supplier
    {
        public int SupplierID { get; set; }

        [Display(Name = "Name")]
        public string SupplierName { get; set; }

        [Display(Name = "Address")]
        public string SupplierAddress { get; set; }

        [Display(Name = "Phone #")]
        public string SupplierPhone { get; set; }

        [Display(Name = "Email")]
        public string SupplierEmail { get; set; }

        public bool Enabled { get; set; }
    }
}