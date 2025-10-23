using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace MVCReg.Models
{
    public class position
    {
        public static object Position { get; internal set; }
        public int Id { get; set; }
        public string Name1 { get; set; }
    }
    public class checkbox
    {
        public string value { get; set; }
        public string text { get; set; }
        public bool IsChecked { get; set; }
    }
    public class insert
    {
        public int Id { get; set; }
        public string Name1 { get; set; }
        public List<checkbox> qual { get; set; }
        public string[] selectedqual { get; set; }

        [Required(ErrorMessage ="Enter the Name")]
        public string Name { get; set; }
        [Range(18,50,ErrorMessage ="Enter Valid Age")]
        public int Age { get; set; }
        [Required(ErrorMessage ="Enter the address")]
        public string Address { get; set; }
        [EmailAddress(ErrorMessage ="Enter Valid EmailAddress")]
        public string Email { get; set; }
        public string Photo { get; set; }
        public string Gender { get; set; }  
       // public string State { get; set; }
        public string Qualification { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
        [Compare("Password",ErrorMessage ="Password Mismatch")]
        public string CPassword { get; set; }
        public string msg { get; set; }
    }
}