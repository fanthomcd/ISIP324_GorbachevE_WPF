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
using ISIP324_GorbachevE.LogicFiles;
using ISIP324_GorbachevE.LogicFiles.Utils;

namespace ISIP324_GorbachevE.Pages
{
    public partial class EndPage : Page
    {
        public EndPage()
        {
            InitializeComponent();
        }

        private void Restart_Click(object sender, RoutedEventArgs e)
        {
            Logger.Instance.StatusText = "Новая игра!\n";
            Player.GetInstance().Reset();
            NavigationService.Navigate(new GamePage());
        }
    }
}
