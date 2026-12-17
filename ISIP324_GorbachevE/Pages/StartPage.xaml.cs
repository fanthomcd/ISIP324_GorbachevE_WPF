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
    public partial class StartPage : Page
    {
        private bool isLoading;

        public StartPage()
        {
            InitializeComponent();
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            BackBTN.IsEnabled = NavigationService != null && NavigationService.CanGoBack;
            UpdateAuthUI();
            LoadFilters();
            LoadMasters();
        }

        private void UpdateAuthUI()
        {
            if (Core.IsAuthorized)
            {
                var role = Core.Context.Role.FirstOrDefault(r => r.Id == Core.CurrentUser.RoleId);
                UserInfoTB.Text = $"Вы вошли как: {Core.CurrentUser.FullName} ({role?.Name})";
                LoginBTN.Content = "Выйти";
                AccountBTN.Visibility = Visibility.Visible;

                if (Core.IsClient) AccountBTN.Content = "Аккаунт";
                else if (Core.IsMaster) AccountBTN.Content = "Мастер";
                else if (Core.IsManager) AccountBTN.Content = "Менеджер";
                else if (Core.IsAdmin) AccountBTN.Content = "Админ";
            }
            else
            {
                UserInfoTB.Text = "Гость";
                LoginBTN.Content = "Войти";
                AccountBTN.Visibility = Visibility.Collapsed;
            }
        }

        private void LoadFilters()
        {
            isLoading = true;
            var services = Core.Context.ServiceType.OrderBy(s => s.Name).ToList();
            services.Insert(0, new ServiceType { Id = 0, Name = "Все услуги" });
            ServiceTypeCB.ItemsSource = services;
            ServiceTypeCB.SelectedIndex = 0;

            var masters = Core.Context.User.Where(u => u.RoleId == 2 && !u.IsFrozen).OrderBy(u => u.FullName).ToList();
            masters.Insert(0, new User { Id = 0, FullName = "Все мастера" });
            MasterCB.ItemsSource = masters;
            MasterCB.SelectedIndex = 0;
            isLoading = false;
        }

        private void LoadMasters()
        {
            if (isLoading) return;

            int serviceId = (ServiceTypeCB.SelectedItem as ServiceType)?.Id ?? 0;
            int masterId = (MasterCB.SelectedItem as User)?.Id ?? 0;

            var query = Core.Context.User
                .Include(u => u.MasterService.Select(ms => ms.ServiceType))
                .Where(u => u.RoleId == 2 && !u.IsFrozen);

            if (masterId > 0)
                query = query.Where(m => m.Id == masterId);

            var masters = query.OrderBy(u => u.FullName).ToList();
            var result = new List<User>();

            foreach (var m in masters)
            {
                var mServices = m.MasterService.Select(ms => ms.ServiceType).OrderBy(s => s.Name).ToList();
                if (mServices.Count == 0) continue;
                if (serviceId > 0 && !mServices.Any(s => s.Id == serviceId)) continue;

                m.AvailableServices = mServices;
                m.SelectedService = serviceId > 0
                    ? mServices.FirstOrDefault(s => s.Id == serviceId)
                    : mServices.First();

                result.Add(m);
            }

            MastersLB.ItemsSource = result;
        }

        private void Filter_Changed(object sender, SelectionChangedEventArgs e)
        {
            LoadMasters();
        }

        private void ResetFilterBTN_Click(object sender, RoutedEventArgs e)
        {
            isLoading = true;
            ServiceTypeCB.SelectedIndex = 0;
            MasterCB.SelectedIndex = 0;
            isLoading = false;
            LoadMasters();
        }

        private void ShowAppointments_Click(object sender, RoutedEventArgs e)
        {
            var master = (sender as Button)?.DataContext as User;
            if (master == null || master.SelectedService == null)
            {
                MessageBox.Show("Выберите услугу у мастера.");
                return;
            }
            NavigationService.Navigate(new AppointmentsListPage(master.Id, master.SelectedService.Id));
        }

        private void LoginBTN_Click(object sender, RoutedEventArgs e)
        {
            if (Core.IsAuthorized)
            {
                Core.Logout();
                UpdateAuthUI();
            }
            else
            {
                NavigationService.Navigate(new LoginPage());
            }
        }

        private void AccountBTN_Click(object sender, RoutedEventArgs e)
        {
            if (!Core.IsAuthorized) return;

            if (Core.IsClient) NavigationService.Navigate(new AccountPage());
            else if (Core.IsMaster) NavigationService.Navigate(new MasterPage());
            else if (Core.IsManager) NavigationService.Navigate(new ManagerPage());
            else if (Core.IsAdmin) NavigationService.Navigate(new AdminPage());
        }

        private void ProductsBTN_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new ProductsPage());
        }

        private void BackBTN_Click(object sender, RoutedEventArgs e)
        {
            if (NavigationService != null && NavigationService.CanGoBack)
                NavigationService.GoBack();
        }
    }
}