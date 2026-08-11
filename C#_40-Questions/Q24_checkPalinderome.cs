using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C__40_Questions
{
    internal class Q24_checkPalinderome
    {
        static void run()
        {
            int n = 12321, temp = n, rev = 0;
            while (temp != 0) { rev = rev * 10 + temp % 10; temp /= 10; }
            Console.WriteLine(n + (rev == n ? " is a Palindrome" : " is not a Palindrome"));
        }
    }
}
