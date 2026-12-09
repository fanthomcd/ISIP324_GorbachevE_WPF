using ISIP324_GorbachevE.LogicFiles.Utils;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ISIP324_GorbachevE.LogicFiles
{
    public class Player : Entity
    {
        private Player(decimal h, decimal d, decimal ap, decimal cc) : base(h, d, ap, cc)
        {
            Reset();
        }

        private static Player _instance = new Player(100, 0, 0, 0);
        public static Player GetInstance() { return _instance; }

        public Weapon weapon;
        public Equipment equip;

        public void Reset()
        {
            maxHealth = 100;
            health = 100;
            isDefencing = false;
            isFrosen = false;
            EquipWeapon(new Weapon("Плевок", 20, 0.01m));
            EquipEquipment(new Equipment("Голый", 0.5m, 1m));
        }

        public override void Attack(Entity kogo, Random rand)
        {
            if (rand.Next(1, 101) > 5)
            {
                decimal dmg = damage * (1 - kogo.armorPercent);
                kogo.health -= dmg;
                Logger.Log($"И наносит {dmg:F1} дамага!");
            }
            else { Logger.Log("Ты промахнулся дебил ха-ха"); }
        }

        public void Defense()
        {
            this.isDefencing = true;
        }

        public void Heal()
        {
            health = maxHealth;
            Logger.Log("Напились зелья. Снова максхп.");
        }

        public bool EquipWeapon(Weapon we)
        {
            this.weapon = we;
            this.damage = we.damage;
            this.critChance = we.critChance;
            Logger.Log($"Equipped {we.name}!");
            return true;
        }

        public void EquipEquipment(Equipment eq)
        {
            this.equip = eq;
            this.armorAbsolute = eq.armorAbsolute;
            this.armorPercent = eq.armorPercent;
            Logger.Log($"Equipped {eq.name}!");
        }
    }
}