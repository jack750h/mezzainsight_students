using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class Device
    {
        public int DeviceID { get; set; }

        [Display(Name = "Name")]
        public string DeviceName { get; set; }
    }
}