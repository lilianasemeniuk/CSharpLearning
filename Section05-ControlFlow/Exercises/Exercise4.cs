using System;
using System.Collections.Generic;
using System.Text;

namespace Exercises
{
    internal class Exercise4
    {
        public static void Run()
        {
            Console.Write("Enter a number: ");
            string input = Console.ReadLine();
            var number = Convert.ToInt32(input);

            for ( int i = 1; i <=10; i++)
            {
                Console.WriteLine($"{number} x {i} = {number * i}"); 
            }
        }
    }
}
