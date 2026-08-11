using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C__40_Questions
{
    internal class Q20_ArraySum
    {
        static void Marunin()
        {
            int[] arr = { 2, 4, 6, 8, 10 };
            int sum = 0;
            for (int i = 0; i < arr.Length; i++) sum += arr[i];
            Console.WriteLine("Sum: " + sum);
        }
    }
}
