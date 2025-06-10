using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class MeasurementType
    {
        public int MeasurementTypeID { get; set; }

        [Display(Name = "Measurement Type")]
        public string TypeName { get; set; }
    }
}