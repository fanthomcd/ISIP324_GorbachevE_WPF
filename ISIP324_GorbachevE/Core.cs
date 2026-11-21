using ISIP324_GorbachevE.Pages;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ISIP324_GorbachevE
{
    internal class Core
    {
        public static CinemaDBEntities Context = new CinemaDBEntities();
        public static User CurrentUser = null;
    }
}
