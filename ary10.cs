using System;

class ary10
{
    public static void Main()
    {
        Console.Write("Enter number of elements: ");
        int n = Convert.ToInt32(Console.ReadLine());

        int[] arr = new int[n];

        // Input elements
        Console.WriteLine("Enter the elements:");
        for (int i = 0; i < n; i++)
        {
            Console.Write($"Element {i + 1}: ");
            arr[i] = Convert.ToInt32(Console.ReadLine());
        }

        Console.Write("\nEnter the position to delete (1 to {0}): ", n);
        int pos = Convert.ToInt32(Console.ReadLine());

        // Validate position
        if (pos < 1 || pos > n)
        {
            Console.WriteLine("Invalid position!");
            return;
        }

        // Shift elements left from the deletion point
        for (int i = pos - 1; i < n - 1; i++)
        {
            arr[i] = arr[i + 1];
        }

        // Display new array
        Console.WriteLine("\nArray after deletion:");
        for (int i = 0; i < n - 1; i++)
        {
            Console.Write(arr[i] + " ");
        }

        Console.WriteLine();
    }
}
