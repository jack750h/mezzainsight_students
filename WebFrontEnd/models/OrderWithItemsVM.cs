using Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebFrontEnd.Models
{
    public class OrderWithItemsVM
    {
        public OrderHeaderInfo Order { get; set; }
        public OrderItemInfo DisplayOrderItem { get; set; }
        public List<OrderItemInfo> OrderItems { get; set; }
    }
}