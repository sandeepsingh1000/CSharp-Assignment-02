using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C__40_Questions
{
    internal class Q40_printtabledowhile
    {
        static void Main()
        {
            int n = 6, i = 1;
            do
            {
                Console.WriteLine($"{n} x {i} = {n * i}");
                i++;
            } while (i <= 10);
        }
    }
}
