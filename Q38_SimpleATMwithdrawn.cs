using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C__40_Questions
{
    internal class Q38_SimpleATMwithdrawn
    {
        static void run()
        {
            int balance = 1000;
            int[] withdrawals = { 200, 500, 400 }; // simulated attempts
            int idx = 0;
            do
            {
                int amount = withdrawals[idx++];
                if (amount <= balance)
                {
                    balance -= amount;
                    Console.WriteLine($"Withdrew {amount}, Remaining balance: {balance}");
                }
                else
                {
                    Console.WriteLine($"Insufficient balance for {amount}");
                }
            } while (idx < withdrawals.Length);
        }
    }
}
