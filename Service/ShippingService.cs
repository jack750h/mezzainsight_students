using Model;
using Model.Entities;
using Repository;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using System.Text;
using System.Threading.Tasks;
using Types;

namespace Service
{
    public class ShippingService
    {
        private readonly ShippingRepo repo;

        public ShippingService()
        {
            repo = new ShippingRepo();
        }

        public List<OrderHeaderInfo> GetOrders()
        {
            return repo.GetOrders();
        }

        //Get the shipping information header with products
        public List<ShippingHeaderWithProductDetails> GetShippingListOrders()
        {
            return repo.GetShippingListOrders();
        }


        public OrderHeaderInfo GetOrder(int orderID)
        {
            return repo.GetOrder(orderID);
        }

        public List<OrderItemInfo> GetOrderItemsFromOrder(int orderID)
        {
            return repo.GetOrderItemsFromOrder(orderID);
        }

        public bool CompleteIncompleteOrder(int orderID, bool completeIncomplete)
        {
            return repo.CompleteIncompleteOrder(orderID, completeIncomplete);
        }

        public bool CreateOrder(OrderHeader order)
        {
            return repo.CreateOrder(order);
        }

        public bool DeleteOrder(int orderID)
        {
            return repo.DeleteOrder(orderID);
        }

        public bool DeleteOrderItem(int orderItemID)
        {
            return repo.DeleteOrderItem(orderItemID);
        }

        public List<OrderItemsList> GetOrderItemsList(int orderID)
        {
            return repo.GetOrderItemsList(orderID);
        }

        public OrderItemsList GetOrderItem(int orderItemID)
        {
            return repo.GetOrderItem(orderItemID);
        }

        public bool EditOrderItem(OrderItemsList orderItem)
        {
            return repo.EditOrderItem(orderItem);
        }

        public bool CreateOrderItemsList(OrderItemsList orderItemsList)
        {
            return repo.CreateOrderItemsList(orderItemsList);
        }

        public int GetOrderCountForDay()
        {
            return repo.GetOrderCountForDay();
        }
    }
}
