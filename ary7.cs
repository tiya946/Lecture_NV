using System;

class ary7
{
    static void Main()
    {
        Console.Write("Enter the number of elements: ");
        int n = Convert.ToInt32(Console.ReadLine());

        int[] arr = new int[n];

        // Input array elements
        Console.WriteLine("Enter the elements:");
        for (int i = 0; i < n; i++)
        {
            Console.Write($"Element {i + 1}: ");
            arr[i] = Convert.ToInt32(Console.ReadLine());
        }

        // Initialize min and max with first element
        int max = arr[0];
        int min = arr[0];

        // Find min and max
        for (int i = 1; i < n; i++)
        {
            if (arr[i] > max)
                max = arr[i];
            if (arr[i] < min)
                min = arr[i];
        }

        // Display results
        Console.WriteLine($"\nMaximum element: {max}");
        Console.WriteLine($"Minimum element: {min}");
    }
}
