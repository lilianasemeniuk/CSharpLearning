using System;
using System.Collections.Generic;
using System.Text;

namespace Exercises
{
    internal class Exercise2
    {
        public static void Run()
        {
            Console.Write("Enter day number (1-7): ");
            string input = Console.ReadLine();
            int dayNum = int.Parse(input);

            switch (dayNum)
            {
                case 1:
                    Console.WriteLine("Monday - workday");
                    break;
                case 2:
                    Console.WriteLine("Tuesday - workday");
                    break;
                case 3:
                    Console.WriteLine("Wednesday - workday");
                    break;
                case 4:
                    Console.WriteLine("Thursday - workday");
                    break;
                case 5:
                    Console.WriteLine("Friday - workday");
                    break;
                case 6:
                    Console.WriteLine("Saturday - weekend");
                    break;
                case 7:
                    Console.WriteLine("Sunday - weekend");
                    break;
                default:
                    Console.WriteLine("Invalid day number");
                    break;
            }
        }
    }
}
