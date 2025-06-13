using Model;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.IO;
using System.Linq;
using System.Text;

namespace WebFrontEnd.Models
{
    public class LoginFilterViewModel
        {
        public Login DisplayAccount { get; set; }
        public int? IDQuery { get; set; }
        public string UserNameQuery { get; set; }
        public string FullNameQuery { get; set; }
        public int? AccessIDQuery { get; set; }
        public List<Login> Accounts { get; set; } = new List<Login>();
     }
}