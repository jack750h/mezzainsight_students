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

        public List<RecvRejects> GetReceivingRejectsByDates(DateTime? startDate, DateTime? endDate)
        {
            List<RecvRejects> info = new List<RecvRejects>();

            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("StartDate", SqlDbType.DateTime, 0, startDate, ParameterDirection.Input),
                new ParmStruct("EndDate", SqlDbType.DateTime, 0, endDate, ParameterDirection.Input)
            };

            DataTable dt = db.GetData("spGetReceivingRejects", parms);

            foreach (DataRow row in dt.Rows)
            {
                info.Add(PopulateRecvRejectsObj(row));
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
                PO_Number = row["PONumber"].ToString(),
                SupLotNo = row["SupLot"].ToString(),
                SupBBD = row["SupBBD"].ToString(),
                ProductTemp = row["TrailerTemp"].ToString()
            };
        }

         private static RecvRejects PopulateRecvRejectsObj(DataRow row)
        {
            return new RecvRejects
            {
                PO_Number = row["PO_Number"].ToString(),
                SupplierID = Convert.ToInt32(row["SuplierID"]),
                SupplierName = row["SupplierName"].ToString(),
                LotNumber = row["LotNo"].ToString(),
                ProductID = Convert.ToInt32(row["ProductID"]),
                ProductName = row["ProductName"].ToString(),
                SupLotNo = row["SuplierLot"].ToString(),
                SupBBD = row["SuplierBBD"].ToString(),
                TransNumber = row["TransNumber"].ToString(),
                ProductTemp = row["TrailerTemp"].ToString(),
                RecDateTime = Convert.ToDateTime(row["RecDateTime"]),
            }; 
        }
    }
}
