using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C__40_Questions
{
    internal class Q32_SumofDigitsdowhile
    {
        static void run()
        {
            int n = 4567, sum = 0;
            do { sum += n % 10; n /= 10; } while (n != 0);
            Console.WriteLine("Sum of digits: " + sum);
        }
    }
}
