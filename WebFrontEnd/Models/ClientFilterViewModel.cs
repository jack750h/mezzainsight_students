using Model;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace WebFrontEnd.Models
{
    public class ClientFilterViewModel
    {
        public Client DisplayClient { get; set; }
        public int? IDQuery { get; set; }
        public string NameQuery { get; set; }
        public string PhoneQuery { get; set; }
        public string AddressQuery { get; set; }
        public string EmailQuery { get; set; }
        public List<Client> Clients { get; set; } = new List<Client>();
    }
}