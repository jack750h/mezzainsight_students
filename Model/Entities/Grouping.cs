using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class Grouping
    {
        [Display(Name = "Group ID")]
        public int GroupID { get; set; }

        [Display(Name = "Group Name")]
        public string GroupName { get; set; }

        [Display(Name = "Product ID")]
        public int ProdID { get; set; }

        [Display(Name = "Product Name")]
        public string ProdName { get; set; }

        public int InGroup { get; set; }
    }
}