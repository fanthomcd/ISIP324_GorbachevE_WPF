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
            Core.Context = new CosmicLodgeDatabaseEntities();

            AppointmentsDG.ItemsSource = Core.Context.Appointment
                .Include(a => a.ServiceType)
                .Include(a => a.AppointmentStatus)
                .Include(a => a.PaymentMethod)
                .Include(a => a.User)
                .Include(a => a.User1)
                .OrderByDescending(a => a.AppointmentDateTime)
                .ToList();

            allClients = Core.Context.User
                .Where(u => (u.RoleId == 1 || u.RoleId == 5) && !u.IsFrozen)
                .OrderBy(u => u.FullName)
                .ToList();
            RefreshClientCombo();

            AppMasterCB.ItemsSource = Core.Context.User
                .Where(u => u.RoleId == 2 && !u.IsFrozen)
                .OrderBy(u => u.FullName)
                .ToList();
            AppMasterCB.SelectedIndex = 0;

            var services = Core.Context.ServiceType.OrderBy(s => s.Name).ToList();
            AppServiceCB.ItemsSource = services;
            AppServiceCB.SelectedIndex = 0;
            ServiceTypesDG.ItemsSource = services;

            AppPaymentCB.ItemsSource = Core.Context.PaymentMethod.ToList();
            AppPaymentCB.SelectedIndex = 0;

            OrdersDG.ItemsSource = Core.Context.Order
                .Include(o => o.User)
                .Include(o => o.PaymentMethod)
                .Include(o => o.OrderStatus)
                .Include(o => o.OrderProduct.Select(op => op.Product))
                .OrderByDescending(o => o.CreatedAt)
                .ToList();

            var pTypes = Core.Context.ProductType.OrderBy(t => t.Name).ToList();
            ProductTypesDG.ItemsSource = pTypes;
            ProdTypeCB.ItemsSource = pTypes;
            ProdTypeCB.SelectedIndex = 0;

            var mans = Core.Context.Manufacturer.OrderBy(m => m.Name).ToList();
            ManufacturersDG.ItemsSource = mans;
            ProdManCB.ItemsSource = mans;
            ProdManCB.SelectedIndex = 0;

            ProductsDG.ItemsSource = Core.Context.Product
                .Include(p => p.ProductType)
                .Include(p => p.Manufacturer)
                .OrderBy(p => p.Name)
                .ToList();
        }

        private void RefreshClientCombo()
        {
            if (AppClientCB == null || ClientSearchTBX == null) return;

            string search = ClientSearchTBX.Text.Trim().ToLower();
            var list = allClients
                .Where(c => string.IsNullOrEmpty(search)
                         || c.FullName.ToLower().Contains(search)
                         || c.Phone.ToLower().Contains(search))
                .ToList();

            list.Insert(0, new User { Id = 0, FullName = "Свободное окно", Phone = "" });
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
            var app = AppointmentsDG.SelectedItem as Appointment;
            if (app == null) return;

            AppDateDP.SelectedDate = app.AppointmentDateTime.Date;
            AppTimeTBX.Text = app.AppointmentDateTime.ToString("HH:mm");
            AppCommentTBX.Text = app.Comment ?? "";
        }

        private void CreateAppBTN_Click(object sender, RoutedEventArgs e)
        {
            if (!TryBuildDateTime(out DateTime dt)) return;

            var master = AppMasterCB.SelectedItem as User;
            var service = AppServiceCB.SelectedItem as ServiceType;
            var client = AppClientCB.SelectedItem as User;
            var payment = AppPaymentCB.SelectedItem as PaymentMethod;

            if (master == null || service == null)
            {
                MessageBox.Show("Выберите мастера и услугу.");
                return;
            }

            bool hasClient = client != null && client.Id > 0;
            if (hasClient)
            {
                var confirm = MessageBox.Show(
                    $"Записать клиента {client.FullName} к мастеру {master.FullName} на {dt:dd.MM.yyyy HH:mm}?",
                    "Подтверждение записи", MessageBoxButton.YesNo, MessageBoxImage.Question);
                if (confirm != MessageBoxResult.Yes) return;
            }

            Core.Context.Appointment.Add(new Appointment
            {
                MasterUserId = master.Id,
                ServiceTypeId = service.Id,
                ClientUserId = hasClient ? (int?)client.Id : null,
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
            var app = AppointmentsDG.SelectedItem as Appointment;
            if (app == null)
            {
                MessageBox.Show("Выберите запись для переноса.");
                return;
            }
            if (!TryBuildDateTime(out DateTime dt)) return;

            var client = AppClientCB.SelectedItem as User;
            var payment = AppPaymentCB.SelectedItem as PaymentMethod;

            if (client != null && client.Id > 0 && app.ClientUserId == null)
            {
                var confirm = MessageBox.Show(
                    $"Записать клиента {client.FullName} на {dt:dd.MM.yyyy HH:mm}?",
                    "Подтверждение записи", MessageBoxButton.YesNo, MessageBoxImage.Question);
                if (confirm != MessageBoxResult.Yes) return;

                app.ClientUserId = client.Id;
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
            var app = AppointmentsDG.SelectedItem as Appointment;
            if (app == null)
            {
                MessageBox.Show("Выберите запись для отмены.");
                return;
            }

            app.AppointmentStatusId = 4; // Отменено
            Core.Context.SaveChanges();
            MessageBox.Show("Запись отменена.");
            LoadAll();
        }

        private void IssueOrderBTN_Click(object sender, RoutedEventArgs e)
        {
            var order = OrdersDG.SelectedItem as Order;
            if (order == null)
            {
                MessageBox.Show("Выберите заказ.");
                return;
            }

            order.OrderStatusId = 2; // Выдан
            Core.Context.SaveChanges();
            MessageBox.Show("Заказ выдан и закрыт!");
            LoadAll();
        }

        private void ProductsDG_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var p = ProductsDG.SelectedItem as Product;
            if (p == null) return;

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

            Core.Context.Product.Add(new Product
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
            var p = ProductsDG.SelectedItem as Product;
            if (p == null)
            {
                MessageBox.Show("Выберите товар.");
                return;
            }
            if (!ReadProductForm(out string name, out decimal price, out int discount, out decimal rating, out ProductType type, out Manufacturer man))
                return;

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
            var p = ProductsDG.SelectedItem as Product;
            if (p == null)
            {
                MessageBox.Show("Выберите товар.");
                return;
            }

            p.IsFrozen = !p.IsFrozen;
            Core.Context.SaveChanges();
            LoadAll();
        }

        private void DeleteProductBTN_Click(object sender, RoutedEventArgs e)
        {
            var p = ProductsDG.SelectedItem as Product;
            if (p == null)
            {
                MessageBox.Show("Выберите товар.");
                return;
            }

            try
            {
                Core.Context.Product.Remove(p);
                Core.Context.SaveChanges();
                LoadAll();
            }
            catch
            {
                Core.Context.Entry(p).State = EntityState.Unchanged;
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

            Core.Context.Manufacturer.Add(new Manufacturer { Name = name });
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

            Core.Context.ProductType.Add(new ProductType { Name = name });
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

            Core.Context.ServiceType.Add(new ServiceType { Name = name, Price = price });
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