using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lecture_n
{
  
    internal class DemoCon3
    {
        public static void Main(string[] args)
        {
            string s1 = args[0];
            string s2 = args[1];
            int n1 = Convert.ToInt32(args[2]);

            Console.WriteLine("Command Line Argumentr::");
            Console.WriteLine("First Try :"+ s1);
            Console.WriteLine("Second Try :" +s2);
            Console.WriteLine("Third Try:" +n1);

        }
    }
}
