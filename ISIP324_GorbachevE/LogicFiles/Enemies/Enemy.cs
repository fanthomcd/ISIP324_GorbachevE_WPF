using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ISIP324_GorbachevE.LogicFiles.Utils;

namespace ISIP324_GorbachevE.LogicFiles
{
    public abstract class Enemy : Entity
    {
        public decimal freezeChance;
        public string name { get; set; }
        public bool ignoreArmour;
        public string imagePath;
        public string image => "/" + imagePath;

        public Enemy(decimal h, decimal d, decimal ap, decimal cc, string n, bool ia, decimal fc = -1) : base(h, d, ap, cc)
        {
            name = n; ignoreArmour = ia; freezeChance = fc;
        }

        public override void Attack(Entity kogo, Random rand)
        {
            if (rand.Next(1, 101) > 5)
            {
                if (kogo.isDefencing && rand.Next(1, 101) < 40)
                {
                    Logger.Log("Успешный блок!");
                    kogo.isDefencing = false;
                    return;
                }

                decimal criting = Convert.ToDecimal(rand.Next(1, 101)) / 100m;
                bool crit = (criting < critChance);
                decimal dmg = damage * ((crit ? 1.75m : 1) - (ignoreArmour ? 0 : kogo.armorPercent)) * (kogo.isDefencing ? 1 - rand.Next(40, 70) / 100m : 1) - kogo.armorAbsolute;
                if (dmg < 0) { dmg = 0; }
                Logger.Log($"И наносит {dmg:F1} дамага.");
                if (crit) Logger.Log($"Кританул! ({critChance * 100:F0}%)");
                kogo.health -= dmg;
                if (rand.Next(1, 101) / 100m < freezeChance)
                {
                    kogo.isFrosen = true;
                    Logger.Log("Зима близко! Подморозили крч");
                }
            }
            else
            {
                Logger.Log("Он промахнулся дебил ха-ха");
            }
        }
    }
}