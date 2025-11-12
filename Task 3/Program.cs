using System;

namespace Task_3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Ask user to input age
            Console.Write("Enter your age: ");
            string input = Console.ReadLine();

            // Convert input to integer
            int age;
            if (!int.TryParse(input, out age))
            {
                Console.WriteLine("Invalid input! Please enter a valid number.");
                return;
            }

            // If-else-if to display age group
            if (age < 13)
            {
                Console.WriteLine("Child");
            }
            else if (age >= 13 && age <= 19)
            {
                Console.WriteLine("Teenager");
            }
            else // age > 19
            {
                Console.WriteLine("Adult");
            }

            // Keep console open
            Console.ReadLine();
        }
    }
}
