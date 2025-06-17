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
    }
}