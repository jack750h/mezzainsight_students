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
    public class ReceivingRepo
    {
        private readonly DataAccess db;

        public ReceivingRepo()
        {
            db = new DataAccess();
        }

        public List<Pallet> GetReceivingByDates(DateTime? startDate, DateTime? endDate)
        {
            List<Pallet> info = new List<Pallet>();

            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("StartDate", SqlDbType.DateTime, 0, startDate, ParameterDirection.Input),
                new ParmStruct("EndDate", SqlDbType.DateTime, 0, endDate, ParameterDirection.Input)
            };

            DataTable dt = db.GetData("spGetReceivingByDates", parms);

            foreach (DataRow row in dt.Rows)
            {
                info.Add(PopulatePalletObj(row));
            }

            return info;
        }


        private static Pallet PopulatePalletObj(DataRow row)
        {
            return new Pallet
            {
                PalletNumber = row["PalletNumber"].ToString(),
                LotNumber = row["LotNumber"].ToString(),
                SupplierID = Convert.ToInt32(row["SupplierID"]),
                SupplierName = row["SupplierName"].ToString(),
                ProductID = Convert.ToInt32(row["ProductID"]),
                ProductName = row["ProductName"].ToString(),
                CaseQuantity = Convert.ToInt32(row["CaseQuantity"]),
                UnitsPerCase = Convert.ToInt32(row["UnitsPerCase"]),
                UnitQuantity = Convert.ToInt32(row["UnitQuantity"]),
                GrossWeight = Convert.ToDecimal(row["GrossWeight"]),
                TareWeight = Convert.ToDecimal(row["TareWeight"]),
                NetWeight = Convert.ToDecimal(row["NetWeight"]),
                Unit = row["Unit"].ToString(),
                PalletStatus = Convert.ToInt32(row["PalletStatusID"]),
                PalletStatusName = row["PalletStatus"].ToString(),
                RecordDateTime = Convert.ToDateTime(row["RecordDateTime"]),
                InsertDateTime = Convert.ToDateTime(row["InsertDateTime"]),
                DeviceID = Convert.ToInt32(row["DeviceID"]),
                DeviceName = row["DeviceName"].ToString(),
            };
        }
    }
}
