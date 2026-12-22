using System;
using System.Collections.Generic;
using System.Linq;
using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level2
{
    /// <summary>
    /// Задание 33. LINQ-запросы по списку сотрудников.
    /// </summary>
    public class Task33_EmployeesLinq : ITask
    {
        /// <inheritdoc />
        public string Title => "LINQ: сотрудники (top-3, avg по отделу, фильтр)";

        /// <inheritdoc />
        public string Description =>
            "Выполнить LINQ-запросы по списку сотрудников: топ-3 по зарплате, " +
            "средняя зарплата по отделу, сотрудники старше 30.";

        /// <inheritdoc />
        public string[] Requirements => new[]
        {
            "Класс Employee: Name, Age, Salary, Department",
            "Список из 10+ сотрудников",
            "Топ-3 по зарплате (убывание)",
            "Средняя зарплата по каждому отделу (GroupBy + Average)",
            "Сотрудники старше 30 (Where)"
        };

        /// <inheritdoc />
        public void Run()
        {
            var employees = new List<Employee>
            {
                new Employee("Иван", 28, 90_000m, "IT"),
                new Employee("Мария", 35, 120_000m, "IT"),
                new Employee("Пётр", 42, 110_000m, "Finance"),
                new Employee("Ольга", 25, 75_000m, "HR"),
                new Employee("Сергей", 31, 105_000m, "IT"),
                new Employee("Анна", 29, 85_000m, "Finance"),
                new Employee("Дмитрий", 45, 150_000m, "IT"),
                new Employee("Елена", 38, 95_000m, "HR"),
                new Employee("Алексей", 22, 60_000m, "Finance"),
                new Employee("Татьяна", 33, 100_000m, "HR"),
                new Employee("Николай", 40, 130_000m, "Finance")
            };

            Console.WriteLine("Топ-3 сотрудника по зарплате:");
            var top3 = employees
                .OrderByDescending(e => e.Salary)
                .Take(3);
            foreach (var e in top3)
            {
                Console.WriteLine($"  {e.Name} — {e.Salary:C0} ({e.Department})");
            }

            Console.WriteLine();
            Console.WriteLine("Средняя зарплата по отделам:");
            var avgByDept = employees
                .GroupBy(e => e.Department)
                .Select(g => new
                {
                    Department = g.Key,
                    AverageSalary = g.Average(e => e.Salary)
                });
            foreach (var item in avgByDept)
            {
                Console.WriteLine($"  {item.Department}: {item.AverageSalary:C0}");
            }

            Console.WriteLine();
            Console.WriteLine("Сотрудники старше 30:");
            var olderThan30 = employees.Where(e => e.Age > 30);
            foreach (var e in olderThan30)
            {
                Console.WriteLine($"  {e.Name}, {e.Age} лет, {e.Department}");
            }
        }
    }

    /// <summary>Сотрудник.</summary>
    public class Employee
    {
        /// <summary>Имя.</summary>
        public string Name { get; }

        /// <summary>Возраст.</summary>
        public int Age { get; }

        /// <summary>Зарплата.</summary>
        public decimal Salary { get; }

        /// <summary>Отдел.</summary>
        public string Department { get; }

        /// <summary>Создаёт сотрудника с заданными данными.</summary>
        public Employee(string name, int age, decimal salary, string department)
        {
            Name = name;
            Age = age;
            Salary = salary;
            Department = department;
        }
    }
}