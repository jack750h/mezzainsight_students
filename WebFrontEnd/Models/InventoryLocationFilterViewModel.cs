using Model;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace WebFrontEnd.Models
{
    public class InventoryLocationFilterViewModel
    {
        public InventoryLocation DisplayInventoryLocation { get; set; }
        public int? IDQuery { get; set; }
        public string DescQuery { get; set; }
        public List<InventoryLocation> InventoryLocations { get; set; } = new List<InventoryLocation>();
    }
}