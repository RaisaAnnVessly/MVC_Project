using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Data;
using System.Data.SqlClient;
using MVC_Project.Models;
using System.Configuration;

namespace MVC_Project.Controllers
{
    public class UserHomeController : Controller
    {
        MVC_ProjEntities obj = new MVC_ProjEntities();
        // GET: UserHome
        public ActionResult UserHome()
        {
            int uid = Convert.ToInt32(Session["uid"]);
            List<JobInsert> appliedjobs = new List<JobInsert>();
            using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["importdataconnection"].ConnectionString))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("sp_getAppliedJobs", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@userid", uid);
                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    JobInsert job = new JobInsert();
                    job.jtitle = dr["job_title"].ToString();
                    job.jtype = dr["job_type"].ToString();
                    job.c_id = Convert.ToInt32(dr["c_id"].ToString());
                    job.skills = dr["skills"].ToString();
                    job.exp = dr["experience"].ToString();
                    job.job_stat = dr["job_status"].ToString();
                    job.loc = dr["location"].ToString();
                    job.sal = Convert.ToInt32(dr["salary"].ToString());
                    appliedjobs.Add(job);
                }
                return View(appliedjobs);
            }
        }
     
    }
}
