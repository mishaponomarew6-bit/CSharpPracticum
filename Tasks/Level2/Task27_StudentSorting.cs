using System;
using System.Collections.Generic;
using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level2
{
    /// <summary>
    /// Задание 27. Сортировка студентов через IComparable и IComparer.
    /// </summary>
    public class Task27_StudentSorting : ITask
    {
        /// <inheritdoc />
        public string Title => "IComparable / IComparer<T> для Student";

        /// <inheritdoc />
        public string Description =>
            "Научить класс Student сортироваться: по среднему баллу (через IComparable) " +
            "и по имени (через IComparer).";

        /// <inheritdoc />
        public string[] Requirements => new[]
        {
            "Класс Student: Name, AverageGrade",
            "IComparable<Student> — сортировка по среднему баллу (по убыванию)",
            "IComparer<Student> ByNameComparer — сортировка по имени",
            "Продемонстрировать обе сортировки на List<Student>"
        };

        /// <inheritdoc />
        public void Run()
        {
            var students = new List<Student>
            {
                new Student("Иван", 4.5),
                new Student("Анна", 4.9),
                new Student("Пётр", 3.8),
                new Student("Мария", 4.2),
                new Student("Олег", 4.7)
            };

            Console.WriteLine("Исходный список:");
            PrintStudents(students);

            students.Sort(); // IComparable — по убыванию среднего балла
            Console.WriteLine();
            Console.WriteLine("После сортировки по среднему баллу (по убыванию):");
            PrintStudents(students);

            students.Sort(new ByNameComparer());
            Console.WriteLine();
            Console.WriteLine("После сортировки по имени:");
            PrintStudents(students);
        }

        private static void PrintStudents(List<Student> students)
        {
            foreach (Student s in students)
            {
                Console.WriteLine($"  {s.Name,-10} {s.AverageGrade:F2}");
            }
        }
    }

    /// <summary>
    /// Студент с именем и средним баллом.
    /// </summary>
    public class Student : IComparable<Student>
    {
        /// <summary>Имя студента.</summary>
        public string Name { get; }

        /// <summary>Средний балл.</summary>
        public double AverageGrade { get; }

        /// <summary>Создаёт студента.</summary>
        public Student(string name, double averageGrade)
        {
            Name = name ?? throw new ArgumentNullException(nameof(name));
            AverageGrade = averageGrade;
        }

        /// <inheritdoc />
        /// <remarks>Сортировка по среднему баллу по убыванию.</remarks>
        public int CompareTo(Student? other)
        {
            if (other == null) return 1;
            // По убыванию: сравниваем в обратном порядке
            return other.AverageGrade.CompareTo(AverageGrade);
        }

        /// <inheritdoc />
        public override string ToString() => $"{Name} ({AverageGrade:F2})";
    }

    /// <summary>
    /// Компаратор для сортировки студентов по имени.
    /// </summary>
    public class ByNameComparer : IComparer<Student>
    {
        /// <inheritdoc />
        public int Compare(Student? x, Student? y)
        {
            if (ReferenceEquals(x, y)) return 0;
            if (x is null) return -1;
            if (y is null) return 1;
            return string.Compare(x.Name, y.Name, StringComparison.Ordinal);
        }
    }
}