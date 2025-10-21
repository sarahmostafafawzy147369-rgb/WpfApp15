using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WpfApp15.Models
{
    public class Products
    {
        [Key]
        public int Produc_ID { get; set; }
        public string Product_Name { get; set; }
        public string Product_Description { get; set; }
        public int Product_Price { get; set; }
        public int Product_Amount { get; set; } 
    }
}
