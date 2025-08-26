using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;

namespace Lecture_n
{
    internal class Demoary2
    {
        public static void Main(String[] args)
        {
            int[,] ary = new int[3, 3];
            Console.WriteLine("Enter the Element of 3x3 array : ");
            for (int i = 0; i<ary.GetLength(0); i++)
            {
                for(int j=0; j < ary.GetLength(1); j++)
                {
                    ary[i, j] = Convert.ToInt32(ary[i, j]);
                }
            }
            for (int i = 0; i < ary.GetLength(0); i++)
            {
                for (int j = 0; j < ary.GetLength(1); j++)
                {

                }
            }
        }
    }
}
