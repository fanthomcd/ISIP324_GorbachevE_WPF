using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ISIP324_GorbachevE.LogicFiles
{
    public class Kovalskii : Skeleton
    {
        public Kovalskii(decimal h, decimal d, decimal ap, decimal cc, string n, bool ia) : base(h, d, ap, cc, n, ia)
        {
            health *= 2.5m; maxHealth = health;
            damage *= 1.3m;
            armorPercent *= 1.4m;
            name = "Ковальский";
            imagePath = "Images/kovalskii.jpg";
        }
    }
}
