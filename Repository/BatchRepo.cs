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

        public List<ShortFall> GetShortFalls(string batchNumber = null)
        {
            List<ShortFall> shortFalls = new List<ShortFall>();

            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@BatchNumber", SqlDbType.VarChar, 0, batchNumber, ParameterDirection.Input),
            };

            DataTable dt = db.GetData("spGetShortFalls", parms);

            foreach (DataRow row in dt.Rows)
            {
                shortFalls.Add(PopulateShortFall(row));
            }

            return shortFalls;
        }

        public List<ShortFall> GetShortFalls(DateTime? startDate = null, DateTime? endDate = null)
        {
            List<ShortFall> shortFalls = new List<ShortFall>();

            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@StartDate", SqlDbType.Date, 0, startDate, ParameterDirection.Input),
                new ParmStruct("@EndDate", SqlDbType.Date, 0, endDate, ParameterDirection.Input)
            };

            DataTable dt = db.GetData("spGetShortFalls", parms);

            foreach (DataRow row in dt.Rows)
            {
                shortFalls.Add(PopulateShortFall(row));
            }

            return shortFalls;
        }

        public int GetBatchCountForDay()
        {
            return (int)db.GetValue("spGetBatchCountForDay");
        }

        public string GetBatchProdName(int batchNumber)
        {
            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@BatchNumber", SqlDbType.VarChar, 0, batchNumber, ParameterDirection.Input),
            };
            return (string)db.GetValue("spGetBatchName", parms);
        }
        
        public int GetBatchProdID(int batchNumber)
        {
            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@BatchNumber", SqlDbType.VarChar, 0, batchNumber, ParameterDirection.Input),
            };
            return (int)db.GetValue("spGetBatchProdID", parms);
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

        public bool LoadAllBatches()
        {
            return db.SendData("adv_LoadBatchTrackingToAllDevice") > 0;
        }

        public List<ProductionGoods> GetDGMProductionByBatch(int batchNumber)
        {
            List<ProductionGoods> goodsList = new List<ProductionGoods>();

            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("BatchNumber", SqlDbType.Int, 0, batchNumber, ParameterDirection.Input)
            };

            DataTable dt = db.GetData("spGetDGMProductionByBatch", parms);

            foreach (DataRow row in dt.Rows)
            {
                goodsList.Add(PopulateProductionGoodsObj(row));
            }

            return goodsList;
        }

        public List<ConsumptionGoods> GetDGMConsumptionByBatch(int batchNumber)
        {
            List<ConsumptionGoods> goodsList = new List<ConsumptionGoods>();

            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("BatchNumber", SqlDbType.Int, 0, batchNumber, ParameterDirection.Input)
            };

            DataTable dt = db.GetData("spGetDGMConsumptionByBatch", parms);

            foreach (DataRow row in dt.Rows)
            {
                goodsList.Add(PopulateConsumptionGoodsObj(row));
            }

            return goodsList;
        }

        public List<YieldReportItem> GetYieldReportItems(int batchNumber)
        {
            List<YieldReportItem> items = new List<YieldReportItem>();

            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("BatchNumber", SqlDbType.Int, 0, batchNumber, ParameterDirection.Input)
            };

            DataTable dt = db.GetData("spGetYieldReport", parms);

            foreach (DataRow row in dt.Rows)
            {
                items.Add(PopulateYieldReportItem(row));
            }

            return items;
        }

        public List<YieldReportItem2> GetYieldReportItems2(int batchNumber)
        {
            List<YieldReportItem2> items = new List<YieldReportItem2>();

            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("BatchNumber", SqlDbType.Int, 0, batchNumber, ParameterDirection.Input)
            };

            DataTable dt = db.GetData("spGetYieldReport2", parms);

            foreach (DataRow row in dt.Rows)
            {
                items.Add(PopulateYieldReportItem2(row));
            }

            return items;
        }

        public List<YieldReportItem3> GetYieldReportItems3(int batchNumber)
        {
            List<YieldReportItem3> items = new List<YieldReportItem3>();

            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("BatchNumber", SqlDbType.Int, 0, batchNumber, ParameterDirection.Input)
            };

            DataTable dt = db.GetData("spGetYieldReport3", parms);

            foreach (DataRow row in dt.Rows)
            {
                items.Add(PopulateYieldReportItem3(row));
            }

            return items;
        }

        public List<YieldReportItem2> GetYieldReportItemsByDateRange(DateTime? startDate, DateTime? endDate, int? recipeID)
        {
            List<YieldReportItem2> items = new List<YieldReportItem2>();

            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@StartDate", SqlDbType.Date, 0, startDate, ParameterDirection.Input),
                new ParmStruct("@EndDate", SqlDbType.Date, 0, endDate, ParameterDirection.Input),
                new ParmStruct("@RecipeID", SqlDbType.Int, 0, recipeID, ParameterDirection.Input)
            };

            DataTable dt = db.GetData("spGetYieldReportByDateRangeAndRecipe2", parms);

            foreach (DataRow row in dt.Rows)
            {
                items.Add(PopulateYieldReportItem2(row));
            }

            return items;
        }

        private ShortFall PopulateShortFall(DataRow row)
        {
            return new ShortFall()
            {
                GroupID = Convert.ToInt32(row["GroupID"]),
                GroupName = row["GroupName"].ToString(),
                TotalAmountNeeded = Convert.ToDecimal(row["TotalAmountNeeded"]),
                Unit = row["Unit"].ToString(),
                TotalInventory = Convert.ToDecimal(row["TotalInventory"]),
                Difference = Convert.ToDecimal(row["TotalInventory"]) - Convert.ToDecimal(row["TotalAmountNeeded"])
            };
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

        private static ProductionGoods PopulateProductionGoodsObj(DataRow row)
        {
            return new ProductionGoods()
            {
                BatchNumber = Convert.ToInt32(row["BatchNumber"]),
                SerialNo = row["SerialNo"].ToString(),
                ProductID = Convert.ToInt32(row["ProductID"]),
                ProductName = row["ProductName"].ToString(),
                Unit = row["Unit"].ToString(),
                NetWgt = Convert.ToDecimal(row["NetWgt"]),
                DateTime = Convert.ToDateTime(row["DateTime"])
            };
        }

        private static ConsumptionGoods PopulateConsumptionGoodsObj(DataRow row)
        {
            return new ConsumptionGoods()
            {
                BatchNumber = Convert.ToInt32(row["BatchNumber"]),
                PalletNumber = row["PalletNumber"].ToString(),
                ProductID = Convert.ToInt32(row["ProductID"]),
                ProductName = row["ProductName"].ToString(),
                Unit = row["Unit"].ToString(),
                UnitQuantity = Convert.ToDecimal(row["UnitQuantity"]),
                ScannedDateTime = Convert.ToDateTime(row["ScannedDateTime"]),
                ReturnStatus = row["ReturnStatus"] != DBNull.Value ? (Convert.ToBoolean(row["ReturnStatus"]) ? "Returned" : "Not Returned") : "Not Returned",
                SupplierLot = row["SupLot"].ToString()
            };
        }

        private static YieldReportItem PopulateYieldReportItem(DataRow row)
        {
            return new YieldReportItem()
            {
                BatchNumber = Convert.ToInt32(row["BatchNumber"]),
                ProductID = Convert.ToInt32(row["ProductID"]),
                RecipeName = row["RecipeName"].ToString(),
                RecipeQty = Convert.ToInt32(row["RecipeQty"]),
                GroupID = Convert.ToInt32(row["GroupID"]),
                GroupName = row["GroupName"].ToString(),
                AmountNeeded = Convert.ToDecimal(row["AmountNeeded"]),
                AmountUsed = Convert.ToDecimal(row["AmountUsed"]),
                Yield = Convert.ToDecimal(row["Yield"]),
                Unit = row["Unit"].ToString()
            };
        }

        private static YieldReportItem2 PopulateYieldReportItem2(DataRow row)
        {
            return new YieldReportItem2()
            {
                BatchNumber = Convert.ToInt32(row["BatchNumber"]),
                ProductID = Convert.ToInt32(row["ProductID"]),
                RecipeName = row["RecipeName"].ToString(),
                RecipeQty = Convert.ToInt32(row["RecipeQty"]),
                GroupID = Convert.ToInt32(row["GroupID"]),
                GroupName = row["GroupName"].ToString(),
                StandardKG = Convert.ToDecimal(row["StandardKG"]),
                ActualKG = Convert.ToDecimal(row["ActualKG"]),
                VarianceKG = Convert.ToDecimal(row["VarianceKG"]),
                StdYield = Convert.ToDecimal(row["StdYield"]),
                ActualYield = Convert.ToDecimal(row["ActualYield"]),
                VarianceYield = Convert.ToDecimal(row["VarianceYield"]),
                StdCostPerKG = Convert.ToDecimal(row["StdCostPerKG"]),
                ActualCostPerKG = Convert.ToDecimal(row["ActualCostPerKG"]),
                VarianceCostPerKG = Convert.ToDecimal(row["VarianceCostPerKG"]),
                StdCost = Convert.ToDecimal(row["StdCost"]),
                ActualCost = Convert.ToDecimal(row["ActualCost"]),
                VarianceCost = Convert.ToDecimal(row["VarianceCost"]),
                Unit = row["Unit"].ToString()
            };
        }

        private static YieldReportItem3 PopulateYieldReportItem3(DataRow row)
        {
            return new YieldReportItem3()
            {
                InputOutput = row["InputOutput"].ToString(),
                ProductID = Convert.ToInt32(row["ProductID"]),
                Description = row["Description"].ToString(),
                StandardYield = Convert.ToDecimal(row["StandardYield"]),
                CostPerKG = Convert.ToDecimal(row["CostPerKG"]),
                ActualKG = Convert.ToDecimal(row["ActualKG"]),
                ActualYield = Convert.ToDecimal(row["ActualYield"]),
                VarianceYield = Convert.ToDecimal(row["VarianceYield"]),
                ActualKGVariance = Convert.ToDecimal(row["ActualKGVariance"]),
                CostVariance = Convert.ToDecimal(row["CostVariance"])
            };
        }

    }
}
 