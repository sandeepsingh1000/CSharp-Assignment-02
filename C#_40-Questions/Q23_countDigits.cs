using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C__40_Questions
{
    internal class Q23_countDigits
    {
        static void run()
        {
            int n = 98765, count = 0;
            while (n != 0) { n /= 10; count++; }
            Console.WriteLine("Digit count: " + count);
        }
    }
}
