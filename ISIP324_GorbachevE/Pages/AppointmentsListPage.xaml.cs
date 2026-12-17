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
        public partial class AppointmentsListPage : Page
        {
            private int masterId;
            private int serviceTypeId;

            public AppointmentsListPage(int mId, int sId)
            {
                masterId = mId;
                serviceTypeId = sId;
                InitializeComponent();
            }

            private void Page_Loaded(object sender, RoutedEventArgs e)
            {
                LoadAppointments();
            }

            private void LoadAppointments()
            {
                var master = Core.Context.Set<User>().FirstOrDefault(u => u.Id == masterId);
                var service = Core.Context.Set<ServiceType>().FirstOrDefault(s => s.Id == serviceTypeId);
                HeaderTB.Text = $"{master?.FullName} — {service?.Name}";

                var list = Core.Context.Set<Appointment>()
                    .Where(a => a.MasterUserId == masterId
                             && a.ServiceTypeId == serviceTypeId
                             && a.ClientUserId == null
                             && a.AppointmentStatusId == 1)
                    .OrderBy(a => a.AppointmentDateTime)
                    .ToList();

                if (FilterDP.SelectedDate.HasValue)
                {
                    DateTime d = FilterDP.SelectedDate.Value.Date;
                    list = list.Where(a => a.AppointmentDateTime.Date == d).ToList();
                }

                AppointmentsLB.ItemsSource = list.Select(a => new AppointmentView
                {
                    Id = a.Id,
                    Source = a
                }).ToList();
            }

            private void FilterDP_SelectedDateChanged(object sender, SelectionChangedEventArgs e)
            {
                LoadAppointments();
            }

            private void ClearDateBTN_Click(object sender, RoutedEventArgs e)
            {
                FilterDP.SelectedDate = null;
                LoadAppointments();
            }

            private void BookBTN_Click(object sender, RoutedEventArgs e)
            {
                if (!Core.IsAuthorized)
                {
                    MessageBox.Show("Для записи необходимо войти в аккаунт.");
                    NavigationService.Navigate(new LoginPage());
                    return;
                }

                if (!Core.IsClient)
                {
                    MessageBox.Show("Самостоятельная запись доступна только клиентам.");
                    return;
                }

                var item = (sender as Button)?.DataContext as AppointmentView;
                if (item == null) return;

                NavigationService.Navigate(new SelectedAppointmentPage(item.Id));
            }

            private void BackBTN_Click(object sender, RoutedEventArgs e)
            {
                if (NavigationService != null && NavigationService.CanGoBack)
                    NavigationService.GoBack();
            }
        }
    }