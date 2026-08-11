using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C__40_Questions
{
    internal class Q13_Factorialusingfor
    {
        static void run()
        {
            int n = 5;
            long fact = 1;
            for (int i = 1; i <= n; i++) fact *= i;
            Console.WriteLine("Factorial: " + fact);
        }
    }
}
