using DAL;
using Model;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Types;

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

        public bool CompleteIncompleteOrder(int orderID, bool completeIncomplete)
        {
            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@OrderID", SqlDbType.Int, 0, orderID, ParameterDirection.Input),
                new ParmStruct("@CompleteIncomplete", SqlDbType.Bit, 0, completeIncomplete, ParameterDirection.Input)
            };

            return db.SendData("spCompleteIncompleteOrder", parms) > 0;
        }

        private static OrderHeaderInfo PopulateOrderHeaderInfoObj(DataRow row)
        {
            return new OrderHeaderInfo
            {
                OrderID = Convert.ToInt32(row["OrderID"]),
                ClientID = Convert.ToInt32(row["ClientID"]),
                ClientName = row["ClientName"].ToString(),
                TrailerNumber = row["TrailerNumber"].ToString(),
                RecDateTime = row["RecDateTime"].ToString(),
                Printed = Convert.ToBoolean(row["Printed"]),
                Completed = Convert.ToBoolean(row["Completed"])
            };
        }
    }
}
