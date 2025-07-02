using Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebFrontEnd.Models
{
    public class SupplierListVM
    {
        public Supplier DisplaySupplier { get; set; }
        public List<Supplier> Suppliers { get; set; }
    }
}