using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C__40_Questions
{
    internal class Q29_ArrayMax
    {
        static void run()
        {
            int[] arr = { 3, 7, 2, 9, 4 };
            int i = 0, max = arr[0];
            while (i < arr.Length)
            {
                if (arr[i] > max) max = arr[i];
                i++;
            }
            Console.WriteLine("Max: " + max);
        }
    }
}
