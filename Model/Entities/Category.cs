using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class Category
    {
        [Display(Name = "Category ID")]
        public int ProductCategoryID { get; set; }

        [Display(Name = "Category")]
        public string ProductCategory { get; set; }
        public bool Enabled { get; set; }
        [Display(Name = "Product Count")]
        public int ProductCount { get; set; }
    }
}