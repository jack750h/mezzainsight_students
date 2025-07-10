using DAL;
using Model;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Types;
using System.Globalization;
using Model.Entities;

namespace Repository
{
    public class ShippingRepo
    {
        private readonly DataAccess db;

        public ShippingRepo()
        {
            db = new DataAccess();
        }

        public List<OrderHeaderInfo> GetOrders()
        {
            List<OrderHeaderInfo> orders = new List<OrderHeaderInfo>();

            DataTable dt = db.GetData("spGetOrders");

            foreach (DataRow dr in dt.Rows)
            {
                orders.Add(PopulateOrderHeaderInfoObj(dr));
            }

            return orders;
        }

        //get shipping orders from stored procedure and sanitize data.
        public List<ShippingHeaderWithProductDetails> GetShippingListOrders()
        {
            List<ShippingHeaderWithProductDetails> orders = new List<ShippingHeaderWithProductDetails>();

            DataTable dt = db.GetData("spGetOrderWithProductDetails");

            foreach (DataRow dr in dt.Rows)
            {
                orders.Add(PopulateShippingOrderObj(dr));
            }

            return orders;
        }

        public OrderHeaderInfo GetOrder(int orderID)
        {
            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@OrderID", SqlDbType.Int, 0, orderID, ParameterDirection.Input)
            };

            DataTable dt = db.GetData("spGetOrder", parms);

            if (dt.Rows.Count > 0)
            {
                return PopulateOrderHeaderInfoObj(dt.Rows[0]);
            }

            return null;
        }

        public List<OrderItemInfo> GetOrderItemsFromOrder(int orderID)
        {
            List<OrderItemInfo> items = new List<OrderItemInfo>();

            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@OrderID", SqlDbType.Int, 0, orderID, ParameterDirection.Input)
            };

            DataTable dt = db.GetData("spGetOrderItemsByOrder", parms);

            foreach (DataRow row in dt.Rows)
            {
                items.Add(PopulateOrderItemInfoObj(row));
            }

            return items;
        }

        public bool CompleteIncompleteOrder(int orderID, bool completeIncomplete)
        {
            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@OrderID", SqlDbType.Int, 0, orderID, ParameterDirection.Input),
                new ParmStruct("@CompleteIncomplete", SqlDbType.Bit, 0, completeIncomplete, ParameterDirection.Input)
            };

            return db.SendData("spCompleteIncompleteOrder", parms) > 0;
        }

        public bool DeleteOrder(int orderID)
        {
            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@OrderID", SqlDbType.Int, 0, orderID, ParameterDirection.Input)
            };

            return db.SendData("spDeleteCancelOrder", parms) > 0;
        }

        public bool DeleteOrderItem(int orderItemID)
        {
            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@OrderItemID", SqlDbType.Int, 0, orderItemID, ParameterDirection.Input)
            };

            return db.SendData("spDeleteOrderItem", parms) > 0;
        }

        public bool CreateOrder(OrderHeader order)
        {
            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@OrderID", SqlDbType.Int, 0, order.OrderID, ParameterDirection.Input),
                new ParmStruct("@ClientID", SqlDbType.VarChar, 50, order.ClientID, ParameterDirection.Input),
                new ParmStruct("@TrailerNumber", SqlDbType.VarChar, 50, order.TrailerNumber, ParameterDirection.Input),
                new ParmStruct("@ShippingDate", SqlDbType.Date, 0, order.ShippingDate, ParameterDirection.Input),
                new ParmStruct("@RecDateTime", SqlDbType.VarChar, 100, order.RecDateTime, ParameterDirection.Input),
            };

            return db.SendData("spCreateOrder", parms) > 0;
        }

        public List<OrderItemsList> GetOrderItemsList(int orderID)
        {
            List<OrderItemsList> items = new List<OrderItemsList>();

            List<ParmStruct> parms = new List<ParmStruct>()
            {
                new ParmStruct("@OrderID", SqlDbType.Int, 0, orderID, ParameterDirection.Input)
            };

            DataTable dt = db.GetData("spGetOrderItemsList", parms);

            foreach (DataRow row in dt.Rows)
            {
                items.Add(PopulateOrderItemsList(row));
            }

            return items;
        }

        public OrderItemsList GetOrderItem(int orderItemID)
        {
            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@OrderItemID", SqlDbType.Int, 0, orderItemID, ParameterDirection.Input)
            };

            DataTable dt = db.GetData("spGetOrderItem", parms);

            if (dt.Rows.Count > 0)
            {
                return PopulateOrderItemsList(dt.Rows[0]);
            }

            return null;
        }

        public bool EditOrderItem(OrderItemsList orderItem)
        {
            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@OrderItemID", SqlDbType.Int, 0, orderItem.OrderItemID, ParameterDirection.Input),
                new ParmStruct("@ProductID", SqlDbType.Int, 0, orderItem.ProductID, ParameterDirection.Input),
                new ParmStruct("@Quantity", SqlDbType.Int, 0, orderItem.Quantity, ParameterDirection.Input),
                new ParmStruct("@CaseOrPallet", SqlDbType.VarChar, 6, orderItem.CaseOrPallet, ParameterDirection.Input),
            };

            return db.SendData("spEditOrderItem", parms) > 0;
        }

        public bool CreateOrderItemsList(OrderItemsList orderItemsList)
        {
            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@OrderID", SqlDbType.Int, 0, orderItemsList.OrderID, ParameterDirection.Input),
                new ParmStruct("@ProductID", SqlDbType.Int, 0, orderItemsList.ProductID, ParameterDirection.Input),
                new ParmStruct("@Quantity", SqlDbType.Int, 50, orderItemsList.Quantity, ParameterDirection.Input),
                new ParmStruct("@CaseOrPallet", SqlDbType.VarChar, 6, orderItemsList.CaseOrPallet, ParameterDirection.Input),
            };

            return db.SendData("spCreateOrderItemsList", parms) > 0;
        }

        private static OrderItemsList PopulateOrderItemsList(DataRow row)
        {
            return new OrderItemsList
            {
                OrderItemID = Convert.ToInt32(row["OrderItemID"]),
                OrderID = Convert.ToInt32(row["OrderID"]),
                ProductID = Convert.ToInt32(row["ProductID"]),
                ProductName = row["ProductName"].ToString(),
                Quantity = Convert.ToInt32(row["Quantity"]),
                CaseOrPallet = row["CaseOrPallet"].ToString()
            };
        }

        private static OrderItemInfo PopulateOrderItemInfoObj(DataRow row)
        {
            return new OrderItemInfo
            {
                OrderItemID = Convert.ToInt32(row["OrderItemID"]),
                OrderID = Convert.ToInt32(row["OrderID"]),
                SerialNo = row["SerialNo"].ToString(),
                ProductName = row["ProductName"].ToString(),
                RecDateTime = row["RecDateTime"].ToString(),
                PalletOrCase = row["PalletOrCase"].ToString()
            };
        }

        private static OrderHeaderInfo PopulateOrderHeaderInfoObj(DataRow row)
        {
            return new OrderHeaderInfo
            {
                OrderID = Convert.ToInt32(row["OrderID"]),
                ClientID = Convert.ToInt32(row["ClientID"]),
                ClientName = row["ClientName"].ToString(),
                TrailerNumber = row["TrailerNumber"].ToString(),
                ShippingDate = Convert.ToDateTime(row["ShippingDate"]),
                RecDateTime = Convert.ToDateTime(row["RecDateTime"]),
                Printed = Convert.ToBoolean(row["Printed"]),
                Completed = Convert.ToBoolean(row["Completed"])
            };
        }


        private static ShippingHeaderWithProductDetails PopulateShippingOrderObj(DataRow row)
        {
            return new ShippingHeaderWithProductDetails
            {
                // Order Header Info
                OrderID = Convert.ToInt64(row["OrderID"]),
                ClientID = Convert.ToInt32(row["ClientID"]),
                TrailerNumber = row["TrailerNumber"].ToString(),
                OrderRecDateTime = row["OrderRecDateTime"].ToString(),
                Completed = Convert.ToBoolean(row["Completed"]),

                // Order Item Info
                OrderItemID = Convert.ToInt32(row["OrderItemID"]),
                PalletNumber = row["PalletNumber"].ToString(),
                PalletOrCase = row["PalletOrCase"].ToString(),
                OrderItemRecDateTime = row["OrderItemRecDateTime"].ToString(),

                // Production Info
                SerialNo = row["SerialNo"].ToString(),
                BatchNo = row["BatchNo"].ToString(),
                ProductID = Convert.ToInt32(row["ProductID"]),
                PackDate = Convert.ToDateTime(row["PackDate"]).ToString("yyyy-MM-dd"),
                BBD = Convert.ToDateTime(row["BBD"]).ToString("yyyy-MM-dd"),
                GrossWeight = Convert.ToDecimal(row["GrossWgt"]),
                TareWeight = Convert.ToDecimal(row["TareWgt"]),
                NetWeight = Convert.ToDecimal(row["NetWgt"]),
                RecDateTime = Convert.ToDateTime(row["FirstProductionTime"]),
                DeviceID = Convert.ToInt32(row["DeviceID"]),
                PalletID = row["PalletID"].ToString(),

                // Product Info
                ProductCode = row["ProductCode"].ToString(),
                ProductName = row["ProductName"].ToString(),
                MeasurementType = row["MeasurementType"].ToString(),
                UnitID = Convert.ToInt32(row["UnitID"]),
                UnitQty = Convert.ToDecimal(row["UnitQty"]),
                GTIN = row["GTIN"].ToString(),
                Traceable = Convert.ToBoolean(row["Traceable"])
            };
        }

        public int GetOrderCountForDay()
        {
            return (int)db.GetValue("spGetOrderCountForDay");
        }
    }
}
