using Model;
using Repository;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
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

        public bool LoadSupplierToScales()
        {
            return repo.LoadSupplierToScales();
        }

        public Supplier GetSupplier(int supplierID)
        {
            return repo.GetSupplier(supplierID);
        }

        public Supplier CreateSupplier(Supplier info)
        {
            if (ValidateSupplier(info))
                return repo.CreateSupplier(info);

            return info;
        }

        public Supplier EditSupplier(Supplier info)
        {
            if (ValidateSupplier(info))
                return repo.EditSupplier(info);

            return info;
        }

        public bool EnableDisableSupplier(int supplierID, bool enableDisable)
        {
            return repo.EnableDisableSupplier(supplierID, enableDisable);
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

        public Client CreateClient(Client info)
        {
            if (ValidateClient(info))
                return repo.CreateClient(info);

            return info;
        }

        public Client EditClient(Client info)
        {
            if (ValidateClient(info))
                return repo.EditClient(info);

            return info;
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

        public int CreateProduct(Product info)
        {
            return repo.CreateProduct(info);
        }

        public bool EditProduct(Product info)
        {
            return repo.EditProduct(info);
        }

        public bool DeleteProduct(int productID, string username)
        {
            return repo.DeleteProduct(productID, username);
        }

        public bool EnableDisableProduct(int productID, bool enableDisable)
        {
            return repo.EnableDisableProduct(productID, enableDisable);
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

        public int CreateCategory(Category info)
        {
            return repo.CreateCategory(info);
        }

        public bool EditCategory(Category info)
        {
            return repo.EditCategory(info);
        }

        public bool DeleteCategory(int categoryID, string username)
        {
            return repo.DeleteCategory(categoryID, username);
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

        public List<Groups> GetGroupsByProduct(int productID)
        {
            return repo.GetGroupsByProduct(productID);
        }

        //public bool CreateGroup(Groups group)
        //{
        //    return repo.CreateGroup(group);
        //}

        public bool CreateGroup(string groupName)
        {
            return repo.CreateGroup(groupName);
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

        #region Validations
        public bool ValidateSupplier(Supplier supplier)
        {
            // Validate Entity
            List<ValidationResult> results = new List<ValidationResult>();
            Validator.TryValidateObject(supplier, new ValidationContext(supplier), results, true);

            foreach (ValidationResult e in results)
            {
                if (string.IsNullOrEmpty(supplier.SupplierEmail) &&
                    e.MemberNames.Contains(nameof(Supplier.SupplierEmail)))
                    continue;

                supplier.AddError(new ValidationError(e.ErrorMessage, ErrorType.Model));
            }

            return supplier.Errors.Count == 0;
        }

        public bool ValidateClient(Client client)
        {
            // Validate Entity
            List<ValidationResult> results = new List<ValidationResult>();
            Validator.TryValidateObject(client, new ValidationContext(client), results, true);

            foreach (ValidationResult e in results)
            {
                if (string.IsNullOrEmpty(client.ClientEmail) &&
                    e.MemberNames.Contains(nameof(Client.ClientEmail)))
                    continue;

                client.AddError(new ValidationError(e.ErrorMessage, ErrorType.Model));
            }

            return client.Errors.Count == 0;
        }
        #endregion
    }
}
