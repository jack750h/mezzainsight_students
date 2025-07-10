using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class BatchTracking
    {
        public string BatchNumber { get; set; }

        public int ProductID { get; set; }

        public int RecipeID { get; set; }

        public bool FinishedScanning { get; set; }

        public bool FinishedPackaging { get; set; }

        public string StartDateTime { get; set; }

        public string EndDateTime { get; set; }

        public int RecipeQty { get; set; }

        public string PickDate { get; set; }

        public string Tag { get; set; }

        public bool SignedOff { get; set; }

        public string ProductName { get; set; }
    }

    public class BatchTrackingRequest
    {
        public string BatchNumber { get; set; }
        public int ProductID { get; set; }
        public bool FinishedScanning { get; set; }
        public bool FinishedPackaging { get; set; }
        public DateTime StartDateTime { get; set; }
        public DateTime? EndDateTime { get; set; }
        public DateTime InsDateTime { get; set; }
        public int RecipeQty { get; set; }
        public DateTime PickDate { get; set; }
        public string Tag { get; set; }
        public bool SignedOff { get; set; }
    }
}
