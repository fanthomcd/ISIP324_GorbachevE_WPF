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

                var users = Core.Context.Set<User>().ToList();
                var services = Core.Context.Set<ServiceType>().ToList();
                var payments = Core.Context.Set<PaymentMethod>().ToList();
                var appStatuses = Core.Context.Set<AppointmentStatus>().ToList();
                var orderStatuses = Core.Context.Set<OrderStatus>().ToList();
                var products = Core.Context.Set<Product>().ToList();
                var orderProducts = Core.Context.Set<OrderProduct>().ToList();

                var apps = Core.Context.Set<Appointment>()
                    .Where(a => a.ClientUserId == userId)
                    .OrderByDescending(a => a.AppointmentDateTime)
                    .ToList();

                AppointmentsDG.ItemsSource = apps.Select(a => new AppointmentView
                {
                    Id = a.Id,
                    Source = a,
                    MasterName = users.FirstOrDefault(u => u.Id == a.MasterUserId)?.FullName,
                    ServiceName = services.FirstOrDefault(s => s.Id == a.ServiceTypeId)?.Name,
                    PaymentName = payments.FirstOrDefault(p => p.Id == a.PaymentMethodId)?.Name,
                    StatusName = appStatuses.FirstOrDefault(s => s.Id == a.AppointmentStatusId)?.Name
                }).ToList();

                var orders = Core.Context.Set<Order>()
                    .Where(o => o.UserId == userId)
                    .OrderByDescending(o => o.CreatedAt)
                    .ToList();

                OrdersDG.ItemsSource = orders.Select(o =>
                {
                    var items = orderProducts.Where(op => op.OrderId == o.Id).ToList();
                    return new OrderView
                    {
                        Source = o,
                        PaymentName = payments.FirstOrDefault(p => p.Id == o.PaymentMethodId)?.Name,
                        StatusName = orderStatuses.FirstOrDefault(s => s.Id == o.OrderStatusId)?.Name,
                        TotalSum = items.Sum(x => x.UnitPrice * x.Quantity),
                        ItemsSummary = string.Join(", ", items.Select(x => $"{products.FirstOrDefault(p => p.Id == x.ProductId)?.Name} x{x.Quantity}"))
                    };
                }).ToList();
            }

            private void BackBTN_Click(object sender, RoutedEventArgs e)
            {
                if (NavigationService != null && NavigationService.CanGoBack)
                    NavigationService.GoBack();
            }
        }
    }