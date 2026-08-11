using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C__40_Questions
{
    internal class Q22_SumofNnum
    {
        static void run()
        {
            int n = 10, sum = 0, i = 1;
            while (i <= n) { sum += i; i++; }
            Console.WriteLine("Sum: " + sum);
        }
    }
}
