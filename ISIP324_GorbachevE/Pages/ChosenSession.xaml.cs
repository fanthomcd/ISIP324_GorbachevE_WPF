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

namespace ISIP324_GorbachevE.Pages
{
    /// <summary>
    /// Логика взаимодействия для ChosenSession.xaml
    /// </summary>
    public partial class ChosenSession : Page
    {
        Session Ses;
        int selectedSeat = -1;
        public ChosenSession(int sid)
        {
            InitializeComponent();
            Ses = Core.Context.Session.FirstOrDefault(s => s.Id == sid);
            HallIdTB.Text = Core.Context.Hall.FirstOrDefault(h => h.Id == Ses.HallId).HallName;
            Movie Fil = Core.Context.Movie.FirstOrDefault(f =>  f.Id == Ses.MovieId);
            MRatingTB.Text = $"{Fil.AgeRating.ToString()}/10";
            if (!string.IsNullOrWhiteSpace(Fil.PosterUrl))
            {
                Poster.Source = new BitmapImage(new Uri(Fil.PosterUrl, UriKind.RelativeOrAbsolute));
            }
            MTitleTB.Text = Fil.Title.ToString();
            MAgeRatingTB.Text = Fil.Rating.ToString();
            MDescriptionTB.Text = Fil.Description.ToString();
            TicketPriceTB.Text = $"{Ses.TicketPrice.ToString()} рублёв";
            JenresTB.Text = string.Join(", ", Fil.Genre.Select(g => g.Name));
            sidushki();
        }
        public void sidushki()
        {
            Siduchki.Children.Clear();
            Hall Hal = Core.Context.Hall.FirstOrDefault(h => h.Id == Ses.HallId);
            List<int> bookedSeats = Core.Context.Ticket.Where(t => t.SessionId == Ses.Id).Select(t => t.SeatId).ToList();

            var hallSeats = Core.Context.Seat.Where(s => s.HallId == Ses.HallId).ToList();

            for (int i = 1; i <= Hal.RowsCount; i++)
            {
                StackPanel bsp = new StackPanel();
                bsp.HorizontalAlignment = HorizontalAlignment.Center;
                bsp.Orientation = Orientation.Horizontal;
                Siduchki.Children.Add(bsp);
                for (int j = 1; j <= Hal.SeatsPerRow; j++)
                {
                    var seat = hallSeats.FirstOrDefault(s => s.RowNumber == i && s.SeatNumber == j);
                    if (seat == null) continue;
                    int tag = seat.Id;
                    if (bookedSeats.Contains(tag) && HideOccupied.IsChecked == true) continue;

                    Button sidushka = new Button()
                    {
                        Content = j.ToString(),
                        Tag = tag,
                        Width = 40,
                        Height = 40,
                    };
                    if (bookedSeats.Contains(tag))
                    {
                        sidushka.Background = Brushes.Gray;
                        sidushka.IsEnabled = false;
                    }
                    else if (selectedSeat == tag)
                    {
                        sidushka.Background = Brushes.Gold;
                        sidushka.Click += sidushki_click;
                    } else
                    {
                        sidushka.Background = Brushes.White;
                        sidushka.Click += sidushki_click;
                    }
                    bsp.Children.Add(sidushka);
                }
            }
        }
        private void sidushki_click(object sender, EventArgs e)
        {
            if (sender as Button == null) return;
            selectedSeat = Convert.ToInt32((sender as Button).Tag);
            sidushki();
        }

        private void Buy_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new TicketChoice(Ses, selectedSeat));
        }

        private void HideOccupied_Click(object sender, RoutedEventArgs e)
        {
            sidushki();
        }
    }
}
