using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lecture_n
{
    public class Employee
    {
        int empId;
        string eName;
        double salary;
        public void getData(int empId , string eName , double salary)
        {
            this.empId = empId;
            this.eName = eName;
            this.salary = salary;
            
        }

        public double getsalary()
        {
            return salary;
        }
        public void showData()
        {
            Console.WriteLine("Emp ID : " + empId);
            Console.WriteLine("Emp Name : " + eName);
            Console.WriteLine("Emp Salary : " + salary);

        }
    }
    internal class ClassDemo1
    {
        public static void Main(string[] args)
        {
            Employee e1 = new Employee();
            e1.getData(111,"AAA",20000);
            //e1.showData();

            Employee e2 = new Employee();
            e2.getData(222, "BBB", 30000);
            //e2.showData();

            if(e1.getsalary() > e2.getsalary())
            {
                e1.showData();
            }
            else
            {
                e2.showData();
            }

        }
    }
}
