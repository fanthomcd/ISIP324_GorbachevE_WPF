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
    /// Логика взаимодействия для ChestPage.xaml
    /// </summary>
    public partial class ChestPage : Page
    {
        Player player;
        Random random;
        Weapon we; Equipment eq;
        bool isWeapon;
        List<Weapon> weapons = new List<Weapon>()
            {
            new Weapon("Пукалка", 2, 0.1m),
            new Weapon("Волына", 15, 0.66m),
            new Weapon("Палочка выручалочка", 5, 0.77m),
            new Weapon("Мороженое 48 копеек", 48, 0.048m),
            new Weapon("RTX 5090", 50, 0.90m),
            new Weapon("Святая мать", 1, 1m),
            new Weapon("уярик", 40, 0.4m),
            new Weapon("Хомяк", 66, 0.96m),
            new Weapon("Ручка", 2, 0.3m),
            new Weapon("Топор Рыкарей", 33, 0.33m),
            new Weapon("Пёся", 1000, 1m),
            };

        List<Equipment> equipment = new List<Equipment>()
            {
            new Equipment("Обычная броня", 0.05m, 1),
            new Equipment("Коcоворотка", 0.15m, 2),
            new Equipment("Железная дева", 0.1m, 5),
            new Equipment("Стальные яйца", 0.88m, 0.88m),
            new Equipment("Мифриловая броня", 0.2m, 10),
            new Equipment("Драконья броня", 0.3m, 20),
            new Equipment("Броня из попы тролля", 0.4m, 5),
            new Equipment("Броня из пёси", 0.77m, 10),
            new Equipment("БДСМ-Костюм", -0.25m, 60),
            new Equipment("Фурсьют", -1m, -50),
            };
        public ChestPage(Player pl, Random rnd )
        {
            player = pl; random = rnd;
            InitializeComponent();
            Console.WriteLine("Вы нашли сундук! Содержимое:");
            int sod = random.Next(0, 3);

            switch (sod)
            {
                case 0: player.Heal(); return;
                case 1: this.EquipWeapon(weapons[random.Next(0, weapons.Count)]); return;
                case 2:this.EquipEquipment(equipment[random.Next(0, equipment.Count)]); return;
            }
        }

        private void EquipEquipment(Equipment equipment)
        {
            eq = equipment;
            ChestContentNameTB.Text = equipment.name;
            ChestContentState1TB.Text = $"Процент Брони: {equipment.armorPercent*100}%";
            ChestContentState2TB.Text = $"Абсолютная роня: {equipment.armorAbsolute}";
            isWeapon = false;
        }

        private void EquipWeapon(Weapon weapon)
        {
            we = weapon;
            ChestContentNameTB.Text = weapon.name;
            ChestContentState1TB.Text = $"Урон: {weapon.damage}";
            ChestContentState2TB.Text = $"Шанс критического удара: {weapon.critChance}";
            isWeapon = true;
        }

        private void TakeBTN_Click(object sender, RoutedEventArgs e)
        {
            if (isWeapon)
            {
                player.EquipWeapon(we);
            } else
            {
                player.EquipEquipment(eq);
            }
        }

        private void ThrowBTN_Click(object sender, RoutedEventArgs e)
        {
            Logger.Log("Ну ладно");
        }
    }
}
