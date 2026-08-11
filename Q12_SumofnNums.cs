using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C__40_Questions
{
    internal class Q12_SumofnNums
    {
        static void run()
        {
            int n = 10, sum = 0;
            for (int i = 1; i <= n; i++) sum += i;
            Console.WriteLine("Sum: " + sum);
        }
    }
}
