using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WpfApp15.Models
{
    public class CartItems
    {
        [Key]
        public int CartItems_ID { get; set; }
        public int Cart_Id {  get; set; }
        [ForeignKey("Cart_Id")]
        public Cart? _cart { get; set; }
        public int Product_Id { get; set; }
        [ForeignKey("Product_Id")]
        public Products ?Products { get; set; }  
    }
}
