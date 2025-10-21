using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using WpfApp15.Data;
using WpfApp15.Models;

namespace WpfApp15
{
    /// <summary>
    /// Interaction logic for HomePage.xaml
    /// </summary>
    public partial class HomePage : Window
    {
        public HomePage(My_User my_User)
        {
            InitializeComponent();
            LoadData();
        }
        public void LoadData()
        {
            using (var db=new MyDbcontext())
            {
                var show_Products = db.Products.Select(t => t.Product_Name).ToList();
                cmb_product.ItemsSource = show_Products;
            }
                
        }
    }
}
