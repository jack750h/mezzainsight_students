using Microsoft.Reporting.WebForms;
using Model;
using Model.DTOs;
using Service;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using WebFrontEnd.Utilities;

namespace WebFrontEnd.Controllers
{
    [AllUsersAuthorize]
    public class RecipeController : Controller
    {
        public readonly RecipeService service = new RecipeService();
        public readonly SetupService setupService = new SetupService();
        public readonly LookupsService lookupService = new LookupsService();

        private readonly ITimeZoneDateTimeProvider _timeProvider = new AtlanticDateTimeProvider();

        public ActionResult Index()
        {
            return View(service.GetRecipes());
        }

        public ActionResult CreateRecipe()
        {
            ViewBag.FinishedProducts = lookupService.GetFinishedProducts();

            return View(new Recipe());
        }

        [HttpPost]
        public ActionResult CreateRecipe(Recipe info)
        {
            ViewBag.FinishedProducts = lookupService.GetFinishedProducts();

            if (ModelState.IsValid)
            {
                if (!service.CreateRecipe(info))
                {
                    TempData["Error"] = "Failed to create recipe, please screenshot this entire page and create a support ticket at: https://advateksupport.azurewebsites.net/";
                    return View(info);
                }

                TempData["Success"] = "Recipe was successfully created!";
            }

            return RedirectToAction("Index");
        }

        public ActionResult RecipeDetails(int? recipeID)
        {
            if (recipeID == null)
            {
                return RedirectToAction("Index", "Recipe");
            }

            Recipe info = service.GetRecipe(recipeID.Value);

            if (info == null)
            {
                return RedirectToAction("Index", "Recipe");
            }

            //ViewBag.Products = setupService.GetProducts();
            ViewBag.Groups = setupService.GetGroups();
            ViewBag.UnitTypes = service.GetUnitTypes();
            ViewBag.RecipeID = recipeID.Value;
            ViewBag.RecipeName = info.ProductName;
            ViewBag.BaseQuantity = info.BaseQuantity;

            var existingIngredients = service.GetRecipeIngredients(recipeID.Value); //Groups
            var newIngredient = new RecipeIngredient { RecipeID = recipeID.Value };

            return View(Tuple.Create(existingIngredients, newIngredient));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult AddRecipeIngredient()
        {
            var newIngredient = new RecipeIngredient();

            int recipeId, productId, unitId;
            decimal quantity;

            if (!int.TryParse(Request.Form["Item2.RecipeID"], out recipeId))
                recipeId = 0;
            if (!int.TryParse(Request.Form["Item2.GroupID"], out productId))
                productId = 0;
            if (!decimal.TryParse(Request.Form["Item2.Quantity"], out quantity))
                quantity = 0;
            if (!int.TryParse(Request.Form["Item2.UnitID"], out unitId))
                unitId = 0;

            newIngredient.RecipeID = recipeId;
            newIngredient.GroupID = productId;
            newIngredient.Quantity = quantity;
            newIngredient.UnitID = unitId;

            //ViewBag.Products = setupService.GetProducts();
            ViewBag.Products = setupService.GetGroups();
            ViewBag.UnitTypes = service.GetUnitTypes();
            ViewBag.RecipeID = newIngredient.RecipeID;
            Recipe info = service.GetRecipe(newIngredient.RecipeID);
            ViewBag.RecipeName = info?.ProductName ?? "Unknown Recipe";
            ViewBag.BaseQuantity = info?.BaseQuantity ?? 0;
            var existingIngredients = service.GetRecipeIngredients(newIngredient.RecipeID);

            if (ModelState.IsValid)
            {
                if (!service.AddRecipeIngredient(newIngredient))
                {
                    TempData["Error"] = "Failed to create ingredient, please screenshot this entire page and create a support ticket at: https://advateksupport.azurewebsites.net/";
                    return View("RecipeDetails", Tuple.Create(existingIngredients, newIngredient));
                }
                TempData["Success"] = "Ingredient added successfully!";
                return RedirectToAction("RecipeDetails", new { recipeID = newIngredient.RecipeID });
            }

            TempData["Error"] = "Failed to add ingredient.";
            return View("RecipeDetails", Tuple.Create(existingIngredients, newIngredient));
        }

        public ActionResult DeleteRecipe(int? recipeID)
        {
            if (recipeID == null)
            {
                return RedirectToAction("Index");
            }

            var recipe = service.GetRecipe(recipeID.Value);

            if (!service.DeleteRecipe(recipeID.Value)) {
                TempData["Error"] = $"Failed to delete recipe #{recipeID}: {recipe.ProductName}.";
            }

            TempData["Success"] = $"Product #{recipeID.Value}: {recipe.ProductName} was successfully deleted.";
            return RedirectToAction("Index");
        }

        public ActionResult DeleteIngredient(int recipeID, int ingredientID)
        {
            service.DeleteIngredient(ingredientID);

            ViewBag.Groups = setupService.GetGroups();
            ViewBag.Products = setupService.GetProducts();
            ViewBag.UnitTypes = service.GetUnitTypes();
            ViewBag.RecipeID = recipeID;
            Recipe info = service.GetRecipe(recipeID);
            ViewBag.RecipeName = info.ProductName;
            ViewBag.BaseQuantity = info.BaseQuantity;

            var existingIngredients = service.GetRecipeIngredients(recipeID);
            var newIngredient = new RecipeIngredient { RecipeID = recipeID };

            return View("RecipeDetails", Tuple.Create(existingIngredients, newIngredient));
        }

        [HttpGet]
        public JsonResult FetchIngredientCounts(int recipeID)
        {
            var ingredients = service.GetInventoryCountsByRecipe(recipeID);

            return Json(ingredients, JsonRequestBehavior.AllowGet);
        }

        public ActionResult RecipeListReport()
        {
            List<RecipeReportItem> info = service.GetRecipeReport();

            if (info == null)
            {
                return RedirectToAction("Index", "Recipe");
            }

            ViewBag.Count = info.Count;
            ViewBag.ReportViewer = GenerateRecipeReport(info);

            return View();
        }

        private ReportViewer GenerateRecipeReport(List<RecipeReportItem> info)
        {
            ReportViewer reportViewer = new ReportViewer
            {
                ProcessingMode = ProcessingMode.Local,
                AsyncRendering = false,
                SizeToReportContent = true
            };

            Debug.WriteLine(info.Count);
            reportViewer.LocalReport.ReportPath = Request.MapPath(Request.ApplicationPath) + @"\Reports\RecipeListReport.rdlc";
            reportViewer.LocalReport.DataSources.Add(new ReportDataSource("RecipeList", info));
            ReportParameter genDateTime = new ReportParameter("genDateTime", _timeProvider.NowInAtlantic().ToString("dddd, MMMM dd, yyyy"));
            ReportParameter reportName = new ReportParameter("reportName", "Recipe List");
            reportViewer.LocalReport.SetParameters(genDateTime);
            reportViewer.LocalReport.SetParameters(reportName);

            return reportViewer;
        }
    }
}