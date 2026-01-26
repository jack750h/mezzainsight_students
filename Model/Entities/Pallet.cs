using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class Pallet
    {
        public string PalletNumber { get; set; }

        public string LotNumber { get; set; }

        public int SupplierID { get; set; }

        public string SupplierName { get; set; }

        public int ProductID { get; set; }

        public string ProductName { get; set; }

        public int CaseQuantity { get; set; }

        public int RemainingCaseQty { get; set; }

        public int UnitsPerCase { get; set; }

        public int UnitQuantity { get; set; }

        public int RemainingUnitQty { get; set; }

        public decimal GrossWeight { get; set; }

        public decimal TareWeight { get; set; }

        public decimal NetWeight { get; set; }

        public decimal RemainingNetWeight { get; set; }

        public string Unit { get; set; }

        public int PalletStatus { get; set; }

        public string PalletStatusName { get; set; }

        public DateTime RecordDateTime { get; set; }

        public DateTime InsertDateTime { get; set; }

        public int DeviceID { get; set; }

        public string DeviceName { get; set; }

        public string SupBBD { get; set; }

        public string PO_Number { get; set; }

        public string ProductTemp { get; set; }

        public string SupLotNo { get; set; }
    }

    public class ScannerPallet
    {
        public string PalletNumber { get; set; }
        public string LotNumber { get; set; }
        public int? SupplierID { get; set; }
        public int? ProductID { get; set; }
        public int? CaseQuantity { get; set; }
        public int? RemainingCaseQuantity { get; set; }
        public int? UnitsPerCase { get; set; }
        public decimal? UnitQuantity { get; set; }
        public decimal? RemainingUnitQuantity { get; set; }
        public decimal? GrossWeight { get; set; }
        public decimal? TareWeight { get; set; }
        public decimal? NetWeight { get; set; }
        public decimal? RemainingNetWeight { get; set; }
        public string Unit { get; set; }
        public string PalletStatus { get; set; }
        public DateTime? RecordDateTime { get; set; }
        public DateTime? InsertDateTime { get; set; }
        public int? DeviceID { get; set; }
        public string PONumber { get; set; }
        public string SupLot { get; set; }
        public DateTime? SupBBD { get; set; }
        public string TrailerTemp { get; set; }
    }


    public class PalletLocation
    {
        [Display(Name = "Pallet Location ID")]
        public int PalletLocationID { get; set; }

        [Display(Name = "Pallet Number")]
        public string PalletNumber { get; set; }

        [Display(Name = "Location ID")]
        public int LocationID { get; set; }

        [Display(Name = "Location")]
        public string LocationName { get; set; }

        [Display(Name = "Scan Date / Time")]
        public string ScanDateTime { get; set; }

        [Display(Name = "Delete Flag")]
        public bool DeleteFlag { get; set; }

        [Display(Name = "Delete Reason")]
        public string DeleteReason { get; set; }
    }

    public class Inventory
    {
        [Display(Name = "Pallet Location ID")]
        public int PalletLocationID { get; set; }

        [Display(Name = "Pallet Number")]
        public string PalletNumber { get; set; }

        [Display(Name = "Product ID")]
        public int ProductID { get; set; }
        [Display(Name = "Product Name")]
        public string ProductName { get; set; }

        [Display(Name = "Tare Weight")]
        public decimal TareWeight { get; set; }

        [Display(Name = "Remaining Net Weight")]
        public decimal RemainingNetWeight { get; set; }

        [Display(Name = "Location ID")]
        public int LocationID { get; set; }

        [Display(Name = "Location")]
        public string LocationName { get; set; }

        [Display(Name = "Scan Date / Time")]
        public string ScanDateTime { get; set; }

        [Display(Name = "Delete Flag")]
        public bool DeleteFlag { get; set; }

        [Display(Name = "Delete Reason")]
        public string DeleteReason { get; set; }
    }
}
