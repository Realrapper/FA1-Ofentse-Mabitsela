using System;

class Program
{
    static void Main()
    {
        // 1. Get user name
        Console.WriteLine("CTU SIMPLE ATM SYSTEM\n");

        Console.Write("HI , WHAT IS YOUR NAME?\n");
        string name = Console.ReadLine();

        // 2. Welcome message in uppercase
        Console.WriteLine($"\nWELCOME {name.ToUpper()}!");

        // 3. Get balance and withdrawal (with validation)
        double balance = GetValidNumber("Enter account balance: ");
        double withdrawal = GetValidNumber("Enter withdrawal amount: ");

        // 4. Process transaction
        if (withdrawal <= balance)
        {
            double newBalance = balance - withdrawal;

            Console.WriteLine("\nWithdrawal successful!");
            Console.WriteLine($"Updated Balance: {newBalance:F2}");
        }
        else
        {
            Console.WriteLine("\nInsufficient funds!");
            Console.WriteLine($"Current Balance: {balance:F2}");
        }

        // 5. Display transaction time
        Console.WriteLine($"Transaction Time: {DateTime.Now:dd MMM yyyy HH:mm:ss}");

        Console.WriteLine("\nPress any key to exit...");
        Console.ReadKey();
    }

    // Validation method
    static double GetValidNumber(string message)
    {
        double value;

        while (true)
        {
            Console.Write(message);
            if (double.TryParse(Console.ReadLine(), out value))
            {
                return value;
            }
            else
            {
                Console.WriteLine("Invalid input. Please enter a numeric value.");
            }
        }
    }
}