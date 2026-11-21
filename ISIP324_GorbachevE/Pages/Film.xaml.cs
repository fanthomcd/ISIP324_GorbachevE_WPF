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
    /// Логика взаимодействия для Film.xaml
    /// </summary>
    public partial class Film : Page
    {
        Movie Fil;
        public Film(int? filmId)
        {
            InitializeComponent();
            Fil = Core.Context.Movie.ToList().FirstOrDefault(f => f.Id == filmId);
            this.Loaded += Film_Loaded;
            HLB.ItemsSource = Core.Context.Session.Where(s => s.MovieId == Fil.Id).ToList();
        }

        private void Film_Loaded(object sender, RoutedEventArgs e)
        {
            DateTB.Text = Fil.ReleaseDate.ToString();
            DescriptionTB.Text = Fil.Description.ToString();
            RatingTB.Text = $"{Fil.Rating.ToString()}/10";
            TitleTB.Text = Fil.Title.ToString();
            JenreTB.Text = string.Join(", ", Fil.Genre.Select(g => g.Name));
            if (!string.IsNullOrWhiteSpace(Fil.PosterUrl))
            {
                Poster.Source = new BitmapImage(new Uri(Fil.PosterUrl, UriKind.RelativeOrAbsolute));
            }

        }

        private void Back_Click(object sender, RoutedEventArgs e)
        {
            NavigationService?.GoBack();
        }
        private void TicketBTN_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.Tag != null)
            {
                if (Core.CurrentUser != null)
                {
                    int sessionId = Convert.ToInt32(btn.Tag);
                    NavigationService.Navigate(new ChosenSession(sessionId));
                } else
                {
                    MessageBox.Show("ТЫЫЫЫ НЕ ЗАЛОГИНИЛСЯ!", "Сволочь, а", MessageBoxButton.OK, MessageBoxImage.Information);

                }
            }
        }
    }
}
