using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace MVC_Project.Models
{
    public class ChechBoxListHelper
    {
        public string Value { get; set; }
        public string Text { get; set; }
        public bool IsChecked { get; set; }
    }
    public class UserInsert
    {
        public List<ChechBoxListHelper> MyFavouriteQual { get; set; }
        public string[] selectedQual { get; set; }

        [Required(ErrorMessage ="Enter name")]
        public string uname { set; get; }

        [Range(18,50,ErrorMessage = "Enter age")]
        public int age { set; get; }

        [Required(ErrorMessage = "Enter address")]
        public string addr { set; get; }

        [RegularExpression(@"^(\d{10})$", ErrorMessage = "Enter valid phone number")]
        public string phone { set; get; }

        [EmailAddress(ErrorMessage = "Enter valid email id")]
        public string email { set; get; }

        [Required(ErrorMessage = "Select gender")]
        public string gender { set; get; }

        public string qual { get; set; }

        [Required(ErrorMessage = "Provide working years of experience")]
        public string exp { set; get; }

        [Required(ErrorMessage = "Enter skills")]
        public string skills { set; get; }

        public string photo { get; set; }

        [Required(ErrorMessage = "Enter username")]
        public string username { get; set; }

        public string pass { get; set; }

        [Compare("pass", ErrorMessage = "Password mismatch")]
        public string cpassword { get; set; }

        public string msg { set; get; }

    }
}