using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ISIP324_GorbachevE.LogicFiles
{
    internal class Game
    {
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
        public Random random = new Random();
        private Player player = Player.GetInstance();
        private int totalSteps = 0;

        public void Battle(int steps)
        {
            Enemy e = steps % 10 != 0 ? EnemyFabric.createEnemy(random, steps) : EnemyFabric.createBoss(random, steps);
            bool playerTurn = true;
            Console.WriteLine($"Встретили врага {e.name}.");
            while (player.isAlive() && e.isAlive())
            {
                Console.WriteLine("     HP:");
                Console.WriteLine($"Enemy HP: {e.health}/{e.maxHealth}");
                Console.WriteLine($"Player HP: {player.health}/{player.maxHealth}");
                if (player.isFrosen)
                {
                    playerTurn = false;
                    Console.WriteLine("Подморозили вас конешно");
                    player.isFrosen = false;
                    player.isDefencing = false;
                    e.Attack(player, random);
                }
                else
                {
                    if (playerTurn)
                    {
                        uint action;
                        do
                        {
                            action = Checker.check("Чд кд? 0 - attack, 1 - defense ");
                        } while (action > 2);
                        if (action == 0) { Console.WriteLine($"Player атакует {e.name}!"); player.Attack(e, random); }
                        if (action == 1) { player.Defense(); Console.WriteLine("Обороняемся"); }
                    }
                    if (!playerTurn)
                    {
                        Console.WriteLine($"{e.name} атакует Player!");
                        e.Attack(player, random);
                    }
                    playerTurn = !playerTurn;
                }
            }
            if (player.isAlive()) Console.WriteLine($"Хороший Player! Ты победил {e.name}!"); else Console.WriteLine($"Твоя смерть - {e.name}. Rest in peace, Player");
        }
        public void Chest()
        {
            Console.WriteLine("Вы нашли сундук! Содержимое:");
            int sod = random.Next(0, 3);
            switch (sod)
            {
                case 0: player.Heal(); return;
                case 1: player.EquipWeapon(weapons[random.Next(0, weapons.Count)]); return;
                case 2: player.EquipEquipment(equipment[random.Next(0, equipment.Count)]); return;
            }
        }

        public void Start()
        {
            while (player.isAlive())
            {
                totalSteps++;
                Console.WriteLine($"Ход №{totalSteps}");
                int e = random.Next(0, 2);
                if (e == 0 && totalSteps % 10 != 0) Chest();
                if (e == 1 || totalSteps % 10 == 0) Battle(totalSteps);
            }
            Console.WriteLine($"You died. Total steps: {totalSteps}");
        }
    }
}
}
