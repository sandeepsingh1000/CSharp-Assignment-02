using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C__40_Questions
{
    internal class Q27_countVowels
    {
        static void run()
        {
            string s = "Hello World";
            int i = 0, count = 0;
            while (i < s.Length)
            {
                char c = char.ToLower(s[i]);
                if ("aeiou".IndexOf(c) != -1) count++;
                i++;
            }
            Console.WriteLine("Vowel count: " + count);
        }
    }
}
