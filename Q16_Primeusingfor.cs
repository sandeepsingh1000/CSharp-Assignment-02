using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C__40_Questions
{
    internal class Q16_Primeusingfor
    {
        static void run()
        {
            int n = 17;
            bool isPrime = n > 1;
            for (int i = 2; i * i <= n; i++)
            {
                if (n % i == 0) { isPrime = false; break; }
            }
            Console.WriteLine(n + (isPrime ? " is Prime" : " is not Prime"));
        }
    }
}
