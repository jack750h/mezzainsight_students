using Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebFrontEnd.Models
{
    public class CategoryListVM
    {
        public Category DisplayCategory { get; set; }
        public List<Category> Categories { get; set; }
    }
}