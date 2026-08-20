using System;
using EmployeeManagementSystem.Models;
using EmployeeManagementSystem.Services;

namespace EmployeeManagementSystem
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Company company = new Company();
            bool running = true;

            while (running)
            {
                Console.WriteLine("\n===========================================");
                Console.WriteLine("    EMPLOYEE MANAGEMENT SYSTEM MENU        ");
                Console.WriteLine("===========================================");
                Console.WriteLine("1. Add Department");
                Console.WriteLine("2. Add Employee to Onboarding Queue");
                Console.WriteLine("3. Process Next Onboarding Employee");
                Console.WriteLine("4. Add Skill to Employee");
                Console.WriteLine("5. Find Employee by ID");
                Console.WriteLine("6. Find Employees by Name");
                Console.WriteLine("7. Print Employees by Department");
                Console.WriteLine("8. Calculate Average Salary");
                Console.WriteLine("9. Print Department Headcount Report");
                Console.WriteLine("10. Print Action History Log");
                Console.WriteLine("11. Print All Company Skills");
                Console.WriteLine("0. Exit");
                Console.WriteLine("===========================================");
                Console.Write("Enter your choice: ");

                string choice = Console.ReadLine() ?? string.Empty;
                Console.WriteLine();

                switch (choice)
                {
                    case "1":
                        AddDepartmentUI(company);
                        break;
                    case "2":
                        AddToOnboardingUI(company);
                        break;
                    case "3":
                        company.ProcessOnboarding();
                        break;
                    case "4":
                        AddSkillToEmployeeUI(company);
                        break;
                    case "5":
                        FindByIdUI(company);
                        break;
                    case "6":
                        FindByNameUI(company);
                        break;
                    case "7":
                        PrintEmployeesByDeptUI(company);
                        break;
                    case "8":
                        decimal avgSalary = company.CalculateAverageSalary();
                        Console.WriteLine($"Average Salary across active employees: ${avgSalary:F2}");
                        break;
                    case "9":
                        company.PrintDepartmentReport();
                        break;
                    case "10":
                        company.PrintActionHistory();
                        break;
                    case "11":
                        company.PrintCompanySkills();
                        break;
                    case "0":
                        running = false;
                        Console.WriteLine("Exiting program. Goodbye!");
                        break;
                    default:
                        Console.WriteLine("Invalid option. Please try again.");
                        break;
                }
            }
        }

        private static void AddDepartmentUI(Company company)
        {
            Console.Write("Enter Department ID: ");
            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.WriteLine("Invalid ID format.");
                return;
            }

            Console.Write("Enter Department Name: ");
            string name = Console.ReadLine() ?? string.Empty;

            Department dept = new Department { Id = id, Name = name };
            company.AddDepartment(dept);
        }

        private static void AddToOnboardingUI(Company company)
        {
            Console.Write("Enter Employee ID: ");
            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.WriteLine("Invalid ID format.");
                return;
            }

            Console.Write("Enter Employee Name: ");
            string name = Console.ReadLine() ?? string.Empty;

            Console.Write("Enter Salary: ");
            if (!decimal.TryParse(Console.ReadLine(), out decimal salary))
            {
                Console.WriteLine("Invalid salary format.");
                return;
            }

            Console.Write("Enter Department ID: ");
            if (!int.TryParse(Console.ReadLine(), out int deptId))
            {
                Console.WriteLine("Invalid Department ID format.");
                return;
            }

            Employee emp = new Employee
            {
                Id = id,
                Name = name,
                Salary = salary,
                DepartmentId = deptId
            };

            company.AddToOnboarding(emp);
        }

        private static void AddSkillToEmployeeUI(Company company)
        {
            Console.Write("Enter Employee ID: ");
            if (!int.TryParse(Console.ReadLine(), out int empId))
            {
                Console.WriteLine("Invalid ID format.");
                return;
            }

            Console.Write("Enter Skill Name: ");
            string skill = Console.ReadLine() ?? string.Empty;

            company.AddSkillToEmployee(empId, skill);
        }

        private static void FindByIdUI(Company company)
        {
            Console.Write("Enter Employee ID to search: ");
            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.WriteLine("Invalid ID format.");
                return;
            }

            Employee? emp = company.FindById(id);
            if (emp != null)
            {
                Console.WriteLine("Employee Found:");
                Console.WriteLine(emp);
            }
            else
            {
                Console.WriteLine("No active employee found with this ID.");
            }
        }

        private static void FindByNameUI(Company company)
        {
            Console.Write("Enter Employee Name to search: ");
            string name = Console.ReadLine() ?? string.Empty;

            var results = company.FindByName(name);
            if (results.Count > 0)
            {
                Console.WriteLine($"Found {results.Count} matching employee(s):");
                foreach (var emp in results)
                {
                    Console.WriteLine(emp);
                }
            }
            else
            {
                Console.WriteLine("No matching employees found.");
            }
        }

        private static void PrintEmployeesByDeptUI(Company company)
        {
            Console.Write("Enter Department ID: ");
            if (!int.TryParse(Console.ReadLine(), out int deptId))
            {
                Console.WriteLine("Invalid Department ID format.");
                return;
            }

            company.PrintEmployeesByDepartment(deptId);
        }
    }
}