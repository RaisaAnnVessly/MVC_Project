using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using MVC_Project.Models;
namespace MVC_Project.Controllers
{
    public class InsertDBController : Controller
    {
        MVC_ProjEntities obj = new MVC_ProjEntities();
        // GET: InsertDB
        public ActionResult Insert_Pageload()
        {
            //Checkboxlist
            UserInsert user = new UserInsert();
            user.MyFavouriteQual = getQualificationData();
            return View(user);
        }

        public List<ChechBoxListHelper> getQualificationData()
        {
            List<ChechBoxListHelper> sts = new List<ChechBoxListHelper>()
            {
                new ChechBoxListHelper { Value = "10th", Text = "10th", IsChecked = true },
                new ChechBoxListHelper { Value = "12th", Text = "12th", IsChecked = false },
                new ChechBoxListHelper { Value = "BCA", Text = "BCA", IsChecked = false },
                new ChechBoxListHelper { Value = "MCA", Text = "MCA", IsChecked = false },
            };
            return sts;
        }

        public ActionResult Insert_click(UserInsert clsobj, HttpPostedFileBase file, FormCollection form)
        {
            if (ModelState.IsValid)
            {
                if (file.ContentLength > 0)
                {
                    string fname = Path.GetFileName(file.FileName);
                    var s = Server.MapPath("~/PHS");
                    string pa = Path.Combine(s, fname);
                    file.SaveAs(pa);
                    //var fullpath = Path.Combine("~\\PHS", fname);
                    clsobj.photo = fname;//set
                }

                var quid = string.Join(",", clsobj.selectedQual);
                clsobj.qual = quid;
                clsobj.MyFavouriteQual = getQualificationData(); //get

                var getmaxid = obj.sp_loginMaxId().FirstOrDefault();
                int mid = Convert.ToInt32(getmaxid);
                int regid = 0;
                if (mid == 0)
                {
                    regid = 1;
                }
                else
                {
                    regid = mid + 1;
                }
                obj.sp_usrReg(regid, clsobj.uname, clsobj.age, clsobj.addr, clsobj.phone, clsobj.email, clsobj.gender, clsobj.qual, clsobj.exp, clsobj.skills, clsobj.photo);
                obj.sp_loginsert(regid, clsobj.username, clsobj.pass,"user");
                clsobj.msg = "Successfully inserted";
                return View("Insert_Pageload", clsobj);

            }
            else
            {
                clsobj.MyFavouriteQual = getQualificationData();
            }
            return View("Insert_Pageload", clsobj);

        }

    }
    
}