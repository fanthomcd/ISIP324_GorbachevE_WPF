using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ISIP324_GorbachevE.LogicFiles
{
    public class Gorlanov : Goblin
    {
        public Gorlanov(decimal h, decimal d, decimal ap, decimal cc, string n, bool ia) : base(h, d, ap, cc, n, ia)
        {
            health *= 2; maxHealth = health;
            damage *= 1.5m;
            armorPercent *= 1.2m;
            critChance += 0.1m;
            name = "ВВГ";
            imagePath = "Images/vvg.jpg";
        }
    }
}
