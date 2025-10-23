using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using MVCReg.Models;

namespace MVCReg.Controllers
{
    public class ProfileController : Controller
    {
        MVCRegEntities1 obj = new MVCRegEntities1();
        // GET: Profile
        public ActionResult pageload()
        {
            var data = obj.sp_profile(Session["uname"].ToString()).FirstOrDefault();
            return View(new Profile
            {
                name = data.Name,
                age = data.Age,
                Position = data.Position,
                address = data.Address,
                email = data.Email,
                photo = data.Photo
            }
            );
        }
        public ActionResult pchange(Profile cobj)
        {

            obj.sp_update(Session["uname"].ToString(), cobj.age, cobj.address);
            var data = obj.sp_profile(Session["uname"].ToString()).FirstOrDefault();
            return View("pageload", new Profile
            {
                name = data.Name,
                age = data.Age,

                address = data.Address,
                email = data.Email,
                photo = data.Photo
            }
            );

        }

        public ActionResult Delete(int id)
        {
            obj.sp_delete(id);
            Session.Clear();
            return RedirectToAction("Home");
        }
       
       

        
    } }
    




       
    


        
