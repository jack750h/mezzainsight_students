using Model;
using Model.Entities;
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
    public class ProductionService
    {
        private readonly ProductionRepo repo;

        public ProductionService()
        {
            repo = new ProductionRepo();
        }

        #region Production
        public List<Production> GetProductionByDates(DateTime? startDate, DateTime? endDate)
        {
            return repo.GetProductionByDates(startDate, endDate);
        }
        
        public List<Production> GetProductionByRoomAndDates(DateTime? startDate, DateTime? endDate, int deviceID)
        {
            return repo.GetProductionByRoomAndDates(startDate, endDate, deviceID);
        }

        public List<ProductionDelta> GetProductionDeltaReport(int productID, DateTime? startDate, DateTime? endDate)
        {
            return repo.GetProductionDeltaReport(productID, startDate, endDate);
        }
        #endregion

        public bool DeleteRecord(string id)
        {
            return repo.DeleteRecord(id);
        }



        #region Device
        public List<Device> GetProductionDevices()
        {
            return repo.GetProductionDevices();
        }

        #endregion
    }
}
