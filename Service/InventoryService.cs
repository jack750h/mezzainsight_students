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

        public InventoryLocation UpdateLocation(InventoryLocation info)
        {
            if(ValidateUpdateInventoryLocation(info))
                return repo.UpdateLocation(info);

            return info;
        }

        #region Validations
        public List<ValidationResult> ValidateInventoryLocation(InventoryLocation i)
        {
            var results = new List<ValidationResult>();
            var context = new ValidationContext(i);
            Validator.TryValidateObject(i, context, results, true);

            if (i.LocationID > 0)
            {
                if (DoesLocationIDExist(i.LocationID))
                {
                    results.Add(new ValidationResult("This Location ID is already taken. Please choose a different one.", new[] { nameof(i.LocationID) }));
                }
            }

            return results;
        }

        public bool ValidateUpdateInventoryLocation(InventoryLocation i)
        {
            // Validate Entity
            List<ValidationResult> results = new List<ValidationResult>();
            Validator.TryValidateObject(i, new ValidationContext(i), results, true);

            foreach (ValidationResult e in results)
            {
                i.AddError(new ValidationError(e.ErrorMessage, ErrorType.Model));
            }

            return i.Errors.Count == 0;
        }

        //public List<ValidationResult> ValidateUpdateInventoryLocation(InventoryLocation i)
        //{
        //    List<ValidationResult> results = new List<ValidationResult>();
        //    Validator.TryValidateObject(i, new ValidationContext(i), results, true);

        //    if (i.LocationID > 0 && i.LocationID != i.StoredLocationID)
        //    {
        //        if (DoesLocationIDExist(i.LocationID))
        //        {
        //            results.Add(new ValidationResult("This Location ID is already taken. Please choose a different one.", new[] { nameof(i.LocationID) }));
        //        }
        //    }

        //    return results;
        //}
        #endregion
    }
}
