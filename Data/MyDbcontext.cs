using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.SqlServer;
using WpfApp15.Models;
namespace WpfApp15.Data
{
    public  class MyDbcontext:DbContext
    {
        public DbSet<Cart> Cart { get; set; }
        public DbSet<CartItems> CartItems { get; set; } 
        public DbSet<My_User>User { get; set; }
        public DbSet<Products> Products { get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Data Source=COM166-LAB3\\SQLEXPRESS;Initial Catalog=OnlineStore;Integrated Security=True;Trust Server Certificate=True");
        }
    }
}
