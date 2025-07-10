using Model;
using Model.Entities;
using Newtonsoft.Json;
using Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Web;
using System.Web.Mvc;
using System.Web.Services.Description;
using WebFrontEnd.Models;

namespace WebFrontEnd.Controllers
{
    public class BatchController : Controller
    {
        private readonly BatchService batchService = new BatchService();
        private readonly RecipeService recipeService = new RecipeService();

        public ActionResult Index()
        {
            var batchList = batchService.GetBatchList();

            return View(batchList);
        }

        public ActionResult Create()
        {
            ViewBag.Recipes = recipeService.GetRecipes();

            return View();
        }

        [HttpPost]
        public ActionResult Create(BatchInfo batch)
        {
            if (ModelState.IsValid)
            {
                batch.BatchNumber = GenerateBatchNumber();
                batch.Tag = "00";

                if (batchService.Create(batch))
                {
                    TempData["Success"] = $"Batch #{batch.BatchNumber} was created successfully!";
                    return RedirectToAction("Index");
                }

                TempData["Error"] = "Failed to create batch. Please try again later.";
            }

            ViewBag.Recipes = recipeService.GetRecipes();

            return View(batch);
        }

        public ActionResult Details(string batchNumber)
        {
            if (batchNumber == null)
            {
                return RedirectToAction("Index");
            }

            var batch = batchService.GetBatchDetails(batchNumber);

            if (batch != null)
            {
                var vm = new BatchDetailsVM()
                {
                    Batch = batch,
                    BatchIngredients = batchService.GetIngredientCounts(batch.ProductID.Value, batch.RecipeQty.Value)
                };

                return View(vm);
            }

            TempData["Error"] = "Failed to find batch.";
            return RedirectToAction("Index");
        }

        [HttpPut]
        public JsonResult LockUnlockBatch (string batchNumber, bool lockUnlock)
        {
            if (batchService.LockUnlockBatch(batchNumber, lockUnlock))
            {
                var _batch = batchService.GetBatchDetails(batchNumber.ToString());
                return Json(_batch);
            }

            var errorResponse = new
            {
                Success = false,
                Message = "Failed to update batch status."
            };

            Response.StatusCode = 500;
            return Json(errorResponse, JsonRequestBehavior.AllowGet);
        }

        private string GenerateBatchNumber()
        {
            DateTime date = DateTime.Now;
            string year = DateTime.Now.ToString("yy");
            int dayOfYear = date.DayOfYear;
            int count = batchService.GetBatchCountForDay();

            string batchNumber = $"{year}{dayOfYear:D3}9{count.ToString().PadLeft(3, '0')}";

            return batchNumber;
        }
    }
}