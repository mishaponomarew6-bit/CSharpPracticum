using System;
using System.Collections.Generic;
using System.Linq;
using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level2
{
    /// <summary>
    /// Задание 34. Группировка слов по первой букве через LINQ.
    /// </summary>
    public class Task34_WordGrouping : ITask
    {
        /// <inheritdoc />
        public string Title => "LINQ: группировка слов по первой букве";

        /// <inheritdoc />
        public string Description =>
            "Сгруппировать список слов по первой букве через GroupBy, " +
            "отсортировать группы по букве и слова внутри групп.";

        /// <inheritdoc />
        public string[] Requirements => new[]
        {
            "Взять список слов (10+)",
            "Сгруппировать через LINQ GroupBy(w => w[0])",
            "Отсортировать группы по первой букве",
            "Внутри группы — отсортировать слова",
            "Вывести «Буква: слово1, слово2, ...»"
        };

        /// <inheritdoc />
        public void Run()
        {
            var words = new List<string>
            {
                "арбуз", "банан", "ананас", "вишня", "абрикос",
                "брусника", "виноград", "апельсин", "груша", "берилл",
                "голубика", "вороника"
            };

            var groups = words
                .GroupBy(w => char.ToUpperInvariant(w[0]))
                .OrderBy(g => g.Key);

            foreach (var group in groups)
            {
                var sortedWords = group.OrderBy(w => w, StringComparer.OrdinalIgnoreCase);
                Console.WriteLine($"{group.Key}: {string.Join(", ", sortedWords)}");
            }
        }
    }
}