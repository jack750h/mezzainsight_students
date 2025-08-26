using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Runtime.CompilerServices;

namespace Model.Entities
{
    public class BatchInfo
    {
        [DisplayName("Batch Number")]
        public string BatchNumber { get; set; }

        [Required]
        [DisplayName("Recipe")]
        public int? ProductID { get; set; }

        [DisplayName("Recipe")]
        public string ProductName { get; set; }

        [Required]
        [DisplayName("Quantity")]
        public int? RecipeQty { get; set; }

        [Required]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = false)]
        public DateTime PickDate { get; set; }

        //[Required]
        //[DisplayName("Start Date Time")]
        //[FutureDate(ErrorMessage = "Start Date cannot be in the past.")]
        //public DateTime StartDateTime { get; set; }

        //[DisplayName("End Date Time")]
        //public DateTime? EndDateTime { get; set; }

        //[DisplayName("Created Date Time")]
        //public DateTime InsDateTime { get; set; }

        [DisplayName("Signed Off?")]
        public bool SignedOff { get; set; }

        public string Tag { get; set; }
    }
}
