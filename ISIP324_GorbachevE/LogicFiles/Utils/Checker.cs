using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ISIP324_GorbachevE
{
    internal class Checker
    {
        public static uint check(string s)
        {
            uint result;
            Console.Write(s);
            while (!uint.TryParse(Console.ReadLine(), out result))
            {
                Console.WriteLine("Это не число! Попробуйте еще раз.");
                Console.Write(s);
            }

            return result;
        }
    }
}
