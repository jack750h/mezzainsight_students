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
    public class ReceivingService
    {
        private readonly ReceivingRepo repo;

        public ReceivingService()
        {
            repo = new ReceivingRepo();
        }

        public List<Pallet> GetReceivingByDates(DateTime? startDate, DateTime? endDate)
        {
            return repo.GetReceivingByDates(startDate, endDate);
        }
        public List<RecvRejects> GetReceivingRejectsByDates(DateTime? startDate, DateTime? endDate)
        {
            return repo.GetReceivingRejectsByDates(startDate, endDate);
        }
        
    }
}
