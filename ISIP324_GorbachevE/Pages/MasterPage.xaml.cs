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
    public partial class MasterPage : Page
    {
        private List<ServiceType> allServices = new List<ServiceType>();

        public MasterPage()
        {
            InitializeComponent();
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            if (!Core.IsMaster)
            {
                MessageBox.Show("Доступно только для мастера.");
                if (NavigationService != null && NavigationService.CanGoBack)
                    NavigationService.GoBack();
                return;
            }

            HeaderTB.Text = $"Мастер: {Core.CurrentUser.FullName}";
            LoadData();
        }

        private void LoadData()
        {
            int masterId = Core.CurrentUser.Id;

            AppointmentsLB.SelectedItem = null;
            AppointmentsLB.ItemsSource = Core.Context.Appointment
                .Include(a => a.ServiceType)
                .Include(a => a.AppointmentStatus)
                .Where(a => a.MasterUserId == masterId)
                .OrderBy(a => a.AppointmentDateTime)
                .ToList();

            allServices = Core.Context.ServiceType.OrderBy(s => s.Name).ToList();
            var myServiceIds = Core.Context.MasterService
                .Where(ms => ms.UserId == masterId)
                .Select(ms => ms.ServiceTypeId)
                .ToList();

            foreach (var s in allServices)
                s.IsSelected = myServiceIds.Contains(s.Id);

            ServicesLB.ItemsSource = allServices;
        }

        private void AppointmentsLB_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var app = AppointmentsLB.SelectedItem as Appointment;
            if (app == null) return;

            AppointmentsLB.SelectedItem = null;
            NavigationService.Navigate(new AppointmentDetailsPage(app.Id));
        }

        private void SaveServicesBTN_Click(object sender, RoutedEventArgs e)
        {
            int masterId = Core.CurrentUser.Id;
            var existing = Core.Context.MasterService.Where(ms => ms.UserId == masterId).ToList();
            Core.Context.MasterService.RemoveRange(existing);
            Core.Context.SaveChanges();

            foreach (var s in allServices.Where(x => x.IsSelected))
            {
                Core.Context.MasterService.Add(new MasterService
                {
                    UserId = masterId,
                    ServiceTypeId = s.Id
                });
            }
            Core.Context.SaveChanges();

            MessageBox.Show("Список услуг обновлён!");
        }

        private void BackBTN_Click(object sender, RoutedEventArgs e)
        {
            if (NavigationService != null && NavigationService.CanGoBack)
                NavigationService.GoBack();
        }
    }
}