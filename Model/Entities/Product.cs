using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class Product
    {
        public int ProductID { get; set; }

        [Display(Name = "Category")]
        public int ProductCategory { get; set; }

        [Display(Name = "Category Name")]
        public string CategoryName { get; set; }

        [Display(Name = "Code")]
        public string ProductCode { get; set; }

        [Display(Name = "Name")]
        public string ProductName { get; set; }

        [Display(Name = "Measurement Type")]
        public int MeasurementType { get; set; }

        [Display(Name = "Unit")]
        public int UnitID { get; set; }

        [Display(Name = "Unit")]
        public string Unit { get; set; }

        [Display(Name = "Unit Quantity")]
        public decimal UnitQty { get; set; }

        [Display(Name = "Mesur. type Name")]
        public string TypeName { get; set; }

        public bool Enabled { get; set; }

        [Display(Name = "BBD (Number of Days)")]
        public int BBD { get; set; }

        [Display(Name = "Tare (kg)")]
        public decimal Tare { get; set; }

        [Display(Name = "Minimum Weight (kg)")]
        public decimal ProdMinWgt { get; set; }

        [Display(Name = "Maximum Weight (kg)")]
        public decimal ProdMaxWgt { get; set; }

        [Display(Name = "Target Weight (kg)")]
        public decimal ProdTargetWgt { get; set; }

        [Display(Name = "Group Type")]
        public string GroupType { get; set; }

        [Display(Name = "Allergen")]
        public string Allergen { get; set; }

        [Display(Name = "Unit Per Case")]
        public int UnitPerCase { get; set; }

        [Display(Name = "Conversion Rate")]
        public decimal ConversionRate { get; set; }
    }
}