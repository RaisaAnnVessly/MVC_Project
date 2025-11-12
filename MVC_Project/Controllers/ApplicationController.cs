using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using MVC_Project.Models;
using System.Data;
using System.Data.SqlClient;
using System.Data.Entity.Core.Objects;
using System.IO;
using System.Configuration;

namespace MVC_Project.Controllers
{
    public class ApplicationController : Controller
    {
        MVC_ProjEntities obj = new MVC_ProjEntities();

        // GET: Application
        public ActionResult Application_load(int jid, int cid)
        {
            TempData["cid"] = cid;
            Session["jid"] = jid;
            int userid = Convert.ToInt32(Session["uid"]);
            int countapply = 0;

            using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["importdataconnection"].ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("sp_GetCountApp", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@uid", userid);
                cmd.Parameters.AddWithValue("@j_id",Session["jid"]);
                con.Open();
                object result = cmd.ExecuteScalar();
                if (result != null)
                {
                    countapply = Convert.ToInt32(result);
                }
                con.Close();
            }

            if (countapply == 1)
            {
                ViewBag.isapplied = countapply;
            }
            return View(getdata());
        }

        public ActionResult Application_click(HttpPostedFileBase file,Applicationcls clsobj)
        {
            if(ModelState.IsValid)
            {
                if(file.ContentLength>0)
                {
                    string fname = Path.GetFileName(file.FileName);
                    var s = Server.MapPath("~/Resume");
                    string pa = Path.Combine(s, fname);
                    file.SaveAs(pa);
                    //var fullpath = Path.Combine("~/Resume", fname);
                    clsobj.cv = fname;
                }
                DateTime currentDate = DateTime.Today;
                clsobj.app_date = currentDate;
                clsobj.uid = Convert.ToInt32(Session["uid"]);
                clsobj.cid = Convert.ToInt32(TempData["cid"]);
                int jobid = Convert.ToInt32(Session["jid"]);
                obj.sp_application(clsobj.uid, clsobj.cid, jobid, clsobj.cv, clsobj.app_date, "applied");
                clsobj.msg = "Applied Succesfully!";
                return View("Application_load", clsobj);
            }
            else
            {
                return View("Application_load", clsobj);
            }
        }
        private Applicationcls getdata()
        {
            using (var con = new SqlConnection(ConfigurationManager.ConnectionStrings["importdataconnection"].ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("sp_GetJobWithID",con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@jid", Session["jid"]);
                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                var joblist = new Applicationcls();
                while(dr.Read())
                {
                    var jobcls = new JobList();
                    jobcls.job_id = Convert.ToInt32(dr["job_id"].ToString());
                    jobcls.c_id = Convert.ToInt32(dr["c_id"].ToString());
                    jobcls.jtitle = dr["job_title"].ToString();
                    jobcls.jtype = dr["job_type"].ToString();
                    jobcls.skills = dr["skills"].ToString();
                    jobcls.experience = dr["experience"].ToString();
                    jobcls.job_status = dr["job_status"].ToString();
                    jobcls.last_date = Convert.ToDateTime(dr["last_date"].ToString());
                    jobcls.location = dr["location"].ToString();
                    jobcls.salary = Convert.ToInt32(dr["salary"].ToString());
                    joblist.selectjobdetails.Add(jobcls);
                }
                con.Close();
                return joblist;
            }
            
        }

    }
}