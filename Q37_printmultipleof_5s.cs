using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C__40_Questions
{
    internal class Q37_printmultipleof_5s
    {
        static void run()
        {
            int i = 1, n = 5;
            do { Console.Write(n * i + " "); i++; } while (i <= 10);
            Console.WriteLine();
        }
    }
}
