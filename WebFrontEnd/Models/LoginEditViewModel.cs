using Model;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.IO;
using System.Linq;
using System.Text;

namespace WebFrontEnd.Models
{
    public class LoginEditViewModel: BaseEntity
        {
            [Display(Name = "User ID")]
            public int UserID { get; set; }

            [Required(ErrorMessage = "Please enter the Username.")]
            [StringLength(255, ErrorMessage = "The Username cannot exceed 50 characters.")]
            public string Username { get; set; }

            [Display(Name = "First Name")]
            [Required(ErrorMessage = "Please enter the First Name.")]
            [StringLength(255, ErrorMessage = "The First Name cannot exceed 100 characters.")]
            public string FirstName { get; set; }

            [Display(Name = "Last Name")]
            [Required(ErrorMessage = "Please enter the Last Name.")]
            [StringLength(255, ErrorMessage = "The Last Name cannot exceed 100 characters.")]
            public string LastName { get; set; }

            [Display(Name = "Full Name")]
            public string FullName { get; set; }

            [Display(Name = "Email Address")]
            [Required(ErrorMessage = "Please enter the Account Email.")]
            [EmailAddress(ErrorMessage = "Please enter a valid email address.")]
            public string EmailAddress { get; set; }

            public string Password { get; set; }

            [Display(Name = "Confirm Password")]
            [Compare("Password", ErrorMessage = "Password and Confirm Password must match.")]
            public string ConfirmPassword { get; set; }

            [Display(Name = "Access ID")]
            public int AccessID { get; set; }

            [Display(Name = "Access Level")]
            public string AccessName { get; set; }
            public DateTime? LastLoggedIn { get; set; }
            public string SecretKey { get; set; }
            public bool IsAuthEnabled { get; set; }
    }
    }