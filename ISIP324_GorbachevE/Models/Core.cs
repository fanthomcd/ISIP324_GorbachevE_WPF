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
    public static class Core
    {
        public static CosmicLodgeDatabaseEntities Context = new CosmicLodgeDatabaseEntities();
        public static User CurrentUser { get; set; }
        public static ObservableCollection<CartItem> Cart { get; } = new ObservableCollection<CartItem>();

        public static bool IsAuthorized => CurrentUser != null;
        public static bool IsClient => CurrentUser != null && (CurrentUser.RoleId == 1 || CurrentUser.RoleId == 5);
        public static bool IsMaster => CurrentUser != null && CurrentUser.RoleId == 2;
        public static bool IsManager => CurrentUser != null && CurrentUser.RoleId == 3;
        public static bool IsAdmin => CurrentUser != null && CurrentUser.RoleId == 4;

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
        public decimal UnitPrice => Product.FinalPrice;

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
}

namespace ISIP324_GorbachevE
{
    public partial class User
    {
        public string StatusText => IsFrozen ? "Заморожен" : "Активен";
        public string DisplayInfo => Id == 0 ? FullName : $"{FullName} ({Phone})";
        public List<ServiceType> AvailableServices { get; set; }
        public ServiceType SelectedService { get; set; }
        public string ServicesSummary => AvailableServices != null
            ? "Услуги: " + string.Join(", ", AvailableServices.Select(s => s.Name))
            : "";
    }

    public partial class ServiceType
    {
        public bool IsSelected { get; set; }
    }

    public partial class Appointment
    {
        public string DateText => AppointmentDateTime.ToString("dd.MM.yyyy");
        public string TimeText => AppointmentDateTime.ToString("HH:mm");
        public string DateTimeText => AppointmentDateTime.ToString("dd.MM.yyyy HH:mm");

        public string MasterName
        {
            get
            {
                if (User != null && User.Id == MasterUserId) return User.FullName;
                if (User1 != null && User1.Id == MasterUserId) return User1.FullName;
                return Models.Core.Context.User.FirstOrDefault(u => u.Id == MasterUserId)?.FullName ?? "";
            }
        }

        public string ClientName
        {
            get
            {
                if (!ClientUserId.HasValue) return "Свободно";
                if (User != null && User.Id == ClientUserId.Value) return User.FullName;
                if (User1 != null && User1.Id == ClientUserId.Value) return User1.FullName;
                return Models.Core.Context.User.FirstOrDefault(u => u.Id == ClientUserId.Value)?.FullName ?? "Свободно";
            }
        }
    }

    public partial class Product
    {
        public decimal FinalPrice => Math.Round(Price * (100 - DiscountPercent) / 100m, 2);
        public bool HasBigDiscount => DiscountPercent > 15;
        public bool CanAddToCart => Models.Core.IsAuthorized;
        public string StatusText => IsFrozen ? "Заморожен" : "В продаже";
        public string PriceText => DiscountPercent > 0 ? $"{FinalPrice:F2} ₽ (-{DiscountPercent}%, было {Price:F2} ₽)" : $"{Price:F2} ₽";
    }

    public partial class Order
    {
        public decimal TotalSum => OrderProduct != null ? OrderProduct.Sum(x => x.UnitPrice * x.Quantity) : 0;
        public string ItemsSummary => OrderProduct != null
            ? string.Join(", ", OrderProduct.Select(x => $"{(x.Product != null ? x.Product.Name : "Товар")} x{x.Quantity}"))
            : "";
    }
}