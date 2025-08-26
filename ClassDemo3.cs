using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Permissions;
using System.Text;
using System.Threading.Tasks;

namespace Lecture_n
{
    public class Timer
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

        public void showData()
        {
            Console.WriteLine("Current Time : " + hour + ":" + minute + ":" + second);
        }
    }
    internal class ClassDemo3
    {
    }
}
