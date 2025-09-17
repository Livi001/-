using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.PortableExecutable;
using System.Text;
using System.Threading.Tasks;

namespace Agile_CodeSmellsRefactoring.SwitchCase
{
    internal class Program
    {
        public static void main(String[] args)
        {

            Employee manager = new Employee(EmployeeType.Manager);
            System.Console.WriteLine("salary of manager: " + manager.getSalary());

            Employee developer = new Employee(EmployeeType.Developer);
            System.Console.WriteLine("salary of developer: " + developer.getSalary());

            Employee apprentice = new Employee(EmployeeType.Apprentice);
            System.Console.WriteLine("salary of apprentice: " + apprentice.getSalary());

        }
    }
}
