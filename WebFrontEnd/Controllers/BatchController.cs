using Model.Entities;
using Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Web;
using System.Web.Mvc;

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
                var ingredients = batchService.GetIngredientCounts(batch.ProductID.Value, batch.RecipeQty.Value);
            }

            ViewBag.Recipes = recipeService.GetRecipes();

            return View(batch);
        }
    }
}