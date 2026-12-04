using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ISIP324_GorbachevE.LogicFiles
{
    internal class Player
    {
        private Player(decimal h, decimal d, decimal ap, decimal cc) : base(h, d, ap, cc)
        {
            this.EquipWeapon(new Weapon("Плевок", 20, 0.01m));
            this.EquipEquipment(new Equipment("Голый", 0.5m, 1m));
        }
        private static Player _instance = new Player(100, 0, 0, 0);
        public static Player GetInstance() { return _instance; }
        public Weapon weapon;
        public Equipment equip;
        public override void Attack(Entity kogo, Random rand)
        {
            if (rand.Next(1, 101) > 5)
            {
                decimal dmg = damage * (1 - kogo.armorPercent);
                kogo.health -= dmg;
                Console.WriteLine($"И наносит {dmg} дамага!");
            }
            else { Console.WriteLine("Ты промахнулся дебил ха-ха"); }
        }
        public void Defense()
        {
            this.isDefencing = true;
        }
        public void Heal()
        {
            health = maxHealth;
            Console.WriteLine("Напились зелья. Снова максхп.");
        }
        public bool EquipWeapon(Weapon we)
        {
            if (this.weapon != null)
            {
                Console.WriteLine($"Новое оружие: {we.name}, его урон: {we.damage}, крит.шанс: {we.critChance}.");
                Console.WriteLine($"Текущее оружие: {weapon.name}, его урон: {weapon.damage}, крит.шанс: {weapon.critChance}.");
                uint action = Checker.check("Equip? 0/1  ");
                if (action == 1)
                {
                    this.weapon = we;
                    this.damage = we.damage;
                    this.critChance = we.critChance;
                    Console.WriteLine($"Equipped {weapon.name}!");
                    return true;
                }
                else
                {
                    Console.WriteLine("Не надел. Ну и ладно.");
                    return false;
                }
            }
            else
            {
                this.weapon = we;
                this.damage = we.damage;
                this.critChance = we.critChance;
                return true;
            }
        }
        public bool EquipEquipment(Equipment eq)
        {
            if (this.equip != null)
            {
                Console.WriteLine($"Новое equipment: {eq.name}, процент брони: {eq.armorPercent}, абсолют брони: {eq.armorAbsolute}.");
                Console.WriteLine($"Текующее equipment: {equip.name}, процент брони: {equip.armorPercent}, абсолют брони: {equip.armorAbsolute}.");
                uint action = Checker.check("Equip? 0/1  ");
                if (action == 1)
                {
                    this.equip = eq;
                    this.armorPercent = eq.armorPercent;
                    this.armorAbsolute = eq.armorAbsolute;
                    Console.WriteLine($"Equipped {eq.name}!");
                    return true;
                }
                else
                {
                    Console.WriteLine("Не надел. Ну и ладно.");
                    return false;
                }
            }
            else
            {
                this.equip = eq;
                this.armorPercent = eq.armorPercent;
                this.armorAbsolute = eq.armorAbsolute;
                return true;
            }
        }
    }
}
