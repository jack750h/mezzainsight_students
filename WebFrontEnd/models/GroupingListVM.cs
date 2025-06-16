using Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WebFrontEnd.Models
{
    public class GroupingListVM
    {
        public Groups Group { get; set; }
        public Grouping DisplayGrouping { get; set; }
        public List<Grouping> Groupings { get; set; }
    }
}
