using Model;
using Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using System.Globalization;
using System.Threading.Tasks;


namespace WebFrontEnd.Controllers
{
    [RoutePrefix("api")]
    public class DataController : ApiController
    {
        private readonly DataService service = new DataService();

        #region Gets
        [Route("getRecipes")]
        [HttpGet]
        public IHttpActionResult GetRecipes()
        {
            return Ok(service.GetRecipes());
        }

        [Route("getClients")]
        [HttpGet]
        public IHttpActionResult GetClients()
        {
            return Ok(service.GetClients());
        }

        [Route("getRecipeIngredients")]
        [HttpGet]
        public IHttpActionResult GetRecipeIngredients()
        {
            return Ok(service.GetRecipeIngredients());
        }

        [Route("getPallets")]
        [HttpGet]
        public IHttpActionResult GetPallets()
        {
            return Ok(service.GetPallets());
        }

        [Route("getPalletLocations")]
        [HttpGet]
        public IHttpActionResult GetPalletLocations()
        {
            return Ok(service.GetPalletLocations());
        }

        [Route("getProducts")]
        [HttpGet]
        public IHttpActionResult GetProducts()
        {
            return Ok(service.GetProducts());
        }

        [Route("getGroups")]
        [HttpGet]
        public IHttpActionResult GetGroups()
        {
            return Ok(service.GetGroups());
        }

        [Route("getGroupings")]
        [HttpGet]
        public IHttpActionResult GetGroupings()
        {
            return Ok(service.GetGroupings());
        }

        [Route("getMeasurementType")]
        [HttpGet]
        public IHttpActionResult GetMeasurementType()
        {
            return Ok(service.GetMeasurementType());
        }

        [Route("getUnitType")]
        [HttpGet]
        public IHttpActionResult GetUnitType()
        {
            return Ok(service.GetUnitType());
        }

        [Route("getInventoryLocations")]
        [HttpGet]
        public IHttpActionResult GetInventoryLocations()
        {
            return Ok(service.GetInventoryLocations());
        }


        [HttpGet]
        [Route("getBatchesByDate")]
        public async Task<IHttpActionResult> GetBatchesByDate(string startDate)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(startDate))
                    return BadRequest("Start date is required.");

                if (!DateTime.TryParse(startDate, out var date))
                    return BadRequest("Invalid date format.");

                var result = await service.GetBatchesOfTheDay(date);

                if (result == null || result.Count == 0)
                    return NotFound(); // HTTP 404 if no records

                return Ok(result); // HTTP 200 with data
            }
            catch (Exception ex)
            {
                // Optional: log the exception
                return InternalServerError(ex); // HTTP 500 with details in debug
            }
        }

        [HttpGet]
        [Route("getShippingList")]
        public async Task<IHttpActionResult> GetShippingList()
        {
            try
            {
                var result = await service.GetShippingList();

                if (result == null)
                    return NotFound(); // HTTP 404 if no records

                return Ok(result); // HTTP 200 with data
            }
            catch (Exception ex)
            {
                // Optional: log the exception
                // TEMPORARY: For debugging only — remove in production!
                return InternalServerError(new Exception("Server error: " + ex.Message, ex));
            }
        }


        [HttpGet]
        [Route("getProductionByProduct")]
        public async Task<IHttpActionResult> GetProductionByProduct(int productId)
        {
            try
            {
                var result = await service.GetGetProductionByProduct(productId);

                if (result == null)
                    return NotFound(); // HTTP 404 if no records

                return Ok(result); // HTTP 200 with data
            }
            catch (Exception ex)
            {
                // Optional: log the exception
                return InternalServerError(ex); // HTTP 500 with details in debug
            }
        }


        #endregion

        #region Posts
        [Route("initializeUpload")]
        [HttpPost]
        public IHttpActionResult InitializeUpload([FromBody] UploadInitRequest request)
        {
            try
            {
                int uploadId = service.InitializeUpload(request.RecordCount, request.DeviceId);
                return Ok(uploadId);
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }

        [Route("insertConsumption")]
        [HttpPost]
        public IHttpActionResult InsertConsumption([FromBody] Consumption info)
        {
            try
            {
                var result = service.InsertConsumption(info);
                switch (result)
                {
                    case InsertResult.Success:
                        return Ok();
                    case InsertResult.AlreadyExists:
                        return Conflict();
                    case InsertResult.OtherFailure:
                        return BadRequest();
                    default:
                        return BadRequest();
                }
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }

        [Route("updateConsumption")]
        [HttpPost]
        public IHttpActionResult UpdateConsumption([FromBody] Consumption info)
        {
            if (info == null)
                return BadRequest("Invalid or missing JSON payload.");

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var result = service.UpdateConsumption(info);
                switch (result)
                {
                    case InsertResult.Success:
                        return Ok();
                    case InsertResult.AlreadyExists:
                        return Conflict();
                    case InsertResult.OtherFailure:
                        return BadRequest();
                    default:
                        return BadRequest();
                }
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }

        }

        [Route("syncBatch")]
        [HttpPost]
        public async Task<IHttpActionResult> SyncBatch([FromBody] BatchTrackingRequest request)
        {
            try
            {
                await service.SyncBatchAsync(request);
                return Ok("Batch synced successfully");
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }

        //[Route("insertPalletLocation")]
        //[HttpPost]
        //public IHttpActionResult InsertPalletLocation([FromBody] PalletLocation info)
        //{
        //    if (info == null)
        //        return BadRequest("Invalid or missing JSON payload.");

        //    if (!ModelState.IsValid)
        //        return BadRequest(ModelState);

        //    try
        //    {
        //        var result = service.InsertPalletLocation(info);
        //        switch (result)
        //        {
        //            case InsertResult.Success:
        //                return Ok();
        //            case InsertResult.AlreadyExists:
        //                return Conflict();
        //            case InsertResult.OtherFailure:
        //                return BadRequest();
        //            default:
        //                return BadRequest();
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        return InternalServerError(ex);
        //    }
        //}

        [Route("insertPalletLocation")]
        [HttpPost]
        public IHttpActionResult InsertPalletLocation([FromBody] PalletLocation info)
        {
            if (info == null)
                return BadRequest("Invalid or missing JSON payload.");

            // Optional: Skip model validation if you're sure payload is always valid
            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values
                    .SelectMany(v => v.Errors)
                    .Select(e => e.ErrorMessage ?? e.Exception?.Message)
                    .ToList();

                return BadRequest(string.Join("; ", errors));
            }

            try
            {
                var result = service.InsertPalletLocation(info);
                if (result == InsertResult.Success)
                    return Ok();

                // All failures will return BadRequest now
                return BadRequest("Failed to insert pallet location.");
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }


        [Route("insertBatchTracking")]
        [HttpPost]
        public IHttpActionResult InsertBatchTracking([FromBody] BatchTracking info)
        {
            try
            {
                var result = service.InsertBatchTracking(info);
                switch (result)
                {


                    case InsertResult.Success:
                        return Ok();
                    case InsertResult.AlreadyExists:
                        return Conflict();
                    case InsertResult.OtherFailure:
                        return BadRequest();
                    default:
                        return BadRequest();
                }
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }

        [Route("insertOrderHeader")]
        [HttpPost]
        public IHttpActionResult InsertOrderHeader([FromBody] OrderHeader info)
        {
            try
            {
                var result = service.InsertOrderHeader(info);
                switch (result)
                {
                    case InsertResult.Success:
                        return Ok();
                    case InsertResult.AlreadyExists:
                        return Conflict();
                    case InsertResult.OtherFailure:
                        return BadRequest();
                    default:
                        return BadRequest();
                }
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }

        [Route("insertOrderItem")]
        [HttpPost]
        public IHttpActionResult InsertOrderItem([FromBody] OrderItem info)
        {
            try
            {
                var result = service.InsertOrderItem(info);
                switch (result)
                {
                    case InsertResult.Success:
                        return Ok();
                    case InsertResult.AlreadyExists:
                        return Conflict();
                    case InsertResult.OtherFailure:
                        return BadRequest();
                    default:
                        return BadRequest();
                }
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }

        [Route("validateUpload")]
        [HttpPost]
        public IHttpActionResult ValidateUpload(int uploadId, int uploadedCount)
        {
            try
            {
                bool isValid = service.ValidateUpload(uploadId, uploadedCount);
                if (isValid)
                    return Ok();
                else
                    return BadRequest();
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }

        [Route("markUploadIncomplete")]
        [HttpPost]
        public IHttpActionResult MarkUploadIncomplete(int uploadId)
        {
            try
            {
                service.MarkUploadIncomplete(uploadId);
                return Ok();
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }

        [Route("markUploadComplete")]
        [HttpPost]
        public IHttpActionResult MarkUploadComplete(int uploadId)
        {
            try
            {
                service.MarkUploadComplete(uploadId);
                return Ok();
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }

        [Route("updateShipping")]
        [HttpPost]
        public async Task<IHttpActionResult> UpdateShippingItem([FromBody] UpdateProductionRequest info)
        {
            if (info == null)
                return BadRequest("Invalid or missing JSON payload.");

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                await service.UpdateShippingStatus(info);
                return Ok(); // assuming success if no exception
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }

        [Route("insertShippingOrder")]
        [HttpPost]
        public IHttpActionResult InsertShippingOrder([FromBody] ShippingRequest info)
        {
            try
            {
                var result = service.InsertShippingInfo(info);
                switch (result)
                {
                    case InsertResult.Success:
                        return Ok();
                    case InsertResult.AlreadyExists:
                        return Conflict();
                    case InsertResult.OtherFailure:
                        return BadRequest();
                    default:
                        return BadRequest();
                }
            }
            catch (Exception ex)
            {
                return Content(HttpStatusCode.InternalServerError, new
                {
                    Message = ex.Message,
                    Inner = ex.InnerException?.Message,
                    StackTrace = ex.StackTrace
                });
            }
        }

        #endregion
    }
}
