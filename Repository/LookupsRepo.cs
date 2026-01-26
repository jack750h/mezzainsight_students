using DAL;
using Model;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Types;

namespace Repository
{
    public class LookupsRepo
    {
        private readonly DataAccess db;

        public LookupsRepo()
        {
            db = new DataAccess();
        }
        #region Suppliers
        public int GetSupplierEnabled(int supplierID)
        {
            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@SupplierID", SqlDbType.Int, 0, supplierID, ParameterDirection.Input)
            };

            return Convert.ToInt32(db.GetValue("spGetSupplierEnabled", parms));
        }

        public List<Supplier> GetSuppliers()
        {
            List<Supplier> info = new List<Supplier>();

            DataTable dt = db.GetData("spGetSuppliers");

            foreach (DataRow row in dt.Rows)
            {
                info.Add(PopulateSupplierObj(row));
            }

            return info;
        }

        private Supplier PopulateSupplierObj(DataRow row)
        {
            return new Supplier
            {
                SupplierID = Convert.ToInt32(row["SupplierID"]),
                SupplierName = row["SupplierName"].ToString(),
                SupplierAddress = row["SupplierName"].ToString(),
                SupplierPhone = row["SupplierName"].ToString(),
                SupplierEmail = row["SupplierName"].ToString(),
                Enabled = Convert.ToBoolean(row["Enabled"])
            };
        }
        #endregion
        #region Client
        public int GetClientEnabled(int ClientID)
        {
            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@ClientID", SqlDbType.Int, 0, ClientID, ParameterDirection.Input)
            };

            return Convert.ToInt32(db.GetValue("spGetClientEnabled", parms));
        }

        public List<Client> GetClients()
        {
            List<Client> info = new List<Client>();

            DataTable dt = db.GetData("spGetClients");

            foreach (DataRow row in dt.Rows)
            {
                info.Add(PopulateClientObj(row));
            }

            return info;
        }
        
        public List<Client> GetEnabledClients()
        {
            List<Client> info = new List<Client>();

            DataTable dt = db.GetData("spGetEnabledClients");

            foreach (DataRow row in dt.Rows)
            {
                info.Add(PopulateClientObj(row));
            }

            return info;
        }

        private Client PopulateClientObj(DataRow row)
        {
            return new Client
            {
                ClientID = Convert.ToInt32(row["ClientID"]),
                ClientName = row["ClientName"].ToString(),
                ClientAddress = row["ClientName"].ToString(),
                ClientPhone = row["ClientName"].ToString(),
                ClientEmail = row["ClientName"].ToString(),
                Enabled = Convert.ToBoolean(row["Enabled"])
            };
        }
        #endregion

        #region Product
        public List<Product> GetProducts()
        {
            List<Product> info = new List<Product>();

            DataTable dt = db.GetData("spGetProducts");

            foreach (DataRow row in dt.Rows)
            {
                info.Add(PopulateProductObj(row));
            }

            return info;
        }
        
        public List<Product> GetProducts4Orders()
        {
            List<Product> info = new List<Product>();

            DataTable dt = db.GetData("spGetProducts4Orders");

            foreach (DataRow row in dt.Rows)
            {
                info.Add(PopulateProductObj(row));
            }

            return info;
        }

        public List<Product> GetFinishedProducts()
        {
            List<Product> info = new List<Product>();

            DataTable dt = db.GetData("spGetFinishedProducts");

            foreach (DataRow row in dt.Rows)
            {
                info.Add(PopulateFinishedProductObj(row));
            }

            return info;
        }

        private Product PopulateProductObj(DataRow row)
        {
            return new Product
            {
                ProductID = Convert.ToInt32(row["ProductID"]),
                CategoryID = Convert.ToInt32(row["ProductCategory"]),
                CategoryName = row["CategoryName"].ToString(),
                ProductCode = row["ProductCode"].ToString(),
                ProductName = row["ProductName"].ToString(),
                MeasurementTypeID = Convert.ToInt32(row["MeasurementType"]),
                UnitID = Convert.ToInt32(row["UnitID"]),
                Unit = row["Unit"].ToString(),
                UnitQty = Convert.ToDecimal(row["UnitQty"]),
                TypeName = row["TypeName"].ToString(),
                Enabled = Convert.ToBoolean(row["Enabled"]),
                BBD = Convert.ToInt32(row["BBD"]),
                Tare = Convert.ToDecimal(row["Tare"])
            };
        }

        private Product PopulateFinishedProductObj(DataRow row)
        {
            return new Product
            {
                ProductID = Convert.ToInt32(row["ProductID"]),
                CategoryID = Convert.ToInt32(row["ProductCategory"]),
                //CategoryName = row["CategoryName"].ToString(),
                ProductCode = row["ProductCode"].ToString(),
                ProductName = row["ProductName"].ToString(),
                MeasurementTypeID = Convert.ToInt32(row["MeasurementType"]),
                //TypeName = row["TypeName"].ToString(),
                Enabled = Convert.ToBoolean(row["Enabled"]),
                BBD = Convert.ToInt32(row["BBD"]),
                Tare = Convert.ToDecimal(row["Tare"])
            };
        }
        #endregion

        #region MeasurementType
        public List<MeasurementType> GetMeasurementTypes()
        {
            List<MeasurementType> info = new List<MeasurementType>();

            DataTable dt = db.GetData("spGetMeasurementTypes");

            foreach (DataRow row in dt.Rows)
            {
                info.Add(PopulateMeasurementTypeObj(row));
            }

            return info;
        }

        private MeasurementType PopulateMeasurementTypeObj(DataRow row)
        {
            return new MeasurementType
            {
                MeasurementTypeID = Convert.ToInt32(row["MeasurementTypeID"]),
                TypeName = row["MeasurementType"].ToString()
            };
        }

        #endregion

        #region ProductCategorys
        public List<ProductCategory> GetProductCategorys()
        {
            List<ProductCategory> info = new List<ProductCategory>();

            DataTable dt = db.GetData("spGetProductCategorys");

            foreach (DataRow row in dt.Rows)
            {
                info.Add(PopulateProductCategoryObj(row));
            }

            return info;
        }

        public List<Device> GetScaleDevices()
        {
            List<Device> info = new List<Device>();

            DataTable dt = db.GetData("spGetScaleDevices");

            foreach (DataRow row in dt.Rows)
            {
                info.Add(PopulateDevicesObj(row));
            }

            return info;
        }

        private ProductCategory PopulateProductCategoryObj(DataRow row)
        {
            return new ProductCategory
            {
                CategoryID = Convert.ToInt32(row["ProductCategoryID"]),
                CategoryName = row["ProductCategory"].ToString(),
                Enabled = Convert.ToBoolean(row["Enabled"])
            };
        }

        private Device PopulateDevicesObj(DataRow row)
        {
            return new Device
            {
                DeviceID = Convert.ToInt32(row["De"]),
                DeviceName = row["ProductCategory"].ToString()
            };
        }
        #endregion

        #region Inventory
        public List<Pallet> GetRawInventory()
        {
            List<Pallet> info = new List<Pallet>();

            DataTable dt = db.GetData("spGetRawInventory");

            foreach (DataRow row in dt.Rows)
            {
                info.Add(PopulatePalletObj(row));
            }

            return info;
        }

        public List<Production> GetProducedInventory()
        {
            List<Production> info = new List<Production>();

            DataTable dt = db.GetData("spGetProducedInventory");

            foreach (DataRow row in dt.Rows)
            {
                info.Add(PopulateProductionObj(row));
            }

            return info;
        }

        public List<ScannedOrderItem> GetOrdersWithScannedItems()
        {
            List<ScannedOrderItem> info = new List<ScannedOrderItem>();

            DataTable dt = db.GetData("spGetOrdersWithScannedItems");

            foreach (DataRow row in dt.Rows)
            {
                info.Add(PopulateScannedOrderItemObj(row));
            }

            return info;
        }
        #endregion

        private static Pallet PopulatePalletObj(DataRow row)
        {
            return new Pallet
            {
                PalletNumber = row["PalletNumber"].ToString(),
                LotNumber = row["LotNumber"].ToString(),
                SupplierID = Convert.ToInt32(row["SupplierID"]),
                SupplierName = row["SupplierName"].ToString(),
                ProductID = Convert.ToInt32(row["ProductID"]),
                ProductName = row["ProductName"].ToString(),
                CaseQuantity = Convert.ToInt32(row["CaseQuantity"]),
                RemainingCaseQty = Convert.ToInt32(row["RemainingCaseQuantity"]),
                UnitsPerCase = Convert.ToInt32(row["UnitsPerCase"]),
                UnitQuantity = Convert.ToInt32(row["UnitQuantity"]),
                RemainingUnitQty = Convert.ToInt32(row["RemainingUnitQuantity"]),
                GrossWeight = Convert.ToDecimal(row["GrossWeight"]),
                TareWeight = Convert.ToDecimal(row["TareWeight"]),
                NetWeight = Convert.ToDecimal(row["NetWeight"]),
                RemainingNetWeight = Convert.ToDecimal(row["RemainingNetWeight"]),
                Unit = row["Unit"].ToString(),
                PalletStatus = Convert.ToInt32(row["PalletStatusID"]),
                PalletStatusName = row["PalletStatus"].ToString(),
                RecordDateTime = Convert.ToDateTime(row["RecordDateTime"]),
                InsertDateTime = Convert.ToDateTime(row["InsertDateTime"]),
                DeviceID = Convert.ToInt32(row["DeviceID"]),
                DeviceName = row["DeviceName"].ToString(),
            };
        }

        private static Production PopulateProductionObj(DataRow row)
        {
            return new Production
            {
                SerialNo = row["SerialNo"].ToString(),
                BatchNo = row["BatchNo"].ToString(),
                ProductID = Convert.ToInt32(row["ProductID"]),
                ProductName = row["ProductName"].ToString(),
                PackDate = Convert.ToDateTime(row["PackDate"]),
                BBD = Convert.ToDateTime(row["BBD"]),
                GrossWgt = Convert.ToDecimal(row["GrossWgt"]),
                TareWgt = Convert.ToDecimal(row["TareWgt"]),
                NetWgt = Convert.ToDecimal(row["NetWgt"]),
                RecDateTime = Convert.ToDateTime(row["RecDateTime"]),
                DeviceID = Convert.ToInt32(row["DeviceID"]),
                DeviceName = row["DeviceName"].ToString()

            };
        }

        private static ScannedOrderItem PopulateScannedOrderItemObj(DataRow row)
        {
            return new ScannedOrderItem
            {
                OrderID = Convert.ToInt32(row["OrderID"]),
                ClientID = Convert.ToInt32(row["ClientID"]),
                ClientName = row["ClientName"].ToString(),
                TrailerNumber = row["TrailerNumber"].ToString(),
                RecDateTime = Convert.ToDateTime(row["OrderRecDateTime"]),
                InsDateTime = Convert.ToDateTime(row["OrderInsDateTime"]),
                Printed = Convert.ToBoolean(row["Printed"]),
                Completed = Convert.ToBoolean(row["Completed"]),
                OrderItemID = Convert.ToInt32(row["OrderItemID"]),
                PalletNumber = row["PalletNumber"].ToString(),
                ItemRecDateTime = Convert.ToDateTime(row["OrderRecDateTime"]),
                ItemInsDateTime = Convert.ToDateTime(row["OrderInsDateTime"]),
            };
        }
    }
}
