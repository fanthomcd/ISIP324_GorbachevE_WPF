using ISIP324_GorbachevE.Pages;
using ISIP324_GorbachevE.Windows;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace ISIP324_GorbachevE
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>

    public partial class MainWindow : Window
    {
        User user = null;
        public MainWindow()
        {
            InitializeComponent();
        }

        private void LoginBTN_Click(object sender, RoutedEventArgs e)
        {
            LoginWindow lw = new LoginWindow();

            if (user == null)
            {
                if (lw.ShowDialog() == true)
                {
                    if (lw.userLogin != null)
                    {
                        user = Core.Context.User.ToList().FirstOrDefault(u => u.Login == lw.userLogin);
                        LoginBTN.Content = $"{lw.userLogin}. Выйти?";
                    }
                }
            } else
            {
                user = null;
                LoginBTN.Content = "Login";
                MessageBox.Show("Вышли(((", "Блин(((", MessageBoxButton.OK, MessageBoxImage.Hand);
            }
        }

        
    }
}
