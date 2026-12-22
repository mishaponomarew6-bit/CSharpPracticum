using System;
using System.Collections.Generic;
using System.Linq;
using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level3
{
    /// <summary>
    /// Задание 36. Поиск дубликатов в списке чисел двумя способами.
    /// </summary>
    public class Task36_Duplicates : ITask
    {
        /// <inheritdoc />
        public string Title => "Дубликаты в List (HashSet + GroupBy)";

        /// <inheritdoc />
        public string Description =>
            "Найти дубликаты в списке чисел двумя способами: через HashSet<int> " +
            "и через LINQ GroupBy.";

        /// <inheritdoc />
        public string[] Requirements => new[]
        {
            "Способ 1: через HashSet<int> — при добавлении проверять Contains",
            "Способ 2: через LINQ GroupBy(x => x).Where(g => g.Count() > 1)",
            "Оба способа оформить отдельными методами",
            "Продемонстрировать на списке с повторяющимися значениями"
        };

        /// <inheritdoc />
        public void Run()
        {
            var numbers = new List<int> { 1, 2, 3, 2, 4, 5, 3, 6, 7, 1, 8, 9, 4 };

            Console.WriteLine($"Исходный список: [{string.Join(", ", numbers)}]");

            var duplicatesHashSet = FindDuplicatesWithHashSet(numbers);
            var duplicatesLinq = FindDuplicatesWithLinq(numbers);

            Console.WriteLine();
            Console.WriteLine($"Способ 1 (HashSet): [{string.Join(", ", duplicatesHashSet)}]");
            Console.WriteLine($"Способ 2 (GroupBy): [{string.Join(", ", duplicatesLinq)}]");

            bool same = new HashSet<int>(duplicatesHashSet).SetEquals(duplicatesLinq);
            Console.WriteLine();
            Console.WriteLine($"Оба способа дают одинаковый набор: {(same ? "да" : "нет")}");
        }

        /// <summary>
        /// Способ 1: поиск дубликатов через HashSet.
        /// </summary>
        private static List<int> FindDuplicatesWithHashSet(List<int> numbers)
        {
            var seen = new HashSet<int>();
            var duplicates = new HashSet<int>();

            foreach (int n in numbers)
            {
                if (!seen.Add(n))
                {
                    duplicates.Add(n);
                }
            }

            return duplicates.ToList();
        }

        /// <summary>
        /// Способ 2: поиск дубликатов через LINQ GroupBy.
        /// </summary>
        private static List<int> FindDuplicatesWithLinq(List<int> numbers)
        {
            return numbers
                .GroupBy(x => x)
                .Where(g => g.Count() > 1)
                .Select(g => g.Key)
                .ToList();
        }
    }
}
