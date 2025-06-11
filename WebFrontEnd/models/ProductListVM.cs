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
        public int? ProductIDQuery { get; set; }
        public string ProductNameQuery { get; set; }
        public int? CategoryQuery { get; set; }
        public string EnabledQuery { get; set; }

        public Product DisplayProduct { get; set; }
        public List<Product> Products { get; set; }
        public List<Category> Categories { get; set; }
    }
}
