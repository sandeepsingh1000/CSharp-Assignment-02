using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C__40_Questions
{
    internal class Q17_SumofDigits
    {
        static void Mairunn()
        {
            int n = 12345, sum = 0;
            for (int temp = n; temp != 0; temp /= 10) sum += temp % 10;
            Console.WriteLine("Sum of digits: " + sum);
        }
    }
}
