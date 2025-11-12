using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace MVC_Project.Models
{
    public class Jobsearch
    {
        public Jobsearch()
        {
            selectjob = new List<JobList>();
            insertse = new JobList();
        }
        public JobList insertse { set; get; }
        public List<JobList> selectjob { set; get; }

    }
    public class JobList
    {
        public int job_id { get; set; }
        public int c_id { get; set; }
        public string jtitle { get; set; }
        public string jtype { get; set; }

        public string skills { get; set; }
        public string experience { get; set; }
        public string job_status { get; set; }
        public System.DateTime last_date { get; set; }
        public string location { get; set; }
        public int salary { get; set; }
    }
}