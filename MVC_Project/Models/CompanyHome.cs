using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace MVC_Project.Models
{
    public class CompanyHome
    {
            public string name { get; set; }
            public string email { get; set; }
            public string phone { get; set; }
            public string qualification { get; set; }
            public string experience { get; set; }
            public string skills { get; set; }
            public string profile_img { get; set; }
            public string cv { get; set; }
            public DateTime app_date { get; set; }
            public int job_id { get; set; }
            public string job_title { get; set; }
            public string job_status { get; set; }


    }
}