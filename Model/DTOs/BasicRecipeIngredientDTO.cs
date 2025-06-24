using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model.DTOs
{
    public class BasicRecipeIngredientDTO
    {
        public int RecipeIngredientID { get; set; }
        public int GroupID { get; set; }
        public string GroupName { get; set; }
        public int TotalCount { get; set; }
    }
}
