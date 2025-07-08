using Model;
using Model.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebFrontEnd.Models
{
    public class NewOrderItemVM
    {
        public OrderHeaderInfo Order { get; set; }
        public OrderItemsList NewOrderItem { get; set; }
        public List<OrderItemsList> CurrentOrderItems { get; set; }
    }
}