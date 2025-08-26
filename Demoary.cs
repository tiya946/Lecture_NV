using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lecture_n
{
    internal class Demoary
    {
        static void Main(string[] args)
        {
            //2X3 array
            //int[,] ary = { { 1, 2 ,5 }, { 3, 4 ,6 } };

            //3X2 array 
            int[,] ary = { { 1, 2 }, { 3, 4 }, { 5, 6 } };

            for(int i = 0; i<ary.GetLength(0); i++)
            {
                for(int j = 0; j<ary.GetLength(1); j++)
                {
                    Console.Write(ary[i, j]);
                }
                Console.WriteLine();
            }
            ;

            //2X2 array 
            //int[,] ary = { { 1, 2 }, { 3, 4 } };
            //int[,] ary = new int[2, 2];
            //ary[0, 0] = 1;
            //ary[0, 1] = 2;
            //ary[1, 0] = 3;
            //ary[1, 1] = 4;

            /* Console.WriteLine("First element  : " + ary[0, 0]);
            Console.WriteLine("Second element : " + ary[0, 1]);
            Console.WriteLine("Second element : " + ary[1,0]);
            Console.WriteLine("Third element  : " + ary[1, 1]);
            Console.WriteLine("Fifth element  : " + ary[2, 0]);
            Console.WriteLine("Sixth element  : " + ary[2, 1]); */

        }
    }
}
