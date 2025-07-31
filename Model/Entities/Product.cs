using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class Product
    {
        [Display(Name = "Product ID")]
        public int ProductID { get; set; }

        [Required]
        [Display(Name = "Product Name")]
        [MaxLength(50)]
        public string ProductName { get; set; }

        [Required(ErrorMessage = "A category is required.")]
        [Display(Name = "Category")]
        //[Range(0, int.MaxValue, ErrorMessage = "A category is required.")]
        public int? CategoryID { get; set; }

        [Display(Name = "Category")]
        public string CategoryName { get; set; }

        [Required]
        [Display(Name = "Code")]
        public string ProductCode { get; set; }

        [Required(ErrorMessage = "A measuring type is required.")]
        [Display(Name = "Measurement Type")]
        public int? MeasurementTypeID { get; set; }

        [Display(Name = "Measuring Type")]
        public string TypeName { get; set; }

        [Required(ErrorMessage = "A unit is required.")]
        [Display(Name = "Unit")]
        public int? UnitID { get; set; }

        public string Unit { get; set; }

        [Required]
        [Display(Name = "Unit Quantity")]
        public decimal? UnitQty { get; set; }

        public bool Enabled { get; set; }

        [Required]
        [Display(Name = "BBD (Number of Days)")]
        public int? BBD { get; set; }

        [Required]
        [Display(Name = "Tare (kg)")]
        public decimal? Tare { get; set; }

        [Required]
        [Display(Name = "Minimum Weight (kg)")]
        public decimal? ProdMinWgt { get; set; }

        [Required]
        [Display(Name = "Maximum Weight (kg)")]
        public decimal? ProdMaxWgt { get; set; }

        [Required]
        [Display(Name = "Target Weight (kg)")]
        public decimal? ProdTargetWgt { get; set; }

        [Required]
        [Display(Name = "Group Type")]
        [MaxLength(50)]
        public string GroupType { get; set; }

        [Required]
        [Display(Name = "Allergen")]
        [MaxLength(50)]
        public string Allergen { get; set; }

        [Required]
        [Display(Name = "Units per Case")]
        [Range(1, 10000)]
        public int? UnitPerCase { get; set; }

        [Required]
        [Display(Name = "Conversion Rate to kg.")]
        [DisplayFormat(DataFormatString = "{0:N3}", ApplyFormatInEditMode = true)]
        public decimal? ConversionRate { get; set; }

        [Required]
        [Display(Name = "Vendor")]
        [MaxLength(50)]
        public string Vendor { get; set; }

        [Required]
        [Display(Name = "MezzaItemNumber")]
        [MaxLength(50)]
        public string MezzaItemNumber { get; set; }

        [Required]
        [Display(Name = "GTIN")]
        [MaxLength(50)]
        public string GTIN { get; set; }

        [Display(Name = "Traceable?")]
        public bool Traceable { get; set; }

        [Display(Name = "No Header on Label?")]
        public bool NoHeaderOnLabel { get; set; }

        [DisplayName("Min. Temperature")]
        public decimal? TempMin { get; set; }

        [DisplayName("Max. Temperature")]
        public decimal? TempMax { get; set; }

        [Required(ErrorMessage = "Cost per Unit is required.")]
        [DisplayName("Cost per Unit")]
        public decimal? CostPerUnit { get; set; }
    }

    public class ScannerProduct
    {
        public int ProductID { get; set; }
        public string ProductCategory { get; set; }
        public string ProductCode { get; set; }
        public string ProductName { get; set; }
        public string MeasurementType { get; set; }
        public int? UnitID { get; set; }
        public decimal? UnitQty { get; set; }
        public bool? Enabled { get; set; }
        public int? BBD { get; set; }  // instead of DateTime?
        public decimal? Tare { get; set; }
        public decimal? ProdMinWgt { get; set; }
        public decimal? ProdMaxWgt { get; set; }
        public string Vendor { get; set; }
        public string MezzaItemNumber { get; set; }
        public string GTIN { get; set; }
        public string GroupType { get; set; }
        public string Allergen { get; set; }
        public decimal? ProdTargetWgt { get; set; }
        public int? UnitPerCase { get; set; }
        public decimal? ConversionRate { get; set; }
        public bool? DeleteFlag { get; set; }
        public string DeletedBy { get; set; }
        public bool? Traceable { get; set; }
        public bool? NoHeaderOnLabel { get; set; }
        public decimal? TempMin { get; set; }
        public decimal? TempMax { get; set; }
        public decimal? CostPerUnit { get; set; }
    }

}