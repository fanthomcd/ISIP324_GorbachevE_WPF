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
                var role = Core.Context.Set<Role>().FirstOrDefault(r => r.Id == Core.CurrentUser.RoleId);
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
            var services = Core.Context.Set<ServiceType>().OrderBy(s => s.Name).ToList();
            services.Insert(0, new ServiceType { Id = 0, Name = "Все услуги" });
            ServiceTypeCB.ItemsSource = services;
            ServiceTypeCB.SelectedIndex = 0;

            var masters = Core.Context.Set<User>().Where(u => u.RoleId == 2 && !u.IsFrozen).OrderBy(u => u.FullName).ToList();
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

            var masters = Core.Context.Set<User>().Where(u => u.RoleId == 2 && !u.IsFrozen).OrderBy(u => u.FullName).ToList();
            var masterServices = Core.Context.Set<MasterService>().ToList();
            var allServices = Core.Context.Set<ServiceType>().ToList();

            if (masterId > 0)
                masters = masters.Where(m => m.Id == masterId).ToList();

            var cards = new List<MasterCardItem>();
            foreach (var m in masters)
            {
                var ids = masterServices.Where(ms => ms.UserId == m.Id).Select(ms => ms.ServiceTypeId).ToList();
                if (serviceId > 0 && !ids.Contains(serviceId)) continue;

                var mServices = allServices.Where(s => ids.Contains(s.Id)).OrderBy(s => s.Name).ToList();
                if (mServices.Count == 0) continue;

                ServiceType preselected = serviceId > 0
                    ? mServices.FirstOrDefault(s => s.Id == serviceId)
                    : mServices.First();

                cards.Add(new MasterCardItem
                {
                    Master = m,
                    Services = mServices,
                    SelectedService = preselected
                });
            }

            MastersLB.ItemsSource = cards;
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
            var card = (sender as Button)?.DataContext as MasterCardItem;
            if (card == null || card.SelectedService == null)
            {
                MessageBox.Show("Выберите услугу у мастера.");
                return;
            }
            NavigationService.Navigate(new AppointmentsListPage(card.Master.Id, card.SelectedService.Id));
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