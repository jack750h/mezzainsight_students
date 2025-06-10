using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class Client
    {
        public int ClientID { get; set; }

        [Display(Name = "Name")]
        public string ClientName { get; set; }

        [Display(Name = "Address")]
        public string ClientAddress { get; set; }

        [Display(Name = "Phone #")]
        public string ClientPhone { get; set; }

        [Display(Name = "Email")]
        public string ClientEmail { get; set; }

        public bool Enabled { get; set; }
    }
}