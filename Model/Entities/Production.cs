using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class Production
    {
        [Display(Name = "Serial / Barcode")]
        public string SerialNo { get; set; }

        [Display(Name = "Batch #")]
        public string BatchNo { get; set; }

        [Display(Name = "Product ID")]
        public int ProductID { get; set; }

        [Display(Name = "Product Name")]
        public string ProductName { get; set; }

        [Display(Name = "PackDate")]
        public DateTime PackDate { get; set; }

        [Display(Name = "Best Before Date")]
        public DateTime BBD { get; set; }

        [Display(Name = "Gross Wgt lbs")]
        public decimal GrossWgt { get; set; }

        [Display(Name = "Tare Wgt lbs")]
        public decimal TareWgt { get; set; }

        [Display(Name = "Net Wgt lbs")]
        public decimal NetWgt { get; set; }

        [Display(Name = "Record DateTime")]
        public DateTime RecDateTime { get; set; }

        [Display(Name = "Device ID")]
        public int DeviceID { get; set; }

        [Display(Name = "Device Name")]
        public string DeviceName { get; set; }

        [Display(Name = "Employee Count")]
        public int EmployeeCount { get; set; }
    }

    public class ProductionScan
    {
        public string SerialNo { get; set; }
        public string BatchNo { get; set; }
        public int ProductID { get; set; }
        public DateTime? PackDate { get; set; }
        public DateTime? BBD { get; set; }
        public decimal? GrossWgt { get; set; }
        public decimal? TareWgt { get; set; }
        public decimal? NetWgt { get; set; }
        public DateTime? RecDateTime { get; set; }
        public DateTime? InsDateTime { get; set; }
        public bool Deleted { get; set; }
        public string DeviceID { get; set; }
        public string PalletID { get; set; }
        public bool Shipped { get; set; }
    }


    public class UpdateProductionRequest
    {
        public string SerialNo { get; set; }
        public string BatchNo { get; set; }
        public int? ProductID { get; set; }
        public DateTime? PackDate { get; set; }
        public DateTime? BBD { get; set; }
        public double? GrossWgt { get; set; }
        public double? TareWgt { get; set; }
        public double? NetWgt { get; set; }
        public DateTime? RecDateTime { get; set; }
        public DateTime? InsDateTime { get; set; }
        public bool? Deleted { get; set; }
        public string DeviceID { get; set; }
        public string PalletID { get; set; }
        public bool? Shipped { get; set; }
    }

    public class ShippingRequest
    {
        public int OrderID { get; set; }
        public string PalletID { get; set; }
        public string CaseID { get; set; }
        public DateTime? ScannedDate { get; set; }
        public bool DeleteFlag { get; set; }
    }

}