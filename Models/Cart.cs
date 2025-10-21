using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WpfApp15.Models
{
    public  class Cart
    {
        [Key]
        public int Cart_ID { get; set; }    
        public int User_Id {  get; set; }
        [ForeignKey("UserId")]  
        public My_User? My_User { get; set; }    
    }
}
