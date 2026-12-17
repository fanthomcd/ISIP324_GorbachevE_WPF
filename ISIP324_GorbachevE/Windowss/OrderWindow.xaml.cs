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
using System.Windows.Shapes;

namespace ISIP324_GorbachevE.Windowss
{
    public partial class OrderWindow : Window
    {
        public OrderWindow()
        {
            InitializeComponent();

            decimal total = Core.Cart.Sum(c => c.TotalPrice);
            SumTB.Text = $"Сумма заказа: {total:F2} ₽";

            PickupDP.DisplayDateStart = DateTime.Today;
            PickupDP.DisplayDateEnd = DateTime.Today.AddDays(7);
            PickupDP.SelectedDate = DateTime.Today.AddDays(1);

            PaymentMethodCB.ItemsSource = Core.Context.Set<PaymentMethod>().ToList();
            PaymentMethodCB.SelectedIndex = 0;
        }

        private void ConfirmBTN_Click(object sender, RoutedEventArgs e)
        {
            if (!PickupDP.SelectedDate.HasValue)
            {
                MessageBox.Show("Выберите дату получения.");
                return;
            }

            DateTime pickup = PickupDP.SelectedDate.Value.Date;
            if (pickup < DateTime.Today || pickup > DateTime.Today.AddDays(7))
            {
                MessageBox.Show("Дату получения можно выбрать не более чем на 7 дней от сегодняшнего дня.");
                return;
            }

            var payment = PaymentMethodCB.SelectedItem as PaymentMethod;
            if (payment == null)
            {
                MessageBox.Show("Выберите способ оплаты.");
                return;
            }

            var order = new Order
            {
                UserId = Core.CurrentUser.Id,
                CreatedAt = DateTime.Now,
                PickupDate = pickup,
                PaymentMethodId = payment.Id,
                OrderStatusId = 1 // Ожидает выдачи
            };
            Core.Context.Set<Order>().Add(order);
            Core.Context.SaveChanges();

            foreach (var item in Core.Cart)
            {
                Core.Context.Set<OrderProduct>().Add(new OrderProduct
                {
                    OrderId = order.Id,
                    ProductId = item.Product.Id,
                    Quantity = item.Quantity,
                    UnitPrice = item.UnitPrice
                });
            }
            Core.Context.SaveChanges();

            Core.Cart.Clear();
            MessageBox.Show("Заказ успешно оформлен!");
            DialogResult = true;
            Close();
        }

        private void CancelBTN_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}