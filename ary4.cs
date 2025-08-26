using System;

class ary4
{
    static void Main()
    {
        Console.Write("Enter the number of elements (n): ");
        int n = Convert.ToInt32(Console.ReadLine());

        int[] values = new int[n];

        // Read n values
        Console.WriteLine($"Enter {n} integer values:");
        for (int i = 0; i < n; i++)
        {
            Console.Write($"Value {i + 1}: ");
            values[i] = Convert.ToInt32(Console.ReadLine());
        }

        // Display in reverse order
        Console.WriteLine("\nValues in reverse order:");
        for (int i = n - 1; i >= 0; i--)
        {
            Console.WriteLine(values[i]);
        }
    }
}
