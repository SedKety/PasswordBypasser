namespace PasswordApplication
{
    internal class Program
    {
        private static string password = "This is the password.";
        static void Main(string[] args)
        {
            Console.WriteLine("What is the password?");

            var input = Console.ReadLine();
            if (input == password)
            {
                Console.WriteLine("Correct! You may proceed.");
            }
            else
            {
                Console.WriteLine("Incorrect password. Access denied.");
            }
        }
    }
}
