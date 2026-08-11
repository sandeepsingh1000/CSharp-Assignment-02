using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C__40_Questions
{
    internal class Q39_guessNumber
    {
        static void run()
        {
            int target = 7;
            int[] guesses = { 3, 9, 7 }; 
            int idx = 0, guess;
            do
            {
                guess = guesses[idx++];
                if (guess < target) Console.WriteLine(guess + " -> Too low");
                else if (guess > target) Console.WriteLine(guess + " -> Too high");
                else Console.WriteLine(guess + " -> Correct!");
            } while (guess != target && idx < guesses.Length);
        }
    }
}
