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
        public partial class SelectedAppointmentPage : Page
        {
            private int appointmentId;
            private Appointment currentAppointment;
            private string masterName;
            private string serviceName;

            public SelectedAppointmentPage(int appId)
            {
                appointmentId = appId;
                InitializeComponent();
            }

            private void Page_Loaded(object sender, RoutedEventArgs e)
            {
                currentAppointment = Core.Context.Set<Appointment>().FirstOrDefault(a => a.Id == appointmentId);
                if (currentAppointment == null)
                {
                    MessageBox.Show("Запись не найдена.");
                    NavigationService.GoBack();
                    return;
                }

                var master = Core.Context.Set<User>().FirstOrDefault(u => u.Id == currentAppointment.MasterUserId);
                var service = Core.Context.Set<ServiceType>().FirstOrDefault(s => s.Id == currentAppointment.ServiceTypeId);
                masterName = master?.FullName;
                serviceName = service?.Name;

                ServiceTB.Text = $"Услуга: {serviceName} ({service?.Price:F2} ₽)";
                MasterTB.Text = $"Мастер: {masterName}";
                DateTB.Text = $"Дата и время: {currentAppointment.AppointmentDateTime:dd.MM.yyyy HH:mm}";

                PaymentMethodCB.ItemsSource = Core.Context.Set<PaymentMethod>().ToList();
                PaymentMethodCB.SelectedIndex = 0;
            }

            private void ConfirmBTN_Click(object sender, RoutedEventArgs e)
            {
                var payment = PaymentMethodCB.SelectedItem as PaymentMethod;
                if (payment == null)
                {
                    MessageBox.Show("Выберите способ оплаты.");
                    return;
                }

                var answer = MessageBox.Show(
                    $"Подтвердить запись на «{serviceName}» к мастеру {masterName} на {currentAppointment.AppointmentDateTime:dd.MM.yyyy HH:mm}?",
                    "Подтверждение записи",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Question);

                if (answer != MessageBoxResult.Yes) return;

                if (currentAppointment.ClientUserId != null || currentAppointment.AppointmentStatusId != 1)
                {
                    MessageBox.Show("Это окно уже занято.");
                    NavigationService.GoBack();
                    return;
                }

                currentAppointment.ClientUserId = Core.CurrentUser.Id;
                currentAppointment.PaymentMethodId = payment.Id;
                currentAppointment.Comment = string.IsNullOrWhiteSpace(CommentTBX.Text) ? null : CommentTBX.Text.Trim();
                currentAppointment.AppointmentStatusId = 2; // Записан
                Core.Context.SaveChanges();

                MessageBox.Show("Вы успешно записаны!");
                NavigationService.Navigate(new StartPage());
            }

            private void BackBTN_Click(object sender, RoutedEventArgs e)
            {
                if (NavigationService != null && NavigationService.CanGoBack)
                    NavigationService.GoBack();
            }
        }
    }