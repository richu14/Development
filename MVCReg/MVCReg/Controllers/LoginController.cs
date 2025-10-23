using System;
using System.Collections.Generic;
using System.Data.Entity.Core.Objects;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using MVCReg.Models;

namespace MVCReg.Controllers
{
    public class LoginController : Controller
    {
        MVCRegEntities1 obj = new MVCRegEntities1();
        // GET: Login
        public ActionResult Pageload()
        {
            return View();
        }
        public ActionResult login(Login objc)
        {
            if(ModelState.IsValid)
                {
                ObjectParameter op = new ObjectParameter("status", typeof(int));
                obj.sp_login(objc.Username, objc.Password, op);
                int val = Convert.ToInt32(op.Value);
                if(val==1)
                { Session["uname"] = objc.Username;
                    return RedirectToAction("Home");
                }
                else
                {
                    ModelState.Clear();
                    objc.msg = "Login Failed";
                    return View("Pageload", objc);
                }

            }
            return View("Pageload", objc);
        }
        public ActionResult Home()
        {
            return View();
        }
    }
}