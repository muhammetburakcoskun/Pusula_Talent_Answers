using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Xml.Linq;

namespace Pusula_Talent_Answers
{
    public class Class3
    {
        public static string FilterPeopleFromXml(string xmlData)
        {
            var criteria = new PersonFilterCriteria
            {
                MinAge = 30,
                Department = "IT",
                MinSalary = 5000,
                MaxHireDate = new DateTime(2019, 1, 1)
            };

            return FilterPeopleFromXml(xmlData, criteria);
        }

        public static string FilterPeopleFromXml(string xmlData, PersonFilterCriteria criteria)
        {
            try
            {
                XDocument doc = XDocument.Parse(xmlData);
                
                var filteredPeople = doc.Descendants("Person")
                    .Where(person => 
                        int.Parse(person.Element("Age").Value) > criteria.MinAge &&
                        person.Element("Department").Value == criteria.Department &&
                        int.Parse(person.Element("Salary").Value) > criteria.MinSalary &&
                        DateTime.Parse(person.Element("HireDate").Value) < criteria.MaxHireDate
                    )
                    .Select(person => new
                    {
                        Name = person.Element("Name").Value,
                        Salary = int.Parse(person.Element("Salary").Value)
                    })
                    .ToList();

                var names = filteredPeople.Select(p => p.Name).OrderBy(n => n).ToList();
                var salaries = filteredPeople.Select(p => p.Salary).ToList();
                
                int totalSalary = salaries.Sum();
                int averageSalary = salaries.Count > 0 ? totalSalary / salaries.Count : 0;
                int maxSalary = salaries.Count > 0 ? salaries.Max() : 0;
                int count = filteredPeople.Count;

                return CreateJsonResult(names, totalSalary, averageSalary, maxSalary, count);
            }
            catch (Exception)
            {
                return CreateJsonResult(new List<string>(), 0, 0, 0, 0);
            }
        }

        public class PersonFilterCriteria
        {
            public int MinAge { get; set; } = 0;
            public string Department { get; set; } = "";
            public int MinSalary { get; set; } = 0;
            public DateTime MaxHireDate { get; set; } = DateTime.MaxValue;
        }

        private static string CreateJsonResult(List<string> names, int totalSalary, int averageSalary, int maxSalary, int count)
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("{");
            sb.Append($"\"Names\":{ToJsonStringArray(names)},");
            sb.Append($"\"TotalSalary\":{totalSalary},");
            sb.Append($"\"AverageSalary\":{averageSalary},");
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
