using Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WebFrontEnd.Models
{
    public class ProductListVM
    {
        public Product DisplayProduct { get; set; }
        public List<Product> Products { get; set; }
    }
}
