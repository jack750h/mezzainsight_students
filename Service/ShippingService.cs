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
    public class ShippingService
    {
        private readonly ShippingRepo repo;

        public ShippingService()
        {
            repo = new ShippingRepo();
        }




    }
}
