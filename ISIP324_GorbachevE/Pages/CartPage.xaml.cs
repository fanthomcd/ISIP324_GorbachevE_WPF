using ISIP324_GorbachevE.Models;
using ISIP324_GorbachevE.Windowss;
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
    public partial class CartPage : Page
    {
        public CartPage()
        {
            InitializeComponent();
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            if (!Core.IsAuthorized)
            {
                MessageBox.Show("Корзина доступна только после авторизации.");
                if (NavigationService != null && NavigationService.CanGoBack)
                    NavigationService.GoBack();
                return;
            }

            CartLB.ItemsSource = Core.Cart;
            UpdateTotal();
        }

        private void UpdateTotal()
        {
            decimal total = Core.Cart.Sum(c => c.TotalPrice);
            TotalTB.Text = $"Итого: {total:F2} ₽";
        }

        private void PlusBTN_Click(object sender, RoutedEventArgs e)
        {
            var item = (sender as Button)?.DataContext as CartItem;
            if (item == null) return;
            item.Quantity++;
            UpdateTotal();
        }

        private void MinusBTN_Click(object sender, RoutedEventArgs e)
        {
            var item = (sender as Button)?.DataContext as CartItem;
            if (item == null) return;
            if (item.Quantity > 1)
                item.Quantity--;
            else
                Core.Cart.Remove(item);
            UpdateTotal();
        }

        private void RemoveBTN_Click(object sender, RoutedEventArgs e)
        {
            var item = (sender as Button)?.DataContext as CartItem;
            if (item == null) return;
            Core.Cart.Remove(item);
            UpdateTotal();
        }

        private void OrderBTN_Click(object sender, RoutedEventArgs e)
        {
            if (Core.Cart.Count == 0)
            {
                MessageBox.Show("Корзина пуста.");
                return;
            }

            var win = new OrderWindow();
            if (win.ShowDialog() == true)
                UpdateTotal();
        }

        private void BackBTN_Click(object sender, RoutedEventArgs e)
        {
            if (NavigationService != null && NavigationService.CanGoBack)
                NavigationService.GoBack();
        }
    }
}