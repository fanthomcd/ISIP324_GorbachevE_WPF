using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ISIP324_GorbachevE.LogicFiles
{
    static public class EnemyFabric
    {
        private static int lastEnemyType = -1;
        private static int lastBossType = -1;

        static public Enemy createEnemy(Random rand, int steps)
        {
            int etype;
            do
            {
                etype = rand.Next(1, 4);
            } while (etype == lastEnemyType);
            lastEnemyType = etype;

            decimal diff = 1 + steps / 50m;
            switch (etype)
            {
                case 1: return new Goblin(rand.Next(40, 60), rand.Next(0, 15), 0.05m, 0.05m, "Гоблин", false);
                case 2: return new Skeleton(rand.Next(20, 50), rand.Next(0, 21), 0.05m, 0.00001m, "Скелет", true);
                case 3: return new Mage(rand.Next(10, 90), rand.Next(1, 33), -0.25m, 0.00000001m, "Маг", false);
                default: return new Gorlanov(rand.Next(50, 150), rand.Next(10, 20), 0.25m, 0.00000001m, "ВВГ", false);
            }
        }

        static public Enemy createBoss(Random rand, int steps)
        {
            int etype;
            do
            {
                etype = rand.Next(1, 5);
            } while (etype == lastBossType);
            lastBossType = etype;

            decimal diff = 1 + steps / 50m;
            switch (etype)
            {
                case 1: return new Gorlanov(rand.Next(50, 150), rand.Next(10, 20), 0.25m, 0.00000001m, "ВВГ", false);
                case 2: return new Pestov(rand.Next(20, 50), rand.Next(0, 21), 0.05m, 0.00001m, "Пестов", true);
                case 3: return new Archmage(rand.Next(10, 90), rand.Next(1, 33), -0.25m, 0.00000001m, "Архимаг", false);
                case 4: return new Kovalskii(rand.Next(20, 50), rand.Next(0, 21), 0.05m, 0.00001m, "Ковальский", true);
                default: return new Gorlanov(999, 99, 0.25m, 0.00000001m, "VVG", false);
            }
        }
    }
}
