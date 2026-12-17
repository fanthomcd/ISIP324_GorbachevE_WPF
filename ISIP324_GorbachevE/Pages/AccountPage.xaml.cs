using ISIP324_GorbachevE.Models;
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
using System.Data.Entity;

namespace ISIP324_GorbachevE.Pages
{
    public partial class AccountPage : Page
    {
        public AccountPage()
        {
            InitializeComponent();
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            if (!Core.IsClient)
            {
                MessageBox.Show("Страница аккаунта доступна только для клиента.");
                if (NavigationService != null && NavigationService.CanGoBack)
                    NavigationService.GoBack();
                return;
            }

            HeaderTB.Text = $"Аккаунт: {Core.CurrentUser.FullName}";
            int userId = Core.CurrentUser.Id;

            AppointmentsDG.ItemsSource = Core.Context.Appointment
                .Include(a => a.ServiceType)
                .Include(a => a.PaymentMethod)
                .Include(a => a.AppointmentStatus)
                .Include(a => a.User)
                .Include(a => a.User1)
                .Where(a => a.ClientUserId == userId)
                .OrderByDescending(a => a.AppointmentDateTime)
                .ToList();

            OrdersDG.ItemsSource = Core.Context.Order
                .Include(o => o.PaymentMethod)
                .Include(o => o.OrderStatus)
                .Include(o => o.OrderProduct.Select(op => op.Product))
                .Where(o => o.UserId == userId)
                .OrderByDescending(o => o.CreatedAt)
                .ToList();
        }

        private void BackBTN_Click(object sender, RoutedEventArgs e)
        {
            if (NavigationService != null && NavigationService.CanGoBack)
                NavigationService.GoBack();
        }
    }
}