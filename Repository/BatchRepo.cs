using DAL;
using Model.DTOs;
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
    public class BatchRepo
    {
        private readonly DataAccess db;

        public BatchRepo()
        {
            db = new DataAccess();
        }

        public List<BatchInfo> GetBatchList()
        {
            List<BatchInfo> batches = new List<BatchInfo>();
            DataTable dt = db.GetData("spGetBatchList");
            
            foreach (DataRow dr in dt.Rows)
            {
                batches.Add(PopulateBatchInfo(dr));
            }

            return batches;
        }

        public List<BatchIngredientDTO> GetIngredientCounts(int productID, int recipeQty)
        {
            List<BatchIngredientDTO> ingredients = new List<BatchIngredientDTO>();

            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@ProductID", SqlDbType.Int, 0, productID, ParameterDirection.Input),
                new ParmStruct("@RecipeQty", SqlDbType.Int, 0, recipeQty, ParameterDirection.Input)
            };

            DataTable dt = db.GetData("spGetBatchIngredientCounts", parms);

            foreach (DataRow dr in dt.Rows)
            {
                ingredients.Add(PopulateBatchIngredientDTO(dr));
            }

            return ingredients;
        }

        public bool Create(BatchInfo batch)
        {
            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@BatchNumber", SqlDbType.VarChar, 0, batch.BatchNumber, ParameterDirection.Input),
                new ParmStruct("@ProductID", SqlDbType.Int, 0, batch.ProductID, ParameterDirection.Input),
                new ParmStruct("@RecipeQty", SqlDbType.Int, 0, batch.RecipeQty, ParameterDirection.Input),
                new ParmStruct("@PickDate", SqlDbType.DateTime, 0, batch.PickDate, ParameterDirection.Input),
                new ParmStruct("@Tag", SqlDbType.VarChar, 0, batch.Tag, ParameterDirection.Input)
            };

            return db.SendData("spCreateBatch", parms) > 0;
        }

        public BatchInfo GetBatchDetails(string batchNumber)
        {
            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@BatchNumber", SqlDbType.VarChar, 0, batchNumber, ParameterDirection.Input)
            };

            DataTable dt = db.GetData("spGetBatchDetails", parms);

            if (dt.Rows.Count > 0)
            {
                return PopulateBatchInfo(dt.Rows[0]);
            }

            return null;
        }

        public int GetBatchCountForDay()
        {
            return (int)db.GetValue("spGetBatchCountForDay");
        }

        public bool LockUnlockBatch(string batchNumber, bool lockUnlock)
        {
            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@BatchNumber", SqlDbType.VarChar, 0, batchNumber, ParameterDirection.Input),
                new ParmStruct("@LockUnlock", SqlDbType.Bit, 0, lockUnlock, ParameterDirection.Input)
            };

            return db.SendData("spLockUnlockBatch", parms) > 0;
        }

        public List<Goods> GetDGMByBatch(int batchNumber)
        {
            List<Goods> goodsList = new List<Goods>();

            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("BatchNumber", SqlDbType.Int, 0, batchNumber, ParameterDirection.Input)
            };

            DataTable dt = db.GetData("spGetDGMByBatch", parms);

            foreach (DataRow row in dt.Rows)
            {
                goodsList.Add(PopulateGoodsObj(row));
            }

            return goodsList;
        }

        private BatchInfo PopulateBatchInfo(DataRow row)
        {
            return new BatchInfo()
            {
                BatchNumber = row["BatchNumber"].ToString(),
                ProductID = Convert.ToInt32(row["ProductID"]),
                ProductName = row["ProductName"].ToString(),
                RecipeQty = Convert.ToInt32(row["RecipeQty"]),
                PickDate = Convert.ToDateTime(row["PickDate"]),
                //EndDateTime = row["EndDateTime"] != DBNull.Value ? Convert.ToDateTime(row["EndDateTime"]) : (DateTime?)null,
                //InsDateTime = Convert.ToDateTime(row["InsDateTime"]),
                SignedOff = Convert.ToBoolean(row["SignedOff"]),
                Tag = row["Tag"].ToString()
            };
        }

        private BatchIngredientDTO PopulateBatchIngredientDTO(DataRow row)
        {
            return new BatchIngredientDTO()
            {
                GroupID = Convert.ToInt32(row["GroupID"]),
                GroupName = row["GroupName"].ToString(),
                Quantity = Convert.ToDecimal(row["Quantity"]),
                AmtNeeded = Convert.ToDecimal(row["AmtNeeded"]),
                AmtInInventory = Convert.ToDecimal(row["AmtInInventory"]),
                UnitID = Convert.ToInt32(row["UnitID"]),
                UnitName = row["Unit"].ToString()
            };
        }

        private static Goods PopulateGoodsObj(DataRow row)
        {
            return new Goods()
            {
                ProductID = Convert.ToInt32(row["ProductID"]),
                ProductName = row["ProductName"].ToString(),
                Unit = row["Unit"].ToString(),
                StandardAmt = Convert.ToDecimal(row["StandardAmt"]),
                UsedAmt = Convert.ToDecimal(row["UsedAmt"]),
                Yield = Convert.ToDecimal(row["Yield"]),
                UsedCost = Convert.ToDecimal(row["UsedCost"])
            };
        }
    }
}
