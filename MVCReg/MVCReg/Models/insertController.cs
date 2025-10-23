using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using MVCReg.Models;
using MVCReg.Controllers;


namespace MVCReg.Models
{
    public class insertController : Controller
    {
        MVCRegEntities1 obj = new MVCRegEntities1();
        // GET: insert
        public ActionResult pageload()
        {
            List<position> stlist = new List<position>
            {
                new position{Id=1,Name1="Software Developer"},
                new position{Id=2,Name1="Software Tester"},
                new position{Id=3,Name1="Data Analyst"},
                new position{Id=4,Name1="Graphic Designer"},
                new position{Id=5,Name1="UI-UX Designer"},
                new position{Id=6,Name1="Project Manager"},
                new position{Id=7,Name1="Database Amainistrator"}

            };
            ViewBag.selstates = new SelectList(stlist, "Id", "Name1");
            insert user = new insert();
            user.qual = getQualificationData();
            return View(user);
        }
        public List<checkbox>getQualificationData()
        {
            List<checkbox> qual = new List<checkbox>()
            {
                new checkbox{value="SSLC",text="SSLC",IsChecked=true},
                new checkbox{value="Plus Two",text="Plus Two",IsChecked=false},
                 new checkbox{value="BCA",text="BCA",IsChecked=false},
                  new checkbox{value="Btech",text="BTech",IsChecked=false},
                   new checkbox{value="BSc",text="BSc",IsChecked=false},
                    new checkbox{value="MCA",text="MCA",IsChecked=false},
                     new checkbox{value="MSc",text="MSc",IsChecked=false},
            };
            return qual;
        }




        public ActionResult Insert_click(insert cobj , HttpPostedFileBase file , FormCollection form)
    {
            if (ModelState.IsValid)
            
            {
                if (file.ContentLength > 0)
                {
                    string f = Path.GetFileName(file.FileName);
                    var s = Server.MapPath("~/Photo");
                    string pa = Path.Combine(s, f);
                    file.SaveAs(pa);
                    var fp = Path.Combine("~\\Photo", f);
                    cobj.Photo = fp;
                }
                List<position> stlist = new List<position>
            {
                new position{Id=1,Name1="Software Developer"},
                new position{Id=2,Name1="Software Tester"},
                new position{Id=3,Name1="Data Analyst"},
                new position{Id=4,Name1="Graphic Designer"},
                new position{Id=5,Name1="UI-UX Designer"},
                new position{Id=6,Name1="ProjetManager"},
                new position{Id=7,Name1="Database Administrator"}

            };
                int selectedId = Convert.ToInt32(form["selstates"]);
                position selectedItem = stlist.FirstOrDefault(c => c.Id == selectedId);
                cobj.Id = selectedItem.Id;
                cobj.Name1 = selectedItem.Name1;
                ViewBag.selstates = new SelectList(stlist, "Id", "Name1");

                var quid = string.Join(",", cobj.selectedqual);
                cobj.Qualification = quid;
                cobj.qual = getQualificationData();

                obj.sp_insert(cobj.Name, cobj.Age, cobj.Address, cobj.Email, cobj.Photo, cobj.Gender, cobj.Name1, cobj.Qualification, cobj.Username, cobj.Password);
                cobj.msg = "Inserted Succesfully";
                return View("pageload", cobj);

            }
            else
            {
                List<position> stlist = new List<position>
            {
                new position{Id=1,Name1="Kerala"},
                new position{Id=2,Name1="Tamilnadu"},
                new position{Id=3,Name1="Karnataka"},
                new position{Id=4,Name1="Goa"},
                new position{Id=5,Name1="Mumbai"},
                new position{Id=6,Name1="Delhi"},
                new position{Id=7,Name1="Kolkata"}

            };
                ViewBag.selstates = new SelectList(stlist, "Id", "Name1");
                cobj.qual = getQualificationData();

            }
            return View("pageload", cobj);

            }
        
    }

    }
