using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C__40_Questions
{
    internal class Q15_Reversenumber
    {
        static void run()
        {
            int n = 1234, rev = 0;
            for (int temp = n; temp != 0; temp /= 10) rev = rev * 10 + temp % 10;
            Console.WriteLine("Reversed: " + rev);
        }
    }
}
