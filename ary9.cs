using System;

class ary9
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

        // Sort array in ascending, then reverse it
        Array.Sort(arr);
        Array.Reverse(arr);

        // Display sorted array
        Console.WriteLine("\nArray in descending order:");
        foreach (int num in arr)
        {
            Console.Write(num + " ");
        }

        Console.WriteLine();
    }
}
