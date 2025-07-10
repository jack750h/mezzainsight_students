using Model;
using Model.Entities;
using Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service
{
    public class ConsumptionService
    {
        private readonly ConsumptionRepo repo;

        public ConsumptionService()
        {
            repo = new ConsumptionRepo();
        }

        public List<Consumption> GetConsumptionByDates(DateTime? startDate, DateTime? endDate)
        {
            return repo.GetConsumptionByDates(startDate, endDate);
        }

        public List<Goods> GetDGMByBatch(int batchNumber)
        {
            return repo.GetDGMByBatch(batchNumber);
        }
    }
}
