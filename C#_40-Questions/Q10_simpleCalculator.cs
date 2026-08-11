using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C__40_Questions
{
    internal class Q10_simpleCalculator
    {
        static void run()
        {
            double a = 10, b = 5;
            char op = '*';
            double result = 0;
            if (op == '+') result = a + b;
            else if (op == '-') result = a - b;
            else if (op == '*') result = a * b;
            else if (op == '/') result = a / b;
            else Console.WriteLine("Invalid operator");
            Console.WriteLine("Result: " + result);
        }
    }
}
