using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Lecture_n
{
    public class Time
    {
        int hour;
        int minute;
        int second;

        public void getData(int hour, int minute, int second)
        {
            this.hour = hour;
            this.minute = minute;
            this.second = second;
        }

        public int getTime()
        {
            return second;
            //return minute;
            //return second;
        }

        public void showData()
        {
            Console.WriteLine(hour + ":" + minute + ":" + second);
        }
    }
    internal class ClassDemo2
    {
        public static void Main(string[] args)
        {
            Time t1 = new Time();
            t1.getData(2, 35, 45);
            //t1.showData();

            Time t2 = new Time();
            t2.getData(4, 45, 25);
            //t2.showData();

            if(t1.getTime() > t2.getTime())
            {
                t1.showData();
            }
            else
            {
                t2.showData();
            }
        }
    }
}
