using System;
using System.Collections.Generic;
using EmployeeManagementSystem.Models;

namespace EmployeeManagementSystem.Services
{
    public class Company
    {
        public List<Employee> ActiveEmployees { get; set; } = new List<Employee>();
        public Dictionary<int, Department> Departments { get; set; } = new Dictionary<int, Department>();
        public Queue<Employee> OnboardingQueue { get; set; } = new Queue<Employee>();
        public Stack<string> ActionHistory { get; set; } = new Stack<string>();
        public HashSet<string> CompanySkills { get; set; } = new HashSet<string>();

        private void LogAction(string description)
        {
            ActionHistory.Push($"[{DateTime.Now:HH:mm:ss}] {description}");
        }

        public void AddDepartment(Department dept)
        {
            if (Departments.ContainsKey(dept.Id))
            {
                Console.WriteLine("Error: A department with the same ID already exists.");
                return;
            }

            Departments.Add(dept.Id, dept);
            LogAction($"Added new department: {dept.Name} (ID: {dept.Id})");
            Console.WriteLine("Department added successfully.");
        }

        public void AddToOnboarding(Employee emp)
        {
            OnboardingQueue.Enqueue(emp);
            LogAction($"Added employee {emp.Name} to onboarding queue.");
            Console.WriteLine("Employee added to onboarding queue.");
        }

        public void ProcessOnboarding()
        {
            if (OnboardingQueue.Count == 0)
            {
                Console.WriteLine("No employees in the onboarding queue.");
                return;
            }

            Employee emp = OnboardingQueue.Dequeue();
            ActiveEmployees.Add(emp);

            LogAction($"Processed onboarding for {emp.Name} and added to active employees.");
            Console.WriteLine($"Processed onboarding for {emp.Name} successfully.");
        }

        public void AddSkillToEmployee(int employeeId, string skill)
        {
            Employee emp = FindById(employeeId);
            if (emp == null)
            {
                Console.WriteLine("Employee not found.");
                return;
            }

            string cleanSkill = skill.Trim();

            emp.Skills.Add(cleanSkill);
            bool isNewToCompany = CompanySkills.Add(cleanSkill);

            LogAction($"Added skill '{cleanSkill}' to employee {emp.Name}.");

            if (isNewToCompany)
                Console.WriteLine("Skill added to employee and registered as a new company-wide skill.");
            else
                Console.WriteLine("Skill added to employee (already exists in company skills).");
        }

        public Employee FindById(int id)
        {
            foreach (Employee emp in ActiveEmployees)
            {
                if (emp.Id == id)
                    return emp;
            }
            return null;
        }

        public List<Employee> FindByName(string name)
        {
            List<Employee> results = new List<Employee>();
            foreach (Employee emp in ActiveEmployees)
            {
                if (emp.Name.IndexOf(name, StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    results.Add(emp);
                }
            }
            return results;
        }

        public void PrintEmployeesByDepartment(int deptId)
        {
            if (!Departments.ContainsKey(deptId))
            {
                Console.WriteLine("Department not found.");
                return;
            }

            Console.WriteLine($"--- Employees in {Departments[deptId].Name} Department ---");
            bool found = false;
            foreach (Employee emp in ActiveEmployees)
            {
                if (emp.DepartmentId == deptId)
                {
                    Console.WriteLine(emp);
                    found = true;
                }
            }

            if (!found)
            {
                Console.WriteLine("No active employees found in this department.");
            }
        }

        public decimal CalculateAverageSalary()
        {
            if (ActiveEmployees.Count == 0) return 0;

            decimal totalSalary = 0;
            foreach (Employee emp in ActiveEmployees)
            {
                totalSalary += emp.Salary;
            }

            return totalSalary / ActiveEmployees.Count;
        }

        public void PrintDepartmentReport()
        {
            Console.WriteLine("--- Department Headcount Report ---");
            foreach (KeyValuePair<int, Department> kvp in Departments)
            {
                int count = 0;
                foreach (Employee emp in ActiveEmployees)
                {
                    if (emp.DepartmentId == kvp.Key)
                    {
                        count++;
                    }
                }
                Console.WriteLine($"Department: {kvp.Value.Name} (ID: {kvp.Key}) -> Employees Count: {count}");
            }
        }

        public void PrintActionHistory()
        {
            Console.WriteLine("--- Action History (Most Recent First) ---");
            if (ActionHistory.Count == 0)
            {
                Console.WriteLine("No logged actions found.");
                return;
            }

            foreach (string log in ActionHistory)
            {
                Console.WriteLine(log);
            }
        }

        public void PrintCompanySkills()
        {
            Console.WriteLine("--- Unique Company Skills ---");
            if (CompanySkills.Count == 0)
            {
                Console.WriteLine("No skills recorded yet.");
                return;
            }

            foreach (string skill in CompanySkills)
            {
                Console.WriteLine($"- {skill}");
            }
        }
    }
}