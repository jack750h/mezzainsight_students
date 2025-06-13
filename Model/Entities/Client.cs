using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class Client : BaseEntity
    {
        [Display(Name = "Client ID")]
        public int ClientID { get; set; }

        [Display(Name = "Client Name")]
        [Required(ErrorMessage = "Please enter the Client Name.")]
        [StringLength(255, ErrorMessage = "The Client Name cannot exceed 50 characters.")] 
        public string ClientName { get; set; }

        [Display(Name = "Client Address")]
        public string ClientAddress { get; set; }

        [Display(Name = "Client Phone")]
        [RegularExpression(@"^\(\d{3}\) \d{3}-\d{4}$", ErrorMessage = "Enter a valid phone number in format (123) 456-7890.")]
        public string ClientPhone { get; set; }

        [Display(Name = "Client Email")]
        [EmailAddress(ErrorMessage = "Please enter a valid email address.")]
        public string ClientEmail { get; set; }

        public bool Enabled { get; set; }
    }
}