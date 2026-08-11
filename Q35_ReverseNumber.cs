using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C__40_Questions
{
    internal class Q35_ReverseNumber
    {
        static void run()
        {
            int n = 6789, rev = 0;
            do { rev = rev * 10 + n % 10; n /= 10; } while (n != 0);
            Console.WriteLine("Reversed: " + rev);
        }
    }
}
