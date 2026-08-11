using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C__40_Questions
{
    internal class Q34_validinputrange
    {
        static void run()
        {
            int[] simulatedInputs = { 150, -5, 42 }; // simulate invalid then valid input
            int idx = 0, num;
            do
            {
                num = simulatedInputs[idx++];
                if (num < 1 || num > 100) Console.WriteLine(num + " is invalid, try again");
            } while ((num < 1 || num > 100) && idx < simulatedInputs.Length);
            Console.WriteLine("Valid number entered: " + num);
        }
    }
}
