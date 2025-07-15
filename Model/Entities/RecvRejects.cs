using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class RecvRejects
    {
        [Display(Name = "PO Number")]
        public string PO_Number { get; set; }

        public int SupplierID { get; set; }

        public string SupplierName { get; set; }

        public string LotNumber { get; set; }

        public int ProductID { get; set; }

        public string ProductName { get; set; }

        public string SupLotNo { get; set; }

        public string SupBBD { get; set; }

        public string TransNumber { get; set; }

        public string ProductTemp { get; set; }

        public DateTime RecDateTime { get; set; }
    }
}