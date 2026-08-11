using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C__40_Questions
{
    internal class Q33_MenuDrive
    {
        static void run()
        {
            int choice;
            int[] simulateInputs = { 1, 2, 3 }; // simulated menu choices
            int idx = 0;
            do
            {
                choice = simulateInputs[idx++];
                switch (choice)
                {
                    case 1: Console.WriteLine("Option 1 selected"); break;
                    case 2: Console.WriteLine("Option 2 selected"); break;
                    default: Console.WriteLine("Exit"); break;
                }
            } while (choice != 3 && idx < simulateInputs.Length);
        }
    }
}
