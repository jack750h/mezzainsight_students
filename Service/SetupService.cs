using Model;
using Repository;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Types;

namespace Service
{
    public class SetupService
    {
        private readonly SetupRepo repo;

        public SetupService()
        {
            repo = new SetupRepo();
        }

        #region Suppliers
        public List<Supplier> GetSuppliers()
        {
            return repo.GetSuppliers();
        }

        public Supplier GetSupplier(int supplierID)
        {
            return repo.GetSupplier(supplierID);
        }

        public bool CreateSupplier(Supplier info)
        {
            return repo.CreateSupplier(info);
        }

        public bool EditSupplier(Supplier info)
        {
            return repo.EditSupplier(info);
        }
        #endregion

        #region Clients
        public List<Client> GetClients()
        {
            return repo.GetClients();
        }

        public Client GetClient(int ClientID)
        {
            return repo.GetClient(ClientID);
        }

        public bool CreateClient(Client info)
        {
            return repo.CreateClient(info);
        }

        public bool EditClient(Client info)
        {
            return repo.EditClient(info);
        }
        #endregion

        #region Products
        public List<Product> GetProducts()
        {
            return repo.GetProducts();
        }

        public bool LoadProdToScales()
        {
            return repo.LoadProdToScales();
        }

        public Product GetProduct(int ProductID)
        {
            return repo.GetProduct(ProductID);
        }

        public bool CreateProduct(Product info)
        {
            return repo.CreateProduct(info);
        }

        public bool EditProduct(Product info)
        {
            return repo.EditProduct(info);
        }
        #endregion

        #region Categorys
        public List<Category> GetCategorys()
        {
            return repo.GetCategorys();
        }

        public Category GetCategory(int CategoryID)
        {
            return repo.GetCategory(CategoryID);
        }

        public bool CreateCategory(Category info)
        {
            return repo.CreateCategory(info);
        }

        public bool EditCategory(Category info)
        {
            return repo.EditCategory(info);
        }

        public bool EnableDisableCategory(int categoryID, bool enableDisable)
        {
            return repo.EnableDisableCategory(categoryID, enableDisable);
        }
        #endregion

        #region Grouping

        public List<Groups> GetGroups()
        {
            return repo.GetGroups();
        }

        public Groups GetGroup(int groupID)
        {
            return repo.GetGroup(groupID);
        }

        public bool CreateGroup(Groups group)
        {
            return repo.CreateGroup(group);
        }

        public List<Grouping> GetGrouping(int groupID)
        {
            return repo.GetGrouping(groupID);
        }

        public bool EditGrouping(int groupID, int productID, int value)
        { 
            return repo.EditGrouping(groupID, productID, value);    
        }

        public bool IsProductInGroup(int productID, int groupID)
        {
            return repo.IsProductInGroup(productID, groupID);
        }

        public bool AddRemoveFromGroup(int productID, int groupID, bool addRemove)
        {
            return repo.AddRemoveFromGroup(productID, groupID, addRemove);
        }

        #endregion
    }
}
