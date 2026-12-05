using ISIP324_GorbachevE.LogicFiles;
using ISIP324_GorbachevE.LogicFiles.Utils;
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
    /// Логика взаимодействия для GamePage.xaml
    /// </summary>
    public partial class GamePage : Page
    {
        public Random random = new Random();
        private int totalSteps = 0;
        private Player player = Player.GetInstance();
        public GamePage()
        {
            InitializeComponent();
            DataContext = Logger.Instance;
        }
        public void Start()
        {
            while (player.isAlive())
            {
                totalSteps++;
                Console.WriteLine($"Ход №{totalSteps}");
                int e = random.Next(0, 2);
                if (e == 0 && totalSteps % 10 != 0) Frame.Navigate(new ChestPage(player, random));
                if (e == 1 || totalSteps % 10 == 0) Frame.Navigate(new BattlePage(totalSteps, player, random));
            }
            Console.WriteLine($"You died. Total steps: {totalSteps}");
        }
    }
}
