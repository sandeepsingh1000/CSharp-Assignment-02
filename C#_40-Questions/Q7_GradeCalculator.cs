using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C__40_Questions
{
    internal class Q7_GradeCalculator
    {
        static void run()
        {
            int marks = 78;
            if (marks >= 90) Console.WriteLine("Grade: A");
            else if (marks >= 75) Console.WriteLine("Grade: B");
            else if (marks >= 60) Console.WriteLine("Grade: C");
            else if (marks >= 40) Console.WriteLine("Grade: D");
            else Console.WriteLine("Grade: F");
        }
    }
}
