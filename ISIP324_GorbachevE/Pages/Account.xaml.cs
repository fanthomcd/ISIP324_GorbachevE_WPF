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
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace ISIP324_GorbachevE.Pages
{
    /// <summary>
    /// Логика взаимодействия для Account.xaml
    /// </summary>
    public partial class Account : Page
    {
        public Account()
        {
            InitializeComponent();
            TLB.ItemsSource = Core.Context.Ticket.Where(t => t.UserId == Core.CurrentUser.Id).ToList();
            NameTB.Text = Core.CurrentUser.FullName;
            LoginTB.Text = Core.CurrentUser.Login;
            PasswordTB.Text = Core.CurrentUser.PasswordHash;
        }

        private void BackBTN_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }
        private void LogoutBTN_Click(object sender, RoutedEventArgs e)
        {
            Core.CurrentUser = null; 
            if (Application.Current.MainWindow is MainWindow mainWin)
            {
                mainWin.LoginBTN.Content = "Login";
            }
            NavigationService.GoBack();
        }
    }
}
