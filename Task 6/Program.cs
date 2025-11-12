namespace Task_6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // 1️⃣ Exception Handling Example
            System.Console.Write("Enter a number: ");
            string input = System.Console.ReadLine();

            try
            {
                int number = System.Convert.ToInt32(input);
                System.Console.WriteLine("You entered: " + number);
            }
            catch (System.FormatException)
            {
                System.Console.WriteLine("Invalid number format");
            }
            finally
            {
                System.Console.WriteLine("Program Executed\n");
            }

            // 2️⃣ Throw Exception Example (Password)
            System.Console.Write("Enter a password: ");
            string password = System.Console.ReadLine();

            try
            {
                if (password.Length < 6)
                {
                    throw new System.Exception("Password must be at least 6 characters.");
                }
                else
                {
                    System.Console.WriteLine("Password satisfied the requirement");
                }
            }
            catch (System.Exception ex)
            {
                System.Console.WriteLine("Error: " + ex.Message);
            }

            System.Console.ReadLine(); // Keep console open
        }
    }
}
