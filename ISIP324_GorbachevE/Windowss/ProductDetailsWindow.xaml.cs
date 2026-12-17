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
        private ProductView productView;

        public ProductDetailsWindow(ProductView pv)
        {
            productView = pv;
            InitializeComponent();

            NameTB.Text = pv.Name;
            TypeTB.Text = $"Тип товара: {pv.ProductTypeName}";
            ManufacturerTB.Text = $"Производитель: {pv.ManufacturerName}";
            PriceTB.Text = $"Цена: {pv.PriceText}";
            RatingTB.Text = $"Оценка: {pv.Rating:F2}";
            DescriptionTB.Text = string.IsNullOrWhiteSpace(pv.Description) ? "Описание отсутствует." : pv.Description;

            AddCartBTN.IsEnabled = Core.IsAuthorized;
        }

        private void AddCartBTN_Click(object sender, RoutedEventArgs e)
        {
            if (!Core.IsAuthorized) return;
            Core.AddToCart(productView.Source);
            MessageBox.Show($"Товар «{productView.Name}» добавлен в корзину.");
        }

        private void CloseBTN_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}