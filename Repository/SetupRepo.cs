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
    public class SetupRepo
    {
        private readonly DataAccess db;

        public SetupRepo()
        {
            db = new DataAccess();
        }

        #region Suppliers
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

        public bool LoadSupplierToScales()
        {

            return db.SendData("adv_LoadSuppliersToAllDevice") > 0;
        }

        public Supplier GetSupplier(int supplierID)
        {
            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@SupplierID", SqlDbType.Int, 0, supplierID, ParameterDirection.Input)
            };

            DataTable dt = db.GetData("spGetSupplier", parms);

            return PopulateSupplierObj(dt.Rows[0]);
        }

        public Supplier CreateSupplier(Supplier info)
        {
            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("SupplierName", SqlDbType.VarChar, 50, info.SupplierName, ParameterDirection.Input),
                new ParmStruct("SupplierAddress", SqlDbType.VarChar, 100, info.SupplierAddress, ParameterDirection.Input),
                new ParmStruct("SupplierPhone", SqlDbType.VarChar, 50, info.SupplierPhone, ParameterDirection.Input),
                new ParmStruct("SupplierEmail", SqlDbType.VarChar, 50, info.SupplierEmail, ParameterDirection.Input)
            };

            int affected = db.SendData("spCreateSupplier", parms);

            if (affected < 0)
            {
                info.AddError(new ValidationError(
                    "There was a problem creating the supplier, " +
                    "please screenshot this entire page and submit a ticket at: " +
                    "https://advateksupport.azurewebsites.net/Home.",
                    ErrorType.System));
            }

            return info;
        }

        public Supplier EditSupplier(Supplier info)
        {
            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@SupplierID", SqlDbType.Int, 0, info.SupplierID, ParameterDirection.Input),
                new ParmStruct("@SupplierName", SqlDbType.VarChar, 50, info.SupplierName, ParameterDirection.Input),
                new ParmStruct("@SupplierAddress", SqlDbType.VarChar, 100, info.SupplierAddress, ParameterDirection.Input),
                new ParmStruct("@SupplierPhone", SqlDbType.VarChar, 50, info.SupplierPhone, ParameterDirection.Input),
                new ParmStruct("@SupplierEmail", SqlDbType.VarChar, 50, info.SupplierEmail, ParameterDirection.Input),
                new ParmStruct("@Enabled", SqlDbType.Int, 0, Convert.ToInt32(info.Enabled), ParameterDirection.Input)
            };

            int affected = db.SendData("spEditSupplier", parms);

            if (affected < 0)
            {
                info.AddError(new ValidationError(
                    "There was a problem updating the supplier, " +
                    "please screenshot this entire page and submit a ticket at: " +
                    "https://advateksupport.azurewebsites.net/Home.",
                    ErrorType.System));
            }

            return info;
        }

        public bool EnableDisableSupplier(int supplierID, bool enableDisable)
        {
            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@SupplierID", SqlDbType.Int, 0, supplierID, ParameterDirection.Input),
                new ParmStruct("@EnableDisable", SqlDbType.Bit, 0, enableDisable, ParameterDirection.Input)
            };

            return db.SendData("spEnableDisableSupplier", parms) > 0;
        }

        private static Supplier PopulateSupplierObj(DataRow row)
        {
            return new Supplier
            {
                SupplierID = Convert.ToInt32(row["SupplierID"]),
                SupplierName = row["SupplierName"].ToString(),
                SupplierAddress = row["SupplierAddress"].ToString(),
                SupplierPhone = row["SupplierPhone"].ToString(),
                SupplierEmail = row["SupplierEmail"].ToString(),
                Enabled = Convert.ToBoolean(row["Enabled"])
            };
        }
        #endregion

        #region Clients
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

        public Client GetClient(int ClientID)
        {
            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@ClientID", SqlDbType.Int, 0, ClientID, ParameterDirection.Input)
            };

            DataTable dt = db.GetData("spGetClient", parms);

            return PopulateClientObj(dt.Rows[0]);
        }

        public Client CreateClient(Client info)
        {
            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("ClientName", SqlDbType.VarChar, 50, info.ClientName, ParameterDirection.Input),
                new ParmStruct("ClientAddress", SqlDbType.VarChar, 100, info.ClientAddress, ParameterDirection.Input),
                new ParmStruct("ClientPhone", SqlDbType.VarChar, 50, info.ClientPhone, ParameterDirection.Input),
                new ParmStruct("ClientEmail", SqlDbType.VarChar, 50, info.ClientEmail, ParameterDirection.Input),
            };

            int affected = db.SendData("spCreateClient", parms);

            if (affected < 0)
            {
                info.AddError(new ValidationError(
                    "There was a problem creating the client, " +
                    "please screenshot this entire page and submit a ticket at: " +
                    "https://advateksupport.azurewebsites.net/Home.",
                    ErrorType.System));
            }

            return info;
        }

        public Client EditClient(Client info)
        {
            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@ClientID", SqlDbType.Int, 0, info.ClientID, ParameterDirection.Input),
                new ParmStruct("@ClientName", SqlDbType.VarChar, 50, info.ClientName, ParameterDirection.Input),
                new ParmStruct("@ClientAddress", SqlDbType.VarChar, 100, info.ClientAddress, ParameterDirection.Input),
                new ParmStruct("@ClientPhone", SqlDbType.VarChar, 50, info.ClientPhone, ParameterDirection.Input),
                new ParmStruct("@ClientEmail", SqlDbType.VarChar, 50, info.ClientEmail, ParameterDirection.Input),
                new ParmStruct("@Enabled", SqlDbType.Int, 0, Convert.ToInt32(info.Enabled), ParameterDirection.Input)
            };

            int affected = db.SendData("spEditClient", parms);

            if (affected < 0)
            {
                info.AddError(new ValidationError(
                    "There was a problem editing the client, " +
                    "please screenshot this entire page and submit a ticket at: " +
                    "https://advateksupport.azurewebsites.net/Home.",
                    ErrorType.System));
            }

            return info;
        }

        private static Client PopulateClientObj(DataRow row)
        {
            return new Client
            {
                ClientID = Convert.ToInt32(row["ClientID"]),
                ClientName = row["ClientName"].ToString(),
                ClientAddress = row["ClientAddress"].ToString(),
                ClientPhone = row["ClientPhone"].ToString(),
                ClientEmail = row["ClientEmail"].ToString(),
                Enabled = Convert.ToBoolean(row["Enabled"])
            };
        }
        #endregion

        #region Products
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

        public Product GetProduct(int ProductID)
        {
            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@ProductID", SqlDbType.Int, 0, ProductID, ParameterDirection.Input)
            };

            DataTable dt = db.GetData("spGetProduct", parms);

            return PopulateProductObj(dt.Rows[0]);
        }

        public int CreateProduct(Product info)
        {
            var _productIDOutput = new ParmStruct("@NewProductID", SqlDbType.Int, 0, null, ParameterDirection.Output);

            List<ParmStruct> parms = new List<ParmStruct>
            {
                _productIDOutput,
                new ParmStruct("ProductCategory", SqlDbType.Int, 0, info.CategoryID, ParameterDirection.Input),
                new ParmStruct("ProductCode", SqlDbType.VarChar, 50, info.ProductCode, ParameterDirection.Input),
                new ParmStruct("ProductName", SqlDbType.VarChar, 50, info.ProductName, ParameterDirection.Input),
                new ParmStruct("MeasurementType", SqlDbType.Int, 0, info.MeasurementTypeID, ParameterDirection.Input),
                new ParmStruct("UnitID", SqlDbType.Int, 0, info.UnitID, ParameterDirection.Input),
                new ParmStruct("UnitQty", SqlDbType.Decimal, 0, info.UnitQty, ParameterDirection.Input),
                new ParmStruct("@BBD", SqlDbType.Int, 0, Convert.ToInt32(info.BBD), ParameterDirection.Input),
                new ParmStruct("@Tare", SqlDbType.Decimal, 0, Convert.ToDecimal(info.Tare), ParameterDirection.Input),
                new ParmStruct("@ProdMinWgt", SqlDbType.Decimal, 0, Convert.ToDecimal(info.ProdMinWgt), ParameterDirection.Input),
                new ParmStruct("@ProdMaxWgt", SqlDbType.Decimal, 0, Convert.ToDecimal(info.ProdMaxWgt), ParameterDirection.Input),
                new ParmStruct("@ProdTargetWgt", SqlDbType.Decimal, 0, Convert.ToDecimal(info.ProdTargetWgt), ParameterDirection.Input),
                new ParmStruct("GroupType", SqlDbType.VarChar, 10, info.GroupType, ParameterDirection.Input),
                new ParmStruct("Allergen", SqlDbType.VarChar, 75, info.Allergen, ParameterDirection.Input),
                new ParmStruct("UnitPerCase", SqlDbType.Decimal, 0, info.UnitPerCase, ParameterDirection.Input),
                new ParmStruct("ConversionRate", SqlDbType.Decimal, 0, info.UnitPerCase, ParameterDirection.Input),
                new ParmStruct("Vendor", SqlDbType.VarChar, 50, info.Vendor, ParameterDirection.Input),
                new ParmStruct("MezzaItemNumber", SqlDbType.VarChar, 50, info.MezzaItemNumber, ParameterDirection.Input),
                new ParmStruct("GTIN", SqlDbType.VarChar, 50, info.GTIN, ParameterDirection.Input),
                new ParmStruct("@Traceable", SqlDbType.Bit, 0, info.Traceable, ParameterDirection.Input),
                new ParmStruct("@NoHeaderOnLabel", SqlDbType.Bit, 0, info.NoHeaderOnLabel, ParameterDirection.Input),
                new ParmStruct("@TempMin", SqlDbType.Decimal, 0, info.TempMin, ParameterDirection.Input),
                new ParmStruct("@TempMax", SqlDbType.Decimal, 0, info.TempMax, ParameterDirection.Input),
                new ParmStruct("@CostPerUnit", SqlDbType.Decimal, 0, info.CostPerUnit, ParameterDirection.Input)
            };

            db.SendData("spCreateProduct", parms);

            return _productIDOutput.Value != DBNull.Value ? (int)_productIDOutput.Value : -1;
        }

        public bool LoadProdToScales()
        {

            return db.SendData("adv_LoadProductsToAllDevice") > 0;
        }
        

        public bool EditProduct(Product info)
        {
            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@ProductID", SqlDbType.Int, 0, info.ProductID, ParameterDirection.Input),
                new ParmStruct("ProductCategory", SqlDbType.Int, 0, info.CategoryID, ParameterDirection.Input),
                new ParmStruct("ProductCode", SqlDbType.VarChar, 50, info.ProductCode, ParameterDirection.Input),
                new ParmStruct("ProductName", SqlDbType.VarChar, 50, info.ProductName, ParameterDirection.Input),
                new ParmStruct("MeasurementType", SqlDbType.Int, 0, info.MeasurementTypeID, ParameterDirection.Input),
                new ParmStruct("UnitID", SqlDbType.Int, 0, info.UnitID, ParameterDirection.Input),
                new ParmStruct("UnitQty", SqlDbType.Decimal, 0, info.UnitQty, ParameterDirection.Input),
                new ParmStruct("@Enabled", SqlDbType.Int, 0, Convert.ToInt32(info.Enabled), ParameterDirection.Input),
                new ParmStruct("@BBD", SqlDbType.Int, 0, Convert.ToInt32(info.BBD), ParameterDirection.Input),
                new ParmStruct("@Tare", SqlDbType.Decimal, 0, Convert.ToDecimal(info.Tare), ParameterDirection.Input),
                new ParmStruct("@ProdMinWgt", SqlDbType.Decimal, 0, Convert.ToDecimal(info.ProdMinWgt), ParameterDirection.Input),
                new ParmStruct("@ProdMaxWgt", SqlDbType.Decimal, 0, Convert.ToDecimal(info.ProdMaxWgt), ParameterDirection.Input),
                new ParmStruct("@ProdTargetWgt", SqlDbType.Decimal, 0, Convert.ToDecimal(info.ProdTargetWgt), ParameterDirection.Input),
                new ParmStruct("GroupType", SqlDbType.VarChar, 10, info.GroupType, ParameterDirection.Input),
                new ParmStruct("Allergen", SqlDbType.VarChar, 75, info.Allergen, ParameterDirection.Input),
                new ParmStruct("UnitPerCase", SqlDbType.Decimal, 0, info.UnitPerCase, ParameterDirection.Input),
                new ParmStruct("ConversionRate", SqlDbType.Decimal, 0, info.ConversionRate, ParameterDirection.Input),
                new ParmStruct("Vendor", SqlDbType.VarChar, 50, info.Vendor, ParameterDirection.Input),
                new ParmStruct("MezzaItemNumber", SqlDbType.VarChar, 50, info.MezzaItemNumber, ParameterDirection.Input),
                new ParmStruct("GTIN", SqlDbType.VarChar, 50, info.GTIN, ParameterDirection.Input),
                new ParmStruct("@Traceable", SqlDbType.Bit, 0, info.Traceable, ParameterDirection.Input),
                new ParmStruct("@NoHeaderOnLabel", SqlDbType.Bit, 0, info.NoHeaderOnLabel, ParameterDirection.Input),
                new ParmStruct("@TempMin", SqlDbType.Decimal, 0, info.TempMin, ParameterDirection.Input),
                new ParmStruct("@TempMax", SqlDbType.Decimal, 0, info.TempMax, ParameterDirection.Input),
                new ParmStruct("@CostPerUnit", SqlDbType.Decimal, 0, info.CostPerUnit, ParameterDirection.Input)
            };

            return db.SendData("spEditProduct", parms) > 0;
        }

        public bool DeleteProduct(int productID, string username)
        {
            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@ProductID", SqlDbType.Int, 0, productID, ParameterDirection.Input),
                new ParmStruct("@Username", SqlDbType.VarChar, 50, username, ParameterDirection.Input)
            };

            return db.SendData("spDeleteProduct", parms) > 0;
        }

        public bool EnableDisableProduct(int productID, bool enableDisable)
        {
            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@ProductID", SqlDbType.Int, 0, productID, ParameterDirection.Input),
                new ParmStruct("@EnableDisable", SqlDbType.Bit, 0, enableDisable, ParameterDirection.Input)
            };

            return db.SendData("spEnableDisableProduct", parms) > 0;
        }

        private static Product PopulateProductObj(DataRow row)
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
                Tare = Convert.ToDecimal(row["Tare"]),
                ProdMinWgt = Convert.ToDecimal(row["ProdMinWgt"]),
                ProdMaxWgt = Convert.ToDecimal(row["ProdMaxWgt"]),
                ProdTargetWgt = Convert.ToDecimal(row["ProdTargetWgt"]),
                GroupType = row["GroupType"].ToString(),
                Allergen = row["Allergen"].ToString(),
                UnitPerCase = Convert.ToInt32(row["UnitPerCase"]),
                ConversionRate = Convert.ToDecimal(row["ConversionRate"]),
                Vendor = row["Vendor"].ToString(),
                MezzaItemNumber = row["MezzaItemNumber"].ToString(),
                GTIN = row["GTIN"].ToString(),
                Traceable = Convert.ToBoolean(row["Traceable"]),
                NoHeaderOnLabel = Convert.ToBoolean(row["NoHeaderOnLabel"]),
                TempMin = row["TempMin"] != DBNull.Value ? Convert.ToDecimal(row["TempMin"]) : (decimal?)null,
                TempMax = row["TempMax"] != DBNull.Value ? Convert.ToDecimal(row["TempMax"]) : (decimal?)null,
                CostPerUnit = Convert.ToDecimal(row["CostPerUnit"])
            };
        }
        #endregion

        #region Categorys
        public List<Category> GetCategorys()
        {
            List<Category> info = new List<Category>();

            DataTable dt = db.GetData("spGetCategorys");

            foreach (DataRow row in dt.Rows)
            {
                info.Add(PopulateCategoryObj(row));
            }

            return info;
        }

        public Category GetCategory(int CategoryID)
        {
            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@CategoryID", SqlDbType.Int, 0, CategoryID, ParameterDirection.Input)
            };

            DataTable dt = db.GetData("spGetCategory", parms);

            return PopulateCategoryObj(dt.Rows[0]);
        }

        public int CreateCategory(Category info)
        {
            var _categoryIDOutput = new ParmStruct("@NewCategoryID", SqlDbType.Int, 0, null, ParameterDirection.Output);

            List<ParmStruct> parms = new List<ParmStruct>
            {
                _categoryIDOutput,
                new ParmStruct("@ProductCategory", SqlDbType.VarChar, 50, info.ProductCategory, ParameterDirection.Input),
            };

            db.SendData("spCreateCategory", parms);

            return _categoryIDOutput.Value != DBNull.Value ? (int)_categoryIDOutput.Value : -1;
        }

        public bool EnableDisableCategory(int categoryID, bool enableDisable)
        {
            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@CategoryID", SqlDbType.Int, 0, categoryID, ParameterDirection.Input),
                new ParmStruct("@EnableDisable", SqlDbType.Bit, 0, enableDisable, ParameterDirection.Input)
            };

            return db.SendData("spEnableDisableCategory", parms) > 0;
        }

        public bool EditCategory(Category info)
        {
            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("ProductCategoryID", SqlDbType.Int, 0, info.ProductCategoryID, ParameterDirection.Input),
                new ParmStruct("ProductCategory", SqlDbType.VarChar, 50, info.ProductCategory, ParameterDirection.Input)
            };

            return db.SendData("spEditCategory", parms) > 0;
        }

        public bool DeleteCategory(int categoryID, string username)
        {
            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@CategoryID", SqlDbType.Int, 0, categoryID, ParameterDirection.Input),
                new ParmStruct("@Username", SqlDbType.VarChar, 50, username, ParameterDirection.Input)
            };

            return db.SendData("spDeleteCategory", parms) > 0;
        }

        private static Category PopulateCategoryObj(DataRow row)
        {
            return new Category
            {
                ProductCategoryID = Convert.ToInt32(row["ProductCategoryID"]),
                ProductCategory = row["ProductCategory"].ToString(),
                Enabled = Convert.ToBoolean(row["Enabled"]),
                ProductCount = Convert.ToInt32(row["ProductCount"])
            };
        }
        #endregion

        #region Grouping
        public List<Groups> GetGroups()
        {
            List<Groups> info = new List<Groups>();

            DataTable dt = db.GetData("spGetGroups");

            foreach (DataRow row in dt.Rows)
            {
                info.Add(PopulateGroupObj(row));
            }

            return info;
        }

        public List<Grouping> GetGroupings()
        {
            List<Grouping> info = new List<Grouping>();

            DataTable dt = db.GetData("spGetGroupings");

            foreach (DataRow row in dt.Rows)
            {
                info.Add(PopulateRowGrouping(row));
            }

            return info;
        }

        public Groups GetGroup(int groupID)
        {
            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@GroupID", SqlDbType.Int, 0, groupID, ParameterDirection.Input)
            };

            DataTable dt = db.GetData("spGetGroup", parms);

            if (dt.Rows.Count > 0)
            {
                return PopulateGroupObj(dt.Rows[0]);
            }

            return null;
        }
        
        public List<Groups> GetGroupsByProduct(int productID)
        {
            List<Groups> groups = new List<Groups>();

            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@ProductID", SqlDbType.Int, 0, productID, ParameterDirection.Input)
            };

            DataTable dt = db.GetData("spGetGroupsByProduct", parms);

            foreach (DataRow row in dt.Rows)
            {
                groups.Add(PopulateGroupObj(row));
            }

            return groups;
        }

        private static Groups PopulateGroupObj(DataRow row)
        {
            return new Groups
            {
                GroupID = Convert.ToInt32(row["GroupID"]),
                GroupName = row["GroupName"] == DBNull.Value ? "" : row["GroupName"].ToString()
                
            };
        }

        public bool CreateGroup(string groupName)
        {
            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@GroupName", SqlDbType.VarChar, 50, groupName, ParameterDirection.Input)
            };

            return db.SendData("spCreateGroup", parms) > 0;
        }

        public List<Grouping> GetGrouping(int groupID)
        {
            List<Grouping> info = new List<Grouping>();

            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@GroupID", SqlDbType.Int, 0, groupID, ParameterDirection.Input)
            };

            DataTable dt = db.GetData("spGetGrouping", parms);

            foreach (DataRow row in dt.Rows)
            {
                info.Add(PopulateGroupingObj(row));
            }

            return info;
        }

        public bool EditGrouping(int groupID, int productID, int value)
        {
            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@GroupID", SqlDbType.Int, 0, groupID, ParameterDirection.Input),
                new ParmStruct("@ProductID", SqlDbType.Int, 0, productID, ParameterDirection.Input),
                new ParmStruct("@Value", SqlDbType.Int, 0, value, ParameterDirection.Input)
            };

            return db.SendData("spEditGrouping", parms) > 0;

        }

        private static Grouping PopulateGroupingObj(DataRow row)
        {
            return new Grouping
            {
                GroupID = Convert.ToInt32(row["GroupID"]),
                GroupName = row["GroupName"].ToString(),
                ProdID = Convert.ToInt32(row["ProdID"]),
                ProdName= row["ProdName"].ToString(),
                InGroup = Convert.ToInt32(row["InGroup"])
            };
        }

        private static Grouping PopulateRowGrouping(DataRow row)
        {
            return new Grouping
            {
                GroupID = Convert.ToInt32(row["GroupID"]),
                ProdID = row["ProductID"] == DBNull.Value ? 0 : Convert.ToInt32(row["ProductID"])
                
            };
        }

        public bool IsProductInGroup(int productID, int groupID)
        {
            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@ProductID", SqlDbType.Int, 0, productID, ParameterDirection.Input),
                new ParmStruct("@GroupID", SqlDbType.Int, 0, groupID, ParameterDirection.Input)
            };

            return Convert.ToBoolean(db.GetValue("spIsProductInGroup", parms));
        }

        public bool AddRemoveFromGroup(int productID, int groupID, bool addRemove)
        {
            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@ProductID", SqlDbType.Int, 0, productID, ParameterDirection.Input),
                new ParmStruct("@GroupID", SqlDbType.Int, 0, groupID, ParameterDirection.Input),
                new ParmStruct("@AddRemove", SqlDbType.Bit, 0, addRemove, ParameterDirection.Input)
            };

            return db.SendData("spAddRemoveFromGroup", parms) > 0;
        }
        #endregion

    }
}
