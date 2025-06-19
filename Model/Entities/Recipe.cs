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
        [Required]
        [Display(Name = "Product")]
        public int? ProductID { get; set; }
        [Display(Name = "Product")]
        public string ProductName { get; set; }
        [Required]
        [Display(Name = "Serving Quantity")]
        [Range(0, int.MaxValue, ErrorMessage = "Serving quantity must be a positive number.")]
        public int? BaseQuantity { get; set; }
    }

    //public class RecipeIngredient
    //{
    //    [Display(Name = "Recipe Ingredient ID")]
    //    public int RecipeIngredientID { get; set; }
    //    [Display(Name = "Recipe ID")]
    //    public int RecipeID { get; set; }
    //    [Display(Name = "Recipe")]
    //    public string RecipeName { get; set; }
    //    [Required(ErrorMessage = "A product is required.")]
    //    [Display(Name = "Product")]
    //    public int ProductID { get; set; }
    //    [Display(Name = "Product")]
    //    public string ProductName { get; set; }
    //    [Required]
    //    [Display(Name = "Quantity")]
    //    [Range(1, 99999, ErrorMessage = "Quantity must be between 0 and 99999.")]
    //    public decimal Quantity { get; set; }
    //    [Required(ErrorMessage = "A unit is required.")]
    //    [Display(Name = "Unit")]
    //    public int UnitID { get; set; }
    //    [Display(Name = "Unit")]
    //    public string Unit { get; set; }
    //}
    public class RecipeIngredient
    {
        [Display(Name = "Recipe Ingredient ID")]
        public int RecipeIngredientID { get; set; }
        [Display(Name = "Recipe ID")]
        public int RecipeID { get; set; }
        [Display(Name = "Recipe")]
        public string RecipeName { get; set; }
        [Required(ErrorMessage = "A product group is required.")]
        [Display(Name = "Group")]
        public int GroupID { get; set; }
        [Display(Name = "Product")]
        public string GroupName { get; set; }
        [Required]
        [Display(Name = "Quantity")]
        [Range(1, 99999, ErrorMessage = "Quantity must be between 0 and 99999.")]
        public decimal Quantity { get; set; }
        [Required(ErrorMessage = "A unit is required.")]
        [Display(Name = "Unit")]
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











