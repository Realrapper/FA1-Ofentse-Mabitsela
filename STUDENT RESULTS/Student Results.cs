using System;

class Program
{
    static void Main()
    {
        // 1. Get student name
        Console.Write("Enter student name: ");
        string name = Console.ReadLine();

        // 2. Get marks with validation
        double mark1 = GetValidMark("Enter mark for Subject 1: ");
        double mark2 = GetValidMark("Enter mark for Subject 2: ");
        double mark3 = GetValidMark("Enter mark for Subject 3: ");

        // 3. Calculate total and average
        double total = mark1 + mark2 + mark3;
        double average = total / 3;

        // 4. Determine result
        string result = average >= 50 ? "PASS" : "FAIL";

        // 5. Display output
        Console.WriteLine("\nSTUDENT RESULTS");
        Console.WriteLine($"Student Name: {name}");
        Console.WriteLine($"Total Marks: {total}");
        Console.WriteLine($"Average Marks: {average:F1}");
        Console.WriteLine($"Result: {result}");
        Console.WriteLine($"Result Issued At: {DateTime.Now:dd MMM yyyy HH:mm:ss}");

        Console.WriteLine("\nPress any key to exit...");
        Console.ReadKey();
    }

    // Method for validation
    static double GetValidMark(string message)
    {
        double mark;
        while (true)
        {
            Console.Write(message);
            if (double.TryParse(Console.ReadLine(), out mark))
            {
                return mark;
            }
            else
            {
                Console.WriteLine("Invalid input. Please enter a numeric value.");
            }
        }
    }
}