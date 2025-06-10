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
    public class InventoryService
    {
        private readonly InventoryRepo repo;

        public InventoryService()
        {
            repo = new InventoryRepo();
        }

        public string GetInventoryLocationName(int locationID)
        {
            return repo.GetInventoryLocationName(locationID);
        }

        public List<Inventory> GetInventory()
        {
            return repo.GetInventory();
        }

        public List<InventoryLocation> GetInventoryLocations()
        {
            return repo.GetInventoryLocations();
        }

        public InventoryLocation GetInventoryLocation(int locationID)
        {
            return repo.GetInventoryLocation(locationID);
        }

        public bool InsertLocation(InventoryLocation info)
        {
            return repo.InsertLocation(info);
        }

        public bool UpdateLocation(InventoryLocation info)
        {
            return repo.UpdateLocation(info);
        }
    }
}
