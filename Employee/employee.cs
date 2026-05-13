using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Employee
{
    internal class employee
    {
        //instance variables
        int eid;
        string ename;
        int esal;

        //static variables
        static string company = "Infosys";

        //instance method

        public void EmployeeDetails()
        {
            Console.WriteLine("enter employee id:");
            eid=int.Parse(Console.ReadLine());
            Console.WriteLine("enter employee name:");
             ename = Console.ReadLine();
            Console.WriteLine("enter employee sal:");
             esal=int.Parse(Console.ReadLine());

        }


        public void DisplayEmployeeDetails()
        {
            Console.WriteLine("employee id:" + eid);
            Console.WriteLine("employee name:" + ename);
            Console.WriteLine("employee salary:" + esal);
            Console.WriteLine("employee company:" + company);
        }

        public static void companyDetails()
        {
            Console.WriteLine("company name:" + company);
        }

        static void Main(string[] args)
        {

            employee [] e = new employee[5];
            for(int i = 0;i<5;i++)
            {
                e[i] = new employee();
                    e[i].EmployeeDetails();
                

            }
            for(int i=0;i<5;i++)
            {
                e[i].DisplayEmployeeDetails();
            }
            employee.companyDetails();
            

        }
    }
}
