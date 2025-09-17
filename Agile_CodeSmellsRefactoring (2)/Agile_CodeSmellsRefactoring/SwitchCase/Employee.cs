using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Agile_CodeSmellsRefactoring.SwitchCase
{
    internal class Employee
    {
        private EmployeeType type;

        public Employee(EmployeeType type)
        {
            this.type = type;
        }

        public int getSalary()
        {
            int salary = 0;

            switch (this.type)
            {
                case EmployeeType.Apprentice:
                    salary = 10000;
                    break;

                case EmployeeType.Developer:
                    salary = 20000;
                    break;

                case EmployeeType.Manager:
                    salary = 30000;
                    break;
            }

            return salary;
        }
    }
}
