using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C__40_Questions
{
    internal class Q36_Armstrong
    {
        static void rubn()
        {
            int n = 153, temp = n, sum = 0;
            do
            {
                int digit = temp % 10;
                sum += digit * digit * digit;
                temp /= 10;
            } while (temp != 0);
            Console.WriteLine(n + (sum == n ? " is an Armstrong number" : " is not an Armstrong number"));
        }
    }
}
