using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task_1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Create an object of Operators class
            Operators op = new Operators();

            // Call all arithmetic methods
            op.Add(10, 5);
            op.Subtract(10, 5);
            op.Multiply(10, 5);
            op.Divide(10, 5);

            // Call OddEvenFinder method
            op.OddEvenFinder(7);
            op.OddEvenFinder(12);

            // Keep console open
            Console.ReadLine();
        }
    }
}
