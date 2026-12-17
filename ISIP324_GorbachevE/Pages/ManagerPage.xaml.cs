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
        private int? selectedAppId;
        private int? selectedProductId;
        private int? selectedManId;
        private int? selectedPTypeId;
        private int? selectedServiceId;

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
            if (AppMasterCB.Items.Count > 0) AppMasterCB.SelectedIndex = 0;

            var services = Core.Context.ServiceType.OrderBy(s => s.Name).ToList();
            AppServiceCB.ItemsSource = services;
            if (AppServiceCB.Items.Count > 0) AppServiceCB.SelectedIndex = 0;
            ServiceTypesDG.ItemsSource = services;

            AppPaymentCB.ItemsSource = Core.Context.PaymentMethod.ToList();
            if (AppPaymentCB.Items.Count > 0) AppPaymentCB.SelectedIndex = 0;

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
            if (ProdTypeCB.Items.Count > 0) ProdTypeCB.SelectedIndex = 0;

            var mans = Core.Context.Manufacturer.OrderBy(m => m.Name).ToList();
            ManufacturersDG.ItemsSource = mans;
            ProdManCB.ItemsSource = mans;
            if (ProdManCB.Items.Count > 0) ProdManCB.SelectedIndex = 0;

            ProductsDG.ItemsSource = Core.Context.Product
                .Include(p => p.ProductType)
                .Include(p => p.Manufacturer)
                .OrderBy(p => p.Name)
                .ToList();

            selectedAppId = null;
            selectedProductId = null;
            selectedManId = null;
            selectedPTypeId = null;
            selectedServiceId = null;
            FreezeProdBTN.Content = "Заморозить";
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

            if (!string.IsNullOrEmpty(search) && list.Count > 1)
                AppClientCB.SelectedIndex = 1;
            else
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

            selectedAppId = app.Id;
            AppDateDP.SelectedDate = app.AppointmentDateTime.Date;
            AppTimeTBX.Text = app.AppointmentDateTime.ToString("HH:mm");
            AppCommentTBX.Text = app.Comment ?? "";
            AppMasterCB.SelectedValue = app.MasterUserId;
            AppServiceCB.SelectedValue = app.ServiceTypeId;

            if (app.PaymentMethodId.HasValue)
                AppPaymentCB.SelectedValue = app.PaymentMethodId.Value;

            if (app.ClientUserId.HasValue)
                AppClientCB.SelectedValue = app.ClientUserId.Value;
            else if (string.IsNullOrWhiteSpace(ClientSearchTBX.Text))
                AppClientCB.SelectedValue = 0;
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

            try
            {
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
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message);
            }
        }

        private void AssignClientBTN_Click(object sender, RoutedEventArgs e)
        {
            int? id = (AppointmentsDG.SelectedItem as Appointment)?.Id ?? selectedAppId;
            if (id == null)
            {
                MessageBox.Show("Выберите свободное окно в таблице.");
                return;
            }

            var client = AppClientCB.SelectedItem as User;
            var payment = AppPaymentCB.SelectedItem as PaymentMethod;
            if (client == null || client.Id == 0)
            {
                MessageBox.Show("Найдите и выберите клиента для записи.");
                return;
            }

            var app = Core.Context.Appointment.Find(id.Value);
            if (app == null) return;

            var confirm = MessageBox.Show(
                $"Записать клиента {client.FullName} на {app.AppointmentDateTime:dd.MM.yyyy HH:mm}?",
                "Подтверждение записи", MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (confirm != MessageBoxResult.Yes) return;

            try
            {
                app.ClientUserId = client.Id;
                app.PaymentMethodId = payment?.Id;
                app.Comment = string.IsNullOrWhiteSpace(AppCommentTBX.Text) ? null : AppCommentTBX.Text.Trim();
                app.AppointmentStatusId = 2; // Записан
                Core.Context.Entry(app).State = EntityState.Modified;
                Core.Context.SaveChanges();

                MessageBox.Show("Клиент записан!");
                LoadAll();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message);
            }
        }

        private void RescheduleAppBTN_Click(object sender, RoutedEventArgs e)
        {
            int? id = (AppointmentsDG.SelectedItem as Appointment)?.Id ?? selectedAppId;
            if (id == null)
            {
                MessageBox.Show("Выберите запись для переноса.");
                return;
            }
            if (!TryBuildDateTime(out DateTime dt)) return;

            var app = Core.Context.Appointment.Find(id.Value);
            if (app == null) return;

            try
            {
                app.AppointmentDateTime = dt;
                if (AppMasterCB.SelectedValue != null)
                    app.MasterUserId = (int)AppMasterCB.SelectedValue;
                if (AppServiceCB.SelectedValue != null)
                    app.ServiceTypeId = (int)AppServiceCB.SelectedValue;
                app.Comment = string.IsNullOrWhiteSpace(AppCommentTBX.Text) ? null : AppCommentTBX.Text.Trim();

                if (app.AppointmentStatusId == 4)
                    app.AppointmentStatusId = app.ClientUserId != null ? 2 : 1;

                Core.Context.Entry(app).State = EntityState.Modified;
                Core.Context.SaveChanges();
                MessageBox.Show("Запись перенесена!");
                LoadAll();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message);
            }
        }

        private void CancelAppBTN_Click(object sender, RoutedEventArgs e)
        {
            int? id = (AppointmentsDG.SelectedItem as Appointment)?.Id ?? selectedAppId;
            if (id == null)
            {
                MessageBox.Show("Выберите запись для отмены.");
                return;
            }

            var app = Core.Context.Appointment.Find(id.Value);
            if (app == null) return;

            app.AppointmentStatusId = 4; // Отменено
            Core.Context.Entry(app).State = EntityState.Modified;
            Core.Context.SaveChanges();
            MessageBox.Show("Запись отменена.");
            LoadAll();
        }

        private void IssueOrderBTN_Click(object sender, RoutedEventArgs e)
        {
            var selected = OrdersDG.SelectedItem as Order;
            if (selected == null)
            {
                MessageBox.Show("Выберите заказ.");
                return;
            }

            var order = Core.Context.Order.Find(selected.Id);
            if (order == null) return;

            order.OrderStatusId = 2; // Выдан
            Core.Context.Entry(order).State = EntityState.Modified;
            Core.Context.SaveChanges();
            MessageBox.Show("Заказ выдан и закрыт!");
            LoadAll();
        }

        private void ProductsDG_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var p = ProductsDG.SelectedItem as Product;
            if (p == null) return;

            selectedProductId = p.Id;
            ProdNameTBX.Text = p.Name;
            ProdPriceTBX.Text = p.Price.ToString();
            ProdDiscountTBX.Text = p.DiscountPercent.ToString();
            ProdRatingTBX.Text = p.Rating.ToString();
            ProdDescTBX.Text = p.Description ?? "";
            ProdTypeCB.SelectedValue = p.ProductTypeId;
            ProdManCB.SelectedValue = p.ManufacturerId;
            FreezeProdBTN.Content = p.IsFrozen ? "Разморозить" : "Заморозить";
        }

        private bool ReadProductForm(out string name, out decimal price, out int discount, out decimal rating, out int typeId, out int manId)
        {
            name = ProdNameTBX.Text.Trim();
            price = 0; discount = 0; rating = 5; typeId = 0; manId = 0;

            if (string.IsNullOrEmpty(name) || ProdTypeCB.SelectedValue == null || ProdManCB.SelectedValue == null)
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

            typeId = (int)ProdTypeCB.SelectedValue;
            manId = (int)ProdManCB.SelectedValue;
            return true;
        }

        private void AddProductBTN_Click(object sender, RoutedEventArgs e)
        {
            if (!ReadProductForm(out string name, out decimal price, out int discount, out decimal rating, out int typeId, out int manId))
                return;

            Core.Context.Product.Add(new Product
            {
                Name = name,
                Description = ProdDescTBX.Text.Trim(),
                Price = price,
                DiscountPercent = discount,
                Rating = rating,
                ProductTypeId = typeId,
                ManufacturerId = manId,
                IsFrozen = false
            });
            Core.Context.SaveChanges();

            MessageBox.Show("Товар добавлен!");
            LoadAll();
        }

        private void EditProductBTN_Click(object sender, RoutedEventArgs e)
        {
            int? id = (ProductsDG.SelectedItem as Product)?.Id ?? selectedProductId;
            if (id == null)
            {
                MessageBox.Show("Выберите товар.");
                return;
            }
            if (!ReadProductForm(out string name, out decimal price, out int discount, out decimal rating, out int typeId, out int manId))
                return;

            var p = Core.Context.Product.Find(id.Value);
            if (p == null) return;

            p.Name = name;
            p.Description = ProdDescTBX.Text.Trim();
            p.Price = price;
            p.DiscountPercent = discount;
            p.Rating = rating;
            p.ProductTypeId = typeId;
            p.ManufacturerId = manId;
            Core.Context.Entry(p).State = EntityState.Modified;
            Core.Context.SaveChanges();

            MessageBox.Show("Товар обновлён!");
            LoadAll();
        }

        private void ToggleFreezeProductBTN_Click(object sender, RoutedEventArgs e)
        {
            int? id = (ProductsDG.SelectedItem as Product)?.Id ?? selectedProductId;
            if (id == null)
            {
                MessageBox.Show("Выберите товар.");
                return;
            }

            var p = Core.Context.Product.Find(id.Value);
            if (p == null) return;

            p.IsFrozen = !p.IsFrozen;
            Core.Context.Entry(p).State = EntityState.Modified;
            Core.Context.SaveChanges();
            LoadAll();
        }

        private void DeleteProductBTN_Click(object sender, RoutedEventArgs e)
        {
            int? id = (ProductsDG.SelectedItem as Product)?.Id ?? selectedProductId;
            if (id == null)
            {
                MessageBox.Show("Выберите товар.");
                return;
            }

            var p = Core.Context.Product.Find(id.Value);
            if (p == null) return;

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
            if (m == null) return;
            selectedManId = m.Id;
            ManNameTBX.Text = m.Name;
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
            int? id = (ManufacturersDG.SelectedItem as Manufacturer)?.Id ?? selectedManId;
            string name = ManNameTBX.Text.Trim();
            if (id == null || string.IsNullOrEmpty(name)) return;

            var m = Core.Context.Manufacturer.Find(id.Value);
            if (m == null) return;

            m.Name = name;
            Core.Context.Entry(m).State = EntityState.Modified;
            Core.Context.SaveChanges();
            LoadAll();
        }

        private void ProductTypesDG_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var t = ProductTypesDG.SelectedItem as ProductType;
            if (t == null) return;
            selectedPTypeId = t.Id;
            PTypeNameTBX.Text = t.Name;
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
            int? id = (ProductTypesDG.SelectedItem as ProductType)?.Id ?? selectedPTypeId;
            string name = PTypeNameTBX.Text.Trim();
            if (id == null || string.IsNullOrEmpty(name)) return;

            var t = Core.Context.ProductType.Find(id.Value);
            if (t == null) return;

            t.Name = name;
            Core.Context.Entry(t).State = EntityState.Modified;
            Core.Context.SaveChanges();
            LoadAll();
        }

        private void ServiceTypesDG_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var s = ServiceTypesDG.SelectedItem as ServiceType;
            if (s == null) return;
            selectedServiceId = s.Id;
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
            int? id = (ServiceTypesDG.SelectedItem as ServiceType)?.Id ?? selectedServiceId;
            string name = ServiceNameTBX.Text.Trim();
            if (id == null || string.IsNullOrEmpty(name) || !Core.TryParseDecimal(ServicePriceTBX.Text, out decimal price))
            {
                MessageBox.Show("Выберите услугу и введите корректные данные.");
                return;
            }

            var s = Core.Context.ServiceType.Find(id.Value);
            if (s == null) return;

            s.Name = name;
            s.Price = price;
            Core.Context.Entry(s).State = EntityState.Modified;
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