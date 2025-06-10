using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class ProdScaleAssingment
    {
        public int ID { get; set; }

        [Display(Name = "Device ID")]
        public int DeviceID { get; set; }

        [Display(Name = "Device Name")]
        public string DeviceName { get; set; }

        [Display(Name = "ProdID")]
        public int ProdID { get; set; }

        [Display(Name = "ProdName")]
        public string ProdName { get; set; }

        public bool Enabled { get; set; }
    }
}