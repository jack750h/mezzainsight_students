using Model.DTOs;
using Model.Entities;
using Repository;
using System;
using System.Collections.Generic;
using System.Linq;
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

        public BatchInfo GetBatchDetails(string batchNumber)
        {
            return batchRepo.GetBatchDetails(batchNumber);
        }

        public int GetBatchCountForDay()
        {
            return batchRepo.GetBatchCountForDay();
        }
    }
}
