using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C__40_Questions
{
    internal class Q5_CheckLeapYear
    {
        static void run()
        {
            int year = 2024;
            if ((year % 4 == 0 && year % 100 != 0) || year % 400 == 0)
                Console.WriteLine(year + " is a Leap Year");
            else
                Console.WriteLine(year + " is not a Leap Year");
        }
    }
}
