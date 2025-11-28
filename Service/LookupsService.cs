using Model;
using Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service
{
    public class LookupsService
    {
        private readonly LookupsRepo repo;

        public LookupsService()
        {
            repo = new LookupsRepo();
        }

        public List<Supplier> GetSuppliers()
        {
            return repo.GetSuppliers();
        }

        public int GetSupplierEnabled(int supplierID)
        {
            return repo.GetSupplierEnabled(supplierID);
        }

        public List<Client> GetClients()
        {
            return repo.GetClients();
        }

        public List<Client> GetEnabledClients()
        {
            return repo.GetEnabledClients();
        }

        public List<Product> GetProducts()
        {
            return repo.GetProducts();
        }

        public List<Product> GetProducts4Orders()
        {
            return repo.GetProducts4Orders();
        }

        public List<Product> GetFinishedProducts()
        {
            return repo.GetFinishedProducts();
        }

        public List<MeasurementType> GetMeasurementTypes()
        {
            return repo.GetMeasurementTypes();
        }

        public List<ProductCategory> GetProductCategorys()
        {
            return repo.GetProductCategorys();
        }

        public List<Device> GetScaleDevices()
        {
            return repo.GetScaleDevices();
        }

        public List<Pallet> GetRawInventory()
        {
            return repo.GetRawInventory();
        }
        public List<Production> GetProducedInventory()
        {
            return repo.GetProducedInventory();
        }
        public List<ScannedOrderItem> GetOrdersWithScannedItems()
        {
            return repo.GetOrdersWithScannedItems();
        }
    }
}
