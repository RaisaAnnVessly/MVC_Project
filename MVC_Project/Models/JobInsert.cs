using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace MVC_Project.Models
{
    public class JobInsert
    {
        public int job_id { set; get; }
        [Required(ErrorMessage ="enter Job title")]
        public string jtitle { set; get; }

        [Required(ErrorMessage = "enter Job type")]
        public string jtype { set; get; }

        public int c_id { set; get; }

        [Required(ErrorMessage ="Enter Required Skills")]
        public string skills { set; get; }

        [Required(ErrorMessage = "Enter Experience")]
        public string exp { set; get; }

        public string job_stat { set; get; }

        [DataType(DataType.Date)]
        public DateTime lst_date { set; get; }

        [Required(ErrorMessage = "Enter location")]
        public string loc { set; get; }

        [Required(ErrorMessage = "Enter Salary")]
        public int sal { set; get; }
        public string msg { set; get; }

    }
}