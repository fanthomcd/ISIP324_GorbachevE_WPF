using ISIP324_GorbachevE.Windows;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Runtime.ConstrainedExecution;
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
    /// <summary>
    /// Логика взаимодействия для Order.xaml
    /// </summary>
    public partial class Order : Page
    {
        decimal total = 0;
        int totalA = 0;
        ObservableCollection<CartItem> ciii = new ObservableCollection<CartItem>(Core.Context.CartItem.ToList());
        public Order()
        {
            InitializeComponent();
            OrderItemsList.ItemsSource = ciii;
            this.Loaded += Order_Loaded;
        }

        private void Order_Loaded(object sender, RoutedEventArgs e)
        {
            OrderItemsList.ItemsSource = ciii;
            ciii = new ObservableCollection<CartItem>(Core.Context.CartItem.ToList());
            OrderItemsList.Items.Refresh();
        }

        private void check(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(EmailTBX.Text) || !EmailTBX.Text.Contains('@') || !EmailTBX.Text.Contains('.'))
            {
                FinalTotalText.Text = "Почта инвалид!!!";
                FinalTotalText.Foreground = Brushes.Red;
            }
            else if (string.IsNullOrWhiteSpace(NameTBX.Text))
            {
                FinalTotalText.Text = "Name инвалид!!!";
                FinalTotalText.Foreground = Brushes.Red;
            }
            else if (string.IsNullOrWhiteSpace(AddressTBX.Text))
            {
                FinalTotalText.Text = "Assredd инвалид!!!";
                FinalTotalText.Foreground = Brushes.Red;
            } else
            {
                List<Product> p = Core.Context.Product.ToList();
                foreach (CartItem ci in Core.Context.CartItem.ToList())
                {
                    total += ci.Quantity * (p.Find(pr => pr.Id == ci.ProductId).Price);
                    totalA += ci.Quantity;
                }
                FinalTotalText.Text = $"Общая сумма: {total} ₽";
            }
        }

        private void OrderBTN_Click(object sender, RoutedEventArgs e)
        {
            ISIP324_GorbachevE.Order o = new ISIP324_GorbachevE.Order()
            {
                CustomerName = NameTBX.Text.Trim(),
                Email = EmailTBX.Text.Trim(),
                Address = AddressTBX.Text.Trim(),
                TotalAmount = totalA,
                CreatedAt = DateTime.Now
            };
            Core.Context.Order.Add(o);
            foreach (CartItem ci in Core.Context.CartItem.ToList())
            {
                Product p = Core.Context.Product.FirstOrDefault(pr => pr.Id == ci.ProductId);
                if (p != null)
                {
                    Core.Context.OrderItem.Add(new OrderItem()
                    {
                        Order = o,
                        PriceAtOrder = p.Price,
                        ProductId = ci.ProductId,
                        Quantity = ci.Quantity
                    });
                }
            }
            Core.Context.CartItem.RemoveRange(Core.Context.CartItem);
            Core.Context.SaveChanges();
            MessageBox.Show("Заказ успешно оформлен и сохранен в базу данных!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }
}
