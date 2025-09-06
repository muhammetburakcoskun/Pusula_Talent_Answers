using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Pusula_Talent_Answers
{
    public class Class4
    {
        public static string FilterEmployees(IEnumerable<(string Name, int Age, string Department, decimal Salary, DateTime HireDate)> employees)
        {
            var criteria = new EmployeeFilterCriteria
            {
                MinAge = 25,
                MaxAge = 40,
                AllowedDepartments = new[] { "IT", "Finance" },
                MinSalary = 5000m,
                MaxSalary = 9000m,
                MinHireDate = new DateTime(2017, 12, 31)
            };

            return FilterEmployees(employees, criteria);
        }

        public static string FilterEmployees(IEnumerable<(string Name, int Age, string Department, decimal Salary, DateTime HireDate)> employees, EmployeeFilterCriteria criteria)
        {
            if (employees == null)
            {
                return CreateJsonResult(new List<string>(), 0, 0, 0, 0, 0);
            }

            var filteredEmployees = employees
                .Where(emp => 
                    emp.Age >= criteria.MinAge && emp.Age <= criteria.MaxAge &&
                    criteria.AllowedDepartments.Contains(emp.Department) &&
                    emp.Salary >= criteria.MinSalary && emp.Salary <= criteria.MaxSalary &&
                    emp.HireDate > criteria.MinHireDate
                )
                .ToList();

            var sortedNames = filteredEmployees
                .OrderByDescending(emp => emp.Name.Length)
                .ThenBy(emp => emp.Name)
                .Select(emp => emp.Name)
                .ToList();

            var salaries = filteredEmployees.Select(emp => emp.Salary).ToList();
            
            decimal totalSalary = salaries.Sum();
            decimal averageSalary = salaries.Count > 0 ? totalSalary / salaries.Count : 0;
            decimal minSalary = salaries.Count > 0 ? salaries.Min() : 0;
            decimal maxSalary = salaries.Count > 0 ? salaries.Max() : 0;
            int count = filteredEmployees.Count;

            return CreateJsonResult(sortedNames, totalSalary, averageSalary, minSalary, maxSalary, count);
        }

        public class EmployeeFilterCriteria
        {
            public int MinAge { get; set; } = 0;
            public int MaxAge { get; set; } = int.MaxValue;
            public string[] AllowedDepartments { get; set; } = new string[0];
            public decimal MinSalary { get; set; } = 0;
            public decimal MaxSalary { get; set; } = decimal.MaxValue;
            public DateTime MinHireDate { get; set; } = DateTime.MinValue;
        }

        private static string CreateJsonResult(List<string> names, decimal totalSalary, decimal averageSalary, decimal minSalary, decimal maxSalary, int count)
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("{");
            sb.Append($"\"Names\":{ToJsonStringArray(names)},");
            sb.Append($"\"TotalSalary\":{totalSalary},");
            sb.Append($"\"AverageSalary\":{Math.Round(averageSalary, 2)},");
            sb.Append($"\"MinSalary\":{minSalary},");
            sb.Append($"\"MaxSalary\":{maxSalary},");
            sb.Append($"\"Count\":{count}");
            sb.Append("}");
            return sb.ToString();
        }

        private static string ToJsonStringArray(List<string> list)
        {
            if (list == null || list.Count == 0)
                return "[]";

            StringBuilder sb = new StringBuilder();
            sb.Append("[");
            
            for (int i = 0; i < list.Count; i++)
            {
                if (i > 0)
                    sb.Append(",");
                sb.Append($"\"{list[i]}\"");
            }
            
            sb.Append("]");
            return sb.ToString();
        }
    }
}
