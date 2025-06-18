using DAL;
using Model;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Types;

namespace Repository
{
    public class InventoryRepo
    {
        private readonly DataAccess db;

        public InventoryRepo()
        {
            db = new DataAccess();
        }

        public string GetInventoryLocationName(int locationID)
        {
            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@LocationID", SqlDbType.Int, 0, locationID, ParameterDirection.Input)
            };

            return Convert.ToString(db.GetValue("spGetInventoryLocationName", parms));
        }

        public List<Inventory> GetInventory()
        {
            List<Inventory> info = new List<Inventory>();

            DataTable dt = db.GetData("spGetInventory");

            foreach (DataRow row in dt.Rows)
            {
                info.Add(PopulateInventoryObj(row));
            }

            return info;
        }

        public List<InventoryLocation> GetInventoryLocations()
        {
            List<InventoryLocation> info = new List<InventoryLocation>();

            DataTable dt = db.GetData("spGetInventoryLocations");

            foreach (DataRow row in dt.Rows) 
            {
                info.Add(PopulateLocationObj(row));
            }

            return info;
        }

        public InventoryLocation GetInventoryLocation(int locationID)
        {
            List<ParmStruct> parms = new List<ParmStruct>()
            {
                new ParmStruct("@LocationID", SqlDbType.Int, 0, locationID, ParameterDirection.Input)
            };

            DataTable dt = db.GetData("spGetInventoryLocation", parms);

            return PopulateLocationObj(dt.Rows[0]);
        }
        
        public InventoryLocation InsertLocation(InventoryLocation info)
        {
            List<ParmStruct> parms = new List<ParmStruct>()
            {
                //new ParmStruct("@LocationID", SqlDbType.Int, 0, info.LocationID, ParameterDirection.Input),
                new ParmStruct("@LocationDescription", SqlDbType.VarChar, 255, info.LocationDescription, ParameterDirection.Input)
            };

            int affected = db.SendData("spInsertInventoryLocation", parms);

            if (affected < 0)
            {
                info.AddError(new ValidationError(
                    "There was a problem creating the inventory location, " +
                    "please contact your system administrators.",
                    ErrorType.System));
            }

            return info;
        }

        public bool DoesLocationIDExist(int locationID)
        {
            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@LocationID", SqlDbType.Int, 0, locationID, 
                ParameterDirection.Input)
            };

            return (int)db.GetValue("spDoesLocationIDExist", parms) > 0;
        }

        public InventoryLocation UpdateLocation(InventoryLocation info)
        {
            List<ParmStruct> parms = new List<ParmStruct>()
            {
                new ParmStruct("@LocationID", SqlDbType.Int, 0, info.LocationID, ParameterDirection.Input),
                new ParmStruct("@LocationDescription", SqlDbType.VarChar, 255, info.LocationDescription, ParameterDirection.Input)
            };

            int affected = db.SendData("spUpdateInventoryLocation", parms);

            if (affected < 0)
            {
                info.AddError(new ValidationError("There was a problem editing the inventory location, " +
                        "please screenshot this entire page and submit a ticket at: " +
                        "https://advateksupport.azurewebsites.net/Home",
                    ErrorType.System));
            }

            return info;
        }

        private static InventoryLocation PopulateLocationObj(DataRow row)
        {
            return new InventoryLocation
            {
                LocationID = Convert.ToInt32(row["LocationID"]),
                LocationDescription = row["LocationDescription"].ToString()
            };
        }

        private static Inventory PopulateInventoryObj(DataRow row)
        {
            return new Inventory
            {
                PalletLocationID = Convert.ToInt32(row["PalletLocationID"]),
                PalletNumber = row["PalletNumber"].ToString(),
                ProductID = Convert.ToInt32(row["ProductID"]),
                ProductName = Convert.ToInt32(row["ProductID"]).ToString() + " - " + row["ProductName"].ToString(),
                TareWeight = Convert.ToDecimal(row["TareWeight"]),
                RemainingNetWeight = Convert.ToDecimal(row["RemainingNetWeight"]),
                LocationID = Convert.ToInt32(row["LocationID"]),
                LocationName = Convert.ToInt32(row["LocationID"]).ToString() + " - " + row["LocationDescription"].ToString(),
                ScanDateTime = row["ScanDateTime"].ToString(),
                DeleteFlag = Convert.ToBoolean(row["DeleteFlag"]),
                DeleteReason = row["DeleteReason"].ToString()
            };
        }
    }
}
