using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using MVC_Project.Models;
using System.Data;
using System.Data.SqlClient;
using System.Configuration; 
namespace MVC_Project.Controllers
{
    public class CompanyHomeController : Controller
    {
        MVC_ProjEntities obj = new MVC_ProjEntities();
        // GET: CompanyView
        public ActionResult CompanyHome()
        {
            int cid = Convert.ToInt32(Session["uid"]);
            List<CompanyHome> applications = new List<CompanyHome>();

            using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["importdataconnection"].ConnectionString))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("sp_ApplicationInCompanyHome", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@c_id", cid);
                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    CompanyHome app = new CompanyHome
                    {
                        job_id=(Convert.ToInt32(dr["job_id"].ToString())),
                        name = dr["name"].ToString(),
                        email = dr["email"].ToString(),
                        phone = dr["phone"].ToString(),
                        qualification = dr["qualification"].ToString(),
                        experience = dr["experience"].ToString(),
                        skills = dr["skills"].ToString(),
                        profile_img = dr["profile_img"].ToString(),
                        cv = dr["cv"].ToString(),
                        app_date = Convert.ToDateTime(dr["app_date"]),
                        job_title = dr["job_title"].ToString(),
                        job_status = dr["job_status"].ToString()
                    };
                    applications.Add(app);
                }
            }

            return View(applications);
        }
    }
}