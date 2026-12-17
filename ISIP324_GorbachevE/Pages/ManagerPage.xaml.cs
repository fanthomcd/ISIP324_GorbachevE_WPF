using ISIP324_GorbachevE.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity;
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
    public partial class ManagerPage : Page
    {
        private List<User> allClients = new List<User>();

        public ManagerPage()
        {
            InitializeComponent();
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            if (!Core.IsManager)
            {
                MessageBox.Show("Доступно только для менеджера.");
                if (NavigationService != null && NavigationService.CanGoBack)
                    NavigationService.GoBack();
                return;
            }

            AppDateDP.SelectedDate = DateTime.Today.AddDays(1);
            LoadAll();
        }

        private void LoadAll()
        {
            var users = Core.Context.Set<User>().ToList();
            var services = Core.Context.Set<ServiceType>().OrderBy(s => s.Name).ToList();
            var payments = Core.Context.Set<PaymentMethod>().ToList();
            var appStatuses = Core.Context.Set<AppointmentStatus>().ToList();
            var orderStatuses = Core.Context.Set<OrderStatus>().ToList();
            var pTypes = Core.Context.Set<ProductType>().OrderBy(t => t.Name).ToList();
            var mans = Core.Context.Set<Manufacturer>().OrderBy(m => m.Name).ToList();
            var products = Core.Context.Set<Product>().OrderBy(p => p.Name).ToList();
            var orderProducts = Core.Context.Set<OrderProduct>().ToList();

            var apps = Core.Context.Set<Appointment>().OrderByDescending(a => a.AppointmentDateTime).ToList();
            AppointmentsDG.ItemsSource = apps.Select(a => new AppointmentView
            {
                Id = a.Id,
                Source = a,
                MasterName = users.FirstOrDefault(u => u.Id == a.MasterUserId)?.FullName,
                ServiceName = services.FirstOrDefault(s => s.Id == a.ServiceTypeId)?.Name,
                ClientName = a.ClientUserId.HasValue
                    ? users.FirstOrDefault(u => u.Id == a.ClientUserId.Value)?.FullName
                    : "Свободно",
                PaymentName = payments.FirstOrDefault(p => p.Id == a.PaymentMethodId)?.Name,
                StatusName = appStatuses.FirstOrDefault(s => s.Id == a.AppointmentStatusId)?.Name
            }).ToList();

            allClients = users.Where(u => (u.RoleId == 1 || u.RoleId == 5) && !u.IsFrozen).OrderBy(u => u.FullName).ToList();
            RefreshClientCombo();

            AppMasterCB.ItemsSource = users.Where(u => u.RoleId == 2 && !u.IsFrozen).OrderBy(u => u.FullName).ToList();
            AppMasterCB.SelectedIndex = 0;

            AppServiceCB.ItemsSource = services;
            AppServiceCB.SelectedIndex = 0;
            ServiceTypesDG.ItemsSource = services;

            AppPaymentCB.ItemsSource = payments;
            AppPaymentCB.SelectedIndex = 0;

            var orders = Core.Context.Set<Order>().OrderByDescending(o => o.CreatedAt).ToList();
            OrdersDG.ItemsSource = orders.Select(o =>
            {
                var client = users.FirstOrDefault(u => u.Id == o.UserId);
                var items = orderProducts.Where(op => op.OrderId == o.Id).ToList();
                return new OrderView
                {
                    Source = o,
                    ClientName = client?.FullName,
                    ClientPhone = client?.Phone,
                    PaymentName = payments.FirstOrDefault(p => p.Id == o.PaymentMethodId)?.Name,
                    StatusName = orderStatuses.FirstOrDefault(s => s.Id == o.OrderStatusId)?.Name,
                    TotalSum = items.Sum(x => x.UnitPrice * x.Quantity),
                    ItemsSummary = string.Join(", ", items.Select(x => $"{products.FirstOrDefault(p => p.Id == x.ProductId)?.Name} x{x.Quantity}"))
                };
            }).ToList();

            ProductTypesDG.ItemsSource = pTypes;
            ProdTypeCB.ItemsSource = pTypes;
            ProdTypeCB.SelectedIndex = 0;

            ManufacturersDG.ItemsSource = mans;
            ProdManCB.ItemsSource = mans;
            ProdManCB.SelectedIndex = 0;

            ProductsDG.ItemsSource = products.Select(p => new ProductView
            {
                Source = p,
                ProductTypeName = pTypes.FirstOrDefault(t => t.Id == p.ProductTypeId)?.Name,
                ManufacturerName = mans.FirstOrDefault(m => m.Id == p.ManufacturerId)?.Name
            }).ToList();
        }

        private void RefreshClientCombo()
        {
            if (AppClientCB == null || ClientSearchTBX == null) return;

            string search = ClientSearchTBX.Text.Trim().ToLower();
            var list = allClients
                .Where(c => string.IsNullOrEmpty(search)
                         || c.FullName.ToLower().Contains(search)
                         || c.Phone.ToLower().Contains(search))
                .Select(c => new ClientOption { Id = c.Id, User = c, DisplayText = $"{c.FullName} ({c.Phone})" })
                .ToList();

            list.Insert(0, new ClientOption { Id = 0, User = null, DisplayText = "Свободное окно" });
            AppClientCB.ItemsSource = list;
            AppClientCB.SelectedIndex = 0;
        }

        private void ClientSearchTBX_TextChanged(object sender, TextChangedEventArgs e)
        {
            RefreshClientCombo();
        }

        private bool TryBuildDateTime(out DateTime dt)
        {
            dt = DateTime.Now;
            if (!AppDateDP.SelectedDate.HasValue || !TimeSpan.TryParse(AppTimeTBX.Text.Trim(), out TimeSpan time))
            {
                MessageBox.Show("Укажите корректную дату и время в формате ЧЧ:ММ.");
                return false;
            }
            dt = AppDateDP.SelectedDate.Value.Date + time;
            return true;
        }

        private void AppointmentsDG_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var view = AppointmentsDG.SelectedItem as AppointmentView;
            if (view == null) return;

            var app = view.Source;
            AppDateDP.SelectedDate = app.AppointmentDateTime.Date;
            AppTimeTBX.Text = app.AppointmentDateTime.ToString("HH:mm");
            AppCommentTBX.Text = app.Comment ?? "";
        }

        private void CreateAppBTN_Click(object sender, RoutedEventArgs e)
        {
            if (!TryBuildDateTime(out DateTime dt)) return;

            var master = AppMasterCB.SelectedItem as User;
            var service = AppServiceCB.SelectedItem as ServiceType;
            var clientOpt = AppClientCB.SelectedItem as ClientOption;
            var payment = AppPaymentCB.SelectedItem as PaymentMethod;

            if (master == null || service == null)
            {
                MessageBox.Show("Выберите мастера и услугу.");
                return;
            }

            bool hasClient = clientOpt != null && clientOpt.Id > 0;
            if (hasClient)
            {
                var confirm = MessageBox.Show(
                    $"Записать клиента {clientOpt.User.FullName} к мастеру {master.FullName} на {dt:dd.MM.yyyy HH:mm}?",
                    "Подтверждение записи", MessageBoxButton.YesNo, MessageBoxImage.Question);
                if (confirm != MessageBoxResult.Yes) return;
            }

            Core.Context.Set<Appointment>().Add(new Appointment
            {
                MasterUserId = master.Id,
                ServiceTypeId = service.Id,
                ClientUserId = hasClient ? (int?)clientOpt.Id : null,
                AppointmentDateTime = dt,
                PaymentMethodId = hasClient ? payment?.Id : null,
                Comment = string.IsNullOrWhiteSpace(AppCommentTBX.Text) ? null : AppCommentTBX.Text.Trim(),
                AppointmentStatusId = hasClient ? 2 : 1
            });
            Core.Context.SaveChanges();

            MessageBox.Show("Запись создана!");
            LoadAll();
        }

        private void RescheduleAppBTN_Click(object sender, RoutedEventArgs e)
        {
            var view = AppointmentsDG.SelectedItem as AppointmentView;
            if (view == null)
            {
                MessageBox.Show("Выберите запись для переноса.");
                return;
            }
            if (!TryBuildDateTime(out DateTime dt)) return;

            var app = view.Source;
            var clientOpt = AppClientCB.SelectedItem as ClientOption;
            var payment = AppPaymentCB.SelectedItem as PaymentMethod;

            if (clientOpt != null && clientOpt.Id > 0 && app.ClientUserId == null)
            {
                var confirm = MessageBox.Show(
                    $"Записать клиента {clientOpt.User.FullName} на {dt:dd.MM.yyyy HH:mm}?",
                    "Подтверждение записи", MessageBoxButton.YesNo, MessageBoxImage.Question);
                if (confirm != MessageBoxResult.Yes) return;

                app.ClientUserId = clientOpt.Id;
                app.PaymentMethodId = payment?.Id;
                app.AppointmentStatusId = 2;
            }

            app.AppointmentDateTime = dt;
            if (app.AppointmentStatusId == 4)
                app.AppointmentStatusId = app.ClientUserId != null ? 2 : 1;

            Core.Context.SaveChanges();
            MessageBox.Show("Запись перенесена!");
            LoadAll();
        }

        private void CancelAppBTN_Click(object sender, RoutedEventArgs e)
        {
            var view = AppointmentsDG.SelectedItem as AppointmentView;
            if (view == null)
            {
                MessageBox.Show("Выберите запись для отмены.");
                return;
            }

            view.Source.AppointmentStatusId = 4; // Отменено
            Core.Context.SaveChanges();
            MessageBox.Show("Запись отменена.");
            LoadAll();
        }

        private void IssueOrderBTN_Click(object sender, RoutedEventArgs e)
        {
            var view = OrdersDG.SelectedItem as OrderView;
            if (view == null)
            {
                MessageBox.Show("Выберите заказ.");
                return;
            }

            view.Source.OrderStatusId = 2; // Выдан
            Core.Context.SaveChanges();
            MessageBox.Show("Заказ выдан и закрыт!");
            LoadAll();
        }

        private void ProductsDG_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var view = ProductsDG.SelectedItem as ProductView;
            if (view == null) return;

            var p = view.Source;
            ProdNameTBX.Text = p.Name;
            ProdPriceTBX.Text = p.Price.ToString();
            ProdDiscountTBX.Text = p.DiscountPercent.ToString();
            ProdRatingTBX.Text = p.Rating.ToString();
            ProdDescTBX.Text = p.Description ?? "";

            foreach (ProductType t in ProdTypeCB.Items)
                if (t.Id == p.ProductTypeId) { ProdTypeCB.SelectedItem = t; break; }

            foreach (Manufacturer m in ProdManCB.Items)
                if (m.Id == p.ManufacturerId) { ProdManCB.SelectedItem = m; break; }
        }

        private bool ReadProductForm(out string name, out decimal price, out int discount, out decimal rating, out ProductType type, out Manufacturer man)
        {
            name = ProdNameTBX.Text.Trim();
            type = ProdTypeCB.SelectedItem as ProductType;
            man = ProdManCB.SelectedItem as Manufacturer;
            price = 0; discount = 0; rating = 5;

            if (string.IsNullOrEmpty(name) || type == null || man == null)
            {
                MessageBox.Show("Заполните название, тип и производителя.");
                return false;
            }
            if (!Core.TryParseDecimal(ProdPriceTBX.Text, out price) || price < 0)
            {
                MessageBox.Show("Некорректная цена.");
                return false;
            }
            if (!int.TryParse(ProdDiscountTBX.Text.Trim(), out discount) || discount < 0 || discount > 99)
            {
                MessageBox.Show("Скидка должна быть от 0 до 99 (0 — убрать скидку).");
                return false;
            }
            if (!Core.TryParseDecimal(ProdRatingTBX.Text, out rating) || rating < 0 || rating > 5)
            {
                MessageBox.Show("Оценка должна быть от 0 до 5.");
                return false;
            }
            return true;
        }

        private void AddProductBTN_Click(object sender, RoutedEventArgs e)
        {
            if (!ReadProductForm(out string name, out decimal price, out int discount, out decimal rating, out ProductType type, out Manufacturer man))
                return;

            Core.Context.Set<Product>().Add(new Product
            {
                Name = name,
                Description = ProdDescTBX.Text.Trim(),
                Price = price,
                DiscountPercent = discount,
                Rating = rating,
                ProductTypeId = type.Id,
                ManufacturerId = man.Id,
                IsFrozen = false
            });
            Core.Context.SaveChanges();

            MessageBox.Show("Товар добавлен!");
            LoadAll();
        }

        private void EditProductBTN_Click(object sender, RoutedEventArgs e)
        {
            var view = ProductsDG.SelectedItem as ProductView;
            if (view == null)
            {
                MessageBox.Show("Выберите товар.");
                return;
            }
            if (!ReadProductForm(out string name, out decimal price, out int discount, out decimal rating, out ProductType type, out Manufacturer man))
                return;

            var p = view.Source;
            p.Name = name;
            p.Description = ProdDescTBX.Text.Trim();
            p.Price = price;
            p.DiscountPercent = discount;
            p.Rating = rating;
            p.ProductTypeId = type.Id;
            p.ManufacturerId = man.Id;
            Core.Context.SaveChanges();

            MessageBox.Show("Товар обновлён!");
            LoadAll();
        }

        private void ToggleFreezeProductBTN_Click(object sender, RoutedEventArgs e)
        {
            var view = ProductsDG.SelectedItem as ProductView;
            if (view == null)
            {
                MessageBox.Show("Выберите товар.");
                return;
            }

            view.Source.IsFrozen = !view.Source.IsFrozen;
            Core.Context.SaveChanges();
            LoadAll();
        }

        private void DeleteProductBTN_Click(object sender, RoutedEventArgs e)
        {
            var view = ProductsDG.SelectedItem as ProductView;
            if (view == null)
            {
                MessageBox.Show("Выберите товар.");
                return;
            }

            try
            {
                Core.Context.Set<Product>().Remove(view.Source);
                Core.Context.SaveChanges();
                LoadAll();
            }
            catch
            {
                Core.Context.Entry(view.Source).State = EntityState.Unchanged;
                MessageBox.Show("Товар есть в заказах — удалить нельзя, используйте заморозку.");
            }
        }

        private void ManufacturersDG_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var m = ManufacturersDG.SelectedItem as Manufacturer;
            if (m != null) ManNameTBX.Text = m.Name;
        }

        private void AddManBTN_Click(object sender, RoutedEventArgs e)
        {
            string name = ManNameTBX.Text.Trim();
            if (string.IsNullOrEmpty(name)) return;

            Core.Context.Set<Manufacturer>().Add(new Manufacturer { Name = name });
            Core.Context.SaveChanges();
            ManNameTBX.Clear();
            LoadAll();
        }

        private void EditManBTN_Click(object sender, RoutedEventArgs e)
        {
            var selected = ManufacturersDG.SelectedItem as Manufacturer;
            string name = ManNameTBX.Text.Trim();
            if (selected == null || string.IsNullOrEmpty(name)) return;

            selected.Name = name;
            Core.Context.SaveChanges();
            LoadAll();
        }

        private void ProductTypesDG_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var t = ProductTypesDG.SelectedItem as ProductType;
            if (t != null) PTypeNameTBX.Text = t.Name;
        }

        private void AddPTypeBTN_Click(object sender, RoutedEventArgs e)
        {
            string name = PTypeNameTBX.Text.Trim();
            if (string.IsNullOrEmpty(name)) return;

            Core.Context.Set<ProductType>().Add(new ProductType { Name = name });
            Core.Context.SaveChanges();
            PTypeNameTBX.Clear();
            LoadAll();
        }

        private void EditPTypeBTN_Click(object sender, RoutedEventArgs e)
        {
            var selected = ProductTypesDG.SelectedItem as ProductType;
            string name = PTypeNameTBX.Text.Trim();
            if (selected == null || string.IsNullOrEmpty(name)) return;

            selected.Name = name;
            Core.Context.SaveChanges();
            LoadAll();
        }

        private void ServiceTypesDG_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var s = ServiceTypesDG.SelectedItem as ServiceType;
            if (s == null) return;
            ServiceNameTBX.Text = s.Name;
            ServicePriceTBX.Text = s.Price.ToString();
        }

        private void AddServiceBTN_Click(object sender, RoutedEventArgs e)
        {
            string name = ServiceNameTBX.Text.Trim();
            if (string.IsNullOrEmpty(name) || !Core.TryParseDecimal(ServicePriceTBX.Text, out decimal price))
            {
                MessageBox.Show("Введите корректные название и цену услуги.");
                return;
            }

            Core.Context.Set<ServiceType>().Add(new ServiceType { Name = name, Price = price });
            Core.Context.SaveChanges();
            ServiceNameTBX.Clear();
            ServicePriceTBX.Clear();
            LoadAll();
        }

        private void EditServiceBTN_Click(object sender, RoutedEventArgs e)
        {
            var selected = ServiceTypesDG.SelectedItem as ServiceType;
            string name = ServiceNameTBX.Text.Trim();
            if (selected == null || string.IsNullOrEmpty(name) || !Core.TryParseDecimal(ServicePriceTBX.Text, out decimal price))
            {
                MessageBox.Show("Выберите услугу и введите корректные данные.");
                return;
            }

            selected.Name = name;
            selected.Price = price;
            Core.Context.SaveChanges();
            LoadAll();
        }

        private void BackBTN_Click(object sender, RoutedEventArgs e)
        {
            if (NavigationService != null && NavigationService.CanGoBack)
                NavigationService.GoBack();
        }
    }
}