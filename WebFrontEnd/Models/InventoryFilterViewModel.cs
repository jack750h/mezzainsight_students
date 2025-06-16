using Model;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace WebFrontEnd.Models
{
    public class InventoryFilterViewModel
    {
        public Inventory DisplayInventory { get; set; }

        #region Active Inventory
        public string APalletNumberQuery { get; set; } = "";
        public string AProductQuery { get; set; } = "";
        public string ALocationQuery { get; set; } = "";
        public decimal? ATareWeightQuery { get; set; } = 0;
        public decimal? ARemainingNetWeightQuery { get; set; } = 0;
        public string AScanDateQuery { get; set; } = "";

        public List<Inventory> ActiveInventory { get; set; } = new List<Inventory>();
        #endregion

        #region Deleted Inventory
        public string DPalletNumberQuery { get; set; } = "";
        public string DProductQuery { get; set; } = "";
        public string DScanDateQuery { get; set; } = "";
        public string DReasonQuery { get; set; } = "";
        public List<Inventory> DeletedInventory { get; set; } = new List<Inventory>();
        #endregion

    }
}