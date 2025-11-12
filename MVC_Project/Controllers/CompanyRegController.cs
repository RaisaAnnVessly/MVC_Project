using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using MVC_Project.Models;

namespace MVC_Project.Controllers
{
    public class CompanyRegController : Controller
    {
        MVC_ProjEntities obj = new MVC_ProjEntities();
        // GET: CompanyReg
        public ActionResult Insertcompany_Pageload()
        {
            return View();
        }

        public ActionResult Insertcompany_click(CompanyInsert clsobj)
        {
            if(ModelState.IsValid)
            {
                var getmaxid = obj.sp_loginMaxId().FirstOrDefault();
                int mid = Convert.ToInt32(getmaxid);
                int regid = 0;
                if(mid==0)
                {
                    regid = 1;
                }
                else
                {
                    regid = mid + 1;
                }
                obj.sp_companyReg(regid, clsobj.name, clsobj.email, clsobj.addr, clsobj.phone, clsobj.website, clsobj.description);
                obj.sp_loginsert(regid, clsobj.uname, clsobj.pass, "company");
                clsobj.msg = "Inserted Successfully";
                return View("Insertcompany_Pageload", clsobj);
            }
            return View("Insertcompany_Pageload", clsobj);
        }
    }
}