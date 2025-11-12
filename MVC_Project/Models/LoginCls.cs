using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace MVC_Project.Models
{
    public class LoginCls
    {
        [Required(ErrorMessage = "Enter username")]
        public string uname { set; get; }
        [Required(ErrorMessage = "Enter password")]
        public string pass { set; get; }
        public string msg { set; get; }

       
    }
}