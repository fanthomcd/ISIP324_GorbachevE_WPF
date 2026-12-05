using ISIP324_GorbachevE.LogicFiles.Utils;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ISIP324_GorbachevE.LogicFiles
{
    public abstract class Entity : Notifier
    {
        public decimal maxHealth;
        public decimal health;
        public decimal damage;
        public decimal armorPercent;
        public decimal armorAbsolute = 0;
        public decimal critChance;
        public bool isDefencing;
        public bool isFrosen = false;
        public abstract void Attack(Entity kogo, Random rand);
        public Entity(decimal h, decimal d, decimal ap, decimal cc)
        {
            maxHealth = h; health = h; damage = d; armorPercent = ap; critChance = cc;
        }
        public bool isAlive()
        {
            return health > 0;
        }
    }
}
