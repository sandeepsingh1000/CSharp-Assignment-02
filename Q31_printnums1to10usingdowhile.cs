using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C__40_Questions
{
    internal class Q31_printnums1to10usingdowhile
    {
        static void run()
        {
            int i = 1;
            do { Console.Write(i + " "); i++; }
            while (i <= 10);
            Console.WriteLine();
        }
    }
}
