using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Channels;

namespace Exercises
{
    internal class Exercise3
    {
        public static void Run()
        {
            Console.Write("Enter a number: ");
            string input = Console.ReadLine();
            int num = int.Parse(input);

            string result = num % 2 == 0 ? "even" : "odd";
            Console.WriteLine($"{num} is {result}");

        }
    }
}
