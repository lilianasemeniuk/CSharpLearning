using System;
using System.Collections.Generic;
using System.Text;

namespace Exercises
{
    internal class Exercise1
    {

        public static void Run()
        {
            Console.Write("Enter your grade: ");
            string input = Console.ReadLine();
            int numGrade = int.Parse(input);

            if (numGrade >= 90 && numGrade <= 100 )
            {
                Console.WriteLine("Grade: A");
            }
            else if ( numGrade >= 75 && numGrade <= 89)
            {
                Console.WriteLine("Grade: B"); 
            } 
            else if ( numGrade >= 60 && numGrade <= 74)
            {
                Console.WriteLine("Grade: C");
            }
            else if ( numGrade >= 0 && numGrade <= 59)
            {
                Console.WriteLine("Grade: F");
            }
            else
            {
                Console.WriteLine("Invalid score");
            }
        }

    }
}
