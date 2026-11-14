using ISIP324_GorbachevE.Windows;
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
    /// <summary>
    /// Логика взаимодействия для Tovari.xaml
    /// </summary>
    public partial class Tovari : Page
    {
        List<Product> producti = new List<Product>();
        public Tovari()
        {
            InitializeComponent();
            producti = Core.Context.Product.ToList();
            ProductList.ItemsSource = producti;
        }


        private void ATC_Click(object sender, RoutedEventArgs e)
        {
            Product product = (sender as Button).DataContext as Product;
            var exists = Core.Context.CartItem.FirstOrDefault(c => c.ProductId == product.Id);
            Quantity qw = new Quantity();

            if (qw.ShowDialog() == true)
            {
                if (exists != null)
                {
                    exists.Quantity += qw.SelectedQuantity;
                }
                else
                {
                    Core.Context.CartItem.Add(new CartItem
                    {
                        ProductId = product.Id,
                        Quantity = qw.SelectedQuantity
                    });
                }
            }
            else
            {
                MessageBox.Show("Авторизация не пройдена");
            }

            Core.Context.SaveChanges();

        }
    }
}
