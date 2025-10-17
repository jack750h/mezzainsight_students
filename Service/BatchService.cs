using Model.DTOs;
using Model.Entities;
using Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices.ComTypes;
using System.Text;
using System.Threading.Tasks;

namespace Service
{
    public class BatchService
    {
        private readonly BatchRepo batchRepo;

        public BatchService()
        {
            batchRepo = new BatchRepo();
        }

        public List<BatchInfo> GetBatchList()
        {
            return batchRepo.GetBatchList();
        }

        public List<BatchIngredientDTO> GetIngredientCounts(int productID, int recipeQty)
        {
            return batchRepo.GetIngredientCounts(productID, recipeQty);
        }

        public bool Create(BatchInfo batch)
        {
            return batchRepo.Create(batch);
        }

        public List<ShortFall> GetShortFalls(string batchNumber = null)
        {
            return batchRepo.GetShortFalls(batchNumber);
        }

        public List<ShortFall> GetShortFalls(DateTime? startDate = null, DateTime? endDate = null)
        {
            return batchRepo.GetShortFalls(startDate, endDate);
        }

        public bool LockUnlockBatch(string batchNumber, bool lockUnlock)
        {
            return batchRepo.LockUnlockBatch(batchNumber, lockUnlock);
        }

        public bool LoadAllBatches()
        {
            return batchRepo.LoadAllBatches();
        }

        public int GetBatchCountForDay()
        {
            return batchRepo.GetBatchCountForDay();
        }

        public List<ProductionGoods> GetDGMProductionByBatch(int batchNumber)
        {
            return batchRepo.GetDGMProductionByBatch(batchNumber);
        }

        public List<ConsumptionGoods> GetDGMConsumptionByBatch(int batchNumber)
        {
            return batchRepo.GetDGMConsumptionByBatch(batchNumber);
        }

        public List<YieldReportItem> GetYieldReportItems(int batchNumber)
        {
            return batchRepo.GetYieldReportItems(batchNumber);
        }

        public List<YieldReportItem2> GetYieldReportItems2(int batchNumber)
        {
            return batchRepo.GetYieldReportItems2(batchNumber);
        }

        public List<YieldReportItem3> GetYieldReportItems3(int batchNumber)
        {
            return batchRepo.GetYieldReportItems3(batchNumber);
        }

        public List<YieldReportItem2> GetYieldReportItemsByDateRange(DateTime? startDate, DateTime? endDate, int? recipeID)
        {
            return batchRepo.GetYieldReportItemsByDateRange(startDate, endDate, recipeID);
        }

        public string GetBatchProdName(int batchNumber)
        {
            return batchRepo.GetBatchProdName(batchNumber);
        }
        public int GetBatchProdID(int batchNumber)
        {
            return batchRepo.GetBatchProdID(batchNumber);
        }
        

    }
}
