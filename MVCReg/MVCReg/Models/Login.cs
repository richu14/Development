using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace MVCReg.Models
{
    public class Login
    {
        [Required(ErrorMessage ="Enter the Username")]
        public string Username { set; get; }
        [Required(ErrorMessage ="Enter the Password")]
        public string Password { set; get; }
        public string msg { set; get; }

    }
}