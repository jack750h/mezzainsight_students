using Model;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace WebFrontEnd.Models
{
    public class SupplierFilterViewModel
    {
        public Supplier DisplaySupplier { get; set; } = new Supplier();
        public int IDQuery { get; set; }
        public string NameQuery { get; set; }
        public string PhoneQuery { get; set; }
        public string AddressQuery { get; set; }
        public string EmailQuery { get; set; }
        public List<Supplier> Suppliers { get; set; } = new List<Supplier>();
    }
}