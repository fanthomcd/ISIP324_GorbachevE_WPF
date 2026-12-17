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
        public partial class ProductsPage : Page
        {
            private bool isLoading;

            public ProductsPage()
            {
                InitializeComponent();
            }

            private void Page_Loaded(object sender, RoutedEventArgs e)
            {
                CartBTN.Visibility = Core.IsAuthorized ? Visibility.Visible : Visibility.Collapsed;
                LoadFilters();
                LoadProducts();
            }

            private void LoadFilters()
            {
                isLoading = true;
                var types = Core.Context.Set<ProductType>().OrderBy(t => t.Name).ToList();
                types.Insert(0, new ProductType { Id = 0, Name = "Все типы" });
                ProductTypeCB.ItemsSource = types;
                ProductTypeCB.SelectedIndex = 0;

                var manufacturers = Core.Context.Set<Manufacturer>().OrderBy(m => m.Name).ToList();
                manufacturers.Insert(0, new Manufacturer { Id = 0, Name = "Все производители" });
                ManufacturerCB.ItemsSource = manufacturers;
                ManufacturerCB.SelectedIndex = 0;

                RatingSortCB.SelectedIndex = 0;
                isLoading = false;
            }

            private void LoadProducts()
            {
                if (isLoading || SearchTBX == null || ProductsLB == null) return;

                string search = SearchTBX.Text.Trim().ToLower();
                int typeId = (ProductTypeCB.SelectedItem as ProductType)?.Id ?? 0;
                int manId = (ManufacturerCB.SelectedItem as Manufacturer)?.Id ?? 0;

                var types = Core.Context.Set<ProductType>().ToList();
                var mans = Core.Context.Set<Manufacturer>().ToList();
                var list = Core.Context.Set<Product>().Where(p => !p.IsFrozen).ToList();

                if (!string.IsNullOrEmpty(search))
                    list = list.Where(p => p.Name.ToLower().Contains(search)).ToList();

                if (typeId > 0)
                    list = list.Where(p => p.ProductTypeId == typeId).ToList();

                if (manId > 0)
                    list = list.Where(p => p.ManufacturerId == manId).ToList();

                switch (RatingSortCB.SelectedIndex)
                {
                    case 1: list = list.OrderByDescending(p => p.Rating).ToList(); break;
                    case 2: list = list.OrderBy(p => p.Rating).ToList(); break;
                    default: list = list.OrderBy(p => p.Name).ToList(); break;
                }

                ProductsLB.ItemsSource = list.Select(p => new ProductView
                {
                    Source = p,
                    ProductTypeName = types.FirstOrDefault(t => t.Id == p.ProductTypeId)?.Name,
                    ManufacturerName = mans.FirstOrDefault(m => m.Id == p.ManufacturerId)?.Name
                }).ToList();
            }

            private void Filter_Changed(object sender, RoutedEventArgs e)
            {
                LoadProducts();
            }

            private void DetailsBTN_Click(object sender, RoutedEventArgs e)
            {
                var item = (sender as Button)?.DataContext as ProductView;
                if (item == null) return;

                var win = new ProductDetailsWindow(item);
                win.ShowDialog();
            }

            private void AddToCartBTN_Click(object sender, RoutedEventArgs e)
            {
                if (!Core.IsAuthorized)
                {
                    MessageBox.Show("Добавление в корзину доступно только после авторизации.");
                    return;
                }

                var item = (sender as Button)?.DataContext as ProductView;
                if (item == null) return;

                Core.AddToCart(item.Source);
                MessageBox.Show($"Товар «{item.Name}» добавлен в корзину.");
            }

            private void CartBTN_Click(object sender, RoutedEventArgs e)
            {
                if (!Core.IsAuthorized)
                {
                    MessageBox.Show("Корзина доступна только после авторизации.");
                    return;
                }
                NavigationService.Navigate(new CartPage());
            }

            private void BackBTN_Click(object sender, RoutedEventArgs e)
            {
                if (NavigationService != null && NavigationService.CanGoBack)
                    NavigationService.GoBack();
            }
        }
    }