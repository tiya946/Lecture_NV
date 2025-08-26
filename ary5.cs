using System;

class ary5
{
    static void Main()
    {
        int[] a = new int[5];
        int[] b = new int[5];

        // Input values into source array
        Console.WriteLine("Enter 5 integers for the source array:");
        for (int i = 0; i < a.Length; i++)
        {
            Console.Write($"Element {i + 1}: ");
            a[i] = Convert.ToInt32(Console.ReadLine());
        }

        // Copy elements from source to destination
        for (int i = 0; i < a.Length; i++)
        {
            b[i] = a[i];
        }

        // Display copied elements
        Console.WriteLine("\nElements copied to B array:");
        for (int i = 0; i < b.Length; i++)
        {
            Console.WriteLine($"Element {i + 1}: {b[i]}");
        }
    }
}
