using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ISIP324_GorbachevE.LogicFiles
{
    public class Goblin : Enemy
    {
        public Goblin(decimal h, decimal d, decimal ap, decimal cc, string n, bool ia) : base(h, d, ap, cc, n, ia)
        {
            imagePath = "Images/goblins.jpg";
        }
    }
}
