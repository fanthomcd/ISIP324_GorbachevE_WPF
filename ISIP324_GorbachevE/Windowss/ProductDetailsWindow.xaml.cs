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
    public partial class ProductDetailsWindow : Window
    {
        private Product product;

        public ProductDetailsWindow(Product pr)
        {
            product = pr;
            InitializeComponent();

            NameTB.Text = pr.Name;
            TypeTB.Text = $"Тип товара: {pr.ProductType?.Name}";
            ManufacturerTB.Text = $"Производитель: {pr.Manufacturer?.Name}";
            PriceTB.Text = $"Цена: {pr.PriceText}";
            RatingTB.Text = $"Оценка: {pr.Rating:F2}";
            DescriptionTB.Text = string.IsNullOrWhiteSpace(pr.Description) ? "Описание отсутствует." : pr.Description;

            AddCartBTN.IsEnabled = Core.IsAuthorized;
        }

        private void AddCartBTN_Click(object sender, RoutedEventArgs e)
        {
            if (!Core.IsAuthorized) return;
            Core.AddToCart(product);
            MessageBox.Show($"Товар «{product.Name}» добавлен в корзину.");
        }

        private void CloseBTN_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}