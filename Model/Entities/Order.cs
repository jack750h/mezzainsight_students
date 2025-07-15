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

        [Required(ErrorMessage = "A client is required.")]
        [DisplayName("Client")]
        public int? ClientID { get; set; }

        public string ClientName { get; set; }

        [Required(ErrorMessage = "A PO number is required.")]
        [DisplayName("PO Number")]
        public string TrailerNumber { get; set; }

        public string RecDateTime { get; set; }

        [Required(ErrorMessage = "A shipping date is required.")]
        [DisplayName("Shipping Date")]
        [DataType(DataType.Date)]
        public DateTime? ShippingDate { get; set; }
    }

    public class OrderHeaderInfo
    {
        [DisplayName("Order ID")]
        public int OrderID { get; set; }

        [DisplayName("Client ID")]
        public int? ClientID { get; set; }

        [DisplayName("Client")]
        public string ClientName { get; set; }

        [DisplayName("PO Number")]
        public string TrailerNumber { get; set; }

        [DisplayName("Shipping Date")]
        public DateTime ShippingDate { get; set; }

        [DisplayName("Rec. Date Time")]
        public DateTime RecDateTime { get; set; }

        public bool Printed { get; set; }

        public bool Completed { get; set; }
    }

    public class OrderItem
    {
        public int OrderItemID { get; set; }

        public int OrderID { get; set; }

        public string PalletNumber { get; set; }

        public string RecDateTime { get; set; }

        public string PalletOrCase { get; set; }

        public int Quantity { get; set; }
    }

    public class OrderHeaderData
    {
        public int OrderID { get; set; }
        public int ClientID { get; set; }
        public string TrailerNumber { get; set; }

        public string ClientName { get; set; }
        public DateTime? RecDateTime { get; set; }
        public bool Printed { get; set; }
        public bool Completed { get; set; }
        public DateTime? ShippingDate { get; set; }
        public DateTime? InsDateTime { get; set; }
    }

    public class ShippingOrderList
    {
        public int OrderItemID { get; set; }
        public int OrderID { get; set; }
        public int ProductID { get; set; }
        public int Quantity { get; set; }
        public string CaseOrPallet { get; set; }

        public string ProductName { get; set; }
        public bool Deleted { get; set; }
    }

    public class OrderItemList
    {
        public int OrderItemID { get; set; }
        public int OrderID { get; set; }
        public int ProductID { get; set; }
        [DisplayName("Case Quantity")]
        public int Quantity { get; set; }
        public string CaseOrPallet { get; set; }
        public bool Deleted { get; set; }
    }

    public class OrderItemInfo
    {
        [DisplayName("Order Item ID")]
        public int OrderItemID { get; set; }

        [DisplayName("Order ID")]
        public int OrderID { get; set; }

        [DisplayName("Serial Number")]
        public string SerialNo { get; set; }

        [DisplayName("Product Name")]
        public string ProductName { get; set; }

        [DisplayName("Rec. Date Time")]
        public string RecDateTime { get; set; }

        [DisplayName("Pallet or Case?")]
        public string PalletOrCase { get; set; }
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

    public class ShippingHeaderWithProductDetails
    {
        // Order Header Info
        public long OrderID { get; set; }
        public int ClientID { get; set; }
        public string TrailerNumber { get; set; }
        public string OrderRecDateTime { get; set; }
        public bool Completed { get; set; }

        // Order Item Info
        public int OrderItemID { get; set; }
        public string PalletNumber { get; set; }
        public string PalletOrCase { get; set; }
        public string OrderItemRecDateTime { get; set; }

        // Production Info
        public string SerialNo { get; set; }
        public string BatchNo { get; set; }
        public int ProductID { get; set; }
        public string PackDate { get; set; }
        public string BBD { get; set; }
        public decimal GrossWeight { get; set; }
        public decimal TareWeight { get; set; }
        public decimal NetWeight { get; set; }
        public DateTime RecDateTime { get; set; }
        public int DeviceID { get; set; }
        public string PalletID { get; set; }

        // Product Info
        public string ProductCode { get; set; }
        public string ProductName { get; set; }
        public string MeasurementType { get; set; }
        public int UnitID { get; set; }
        public decimal UnitQty { get; set; }
        public string GTIN { get; set; }
        public bool Traceable { get; set; }
    }

    public class OrderDataResponse
    {
        public List<OrderHeaderData> Orders { get; set; }
        public List<ShippingOrderList> OrderItems { get; set; }
    }


}
