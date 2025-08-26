using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lecture_n
{
    internal class ary2
    {
        public static void Main(string[] args)
        {
            int[] numbers = { 10, 20, 30, 40, 50 };

            // Display using string.Join
            Console.WriteLine("Array elements are:" );
            for(int i = 0; i<numbers.Length; i++)
            {
                Console.WriteLine(numbers[i]);
            }
        }
    }
}
