using Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebFrontEnd.Models
{
    public class ClientListVM
    {
        public Client DisplayClient { get; set; }
        public List<Client> Clients { get; set; }
    }
}