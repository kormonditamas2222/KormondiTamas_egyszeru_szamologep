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

namespace egyszeru_szamologep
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

        private void btn_be_Click(object sender, RoutedEventArgs e)
        {
            string nev = tb_be.Text;
            string[] reszek = nev.Split(" ");
            int elso = int.Parse(reszek[0]);
            int masodik = int.Parse(reszek[2]);
            string operathor = reszek[1];

            if (operathor == "+")
            {
                lb_ki.Content = elso + masodik;
            }
            else if (operathor == "-")
            {
                lb_ki.Content = elso - masodik;
            }
            else if (operathor == "*")
            {
                lb_ki.Content = elso * masodik;
            }
            else if (operathor == "/")
            {
                if (masodik != 0)
                {
                    lb_ki.Content = elso / masodik;
                }
                else
                {
                    lb_ki.Content = "Nullával való osztás nem szabad!";
                }
            }
            else
            {
                lb_ki.Content = "Hibás bevitel";
            }
        }

        private void btn_c_Click(object sender, RoutedEventArgs e)
        {
            tb_be.Text = "";
            lb_ki.Content = "";
        }
    }
}