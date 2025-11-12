using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using MVC_Project.Models;

namespace MVC_Project.Controllers
{
    public class JobInsertController : Controller
    {
        MVC_ProjEntities obj = new MVC_ProjEntities();
        // GET: JobInsert
        public ActionResult Job_Pageload()
        {
            return View();
        }
        public ActionResult Job_Click(JobInsert clsobj)
        {
            if(ModelState.IsValid)
            {
                int cid = Convert.ToInt32(Session["uid"]);
                obj.sp_jobInsert(cid,clsobj.jtitle,clsobj.jtype, clsobj.skills, clsobj.exp, clsobj.job_stat, clsobj.lst_date, clsobj.loc, clsobj.sal);
                clsobj.msg = "Inserted successfully";
            }
            return View("Job_Pageload",clsobj);
        }
    }
}