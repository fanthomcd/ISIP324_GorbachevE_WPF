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
    /// Логика взаимодействия для TicketChoice.xaml
    /// </summary>
    public partial class TicketChoice : Page
    {
        Session Ses;
        int seat = -1;
        public TicketChoice(Session S, int seatId)
        {
            InitializeComponent();
            Ses = S; seat = seatId;
            HallIdTB.Text = Core.Context.Hall.FirstOrDefault(h => h.Id == Ses.HallId).HallName;
            Movie Fil = Core.Context.Movie.FirstOrDefault(f => f.Id == Ses.MovieId);
            MRatingTB.Text = $"{Fil.Rating.ToString()}/10";
            if (!string.IsNullOrWhiteSpace(Fil.PosterUrl))
            {
                Poster.Source = new BitmapImage(new Uri(Fil.PosterUrl, UriKind.RelativeOrAbsolute));
            }
            MTitleTB.Text = Fil.Title.ToString();
            MAgeRatingTB.Text = Fil.Rating.ToString();
            MDescriptionTB.Text = Fil.Description.ToString();
            TicketPriceTB.Text = $"{Ses.TicketPrice.ToString()} рублёв";
        }

        private void Buyy_Click(object sender, RoutedEventArgs e)
        {
            Core.Context.Ticket.Add(new Ticket() { UserId = Core.CurrentUser.Id, SessionId = Ses.Id, SeatId = seat, PurchaseDate = DateTime.Now, FinalPrice = Ses.TicketPrice});
            Core.Context.SaveChanges();
            NavigationService.Navigate(new MainPage());
        }
    }
}
