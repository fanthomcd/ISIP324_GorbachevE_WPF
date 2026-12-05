using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ISIP324_GorbachevE.LogicFiles
{
    public class Archmage : Mage
    {
        public Archmage(decimal h, decimal d, decimal ap, decimal cc, string n, bool ia) : base(h, d, ap, cc, n, ia)
        {
            health *= 1.8m; maxHealth = health;
            damage *= 1.6m;
            armorPercent *= 1.1m;
            name = "Архимаг C++";
            freezeChance += 0.1m;
            imagePath = "Images/archmageSharp.jpg";
        }
    }
}
