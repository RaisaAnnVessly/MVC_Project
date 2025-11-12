using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace MVC_Project.Models
{
    public class CompanyInsert
    {
        [Required(ErrorMessage ="Enter the name")]
        public string name { set; get; }

        [EmailAddress(ErrorMessage = "Enter vaild email id")]
        public string email { get; set; }

        [Required(ErrorMessage = "Enter the address")]
        public string addr { get; set; }

        [RegularExpression(@"^(\d{10})$",ErrorMessage = "Enter valid phone number")]
        public string phone { get; set; }

        [Required(ErrorMessage = "Enter website")]
        public string website { set; get; }

        [Required(ErrorMessage = "Enter company description")]
        public string description { set; get; }

        [Required(ErrorMessage = "Enter username")]
        public string uname { get; set; }

        public string pass { get; set; }

        [Compare("pass",ErrorMessage = "Password mismatch")]
        public string cpassword { get; set; }

        public string msg { get; set; }
    }
}