using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class OrderHeader
    {
        public int OrderID { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "A client is required.")]
        [DisplayName("Client")]
        public int? ClientID { get; set; }

        [Required(ErrorMessage = "A trailer number is required.")]
        [DisplayName("Trailer Number")]
        public string TrailerNumber { get; set; }

        public string RecDateTime { get; set; }
    }

    public class OrderHeaderInfo
    {
        public int OrderID { get; set; }

        public int? ClientID { get; set; }

        public string ClientName { get; set; }

        public string TrailerNumber { get; set; }

        public string RecDateTime { get; set; }

        public bool Printed { get; set; }

        public bool Completed { get; set; }
    }

    public class OrderItem
    {
        public int OrderItemID { get; set; }

        public int OrderID { get; set; }

        public string PalletNumber { get; set; }

        public string RecDateTime { get; set; }
    }

    public class OrderItemInfo
    {
        public int OrderItemID { get; set; }

        public int OrderID { get; set; }

        public string PalletNumber { get; set; }

        public string ProductName { get; set; }

        public string RecDateTime { get; set; }
    }

    public  class ScannedOrderItem
    {
        public int OrderID { get; set; }
        public int ClientID { get; set; }
        public string ClientName { get; set; }
        public string TrailerNumber { get; set; }
        public DateTime RecDateTime { get; set; }
        public DateTime InsDateTime { get; set; }
        public bool Printed { get; set; }
        public bool Completed { get; set; }
        public int OrderItemID { get; set; }
        public string PalletNumber { get; set; }
        public DateTime ItemRecDateTime { get; set; }
        public DateTime ItemInsDateTime { get; set; }
    }

}
