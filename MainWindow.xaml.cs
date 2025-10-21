using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using WpfApp15.Data;

namespace WpfApp15
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(txt_name.Text) || string.IsNullOrEmpty(txt_pass.Password))

            {
                MessageBox.Show("Please User Name And Pssword Must Be Compelete!");
                return;
            }
            if(!txt_pass.Password.Trim().All(char.IsDigit))
            {
                MessageBox.Show("Password Must Be Number");
                return; 
            }
            using (var db = new MyDbcontext())
            {
                var Check_User = db.User.FirstOrDefault(t => t.User_name == txt_name.Text && t.User_Password == int.Parse(txt_pass.Password));
                if(Check_User==null)
                {
                    MessageBox.Show("User not Found !");
                    return;
                }
                HomePage homePage  =new HomePage();
                homePage.Show()

            }


        }
    }
}