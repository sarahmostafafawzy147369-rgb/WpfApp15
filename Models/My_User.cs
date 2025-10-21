using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WpfApp15.Models
{
    public  class My_User
    {
        [Key]
        public int User_ID { get; set; }    
        public string ?User_name { get; set; }   
        public int ?User_Password { get; set; }  
        public string? User_Email { get; set; }
        public string? User_Role { get; set; }   
    }
}
