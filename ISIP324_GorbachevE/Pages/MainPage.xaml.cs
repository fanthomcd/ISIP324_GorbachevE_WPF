using System;
using System.Collections;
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

namespace ISIP324_GorbachevE.Pages
{
    /// <summary>
    /// Логика взаимодействия для MainPage.xaml
    /// </summary>
    public partial class MainPage : Page
    {
        List<Movie> filmi = Core.Context.Movie.ToList();
        List<string> SortTypes = new List<string>() { "Rating", "Title" };
        public MainPage()
        {
            InitializeComponent();
            FLB.ItemsSource = filmi;
            SortCB.ItemsSource = SortTypes;
        }

        public void ApplySort(string sortOption)
        {
            if (Core.Context.Movie.ToList() == null) return;

            List<Movie> ms = Core.Context.Movie.ToList();

            switch (sortOption)
            {
                case "Title":
                    ms = ms.OrderBy(m => m.Title).ToList();
                    break;
                case "Rating":
                    ms = ms.OrderByDescending(m => m.Rating).ToList();
                    break;
                default:
                    break;
            }

            FLB.ItemsSource = ms;
        }

        internal void ApplySearch(string searchZapros)
        {
            List<Movie> ms = Core.Context.Movie.ToList();
            ms = ms.FindAll(m => m.Title.Contains(searchZapros));
            FLB.ItemsSource = ms;
        }
        private void SearchBTN_Click(object sender, RoutedEventArgs e)
        {
                string searchZapros = SearchTBX.Text;

                if (!string.IsNullOrEmpty(searchZapros))
                {
                    ApplySearch(searchZapros);
                }
        }

        private void SortCB_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
                string selectedSort = SortCB.SelectedItem.ToString();

                if (!string.IsNullOrEmpty(selectedSort))
                {
                    ApplySort(selectedSort);
                }
        }
        private void TicketBTN_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.Tag != null)
            {
                int filmId = Convert.ToInt32(btn.Tag);
                NavigationService.Navigate(new Film(filmId));
            }
        }
    }
}
