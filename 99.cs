using System;
using System.Collections.Generic;
using System.Linq;

namespace LinqHomework
{
    public class Employee
    {
        public string Fio { get; set; }
        public string Position { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public decimal Salary { get; set; }
    }

    public class Firm
    {
        public string Name { get; set; }
        public DateTime FoundedDate { get; set; }
        public string Profile { get; set; }
        public string DirectorFio { get; set; }
        public int EmployeeCount { get; set; }
        public string Address { get; set; }
        public List<Employee> Employees { get; set; } = new List<Employee>();
    }

    class Program
    {
        static void Main()
        {
            List<Firm> firms = new List<Firm>
            {
                new Firm { Name = "Global IT", FoundedDate = new DateTime(2015, 10, 5), Profile = "IT", DirectorFio = "John Black", EmployeeCount = 150, Address = "London" },
                new Firm { Name = "Fast Food Star", FoundedDate = DateTime.Now.AddDays(-123), Profile = "Marketing", DirectorFio = "Alice White", EmployeeCount = 250, Address = "London" },
                new Firm { Name = "White Soft", FoundedDate = new DateTime(2020, 1, 1), Profile = "IT", DirectorFio = "Jim Black", EmployeeCount = 50, Address = "Manchester" },
                new Firm { Name = "Marketing Pro", FoundedDate = new DateTime(2025, 1, 1), Profile = "Marketing", DirectorFio = "Bob White", EmployeeCount = 350, Address = "London" }
            };

            // ЗАВДАННЯ 1
            var allFirms = from f in firms select f;
            var foodFirms = from f in firms where f.Name.Contains("Food") select f;
            var marketingFirms = from f in firms where f.Profile == "Marketing" select f;
            var marketingOrIt = from f in firms where f.Profile == "Marketing" || f.Profile == "IT" select f;
            var moreThan100 = from f in firms where f.EmployeeCount > 100 select f;
            var range100To300 = from f in firms where f.EmployeeCount >= 100 && f.EmployeeCount <= 300 select f;
            var londonFirms = from f in firms where f.Address == "London" select f;
            var whiteDirector = from f in firms where f.DirectorFio.EndsWith("White") select f;
            var olderThan2Years = from f in firms where f.FoundedDate < DateTime.Now.AddYears(-2) select f;
            var founded123DaysAgo = from f in firms where (DateTime.Now - f.FoundedDate).Days == 123 select f;
            var blackDirectorWhiteFirm = from f in firms where f.DirectorFio.EndsWith("Black") && f.Name.Contains("White") select f;

            // ЗАВДАННЯ 2
            var allFirmsM = firms.ToList();
            var foodFirmsM = firms.Where(f => f.Name.Contains("Food"));
            var marketingFirmsM = firms.Where(f => f.Profile == "Marketing");
            var marketingOrItM = firms.Where(f => f.Profile == "Marketing" || f.Profile == "IT");
            var moreThan100M = firms.Where(f => f.EmployeeCount > 100);
            var range100To300M = firms.Where(f => f.EmployeeCount >= 100 && f.EmployeeCount <= 300);
            var londonFirmsM = firms.Where(f => f.Address == "London");
            var whiteDirectorM = firms.Where(f => f.DirectorFio.EndsWith("White"));
            var olderThan2YearsM = firms.Where(f => f.FoundedDate < DateTime.Now.AddYears(-2));
            var founded123DaysAgoM = firms.Where(f => (DateTime.Now - f.FoundedDate).Days == 123);
            var blackDirectorWhiteFirmM = firms.Where(f => f.DirectorFio.EndsWith("Black") && f.Name.Contains("White"));
             
            Console.WriteLine("Фірми в Лондоні:");
            foreach (var f in londonFirms) Console.WriteLine($"- {f.Name}");

            Console.ReadKey();
        }
    }
}