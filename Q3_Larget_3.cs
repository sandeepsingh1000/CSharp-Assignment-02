using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C__40_Questions
{
    internal class Q3_Larget_3
    {
        static void run()
        {
            int a = 5, b = 12, c = 9;
            if (a >= b && a >= c) Console.WriteLine("Largest: " + a);
            else if (b >= a && b >= c) Console.WriteLine("Largest: " + b);
            else Console.WriteLine("Largest: " + c);
        }
    }
}
