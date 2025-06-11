using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class Groups
    {
        public int GroupID { get; set; }

        [Required]
        [Display(Name = "Group Name")]
        public string GroupName { get; set; }
    }
}
