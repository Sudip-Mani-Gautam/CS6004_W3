using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task_2
{
    internal class NullOperations
    {
        public void PerformNullChecks()
        {
            // Declare a string variable and assign null
            string username = null;

            // 1. Null check using Ternary Operator
            string message = (username == null) ? "Username is not available" : username;
            Console.WriteLine("Ternary Operator: " + message);

            // 2. Null check using Null-Coalescing Operator
            Console.WriteLine("Null-Coalescing Operator: " + (username ?? "Username is not available"));

            // 3. Null-Coalescing Assignment Operator
            username ??= "DefaultUser";
            Console.WriteLine("After Null-Coalescing Assignment: " + username);
        }
    }
}
