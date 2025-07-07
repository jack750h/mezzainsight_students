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

        public List<BatchIngredientDTO> GetIngredientCounts(int productID, decimal recipeQty)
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

        //public int Create(BatchInfo batch)
        //{
        //    var _batchIDOutput = new ParmStruct("@NewBatchID", SqlDbType.Int, 0, null, ParameterDirection.Output);
        //}

        private BatchInfo PopulateBatchInfo(DataRow row)
        {
            return new BatchInfo()
            {
                BatchNumber = row["BatchNumber"].ToString(),
                ProductID = Convert.ToInt32(row["ProductID"]),
                ProductName = row["ProductName"].ToString(),
                RecipeQty = Convert.ToInt32(row["RecipeQty"]),
                StartDateTime = Convert.ToDateTime(row["StartDateTime"]),
                EndDateTime = row["EndDateTime"] != DBNull.Value ? Convert.ToDateTime(row["EndDateTime"]) : (DateTime?)null,
                InsDateTime = Convert.ToDateTime(row["InsDateTime"]),
                SignedOff = Convert.ToBoolean(row["SignedOff"])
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
                UnitID = Convert.ToInt32(row["UnitID"]),
                UnitName = row["Unit"].ToString()
            };
        } 
    }
}
