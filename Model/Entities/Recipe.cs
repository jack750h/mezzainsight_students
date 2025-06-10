using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class Recipe
    {
        [Display(Name = "Recipe ID")]
        public int RecipeID { get; set; }
        [Display(Name = "Product ID")]
        public int ProductID { get; set; }
        [Display(Name = "Product")]
        public string ProductName { get; set; }
        [Display(Name = "Base Quantity")]
        public int BaseQuantity { get; set; }
    }

    public class RecipeIngredient
    {
        [Display(Name = "Recipe Ingredient ID")]
        public int RecipeIngredientID { get; set; }
        [Display(Name = "Recipe ID")]
        public int RecipeID { get; set; }
        [Display(Name = "Recipe")]
        public string RecipeName { get; set; }
        [Display(Name = "Product ID")]
        public int ProductID { get; set; }
        [Display(Name = "Product")]
        public string ProductName { get; set; }
        [Display(Name = "Quantity")]
        public decimal Quantity { get; set; }
        [Display(Name = "Unit ID")]
        public int UnitID { get; set; }
        [Display(Name = "Unit")]
        public string Unit { get; set; }
    }

    public class UnitType
    {
        [Display(Name = "Unit ID")]
        public int UnitID { get; set; }

        public string Unit { get; set; }
    }
}











