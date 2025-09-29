using DAL;
using Model;
using Model.Entities;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Types;

namespace Repository
{
    public class ProductionRepo
    {
        private readonly DataAccess db;

        public ProductionRepo()
        {
            db = new DataAccess();
        }

        #region Production

        public List<Production> GetProductionByDates(DateTime? startDate, DateTime? endDate)
        {
            List<Production> info = new List<Production>();

            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("StartDate", SqlDbType.DateTime, 0, startDate, ParameterDirection.Input),
                new ParmStruct("EndDate", SqlDbType.DateTime, 0, endDate, ParameterDirection.Input)
            };

            DataTable dt = db.GetData("spGetProductionByDate", parms);

            foreach (DataRow row in dt.Rows)
            {
                info.Add(PopulateProductionObj(row));
            }

            return info;
        }

        public List<ProductionDelta> GetProductionDeltaReport(int productID, DateTime? startDate, DateTime? endDate)
        {
            List<ProductionDelta> delta = new List<ProductionDelta>();

            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("ProductID", SqlDbType.Int, 0, productID, ParameterDirection.Input),
                new ParmStruct("StartDate", SqlDbType.DateTime, 0, startDate, ParameterDirection.Input),
                new ParmStruct("EndDate", SqlDbType.DateTime, 0, endDate, ParameterDirection.Input)
            };

            DataTable dt = db.GetData("spGetProductionDeltaReport", parms);

            foreach (DataRow row in dt.Rows)
            {
                delta.Add(
                    new ProductionDelta
                    {
                        ProductID = Convert.ToInt32(row["ProductID"]),
                        ProductName = row["ProductName"].ToString(),
                        WeightDelta = Convert.ToDecimal(row["WeightDelta"])
                    }
                );
            }

            return delta;
        }

        private static Production PopulateProductionObj(DataRow row)
        {
            return new Production
            {
                SerialNo = row["SerialNo"].ToString(),
                BatchNo = row["BatchNo"].ToString(),
                ProductID = Convert.ToInt32(row["ProductID"]),
                ProductName = row["ProductName"].ToString(),
                PackDate = Convert.ToDateTime(row["PackDate"]),
                BBD = Convert.ToDateTime(row["BBD"]),
                GrossWgt = Convert.ToDecimal(row["GrossWgt"]),
                TareWgt = Convert.ToDecimal(row["TareWgt"]),
                NetWgt = Convert.ToDecimal(row["NetWgt"]),
                RecDateTime = Convert.ToDateTime(row["RecDateTime"]),
                DeviceID = Convert.ToInt32(row["DeviceID"]),
                DeviceName = row["DeviceName"].ToString(),
                EmployeeCount = Convert.ToInt32(row["EmployeeCount"])
            };
        }

        public List<Production> GetProductionByRoomAndDates(DateTime? startDate, DateTime? endDate, int deviceID)
        {
            List<Production> info = new List<Production>();

            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("StartDate", SqlDbType.DateTime, 0, startDate, ParameterDirection.Input),
                new ParmStruct("EndDate", SqlDbType.DateTime, 0, endDate, ParameterDirection.Input),
                new ParmStruct("DeviceID", SqlDbType.Int, 0, deviceID, ParameterDirection.Input)
            };

            DataTable dt = db.GetData("spGetProductionByDeviceAndDates", parms);

            foreach (DataRow row in dt.Rows)
            {
                info.Add(PopulateProductionObj(row));
            }

            return info;
        }

        public bool DeleteRecord(string id)
        {
            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@SerialNo", SqlDbType.VarChar, 20, id, ParameterDirection.Input)

            };

            return db.SendData("spDeleteProductionBySerialNo", parms) > 0;
        }

        #endregion

        #region Device

        public List<Device> GetProductionDevices()
        {
            List<Device> info = new List<Device>();

            DataTable dt = db.GetData("spGetProductionDevices");

            foreach (DataRow row in dt.Rows)
            {
                info.Add(PopulateDeviceObj(row));
            }

            return info;
        }


        private static Device PopulateDeviceObj(DataRow row)
        {
            return new Device
            {
                DeviceID = Convert.ToInt32(row["DeviceID"]),
                DeviceName = row["DeviceName"].ToString()

            };
        }
        #endregion
    }
}
