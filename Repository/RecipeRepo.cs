using DAL;
using Model;
using Model.DTOs;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Types;

namespace Repository
{
    public class RecipeRepo
    {
        private readonly DataAccess db;

        public RecipeRepo()
        {
            db = new DataAccess();
        }

        #region Recipe
        public List<Recipe> GetRecipes()
        {
            List<Recipe> info = new List<Recipe>();

            DataTable dt = db.GetData("spGetRecipes");

            foreach (DataRow row in dt.Rows)
            {
                info.Add(PopulateRecipeObj(row));
            }

            return info;
        }

        public Recipe GetRecipe(int? recipeID)
        {
            if (recipeID == null)
            {
                recipeID = 0;
            }
            List<ParmStruct> parms = new List<ParmStruct>()
            {
                new ParmStruct("@RecipeID", SqlDbType.Int, 0, recipeID, ParameterDirection.Input)
            };

            DataTable dt = db.GetData("spGetRecipe", parms);

            if (dt.Rows.Count > 0 )
            {
                return PopulateRecipeObj(dt.Rows[0]);
            }

            return null;
        }

        public bool CreateRecipe(Recipe info)
        {
            List<ParmStruct> parms = new List<ParmStruct>()
            {
                new ParmStruct("@ProductID", SqlDbType.Int, 0, info.ProductID, ParameterDirection.Input),
                new ParmStruct("@BaseQuantity", SqlDbType.Int, 0, info.BaseQuantity, ParameterDirection.Input)
            };

            return db.SendData("spCreateRecipe", parms) > 0;
        }
        
        public List<RecipeReportItem> GetRecipeReport()
        {
            List<RecipeReportItem> items = new List<RecipeReportItem>();

            DataTable dt = db.GetData("spGetRecipeReport");

            foreach (DataRow row in dt.Rows)
            {
                items.Add(PopulateRecipeReportItem(row));
            }

            return items;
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

        private static RecipeReportItem PopulateRecipeReportItem(DataRow row)
        {
            return new RecipeReportItem
            {
                RecipeID = Convert.ToInt32(row["RecipeID"]),
                RecipeName = row["RecipeName"].ToString(),
                GroupID = Convert.ToInt32(row["GroupID"]),
                IngredientName = row["IngredientName"].ToString(),
                Quantity = Convert.ToDecimal(row["Quantity"]),
                Unit = row["Unit"].ToString()
            };
        }
        #endregion

        #region RecipeIngredients
        public List<RecipeIngredient> GetRecipeIngredients(int recipeID)
        {
            List<RecipeIngredient> info = new List<RecipeIngredient>();

            List<ParmStruct> parms = new List<ParmStruct>()
            {
                new ParmStruct("@RecipeID", SqlDbType.Int, 0, recipeID, ParameterDirection.Input)
            };

            DataTable dt = db.GetData("spGetRecipeIngredients", parms);

            foreach (DataRow row in dt.Rows)
            {
                info.Add(PopulateRecipeIngredientObj(row));
            }

            return info;
        }

        public bool DeleteRecipe(int recipeID)
        {
            List<ParmStruct> parms = new List<ParmStruct>()
            {
                new ParmStruct("@RecipeID", SqlDbType.Int, 0, recipeID, ParameterDirection.Input)
            };

            return db.SendData("spDeleteRecipe", parms) > 0;
        }

        public bool AddRecipeIngredient(RecipeIngredient info)
        {
            List<ParmStruct> parms = new List<ParmStruct>()
            {
                new ParmStruct("@RecipeID", SqlDbType.Int, 0, info.RecipeID, ParameterDirection.Input),
                new ParmStruct("@GroupID", SqlDbType.Int, 0, info.GroupID, ParameterDirection.Input),
                new ParmStruct("@Quantity", SqlDbType.Decimal, 0, info.Quantity, ParameterDirection.Input),
                new ParmStruct("@UnitID", SqlDbType.Int, 0, info.UnitID, ParameterDirection.Input),
            };

            return db.SendData("spAddRecipeIngredient", parms) > 0;
        }

        public bool DeleteIngredient(int ingredientID)
        {
            List<ParmStruct> parms = new List<ParmStruct>()
            {
                new ParmStruct("@IngredientID", SqlDbType.Int, 0, ingredientID, ParameterDirection.Input)
            };

            return db.SendData("spDeleteIngredient", parms) > 0;
        }

        public List<BasicRecipeIngredientDTO> GetInventoryCountsByRecipe(int recipeID)
        {
            List<BasicRecipeIngredientDTO> ingredients = new List<BasicRecipeIngredientDTO>();
           
            List<ParmStruct> parms = new List<ParmStruct>()
            {
                new ParmStruct("@RecipeID", SqlDbType.Int, 0, recipeID, ParameterDirection.Input)
            };

            DataTable dt = db.GetData("spGetInventoryCountsByRecipe", parms);

            foreach (DataRow row in dt.Rows)
            {
                ingredients.Add(PopulateBasicIngredientDTO(row));
            }

            return ingredients;
        }

        private static RecipeIngredient PopulateRecipeIngredientObj(DataRow row)
        {
            return new RecipeIngredient
            {
                RecipeIngredientID = Convert.ToInt32(row["RecipeIngredientID"]),
                RecipeID = Convert.ToInt32(row["RecipeID"]),
                RecipeName = row["RecipeName"].ToString(),
                GroupID = Convert.ToInt32(row["GroupID"]),
                GroupName = row["GroupName"].ToString(),
                Quantity = Convert.ToDecimal(row["Quantity"]),
                UnitID = Convert.ToInt32(row["UnitID"]),
                Unit = row["Unit"].ToString()
            };
        }

        private static BasicRecipeIngredientDTO PopulateBasicIngredientDTO(DataRow row)
        {
            return new BasicRecipeIngredientDTO
            {
                RecipeIngredientID = Convert.ToInt32(row["RecipeIngredientID"]),
                GroupID = Convert.ToInt32(row["GroupID"]),
                GroupName = row["GroupName"].ToString(),
                TotalCount = Convert.ToInt32(row["TotalCount"])
            };
        }
        #endregion

        #region Lookup
        public List<UnitType> GetUnitTypes()
        {
            List<UnitType> info = new List<UnitType>();

            DataTable dt = db.GetData("spGetUnitTypes");

            foreach (DataRow row in dt.Rows)
            {
                info.Add(PopulateUnitTypeObj(row));
            }

            return info;
        }

        private static UnitType PopulateUnitTypeObj(DataRow row)
        {
            return new UnitType
            {
                UnitID = Convert.ToInt32(row["UnitID"]),
                Unit = row["Unit"].ToString()
            };
        }
        #endregion
    }
}