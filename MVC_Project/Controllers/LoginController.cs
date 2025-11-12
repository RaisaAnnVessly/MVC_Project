using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using MVC_Project.Models;
namespace MVC_Project.Controllers
{
    public class LoginController : Controller
    {
        MVC_ProjEntities obj = new MVC_ProjEntities();
        // GET: Login
        public ActionResult Login_Pageload()
        {
            return View();
        }
        public ActionResult UserHome()
        {
            return View();
        }
        public ActionResult CompanyHome()
        {
            return View();
        }
        public ActionResult Login_Click(LoginCls clsobj)
        {
            if(ModelState.IsValid)
            {
                var val = obj.sp_loginCountId(clsobj.uname, clsobj.pass).First();
                if(val==1)
                {
                    var uid = obj.sp_getLogId(clsobj.uname, clsobj.pass).FirstOrDefault();
                    Session["uid"] = uid;

                    var usertype = obj.sp_loginType(clsobj.uname, clsobj.pass).FirstOrDefault();
                    if(usertype=="company")
                    {
                        return RedirectToAction("CompanyHome","CompanyHome");
                    }
                    else
                    {
                        return RedirectToAction("UserHome", "UserHome");
                    }
                }
                else
                {
                    ModelState.Clear();
                    clsobj.msg = "Invalid username and password";
                    return View("Login_Pageload", clsobj);
                }
            }
            else
            {
                ModelState.Clear();
                clsobj.msg = "Invalid login";
                return View("Login_Pageload",clsobj);
            }
        }
    }
}