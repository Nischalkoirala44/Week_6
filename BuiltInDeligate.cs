using System;

// Task 3: Built-in Delegate
class BuiltInDelegate
{
    static void Main(string[] args)
    {
        Console.WriteLine("=== Task 3: Built-in Delegate ===\n");

        int[] values = { 4, 7, 12, 15, 20, 3, 8 };

        Console.WriteLine("Even Numbers:");
        FilterAndShow(values, n => n % 2 == 0);

        Console.WriteLine("\nNumbers Greater Than 10:");
        FilterAndShow(values, n => n > 10);
    }

    // Task 3 Method to filter and display items based on a rule
    static void FilterAndShow(int[] items, Func<int, bool> rule)
    {
        foreach (var item in items)
        {
            if (rule(item))
            {
                Console.WriteLine(item);
            }
        }
    }
}
