using Model;
using Repository;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Types;

namespace Service
{
    public class DataService
    {
        private readonly DataRepo repo;

        public DataService()
        {
            repo = new DataRepo();
        }

        #region Gets
        public List<Recipe> GetRecipes()
        {
            return repo.GetRecipes();
        }

        public List<Client> GetClients()
        {
            return repo.GetClients();
        }

        public List<RecipeIngredient> GetRecipeIngredients()
        {
            return repo.GetRecipeIngredients();
        }

        public List<ScannerPallet> GetPallets()
        {
            return repo.GetPallets();
        }

        public List<Product> GetProducts()
        {
            return repo.GetProducts();
        }

        public List<Grouping> GetGroupings()
        {
            return repo.GetGroupings();
        }

        public List<Groups> GetGroups()
        {
            return repo.GetGroups();
        }

        public List<MeasurementType> GetMeasurementType()
        {
            return repo.GetMeasurementType();
        }

        public List<UnitType> GetUnitType()
        {
            return repo.GetUnitType();
        }

        public List<PalletLocation> GetPalletLocations()
        {
            return repo.GetPalletLocations();
        }

        public List<InventoryLocation> GetInventoryLocations()
        {
            return repo.GetInventoryLocations();
        }

        public async Task<List<BatchTracking>> GetBatchesOfTheDay(DateTime? date)
        {
            if (!date.HasValue)
                throw new ArgumentNullException(nameof(date));

            //return await repo.GetBatchesOfTheDay(date.Value);

            var result = await repo.GetBatchesOfTheDay(date.Value);

            return result ?? new List<BatchTracking>(); // ensure not null
        }

        public async Task<List<ProductionScan>> GetGetProductionByProduct(int ProductId)
        {

            var result = await repo.GetProductionByProduct(ProductId);

            return result ?? new List<ProductionScan>(); // ensure not null
        }

        public async Task<OrderDataResponse> GetShippingList()
        {

            var result = await repo.GetShippingOrders();

            return result;
        }

        #endregion

        #region Posts
        public int InitializeUpload(int recordCount, string deviceId)
        {
            return repo.InitializeUpload(recordCount, deviceId);
        }

        public InsertResult InsertConsumption(Consumption info)
        {
            return repo.InsertConsumption(info);
        }

        public InsertResult UpdateConsumption(Consumption info)
        {
            return repo.UpdateConsumption(info);
        }


        public InsertResult InsertPalletLocation(PalletLocation info)
        {
            return repo.InsertPalletLocation(info);
        }

        public async Task SyncBatchAsync(BatchTrackingRequest request)
        {
            await repo.SyncBatchAsync(request);
        }


        public InsertResult InsertBatchTracking(BatchTracking info)
        {
            if (DateTime.TryParseExact(info.StartDateTime, "yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime start))
                return repo.InsertBatchTracking(info, start);
            return InsertResult.OtherFailure;
        }

        public InsertResult InsertOrderHeader(OrderHeader info)
        {
            return repo.InsertOrderHeader(info);
        }

        public InsertResult InsertOrderItem(OrderItem info)
        {
            return repo.InsertOrderItem(info);
        }

        public InsertResult InsertShippingInfo(ShippingRequest info)
        {
            return repo.InsertShippingInfo(info);
        }
        public bool ValidateUpload(int uploadID, int uploadedCount)
        {
            return repo.ValidateUpload(uploadID, uploadedCount);
        }

        public void MarkUploadComplete(int uploadID)
        {
            repo.MarkUploadComplete(uploadID);
        }

        public void MarkUploadIncomplete(int uploadID)
        {
            repo.MarkUploadIncomplete(uploadID);
        }

        public async Task UpdateShippingStatus(UpdateProductionRequest request)
        {
            await repo.UpdateShippingStatus(request);
        }

        #endregion
    }
}
