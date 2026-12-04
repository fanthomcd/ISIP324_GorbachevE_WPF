using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ISIP324_GorbachevE.LogicFiles
{
    internal class Equipment
    {
        public string name;
        public decimal armorPercent;
        public decimal armorAbsolute;
        public Equipment(string n, decimal a, decimal aa)
        {
            name = n; armorPercent = a; armorAbsolute = aa;
        }
    }
}
