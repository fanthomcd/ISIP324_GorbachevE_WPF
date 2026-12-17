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
    public partial class AppointmentDetailsPage : Page
    {
        private int appointmentId;

        public AppointmentDetailsPage(int appId)
        {
            appointmentId = appId;
            InitializeComponent();
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            LoadDetails();
        }

        private void LoadDetails()
        {
            var app = Core.Context.Set<Appointment>().FirstOrDefault(a => a.Id == appointmentId);
            if (app == null)
            {
                MessageBox.Show("Запись не найдена.");
                NavigationService.GoBack();
                return;
            }

            var client = app.ClientUserId.HasValue
                ? Core.Context.Set<User>().FirstOrDefault(u => u.Id == app.ClientUserId.Value)
                : null;
            var service = Core.Context.Set<ServiceType>().FirstOrDefault(s => s.Id == app.ServiceTypeId);
            var status = Core.Context.Set<AppointmentStatus>().FirstOrDefault(s => s.Id == app.AppointmentStatusId);

            DateTimeTB.Text = $"Дата и время: {app.AppointmentDateTime:dd.MM.yyyy HH:mm}";
            ClientNameTB.Text = $"Клиент: {(client != null ? client.FullName : "Свободное окно")}";
            ClientPhoneTB.Text = $"Телефон: {(client != null ? client.Phone : "—")}";
            ServiceTB.Text = $"Услуга: {service?.Name}";
            CommentTB.Text = $"Комментарий: {(string.IsNullOrWhiteSpace(app.Comment) ? "—" : app.Comment)}";
            StatusTB.Text = $"Статус: {status?.Name}";

            CompleteBTN.IsEnabled = app.AppointmentStatusId == 2 && app.ClientUserId != null;
        }

        private void CompleteBTN_Click(object sender, RoutedEventArgs e)
        {
            var app = Core.Context.Set<Appointment>().FirstOrDefault(a => a.Id == appointmentId);
            if (app == null) return;

            app.AppointmentStatusId = 3; // Выполнено
            Core.Context.SaveChanges();

            MessageBox.Show("Запись отмечена как выполненная!");
            LoadDetails();
        }

        private void BackBTN_Click(object sender, RoutedEventArgs e)
        {
            if (NavigationService != null && NavigationService.CanGoBack)
                NavigationService.GoBack();
        }
    }
}