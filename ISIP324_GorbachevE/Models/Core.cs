using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;

namespace ISIP324_GorbachevE.Models
{
    internal class Core
    {
            public static CosmicLodgeDatabaseEntities Context = new CosmicLodgeDatabaseEntities();
            public static User CurrentUser { get; set; }
            public static ObservableCollection<CartItem> Cart { get; } = new ObservableCollection<CartItem>();

            public static bool IsAuthorized => CurrentUser != null;
            public static bool IsClient => CurrentUser != null && (CurrentUser.RoleId == 1 || CurrentUser.RoleId == 5);
            public static bool IsMaster => CurrentUser != null && CurrentUser.RoleId == 2;
            public static bool IsManager => CurrentUser != null && CurrentUser.RoleId == 3;
            public static bool IsAdmin => CurrentUser != null && CurrentUser.RoleId == 4;

            public static decimal GetFinalPrice(Product p)
            {
                return Math.Round(p.Price * (100 - p.DiscountPercent) / 100m, 2);
            }

            public static void AddToCart(Product product)
            {
                CartItem existing = Cart.FirstOrDefault(c => c.Product.Id == product.Id);
                if (existing != null)
                    existing.Quantity++;
                else
                    Cart.Add(new CartItem { Product = product, Quantity = 1 });
            }

            public static void Logout()
            {
                CurrentUser = null;
                Cart.Clear();
            }

            public static bool TryParseDecimal(string text, out decimal result)
            {
                if (string.IsNullOrWhiteSpace(text))
                {
                    result = 0;
                    return false;
                }
                string normalized = text.Trim().Replace(',', '.');
                return decimal.TryParse(normalized, NumberStyles.Any, CultureInfo.InvariantCulture, out result);
            }
        }

        public class CartItem : INotifyPropertyChanged
        {
            public Product Product { get; set; }
            public decimal UnitPrice => Core.GetFinalPrice(Product);

            private int _quantity;
            public int Quantity
            {
                get => _quantity;
                set
                {
                    _quantity = value;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(TotalPrice));
                }
            }

            public decimal TotalPrice => UnitPrice * Quantity;

            public event PropertyChangedEventHandler PropertyChanged;
            private void OnPropertyChanged([CallerMemberName] string name = null)
            {
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
            }
        }

        public class MasterCardItem
        {
            public User Master { get; set; }
            public List<ServiceType> Services { get; set; }
            public ServiceType SelectedService { get; set; }
            public string ServicesSummary => "Услуги: " + string.Join(", ", Services.Select(s => s.Name));
        }

        public class ClientOption
        {
            public int Id { get; set; }
            public User User { get; set; }
            public string DisplayText { get; set; }
        }

        public class AppointmentView
        {
            public int Id { get; set; }
            public Appointment Source { get; set; }
            public string DateText => Source.AppointmentDateTime.ToString("dd.MM.yyyy");
            public string TimeText => Source.AppointmentDateTime.ToString("HH:mm");
            public string DateTimeText => Source.AppointmentDateTime.ToString("dd.MM.yyyy HH:mm");
            public string MasterName { get; set; }
            public string ServiceName { get; set; }
            public string ClientName { get; set; }
            public string PaymentName { get; set; }
            public string StatusName { get; set; }
            public string Comment => Source.Comment ?? "";
        }

        public class ProductView
        {
            public Product Source { get; set; }
            public int Id => Source.Id;
            public string Name => Source.Name;
            public string Description => Source.Description;
            public decimal Price => Source.Price;
            public int DiscountPercent => Source.DiscountPercent;
            public decimal Rating => Source.Rating;
            public string ProductTypeName { get; set; }
            public string ManufacturerName { get; set; }
            public decimal FinalPrice => Core.GetFinalPrice(Source);
            public bool HasBigDiscount => Source.DiscountPercent > 15;
            public bool CanAddToCart => Core.IsAuthorized;
            public string StatusText => Source.IsFrozen ? "Заморожен" : "В продаже";
            public string PriceText => Source.DiscountPercent > 0
                ? $"{FinalPrice:F2} ₽ (-{Source.DiscountPercent}%, было {Source.Price:F2} ₽)"
                : $"{Source.Price:F2} ₽";
        }

        public class OrderView
        {
            public Order Source { get; set; }
            public int Id => Source.Id;
            public string ClientName { get; set; }
            public string ClientPhone { get; set; }
            public DateTime CreatedAt => Source.CreatedAt;
            public DateTime PickupDate => Source.PickupDate;
            public string PaymentName { get; set; }
            public string StatusName { get; set; }
            public string ItemsSummary { get; set; }
            public decimal TotalSum { get; set; }
        }

        public class UserView
        {
            public User Source { get; set; }
            public int Id => Source.Id;
            public string FullName => Source.FullName;
            public string Phone => Source.Phone;
            public string Login => Source.Login;
            public string RoleName { get; set; }
            public string StatusText => Source.IsFrozen ? "Заморожен" : "Активен";
        }
    }