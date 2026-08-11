using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C__40_Questions
{
    internal class Q6_Check_vowel_Consonent
    {
        static void run()
        {
            char ch = 'e';
            char c = char.ToLower(ch);
            if (c == 'a' || c == 'e' || c == 'i' || c == 'o' || c == 'u')
                Console.WriteLine(ch + " is a Vowel");
            else
                Console.WriteLine(ch + " is a Consonant");
        }
    }
}
