using System;

namespace Task_5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // 1️⃣ For loop: Sum from 1 to N
            Console.Write("Enter a number N: ");
            int N = int.Parse(Console.ReadLine());
            int sum = 0;

            for (int i = 1; i <= N; i++)
            {
                sum += i;
            }
            Console.WriteLine($"Sum from 1 to {N} is: {sum}");

            // 2️⃣ While loop: Print numbers 1 to 20, skip multiples of 4, stop at 15
            Console.WriteLine("\nNumbers from 1 to 20 (skip multiples of 4, stop at 15):");
            int number = 1;
            while (number <= 20)
            {
                if (number % 4 == 0)
                {
                    number++; // Skip multiples of 4
                    continue;
                }
                if (number == 15)
                {
                    break; // Stop loop when number is 15
                }
                Console.Write(number + " ");
                number++;
            }
            Console.WriteLine();

            // 3️⃣ Foreach loop: Sum of all elements in an array
            int[] arr = { 2, 4, 6, 8, 10 }; // Example array
            int arraySum = 0;

            foreach (int item in arr)
            {
                arraySum += item;
            }
            Console.WriteLine($"\nSum of array elements: {arraySum}");

            // Keep console open
            Console.ReadLine();
        }
    }
}
