using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C__40_Questions
{
    internal class Q28_PowerusingWhile
    {
        static void run()
        {
            int baseNum = 3, exp = 4, result = 1;
            while (exp > 0) { result *= baseNum; exp--; }
            Console.WriteLine("Result: " + result);
        }
    }
}
