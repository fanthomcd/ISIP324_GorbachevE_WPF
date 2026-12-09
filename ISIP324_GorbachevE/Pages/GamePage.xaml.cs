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
    public partial class GamePage : Page
    {
        public Random random = new Random(); 
        private int totalSteps = 0;
        private bool? wasLastChest = null;
        private Player player = Player.GetInstance();
        public GamePage()
        {
            InitializeComponent();
            DataContext = Logger.Instance;
            UpdateUI();
            NextStep();
        }

        public void UpdateUI()
        {
            decimal hp = player.health < 0 ? 0 : player.health;
            HealthTB.Text = $"HP: {hp:F0}/{player.maxHealth:F0}";
            HealthPB.Maximum = (double)player.maxHealth;
            HealthPB.Value = (double)hp;

            WNameTB.Text = player.weapon.name;
            WDamageTB.Text = $"Урон: {player.weapon.damage}";
            WCritChanceTB.Text = $"Крит: {player.weapon.critChance * 100:F0}%";

            ENameTB.Text = player.equip.name;
            EArmorPercentTB.Text = $"Броня: {player.equip.armorPercent * 100:F0}%";
            EArmorAbsoluteTB.Text = $"Абс: {player.equip.armorAbsolute}";
        }

        public void NextStep()
        {
            UpdateUI();

            if (!player.isAlive())
            {
                Logger.Log($"Вы погибли. Пройдено этажей: {totalSteps}");
                NavigationService?.Navigate(new EndPage());
                return;
            }

            totalSteps++;
            FloorTB.Text = $"Этаж №{totalSteps}";
            Logger.Log($"--- Этаж №{totalSteps} ---");

            bool isChest;
            if (totalSteps % 10 == 0)
            {
                isChest = false; 
            }
            else if (wasLastChest == null)
            {
                isChest = random.Next(0, 2) == 0; 
            }
            else
            {
                isChest = !wasLastChest.Value; 
            }

            wasLastChest = isChest;

            if (isChest)
                Frame.Navigate(new ChestPage(player, random, this));
            else
                Frame.Navigate(new BattlePage(totalSteps, player, random, this));
        }
        private void Logi_SizeChanged(object sender, System.Windows.SizeChangedEventArgs e)
        {
            LogScroll.ScrollToBottom();
        }
    }
}