using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace MVC_Project.Models
{
    public class Applicationcls
    {
        public int uid { set; get; }
        public int cid { set; get; }
        public int job_id { set; get; }
        public string cv { set; get; }
        public DateTime app_date { set; get; }
        public string app_status { set; get; }
        public string msg { set; get; }
        public List<JobList> selectjobdetails { get; set; } = new List<JobList>();
    }
}