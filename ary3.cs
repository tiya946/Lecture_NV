using System;

class ary3
{
    static void Main()
    {
        int[] numbers = new int[5];

        // Accepting 5 integers from the user
        Console.WriteLine("Enter 5 integers:");
        for (int i = 0; i < numbers.Length; i++)
        {
            Console.Write($"Enter number {i + 1}: ");
            numbers[i] = Convert.ToInt32(Console.ReadLine());
        }

        // Sorting the array
        Array.Sort(numbers);

        // Displaying sorted array
        Console.WriteLine("\nSorted numbers in ascending order:");
        foreach (int number in numbers)
        {
            Console.WriteLine(number);
        }
    }
}
