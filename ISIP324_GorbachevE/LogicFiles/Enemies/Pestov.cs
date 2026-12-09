using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ISIP324_GorbachevE.LogicFiles
{
    public class Pestov : Skeleton
    {
        public Pestov(decimal h, decimal d, decimal ap, decimal cc, string n, bool ia) : base(h, d, ap, cc, n, ia)
        {
            health *= 1.3m; maxHealth = health;
            damage *= 1.8m;
            armorPercent *= 0.6m;
            freezeChance += 0.15m;
            name = "Пестов С--";
            imagePath = "Images/arcmageMinusnus.jpg";
        }
    }
}
