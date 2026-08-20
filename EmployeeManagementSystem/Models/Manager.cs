using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeManagementSystem.Models
{
    internal class Manager : Employee
    {
        public List<Employee> TeamMembers { get; set; } = new List<Employee>();

        public Manager(int id, string name, DateTime hireDate, int departmentId, decimal salary)
            : base(id, name, hireDate, departmentId, salary)
        {
        }

    }
}
