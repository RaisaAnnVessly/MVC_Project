using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using MVC_Project.Models;
using System.Data.SqlClient;
using System.Configuration;
using System.Data;

namespace MVC_Project.Controllers
{
    public class JobDisplayController : Controller
    {
        MVC_ProjEntities obj = new MVC_ProjEntities();
        // GET: JobDisplay
        public ActionResult Job_Display()
        {
            return View(GetJobList());
        }
        public Jobsearch GetJobList()
        {
            var joblists = new Jobsearch(); // Jobsearch object
            var jobs = obj.sp_listJobs().ToList();// Call stored procedure

            foreach (var j in jobs)
            {
                var jobobj = new JobList
                {
                    job_id = j.job_id,
                    c_id = j.c_id,
                    jtitle = j.job_title,
                    jtype = j.job_type,
                    skills = j.skills,
                    experience = j.experience,
                    job_status = j.job_status,
                    last_date = j.last_date,
                    location = j.location,
                    salary = j.salary
                };

                joblists.selectjob.Add(jobobj);
            }
            return joblists;
        }

        public ActionResult searchjob_click(Jobsearch clsobj)
        {
            string qry = "";
            if (!string.IsNullOrWhiteSpace(clsobj.insertse.jtype))
            {
                qry += "and job_type like '%" + clsobj.insertse.jtype + "%'";
            }
            if (!string.IsNullOrWhiteSpace(clsobj.insertse.experience))
            {
                qry+="and experience like '%"+clsobj.insertse.experience+"%'";
            }
            if (!string.IsNullOrWhiteSpace(clsobj.insertse.skills))
            {
                qry += "and skills like '%" + clsobj.insertse.skills + "%'";
            }
            if (!string.IsNullOrWhiteSpace(clsobj.insertse.location))
            {
                qry += "and location like '%" + clsobj.insertse.location + "%'";
            }
            return View("Job_Display", getdata(clsobj,qry));
        }

        private Jobsearch getdata(Jobsearch clsobj,string qry)
        {
            using (var con = new SqlConnection(ConfigurationManager.ConnectionStrings["importdataconnection"].ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("sp_Jobsearches", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@qry", qry);
                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                var joblist = new Jobsearch();
                while(dr.Read())
                {
                    var jobcls = new JobList();
                    jobcls.job_id = Convert.ToInt32(dr["job_id"].ToString());
                    jobcls.c_id = Convert.ToInt32(dr["c_id"].ToString());
                    jobcls.jtitle = dr["job_title"].ToString();
                    jobcls.jtype = dr["job_type"].ToString();
                    jobcls.skills= dr["skills"].ToString();
                    jobcls.experience= dr["experience"].ToString();
                    jobcls.job_status= dr["job_status"].ToString();
                    jobcls.last_date= Convert.ToDateTime(dr["last_date"].ToString());
                    jobcls.location= dr["location"].ToString();
                    jobcls.salary= Convert.ToInt32(dr["salary"].ToString());

                    joblist.selectjob.Add(jobcls);

                }
                con.Close();
                return joblist;
            }
            
        }


    }
}