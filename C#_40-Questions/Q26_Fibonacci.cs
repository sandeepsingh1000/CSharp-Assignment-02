using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C__40_Questions
{
    internal class Q26_Fibonacci
    {
        static void run()
        {
            int n = 10, a = 0, b = 1, count = 0;
            while (count < n)
            {
                Console.Write(a + " ");
                int next = a + b;
                a = b; 
                b = next;
                count++;
            }
            Console.WriteLine();
        }
    }
}
