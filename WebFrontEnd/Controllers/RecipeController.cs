using Model;
using Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace WebFrontEnd.Controllers
{
    public class RecipeController : Controller
    {
        public readonly RecipeService service = new RecipeService();
        public readonly SetupService setupService = new SetupService();
        public readonly LookupsService lookupService = new LookupsService();

        public ActionResult Index()
        {
            if (Session["Username"] == null)
                return RedirectToAction("NoPermission", "Login");

            if (TempData["ErrorMsg"] != null)
                ViewBag.ErrorMsg = TempData["ErrorMsg"];

            return View(service.GetRecipes());
        }

        public ActionResult CreateRecipe()
        {
            if (Session["Username"] == null)
                return RedirectToAction("NoPermission", "Login");

            ViewBag.FinishedProducts = lookupService.GetFinishedProducts();

            return View(new Recipe());
        }

        [HttpPost]
        public ActionResult CreateRecipe(Recipe info)
        {
            if (Session["Username"] == null)
                return RedirectToAction("NoPermission", "Login");

            ViewBag.FinishedProducts = lookupService.GetFinishedProducts();

            if (info.ProductID <= 0)
            {
                ViewBag.Msg = "You must select a Product!";
                return View(info);
            }
            if (info.BaseQuantity <= 0)
            {
                ViewBag.Msg = "Base Quantity must be a positive number.";
                return View(info);
            }
            if (!service.CreateRecipe(info))
            {
                ViewBag.Msg = "There was an issue creating that Recipe, please screenshot this entire page and create a support ticket at: https://advateksupport.azurewebsites.net/";
                return View(info);
            }

            return RedirectToAction("Index");
        }

        public ActionResult RecipeDetails(int recipeID)
        {
            if (Session["Username"] == null)
                return RedirectToAction("NoPermission", "Login");

            ViewBag.Products = setupService.GetProducts();
            ViewBag.UnitTypes = service.GetUnitTypes();
            ViewBag.RecipeID = recipeID;
            Recipe info = service.GetRecipe(recipeID);
            ViewBag.RecipeName = info.ProductName;
            ViewBag.BaseQuantity = info.BaseQuantity;

            var existingIngredients = service.GetRecipeIngredients(recipeID);
            var newIngredient = new RecipeIngredient { RecipeID = recipeID };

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
            if (!int.TryParse(Request.Form["Item2.ProductID"], out productId))
                productId = 0;
            if (!decimal.TryParse(Request.Form["Item2.Quantity"], out quantity))
                quantity = 0;
            if (!int.TryParse(Request.Form["Item2.UnitID"], out unitId))
                unitId = 0;

            newIngredient.RecipeID = recipeId;
            newIngredient.ProductID = productId;
            newIngredient.Quantity = quantity;
            newIngredient.UnitID = unitId;

            ViewBag.Products = setupService.GetProducts();
            ViewBag.UnitTypes = service.GetUnitTypes();
            ViewBag.RecipeID = newIngredient.RecipeID;
            Recipe info = service.GetRecipe(newIngredient.RecipeID);
            ViewBag.RecipeName = info?.ProductName ?? "Unknown Recipe";
            ViewBag.BaseQuantity = info?.BaseQuantity ?? 0;
            var existingIngredients = service.GetRecipeIngredients(newIngredient.RecipeID);

            //if (newIngredient.RecipeID <= 0)
            //{
            //    ViewBag.Msg = "There was an issue creating that Recipe Ingredient, please screenshot this entire page and create a support ticket at: https://advateksupport.azurewebsites.net/";
            //    return View("RecipeDetails", Tuple.Create(existingIngredients, newIngredient));
            //}
            if (ModelState.IsValid)
            {
                if (!service.AddRecipeIngredient(newIngredient))
                {
                    ViewBag.Msg = "There was an issue creating that Recipe Ingredient, please screenshot this entire page and create a support ticket at: https://advateksupport.azurewebsites.net/";
                    return View("RecipeDetails", Tuple.Create(existingIngredients, newIngredient));
                }
                return RedirectToAction("RecipeDetails", new { recipeID = newIngredient.RecipeID });
            }

            return View("RecipeDetails", Tuple.Create(existingIngredients, newIngredient));
        }

        public ActionResult DeleteRecipe(int recipeID)
        {
            if (Session["Username"] == null)
                return RedirectToAction("NoPermission", "Login");

            if (service.DeleteRecipe(recipeID)) {
                return RedirectToAction("Index");
            }

            var recipe = service.GetRecipe(recipeID);
            TempData["ErrorMsg"] = $"An error occurred while deleting recipe #{recipeID}: {recipe.ProductName}";

            return RedirectToAction("Index");
        }

        public ActionResult DeleteIngredient(int recipeID, int ingredientID)
        {
            if (Session["Username"] == null)
                return RedirectToAction("NoPermission", "Login");

            service.DeleteIngredient(ingredientID);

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
    }
}