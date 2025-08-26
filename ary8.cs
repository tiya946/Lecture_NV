using System;
using System.Collections.Generic;

class ary8
{
    static void Main()
    {
        Console.Write("Enter the number of elements: ");
        int n = Convert.ToInt32(Console.ReadLine());

        int[] inputArray = new int[n];

        // Read elements into array
        Console.WriteLine("Enter the elements:");
        for (int i = 0; i < n; i++)
        {
            Console.Write($"Element {i + 1}: ");
            inputArray[i] = Convert.ToInt32(Console.ReadLine());
        }

        // Use lists to separate even and odd numbers
        List<int> evenList = new List<int>();
        List<int> oddList = new List<int>();

        foreach (int num in inputArray)
        {
            if (num % 2 == 0)
                evenList.Add(num);
            else
                oddList.Add(num);
        }

        // Display even numbers
        Console.WriteLine("\nEven numbers:");
        foreach (int even in evenList)
        {
            Console.Write(even + " ");
        }

        // Display odd numbers
        Console.WriteLine("\n\nOdd numbers:");
        foreach (int odd in oddList)
        {
            Console.Write(odd + " ");
        }

        Console.WriteLine();
    }
}
