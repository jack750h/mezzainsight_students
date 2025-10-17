using DAL;
using Model;
using Model.Entities;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Runtime.InteropServices.ComTypes;
using System.Text;
using System.Threading.Tasks;
using Types;

namespace Repository
{
    public class ConsumptionRepo
    {
        private readonly DataAccess db;

        public ConsumptionRepo()
        {
            db = new DataAccess();
        }

        public List<Consumption> GetConsumptionByDates(DateTime? startDate, DateTime? endDate)
        {
            List<Consumption> info = new List<Consumption>();

            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("StartDate", SqlDbType.DateTime, 0, startDate, ParameterDirection.Input),
                new ParmStruct("EndDate", SqlDbType.DateTime, 0, endDate, ParameterDirection.Input)
            };

            DataTable dt = db.GetData("spGetConsumptionByDates", parms);

            foreach (DataRow row in dt.Rows)
            {
                info.Add(PopulateConsumptionObj(row));
            }

            return info;
        }

        private static Consumption PopulateConsumptionObj(DataRow row)
        {
            return new Consumption
            {
                ConsumptionID = Convert.ToInt32(row["ConsumptionID"]),
                BatchNumber = row["BatchNumber"].ToString(),
                ProductID = Convert.ToInt32(row["ProductID"]),
                ProductName = row["ProductName"].ToString(),
                PalletNumber = row["PalletNumber"].ToString(),
                UnitQuantity = row["UnitQuantity"].ToString(),
                Unit = Convert.ToInt32(row["Unit"]),
                UnitName = row["UnitName"].ToString(),
                DateTime = row["DateTime"].ToString(),
                RecvLotNo = row["RecvLotNo"].ToString(),
                SupplierName = row["SupplierName"].ToString(),
                SupLot = row["SupLot"].ToString()
            };
        }
    }
}
