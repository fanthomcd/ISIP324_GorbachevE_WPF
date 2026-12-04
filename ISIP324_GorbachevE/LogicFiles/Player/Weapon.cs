using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ISIP324_GorbachevE.LogicFiles
{
    internal class Weapon
    {
        public string name;
        public decimal damage;
        public decimal critChance;
        public Weapon(string n, decimal d, decimal c)
        {
            name = n; damage = d; critChance = c;
        }
    }
}
