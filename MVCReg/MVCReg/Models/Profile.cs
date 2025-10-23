using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace MVCReg.Models
{
    public class Profile
    {
        public int id { set; get; }

        public string name { set; get; }
        public int age { set; get; }
        public string address { set; get; }
        public string email { set; get; }
        public string Position { set; get; }
        public string photo { set; get; }
        public string msg { set; get; }
        public object sp_profile { get; internal set; }
        public List<Profile> profiles { get; set; }
    }
}