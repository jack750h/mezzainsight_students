using DAL;
using Model;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Types;

namespace Repository
{
    public class ShippingRepo
    {
        private readonly DataAccess db;

        public ShippingRepo()
        {
            db = new DataAccess();
        }


    }
}
