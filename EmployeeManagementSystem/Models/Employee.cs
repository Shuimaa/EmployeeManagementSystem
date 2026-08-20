using System;
using System.Collections.Generic;

namespace EmployeeManagementSystem.Models
{
    public class Employee
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public DateTime HireDate { get; set; } = DateTime.Now;
        public int DepartmentId { get; set; }
        public decimal Salary { get; set; }
        public HashSet<string> Skills { get; set; } = new HashSet<string>();

        public Employee() { }

        public Employee(int id, string name, DateTime hireDate, int departmentId, decimal salary)
        {
            Id = id;
            Name = name;
            HireDate = hireDate;
            DepartmentId = departmentId;
            Salary = salary;
        }

        public override string ToString()
        {
            return $"ID: {Id}, Name: {Name}, DeptID: {DepartmentId}, Salary: ${Salary:F2}, Skills: [{string.Join(", ", Skills)}]";
        }
    }
}