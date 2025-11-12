using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Create an object of NullOperations class
            NullOperations nullOp = new NullOperations();

            // Call PerformNullChecks method
            nullOp.PerformNullChecks();

            // Keep console open
            Console.ReadLine();
        }
    }
}
