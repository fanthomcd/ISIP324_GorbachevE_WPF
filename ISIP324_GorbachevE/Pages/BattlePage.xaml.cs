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
    /// Логика взаимодействия для BattlePage.xaml
    /// </summary>
    public partial class BattlePage : Page
    {
        int steps;
        Player player;
        Random random;
        List<Enemy> enemies = new List<Enemy>(); 

        public BattlePage(int ts, Player pl, Random rd)
        {
            steps = ts;
            player = pl;
            random = rd;
            InitializeComponent();
            StartBattle(); 
        }

        private void StartBattle()
        {
            int count = steps % 10 == 0 ? 1 : random.Next(1, 4);
            for (int i = 0; i < count; i++)
            {
                Enemy e = steps % 10 != 0 ? EnemyFabric.createEnemy(random, steps) : EnemyFabric.createBoss(random, steps);
                Logger.Log($"Встретили врага {e.name}.");
                enemies.Add(e);
            }
            EnemiesB.ItemsSource = enemies;
        }

        private void Attack_Click(object sender, RoutedEventArgs e)
        {
            Enemy target = EnemiesB.SelectedItem as Enemy;
            if (target == null || !target.isAlive())
            {
                Logger.Log("Выберите живого врага для атаки!");
                return;
            }

            player.Attack(target, random);
            EnemiesB.Items.Refresh();

            EndPlayerTurn();
        }


        private void Defence_Click(object sender, RoutedEventArgs e)
        {
            player.Defense();
            EndPlayerTurn();
        }

        private void EndPlayerTurn()
        {
            if (!AnyEnemyAlive())
            {
                Logger.Log("Победа! Все враги повержены.");
                SetButtonsEnabled(false);
                return;
            }

            EnemiesTurn();
        }

        private void EnemiesTurn()
        {
            SetButtonsEnabled(false);
            foreach (Enemy e in enemies)
            {
                if (e.isAlive())
                {
                    Logger.Log($"{e.name} атакует!");
                    e.Attack(player, random);
                }
                if (!player.isAlive())
                {
                    Logger.Log("Вы погибли...");
                    return;
                }
            }

            if (player.isFrosen)
            {
                Logger.Log("Подморозили вас конечно! Пропуск хода.");
                player.isFrosen = false;
                player.isDefencing = false;
                EnemiesTurn(); // Враги бьют снова
                return;
            }

            // Возвращаем управление игроку
            SetButtonsEnabled(true);
        }

        private bool AnyEnemyAlive()
        {
            return enemies.Any(e => e.isAlive());
        }

        private void SetButtonsEnabled(bool isEnabled)
        {
            AttackBTN.IsEnabled = isEnabled;
            DefenseBTN.IsEnabled = isEnabled;
        }
    }
}
