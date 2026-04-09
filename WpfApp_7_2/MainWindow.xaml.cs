using System.IO;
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

namespace WpfApp_7_2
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
            //Window1 window1 = new Window1();
            ////window1.Show();
            ////this.Close();

            //window1.ShowDialog();

            string login = tb1.Text;
            string password = tb2.Text;

            login = login.Trim();
            password = password.Trim();

            string logPas = login + " " + password;

            string dataPath = @"D:\ProjectsCsharp\C#2026_mobile\WpfApp_7_2\WpfApp_7_2\Users.txt";

            string[] content = File.ReadAllLines(dataPath); ;

            bool userExist = false;
            foreach (string line in content)
            {
                string[] parts = line.Split(' ');
                if (parts.Length >= 1 && parts[0] == login)
                {
                    userExist = true;
                    break;
                }
            }

            if (userExist)
            {
                lb1.Content = "User with this login already exist!";
            }
            else
            {
                File.AppendAllText(dataPath, $"\n{logPas}");
                lb1.Content = login + " succes registration!";
            }

        }

        private void btn2_Click(object sender, RoutedEventArgs e)
        {
            string login = tb1.Text;
            string password = tb2.Text;

            login = login.Trim();
            password = password.Trim();

            string logPas = login + " " + password;

            string dataPath = @"D:\ProjectsCsharp\C#2026_mobile\WpfApp_7_2\WpfApp_7_2\Users.txt";

            string[] content = File.ReadAllLines(dataPath);

            bool CorrectLogin = false;
            foreach (string line in content)
            {
                string[] parts = line.Split(' ');
                if (parts.Length >= 2)
                {
                    string trueLogin = parts[0];
                    string truePassword = parts[1];

                    if (trueLogin == login && truePassword == password)
                    {
                        CorrectLogin = true;
                        break;
                    }
                }
            }

            if (CorrectLogin)
            {
                Window1 window1 = new Window1();

                window1.Show();

                this.Close();
            }
            else
            {
                lb1.Content = "login or password is wrong!";
            }
        }

    }
}