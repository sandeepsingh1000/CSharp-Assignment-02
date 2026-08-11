using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C__40_Questions
{
    internal class Q9_check_divisible_by3_5
    {
        static void Run()
        {
            int n = 15;
            if (n % 3 == 0 && n % 5 == 0) Console.WriteLine(n + " is divisible by both 3 and 5");
            else Console.WriteLine(n + " is not divisible by both");
        }
    }
}
