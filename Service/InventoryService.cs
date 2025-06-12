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

        public InventoryLocation InsertLocation(InventoryLocation info)
        {
            return repo.InsertLocation(info);
        }

        public bool DoesLocationIDExist(int locationID)
        {
            return repo.DoesLocationIDExist(locationID);
        }

        public bool UpdateLocation(InventoryLocation info)
        {
            return repo.UpdateLocation(info);
        }

        #region Validations
        public List<ValidationResult> ValidateInventoryLocation(InventoryLocation i)
        {
            var results = new List<ValidationResult>();
            var context = new ValidationContext(i);
            Validator.TryValidateObject(i, context, results, true);

            if (!string.IsNullOrWhiteSpace(i.LocationID.ToString()))
            {
                if (DoesLocationIDExist(i.LocationID.Value))
                {
                    results.Add(new ValidationResult("This Location ID is already taken. Please choose a different one.", new[] { nameof(i.LocationID) }));
                }
            }

            return results;
        }
        #endregion
    }
}
