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

        [Display(Name = "Group Name")]
        public string GroupName { get; set; }  // Option 1: Nullable reference type (C# 8.0+)

        // OR if not using nullable reference types:
        // public string GroupName { get; set; }  // Option 2: Remove [Required] only
    }
}