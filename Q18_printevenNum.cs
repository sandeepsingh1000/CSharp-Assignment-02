using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C__40_Questions
{
    internal class Q18_printevenNum
    {
        static void run()
        {
            for (int i = 1; i <= 20; i++)
                if (i % 2 == 0) Console.Write(i + " ");
            Console.WriteLine();
        }
    }
}
