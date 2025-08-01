using DAL;
using Model;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using Types;

namespace Repository
{
    public class DataRepo
    {
        private readonly DataAccess db;
        private readonly SetupRepo setupRep;
        private readonly RecipeRepo recipeRepo;
        private readonly LookupsRepo lookUpRepo;
        private readonly InventoryRepo inventoryRepo;

        public DataRepo()
        {
            db = new DataAccess();
            setupRep = new SetupRepo();
            recipeRepo = new RecipeRepo();
            lookUpRepo = new LookupsRepo();
            inventoryRepo = new InventoryRepo();
        }

        #region Gets
        public List<Recipe> GetRecipes()
        {
            List<Recipe> info = new List<Recipe>();

            DataTable dt = db.GetData("spGetAPIRecipes");

            foreach (DataRow row in dt.Rows)
            {
                info.Add(PopulateRecipeObj(row));
            }

            return info;
        }

        public List<Client> GetClients()
        {
            List<Client> info = new List<Client>();

            DataTable dt = db.GetData("spGetAPIClients");

            foreach (DataRow row in dt.Rows)
            {
                info.Add(PopulateClientObj(row));
            }

            return info;
        }

        public List<RecipeIngredient> GetRecipeIngredients()
        {
            List<RecipeIngredient> info = new List<RecipeIngredient>();

            DataTable dt = db.GetData("spGetAPIRecipeIngredients");

            foreach (DataRow row in dt.Rows)
            {
                info.Add(PopulateRecipeIngredientObj(row));
            }

            return info;
        }

        public List<ScannerPallet> GetPallets()
        {
            List<ScannerPallet> info = new List<ScannerPallet>();

            DataTable dt = db.GetData("spGetAPIPallets");

            foreach (DataRow row in dt.Rows)
            {
                info.Add(PopulateScanPalletObj(row));
            }

            return info;
        }


        public List<Product> GetProducts()
        {
            return setupRep.GetProducts();
        }

        public List<Groups> GetGroups()
        {
            return setupRep.GetGroups();
        }

        public List<Grouping> GetGroupings()
        {
            return setupRep.GetGroupings();
        }

        public List<MeasurementType> GetMeasurementType()
        {
            return lookUpRepo.GetMeasurementTypes();
        }

        public List<UnitType> GetUnitType()
        {
            return recipeRepo.GetUnitTypes();

        }

        public List<PalletLocation> GetPalletLocations()
        {
            List<PalletLocation> info = new List<PalletLocation>();

            DataTable dt = db.GetData("spGetAPIPalletLocations");

            foreach (DataRow row in dt.Rows)
            {
                info.Add(PopulatePalletLocationObj(row));
            }

            return info;
        }

        public List<InventoryLocation> GetInventoryLocations()
        {
            return inventoryRepo.GetInventoryLocations();
        }


        // Asynchronously retrieves a list of BatchTracking records for a specific pick date
        public async Task<List<BatchTracking>> GetBatchesOfTheDay(DateTime pickDate)
        {
            return await DbHelper.ExecuteReaderAsync(
                // Name of the stored procedure to call
                "spAPIGetBatchTrackingByPickDate",

                // Parameters to pass into the stored procedure (in this case, @PickDate)
                new Dictionary<string, object> { { "@PickDate", pickDate } },

                // Mapping function to convert each SqlDataReader row into a BatchTracking object
                reader => Task.FromResult(new BatchTracking
                {
                    // Read and convert each field from the data reader into the model's properties
                    BatchNumber = reader["BatchNumber"].ToString(),
                    ProductID = Convert.ToInt32(reader["ProductID"]),
                    FinishedScanning = Convert.ToBoolean(reader["FinishedScanning"]),
                    FinishedPackaging = Convert.ToBoolean(reader["FinishedPackaging"]),
                    StartDateTime = reader["StartDateTime"].ToString(),
                    EndDateTime = reader["EndDateTime"].ToString(),
                    RecipeQty = Convert.ToInt32(reader["RecipeQty"]),
                    PickDate = reader["PickDate"].ToString(),
                    Tag = reader["Tag"].ToString(),
                    SignedOff = Convert.ToBoolean(reader["SignedOff"]),
                    RecipeID = reader["RecipeID"] == DBNull.Value ? 0 : Convert.ToInt32(reader["RecipeID"]),
                    ProductName = reader["ProductName"].ToString(),
                }));
        }

        /// <summary>
        /// Asynchronously inserts a new batch tracking record into the database
        /// using the stored procedure 'sp_InsertBatchTracking'.
        /// </summary>
        /// <param name="batch">The BatchTracking object containing data to insert.</param>
        public async Task InsertBatchTrackingAsync(BatchTracking batch)
        {
            // Create a dictionary of parameters to pass to the stored procedure
            var parameters = new Dictionary<string, object>
            {
                // Add required parameters from the BatchTracking object
                { "@BatchNumber", batch.BatchNumber },
                { "@ProductID", batch.ProductID },
                { "@FinishedScanning", batch.FinishedScanning },
                { "@FinishedPackaging", batch.FinishedPackaging },

                // Use DBNull.Value for nullable DateTime fields if they are null
                { "@StartDateTime", batch.StartDateTime.ToString() },
                { "@EndDateTime", batch.EndDateTime.ToString() },

                { "@RecipeQty", batch.RecipeQty },
                { "@PickDate", batch.PickDate.ToString() }
            };

            // Call the helper method to execute the insert stored procedure asynchronously
            await DbHelper.ExecuteNonQueryAsync("sp_InsertBatchTracking", parameters);
        }

        public async Task SyncBatchAsync(BatchTrackingRequest request)
        {
            var parameters = new Dictionary<string, object>
            {
                { "@BatchNumber", request.BatchNumber },
                { "@ProductID", request.ProductID },
                { "@FinishedScanning", request.FinishedScanning },
                { "@FinishedPackaging", request.FinishedPackaging },
                { "@StartDateTime", request.StartDateTime },
                { "@EndDateTime", request.EndDateTime ?? (object)DBNull.Value },
                { "@InsDateTime", request.InsDateTime },
                { "@RecipeQty", request.RecipeQty },
                { "@PickDate", request.PickDate },
                { "@Tag", request.Tag ?? (object)DBNull.Value },
                { "@SignedOff", request.SignedOff }
            };

            //await DbHelper.ExecuteNonQueryAsync("spAPISyncBatchTracking", parameters);
            var rowsAffected = await DbHelper.ExecuteNonQueryAsync("spAPISyncBatchTracking", parameters);
            Console.WriteLine($"Rows affected: {rowsAffected}");
        }


        #endregion

        #region Posts
        public int InitializeUpload(int recordCount, string deviceId)
        {
            List<ParmStruct> parms = new List<ParmStruct>()
            {
                new ParmStruct("@RecordCount", SqlDbType.Int, 0, recordCount, ParameterDirection.Input),
                new ParmStruct("@DeviceID", SqlDbType.VarChar, 0, deviceId, ParameterDirection.Input),
                new ParmStruct("@UploadID", SqlDbType.Int, 0, 0, ParameterDirection.Output)
            };

            db.SendData("spInitializeUpload", parms);

            return (int)parms.Where(x => x.Name == "@UploadID").FirstOrDefault().Value;
        }

        public InsertResult InsertConsumption(Consumption info)
        {
            List<ParmStruct> parms = new List<ParmStruct>()
            {
                new ParmStruct("@BatchNumber", SqlDbType.VarChar, 50, info.BatchNumber, ParameterDirection.Input),
                new ParmStruct("@ProductID", SqlDbType.Int, 0, info.ProductID, ParameterDirection.Input),
                new ParmStruct("@PalletNumber", SqlDbType.VarChar, 50, info.PalletNumber, ParameterDirection.Input),
                new ParmStruct("@UnitQuantity", SqlDbType.Decimal, 0, info.UnitQuantity, ParameterDirection.Input),
                new ParmStruct("@Unit", SqlDbType.Int, 0, info.Unit, ParameterDirection.Input),
                new ParmStruct("@DateTime", SqlDbType.VarChar, 0, info.DateTime, ParameterDirection.Input),
                new ParmStruct("@ReturnStatus", SqlDbType.VarChar, 0, info.ReturnStatus, ParameterDirection.Input)
            };

            try
            {
                int rowsAffected = db.SendData("spInsertAPIConsumption", parms);
                return rowsAffected > 0 ? InsertResult.Success : InsertResult.OtherFailure;
            }
            catch (SqlException ex)
            {
                if (ex.Number == 2627 || ex.Number == 2601) // Unique constraint violation
                    return InsertResult.AlreadyExists;
                else
                    return InsertResult.OtherFailure;
            }
        }

        public InsertResult UpdateConsumption(Consumption info)
        {
            List<ParmStruct> parms = new List<ParmStruct>()
            {
                new ParmStruct("@BatchNumber", SqlDbType.VarChar, 50, info.BatchNumber, ParameterDirection.Input),
                new ParmStruct("@ProductID", SqlDbType.Int, 0, info.ProductID, ParameterDirection.Input),
                new ParmStruct("@PalletNumber", SqlDbType.VarChar, 50, info.PalletNumber, ParameterDirection.Input),
                new ParmStruct("@UnitQuantity", SqlDbType.Decimal, 0, info.UnitQuantity, ParameterDirection.Input),
                new ParmStruct("@Unit", SqlDbType.Int, 0, info.Unit, ParameterDirection.Input),
                new ParmStruct("@DateTime", SqlDbType.VarChar, 0, info.DateTime, ParameterDirection.Input),
                new ParmStruct("@ReturnStatus", SqlDbType.VarChar, 0, info.ReturnStatus, ParameterDirection.Input)
            };

                try
                {
                    int rowsAffected = db.SendData("spAPIUpdateProductionDynamic", parms);
                    return rowsAffected > 0 ? InsertResult.Success : InsertResult.OtherFailure;
                }
                catch (SqlException ex)
                {
                    return InsertResult.OtherFailure;
                }
        }

        public async Task UpdateShippingStatus(UpdateProductionRequest request)
        {
            var parameters = new Dictionary<string, object>
            {
                ["@SerialNo"] = request.SerialNo, // Required
                ["@PalletID"] = request.PalletID,
                ["@Shipped"] = request.Shipped
            };

            await DbHelper.ExecuteNonQueryAsync("spAPIUpdateProductionRecord", parameters);
        }

        public async Task<List<ProductionScan>> GetProductionByProduct(int productId)
        {
            return await DbHelper.ExecuteReaderAsync(
                "spAPIGetProductionByProductID",
                new Dictionary<string, object> { { "@ProductID", productId } },

                reader => Task.FromResult(new ProductionScan
                {
                    SerialNo = reader["SerialNo"]?.ToString() ?? string.Empty,
                    BatchNo = reader["BatchNo"]?.ToString() ?? string.Empty,
                    ProductID = reader["ProductID"] == DBNull.Value ? 0 : Convert.ToInt32(reader["ProductID"]),
                    PackDate = reader["PackDate"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(reader["PackDate"]),
                    BBD = reader["BBD"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(reader["BBD"]),
                    GrossWgt = reader["GrossWgt"] == DBNull.Value ? 0m : Convert.ToDecimal(reader["GrossWgt"]),
                    TareWgt = reader["TareWgt"] == DBNull.Value ? 0m : Convert.ToDecimal(reader["TareWgt"]),
                    NetWgt = reader["NetWgt"] == DBNull.Value ? 0m : Convert.ToDecimal(reader["NetWgt"]),
                    RecDateTime = reader["RecDateTime"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(reader["RecDateTime"]),
                    InsDateTime = reader["InsDateTime"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(reader["InsDateTime"]),
                    Deleted = reader["Deleted"] == DBNull.Value ? false : Convert.ToBoolean(reader["Deleted"]),
                    DeviceID = reader["DeviceID"]?.ToString() ?? string.Empty,
                    PalletID = reader["PalletID"]?.ToString() ?? string.Empty,
                    Shipped = reader["Shipped"] == DBNull.Value ? false : Convert.ToBoolean(reader["Shipped"])
                }));

        }



        public async Task<OrderDataResponse> GetShippingOrders()
        {
            var (orders, items) = await DbHelper.ExecuteTwoListResultSetsAsync<OrderHeaderData, ShippingOrderList>(
            "spAPIgetOrdersAndItems",
            parameters: null,
            mapFirstResult: reader =>
            {
                var order = new OrderHeaderData();

                try { order.OrderID = Convert.ToInt32(reader["OrderID"]); }
                catch (Exception ex) { order.TrailerNumber = "ERROR at OrderID: " + ex.Message; return order; }

                try { order.ClientID = Convert.ToInt32(reader["ClientID"]); }
                catch (Exception ex) { order.TrailerNumber = "ERROR at ClientID: " + ex.Message; return order; }

                try { order.TrailerNumber = reader["TrailerNumber"]?.ToString(); }
                catch (Exception ex) { order.TrailerNumber = "ERROR at TrailerNumber: " + ex.Message; return order; }

                try { order.ClientName = reader["ClientName"]?.ToString(); }
                catch (Exception ex) { order.ClientName = "ERROR at ClientName: " + ex.Message; return order; }

                try
                {
                    DateTime recDt;
                    if (DateTime.TryParse(reader["RecDateTime"]?.ToString(), out recDt))
                        order.RecDateTime = recDt;
                    else
                        order.RecDateTime = null;
                }
                catch (Exception ex)
                {
                    order.TrailerNumber = "ERROR at RecDateTime parse: " + ex.Message;
                    return order;
                }

                try { order.Printed = Convert.ToInt32(reader["Printed"]) == 1; }
                catch (Exception ex) { order.TrailerNumber = "ERROR at Printed: " + ex.Message; return order; }

                try { order.Completed = Convert.ToInt32(reader["Completed"]) == 1; }
                catch (Exception ex) { order.TrailerNumber = "ERROR at Completed: " + ex.Message; return order; }

                try
                {
                    DateTime shipDt;
                    if (DateTime.TryParse(reader["ShippingDate"]?.ToString(), out shipDt))
                        order.ShippingDate = shipDt;
                    else
                        order.ShippingDate = null;
                }
                catch (Exception ex)
                {
                    order.TrailerNumber = "ERROR at ShippingDate parse: " + ex.Message;
                    return order;
                }

                // InsDateTime
                try
                {
                    DateTime insDt;
                    if (DateTime.TryParse(reader["InsDateTime"]?.ToString(), out insDt))
                        order.InsDateTime = insDt;
                    else
                        order.InsDateTime = null;
                }
                catch (Exception ex)
                {
                    order.TrailerNumber = "ERROR at InsDateTime parse: " + ex.Message;
                    return order;
                }

                return order;
            },

        mapSecondResult: reader =>
            {
                var item = new ShippingOrderList();

                try { item.OrderItemID = Convert.ToInt32(reader["OrderItemID"]); }
                catch (Exception ex) { item.CaseOrPallet = "ERROR at OrderItemID: " + ex.Message; return item; }

                try { item.OrderID = Convert.ToInt32(reader["OrderID"]); }
                catch (Exception ex) { item.CaseOrPallet = "ERROR at OrderID: " + ex.Message; return item; }

                try { item.ProductID = Convert.ToInt32(reader["ProductID"]); }
                catch (Exception ex) { item.CaseOrPallet = "ERROR at ProductID: " + ex.Message; return item; }

                try { item.Quantity = Convert.ToInt32(reader["Quantity"]); }
                catch (Exception ex) { item.CaseOrPallet = "ERROR at Quantity: " + ex.Message; return item; }

                try { item.CaseOrPallet = reader["CaseOrPallet"]?.ToString(); }
                catch (Exception ex) { item.CaseOrPallet = "ERROR at CaseOrPallet: " + ex.Message; return item; }

                try { item.ProductName = reader["ProductName"]?.ToString(); }
                catch (Exception ex) { item.ProductName = "ERROR at ProductName: " + ex.Message; return item; }

                try { item.Deleted = Convert.ToInt32(reader["Deleted"]) == 1; }
                catch (Exception ex) { item.CaseOrPallet = "ERROR at Deleted: " + ex.Message; return item; }

                return item;
            }
           );

            return new OrderDataResponse
            {
                Orders = orders,
                OrderItems = items
            };
        }

        public InsertResult InsertPalletLocation(PalletLocation info)
        {
            List<ParmStruct> parms = new List<ParmStruct>()
            {
                new ParmStruct("@PalletLocationID", SqlDbType.Int, 0, info.PalletLocationID, ParameterDirection.Input),
                new ParmStruct("@PalletNumber", SqlDbType.VarChar, 50, info.PalletNumber, ParameterDirection.Input),
                new ParmStruct("@LocationID", SqlDbType.Int, 0, info.LocationID, ParameterDirection.Input),
                new ParmStruct("@ScanDateTime", SqlDbType.VarChar, 200, info.ScanDateTime, ParameterDirection.Input),
                new ParmStruct("@DeleteFlag", SqlDbType.Bit, 0, info.DeleteFlag, ParameterDirection.Input),
                new ParmStruct("@DeleteReason", SqlDbType.VarChar, 200, info.DeleteReason, ParameterDirection.Input),
                new ParmStruct("@Result", SqlDbType.Int, 0, null, ParameterDirection.Output)
            };

            try
            {
                //int rowsAffected = db.SendData("spInsertAPIPalletLocation", parms);
                //return rowsAffected > 0 ? InsertResult.Success : InsertResult.OtherFailure;
                db.SendData("spInsertAPIPalletLocation", parms);
                int resultCode = (int)(parms.First(p => p.Name == "@Result").Value ?? -1);

                switch (resultCode)
                {
                    case 1:
                        return InsertResult.Success;
                    case 2:
                        return InsertResult.Success;
                    case -1:
                        return InsertResult.OtherFailure;
                    default:
                        return InsertResult.OtherFailure;
                }
            }
            catch (SqlException ex)
            {
                // Log ex.Message and ex.Number
                Console.WriteLine($"SQL Error: {ex.Number} - {ex.Message}");
                return ex.Number == 2627 || ex.Number == 2601 ? InsertResult.AlreadyExists : InsertResult.OtherFailure;
            }
        }

        public InsertResult InsertBatchTracking(BatchTracking info, DateTime start)
        {
            List<ParmStruct> parms = new List<ParmStruct>()
            {
                new ParmStruct("@BatchNumber", SqlDbType.VarChar, 50, info.BatchNumber, ParameterDirection.Input),
                new ParmStruct("@ProductID", SqlDbType.Int, 0, info.ProductID, ParameterDirection.Input),
                new ParmStruct("@FinishedScanning", SqlDbType.Bit, 0, info.FinishedScanning, ParameterDirection.Input),
                new ParmStruct("@FinishedProduction", SqlDbType.Bit, 0, info.FinishedPackaging, ParameterDirection.Input),
                new ParmStruct("@StartDateTime", SqlDbType.DateTime, 0, start, ParameterDirection.Input)
            };

            try
            {
                int rowsAffected = db.SendData("spUpsertBatchTracking", parms);
                return rowsAffected > 0 ? InsertResult.Success : InsertResult.OtherFailure;
            }
            catch (SqlException ex)
            {
                if (ex.Number == 2627 || ex.Number == 2601) // Unique constraint violation
                    return InsertResult.AlreadyExists;
                else
                    return InsertResult.OtherFailure;
            }
        }

        public InsertResult InsertOrderHeader(OrderHeader info)
        {
            List<ParmStruct> parms = new List<ParmStruct>()
            {
                new ParmStruct("@OrderID", SqlDbType.Int, 0, info.OrderID, ParameterDirection.Input),
                new ParmStruct("@ClientID", SqlDbType.Int, 0, info.ClientID, ParameterDirection.Input),
                new ParmStruct("@TrailerNumber", SqlDbType.VarChar, 50, info.TrailerNumber, ParameterDirection.Input),
                new ParmStruct("@RecDateTime", SqlDbType.VarChar, 100, info.RecDateTime, ParameterDirection.Input)
            };

            try
            {
                int rowsAffected = db.SendData("spInsertAPIOrderHeader", parms);
                return rowsAffected > 0 ? InsertResult.Success : InsertResult.OtherFailure;
            }
            catch (SqlException ex)
            {
                if (ex.Number == 2627 || ex.Number == 2601) // Unique constraint violation
                    return InsertResult.AlreadyExists;
                else
                    return InsertResult.OtherFailure;
            }
        }

        public InsertResult InsertOrderItem(OrderItem info)
        {
            List<ParmStruct> parms = new List<ParmStruct>()
            {
                new ParmStruct("@OrderItemID", SqlDbType.Int, 0, info.OrderItemID, ParameterDirection.Input),
                new ParmStruct("@OrderID", SqlDbType.Int, 0, info.OrderID, ParameterDirection.Input),
                new ParmStruct("@PalletNumber", SqlDbType.VarChar, 50, info.PalletNumber, ParameterDirection.Input),
                new ParmStruct("@RecDateTime", SqlDbType.VarChar, 100, info.RecDateTime, ParameterDirection.Input),
                new ParmStruct("@PalletOrCase", SqlDbType.VarChar, 100, info.PalletOrCase, ParameterDirection.Input)
            };

            try
            {
                int rowsAffected = db.SendData("spInsertAPIOrderItem", parms);
                return rowsAffected > 0 ? InsertResult.Success : InsertResult.OtherFailure;
            }
            catch (SqlException ex)
            {
                if (ex.Number == 2627 || ex.Number == 2601) // Unique constraint violation
                    return InsertResult.AlreadyExists;
                else
                    return InsertResult.OtherFailure;
            }
        }

        public InsertResult InsertShippingInfo(ShippingRequest info)
        {
            List<ParmStruct> parms = new List<ParmStruct>()
    {
        new ParmStruct("@OrderID", SqlDbType.Int, 0, info.OrderID, ParameterDirection.Input),
        new ParmStruct("@PalletID", SqlDbType.VarChar, 20, info.PalletID, ParameterDirection.Input),
        new ParmStruct("@CaseID", SqlDbType.VarChar, 20, info.CaseID, ParameterDirection.Input),
        new ParmStruct("@ScannedDate", SqlDbType.DateTime, 0,
            info.ScannedDate != null ? (object)info.ScannedDate : DBNull.Value,
            ParameterDirection.Input),
        new ParmStruct("@DeleteFlag", SqlDbType.Bit, 0, info.DeleteFlag, ParameterDirection.Input)
    };

            try
            {
                int rowsAffected = db.SendData("spAPIInsertShipping", parms);
                return rowsAffected > 0 ? InsertResult.Success : InsertResult.OtherFailure;
            }
            catch (SqlException ex)
            {
                if (ex.Number == 2627 || ex.Number == 2601)
                    return InsertResult.AlreadyExists;
                else
                    return InsertResult.OtherFailure;
            }
        }



        public bool ValidateUpload(int uploadID, int uploadedCount)
        {
            List<ParmStruct> parms = new List<ParmStruct>()
            {
                new ParmStruct("@UploadID", SqlDbType.Int, 0, uploadID, ParameterDirection.Input)
            };

            int expectedUpload = Convert.ToInt32(db.GetValue("spValidateUpload", parms));

            return (expectedUpload == uploadedCount);
        }

        public void MarkUploadComplete(int uploadID)
        {
            List<ParmStruct> parms = new List<ParmStruct>()
            {
                new ParmStruct("@UploadID", SqlDbType.Int, 0, uploadID, ParameterDirection.Input)
            };

            db.SendData("spMarkUploadComplete", parms);
        }

        public void MarkUploadIncomplete(int uploadID)
        {
            List<ParmStruct> parms = new List<ParmStruct>()
            {
                new ParmStruct("@UploadID", SqlDbType.Int, 0, uploadID, ParameterDirection.Input)
            };

            db.SendData("spMarkUploadIncomplete", parms);
        }
        #endregion

        #region Populates
        private static Pallet PopulatePalletObj(DataRow row)
        {
            return new Pallet
            {
                PalletNumber = row["PalletNumber"].ToString(),
                LotNumber = row["LotNumber"].ToString(),
                SupplierID = Convert.ToInt32(row["SupplierID"]),
                ProductID = Convert.ToInt32(row["ProductID"]),
                CaseQuantity = Convert.ToInt32(row["CaseQuantity"]),
                UnitsPerCase = Convert.ToInt32(row["UnitsPerCase"]),
                UnitQuantity = Convert.ToInt32(row["UnitQuantity"]),
                GrossWeight = Convert.ToDecimal(row["GrossWeight"]),
                TareWeight = Convert.ToDecimal(row["TareWeight"]),
                Unit = row["Unit"].ToString(),
                NetWeight = Convert.ToDecimal(row["NetWeight"]),
                PalletStatus = Convert.ToInt32(row["PalletStatus"]),
                RecordDateTime = Convert.ToDateTime(row["RecordDateTime"]),
                InsertDateTime = Convert.ToDateTime(row["InsertDateTime"]),
                DeviceID = Convert.ToInt32(row["DeviceID"]),
                SupBBD = row["SupBBD"].ToString()
            };
        }

        private static ScannerPallet PopulateScanPalletObj(DataRow row)
        {
            return new ScannerPallet
            {
                PalletNumber = row["PalletNumber"].ToString(),
                LotNumber = row["LotNumber"].ToString(),
                SupplierID = row["SupplierID"] != DBNull.Value ? Convert.ToInt32(row["SupplierID"]) : (int?)null,
                ProductID = row["ProductID"] != DBNull.Value ? Convert.ToInt32(row["ProductID"]) : (int?)null,
                CaseQuantity = row["CaseQuantity"] != DBNull.Value ? Convert.ToInt32(row["CaseQuantity"]) : (int?)null,
                RemainingCaseQuantity = row.Table.Columns.Contains("RemainingCaseQuantity") && row["RemainingCaseQuantity"] != DBNull.Value ? Convert.ToInt32(row["RemainingCaseQuantity"]) : (int?)null,
                UnitsPerCase = row["UnitsPerCase"] != DBNull.Value ? Convert.ToInt32(row["UnitsPerCase"]) : (int?)null,
                UnitQuantity = row["UnitQuantity"] != DBNull.Value ? Convert.ToDecimal(row["UnitQuantity"]) : (decimal?)null,
                RemainingUnitQuantity = row.Table.Columns.Contains("RemainingUnitQuantity") && row["RemainingUnitQuantity"] != DBNull.Value ? Convert.ToDecimal(row["RemainingUnitQuantity"]) : (decimal?)null,
                GrossWeight = row["GrossWeight"] != DBNull.Value ? Convert.ToDecimal(row["GrossWeight"]) : (decimal?)null,
                TareWeight = row["TareWeight"] != DBNull.Value ? Convert.ToDecimal(row["TareWeight"]) : (decimal?)null,
                NetWeight = row["NetWeight"] != DBNull.Value ? Convert.ToDecimal(row["NetWeight"]) : (decimal?)null,
                RemainingNetWeight = row.Table.Columns.Contains("RemainingNetWeight") && row["RemainingNetWeight"] != DBNull.Value ? Convert.ToDecimal(row["RemainingNetWeight"]) : (decimal?)null,
                Unit = row["Unit"].ToString(),
                PalletStatus = row["PalletStatus"].ToString(),
                RecordDateTime = row["RecordDateTime"] != DBNull.Value ? Convert.ToDateTime(row["RecordDateTime"]) : (DateTime?)null,
                InsertDateTime = row["InsertDateTime"] != DBNull.Value ? Convert.ToDateTime(row["InsertDateTime"]) : (DateTime?)null,
                DeviceID = row["DeviceID"] != DBNull.Value ? Convert.ToInt32(row["DeviceID"]) : (int?)null,
                PONumber = row["PONumber"].ToString(),
                SupLot = row["SupLot"].ToString(),
                SupBBD = TryParseSupBBD(row["SupBBD"]),
                TrailerTemp = row["TrailerTemp"] != DBNull.Value ? Convert.ToDecimal(row["TrailerTemp"]) : (decimal?)null
            };
        }

        private static DateTime? TryParseSupBBD(object value)
        {
            if (value == null || value == DBNull.Value)
                return null;

            string str = value.ToString().Trim();

            // Reject obviously invalid values early
            if (string.IsNullOrEmpty(str) || str == "00000000" || str == "99999999")
                return null;

            DateTime parsed;
            if (DateTime.TryParseExact(str, "yyyyMMdd", CultureInfo.InvariantCulture, DateTimeStyles.None, out parsed))
                return parsed;

            return null;
        }



        private static Client PopulateClientObj(DataRow row)
        {
            return new Client
            {
                ClientID = Convert.ToInt32(row["ClientID"]),
                ClientName = row["ClientName"].ToString()
            };
        }

        private static PalletLocation PopulatePalletLocationObj(DataRow row)
        {
            return new PalletLocation
            {
                PalletNumber = row["PalletNumber"].ToString(),
                LocationID = Convert.ToInt32(row["LocationID"]),
                ScanDateTime = row["ScanDateTime"].ToString(),
                LocationName = row["LocationName"] == DBNull.Value ? "" : row["LocationName"].ToString(),
                //DeleteFlag = row["DeleteFlag"] == DBNull.Value ? false : Convert.ToBoolean(row["DeleteFlag"])

            };
        }

        private static Recipe PopulateRecipeObj(DataRow row)
        {
            return new Recipe
            {
                RecipeID = Convert.ToInt32(row["RecipeID"]),
                ProductID = Convert.ToInt32(row["ProductID"]),
                ProductName = row["ProductName"].ToString(),
                BaseQuantity = Convert.ToInt32(row["BaseQuantity"])
            };
        }

        private static RecipeIngredient PopulateRecipeIngredientObj(DataRow row)
        {
            return new RecipeIngredient
            {
                RecipeIngredientID = Convert.ToInt32(row["RecipeIngredientID"]),
                RecipeID = Convert.ToInt32(row["RecipeID"]),
                GroupID = Convert.ToInt32(row["GroupID"]),
                GroupName = row["GroupName"].ToString(),
                Quantity = Convert.ToDecimal(row["Quantity"]),
                UnitID = Convert.ToInt32(row["UnitID"])
            };
        }
        #endregion

        private ScannerProduct PopulateScannerProductObj(DataRow row)
        {
            return new ScannerProduct
            {
                ProductID = Convert.ToInt32(row["ProductID"]),
                ProductCategory = row["ProductCategory"].ToString(),
                ProductCode = row["ProductCode"].ToString(),
                ProductName = row["ProductName"].ToString(),
                MeasurementType = row["MeasurementType"].ToString(),
                UnitID = row["UnitID"] != DBNull.Value ? Convert.ToInt32(row["UnitID"]) : (int?)null,
                UnitQty = row["UnitQty"] != DBNull.Value ? Convert.ToDecimal(row["UnitQty"]) : (decimal?)null,
                Enabled = row["Enabled"] != DBNull.Value ? Convert.ToBoolean(row["Enabled"]) : (bool?)null,
                BBD = row["BBD"] != DBNull.Value ? Convert.ToInt32(row["BBD"]) : (int?)null,
                Tare = row["Tare"] != DBNull.Value ? Convert.ToDecimal(row["Tare"]) : (decimal?)null,
                ProdMinWgt = row["ProdMinWgt"] != DBNull.Value ? Convert.ToDecimal(row["ProdMinWgt"]) : (decimal?)null,
                ProdMaxWgt = row["ProdMaxWgt"] != DBNull.Value ? Convert.ToDecimal(row["ProdMaxWgt"]) : (decimal?)null,
                Vendor = row["Vendor"].ToString(),
                MezzaItemNumber = row["MezzaItemNumber"].ToString(),
                GTIN = row["GTIN"].ToString(),
                GroupType = row["GroupType"].ToString(),
                Allergen = row["Allergen"].ToString(),
                ProdTargetWgt = row["ProdTargetWgt"] != DBNull.Value ? Convert.ToDecimal(row["ProdTargetWgt"]) : (decimal?)null,
                UnitPerCase = row["UnitPerCase"] != DBNull.Value ? Convert.ToInt32(row["UnitPerCase"]) : (int?)null,
                ConversionRate = row["ConversionRate"] != DBNull.Value ? Convert.ToDecimal(row["ConversionRate"]) : (decimal?)null,
                DeleteFlag = row["DeleteFlag"] != DBNull.Value ? Convert.ToBoolean(row["DeleteFlag"]) : (bool?)null,
                DeletedBy = row["DeletedBy"].ToString(),
                Traceable = row["Traceable"] != DBNull.Value ? Convert.ToBoolean(row["Traceable"]) : (bool?)null,
                NoHeaderOnLabel = row["NoHeaderOnLabel"] != DBNull.Value ? Convert.ToBoolean(row["NoHeaderOnLabel"]) : (bool?)null,
                TempMin = row["TempMin"] != DBNull.Value ? Convert.ToDecimal(row["TempMin"]) : (decimal?)null,
                TempMax = row["TempMax"] != DBNull.Value ? Convert.ToDecimal(row["TempMax"]) : (decimal?)null,
                CostPerUnit = row["CostPerUnit"] != DBNull.Value ? Convert.ToDecimal(row["CostPerUnit"]) : (decimal?)null
            };
        }

    }

}
