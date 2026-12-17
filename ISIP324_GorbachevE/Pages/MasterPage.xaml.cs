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
    public class MasterServiceCheckItem
    {
        public ServiceType Service { get; set; }
        public bool IsSelected { get; set; }
    }

    public partial class MasterPage : Page
    {
        private List<MasterServiceCheckItem> serviceItems = new List<MasterServiceCheckItem>();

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
            var allServices = Core.Context.Set<ServiceType>().OrderBy(s => s.Name).ToList();
            var statuses = Core.Context.Set<AppointmentStatus>().ToList();

            var apps = Core.Context.Set<Appointment>()
                .Where(a => a.MasterUserId == masterId)
                .OrderBy(a => a.AppointmentDateTime)
                .ToList();

            AppointmentsLB.SelectedItem = null;
            AppointmentsLB.ItemsSource = apps.Select(a => new AppointmentView
            {
                Id = a.Id,
                Source = a,
                ServiceName = allServices.FirstOrDefault(s => s.Id == a.ServiceTypeId)?.Name,
                StatusName = statuses.FirstOrDefault(s => s.Id == a.AppointmentStatusId)?.Name
            }).ToList();

            var myServiceIds = Core.Context.Set<MasterService>()
                .Where(ms => ms.UserId == masterId)
                .Select(ms => ms.ServiceTypeId)
                .ToList();

            serviceItems = allServices.Select(s => new MasterServiceCheckItem
            {
                Service = s,
                IsSelected = myServiceIds.Contains(s.Id)
            }).ToList();

            ServicesLB.ItemsSource = serviceItems;
        }

        private void AppointmentsLB_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var app = AppointmentsLB.SelectedItem as AppointmentView;
            if (app == null) return;

            AppointmentsLB.SelectedItem = null;
            NavigationService.Navigate(new AppointmentDetailsPage(app.Id));
        }

        private void SaveServicesBTN_Click(object sender, RoutedEventArgs e)
        {
            int masterId = Core.CurrentUser.Id;
            var existing = Core.Context.Set<MasterService>().Where(ms => ms.UserId == masterId).ToList();
            Core.Context.Set<MasterService>().RemoveRange(existing);
            Core.Context.SaveChanges();

            foreach (var item in serviceItems.Where(x => x.IsSelected))
            {
                Core.Context.Set<MasterService>().Add(new MasterService
                {
                    UserId = masterId,
                    ServiceTypeId = item.Service.Id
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
