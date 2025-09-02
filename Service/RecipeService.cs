using Model;
using Model.DTOs;
using Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service
{
    public class RecipeService
    {
        private readonly RecipeRepo repo;

        public RecipeService()
        {
            repo = new RecipeRepo();
        }

        public List<Recipe> GetRecipes()
        {
            return repo.GetRecipes();
        }

        public Recipe GetRecipe(int? recipeID)
        {
            return repo.GetRecipe(recipeID);
        }

        public bool CreateRecipe(Recipe info)
        {
            return repo.CreateRecipe(info);
        }

        public bool DeleteRecipe(int recipeID)
        {
            return repo.DeleteRecipe(recipeID);
        }

        public List<RecipeReportItem> GetRecipeReport()
        {
            return repo.GetRecipeReport();
        }

        public List<RecipeIngredient> GetRecipeIngredients(int recipeID)
        {
            return repo.GetRecipeIngredients(recipeID);
        }

        public bool AddRecipeIngredient(RecipeIngredient info)
        {
            return repo.AddRecipeIngredient(info);
        }

        public bool DeleteIngredient(int ingredientID)
        {
            return repo.DeleteIngredient(ingredientID);
        }

        public List<UnitType> GetUnitTypes()
        {
            return repo.GetUnitTypes();
        }

        public List<BasicRecipeIngredientDTO> GetInventoryCountsByRecipe(int recipeID)
        {
            return repo.GetInventoryCountsByRecipe(recipeID);
        }
    }
}
