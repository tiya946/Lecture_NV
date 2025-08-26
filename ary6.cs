using System;

class ary6
{
    static void Main()
    {
        Console.Write("Enter the number of elements: ");
        int n = Convert.ToInt32(Console.ReadLine());

        int[] arr = new int[n];
        int duplicateCount = 0;

        // Input elements
        Console.WriteLine("Enter the elements:");
        for (int i = 0; i < n; i++)
        {
            Console.Write($"Element {i + 1}: ");
            arr[i] = Convert.ToInt32(Console.ReadLine());
        }

        // Count duplicates
        bool[] visited = new bool[n];

        for (int i = 0; i < n; i++)
        {
            if (visited[i])
                continue;

            int count = 1;

            for (int j = i + 1; j < n; j++)
            {
                if (arr[i] == arr[j])
                {
                    visited[j] = true;
                    count++;
                }
            }

            if (count > 1)
            {
                duplicateCount++;
                Console.WriteLine($"Element {arr[i]} appears {count} times.");
            }
        }

        Console.WriteLine($"\nTotal number of duplicate elements: {duplicateCount}");
    }
}
