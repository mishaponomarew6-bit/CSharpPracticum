using System;
using System.Collections.Generic;
using System.Linq;
using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level1
{
    /// <summary>
    /// Задание 13. Подсчёт вхождений слов в тексте через Dictionary.
    /// </summary>
    public class Task13_WordCounter : ITask
    {
        /// <inheritdoc />
        public string Title => "Счётчик вхождений слов в тексте (Dictionary)";

        /// <inheritdoc />
        public string Description =>
            "Посчитать, сколько раз каждое слово встречается в тексте, " +
            "и вывести пары «слово → количество», отсортированные по убыванию количества.";

        /// <inheritdoc />
        public string[] Requirements => new[]
        {
            "Использовать Dictionary<string, int>",
            "Разбить текст на слова (по пробелам и знакам пунктуации)",
            "Привести слова к нижнему регистру",
            "Вывести пары «слово → количество», отсортированные по убыванию количества"
        };

        /// <inheritdoc />
        public void Run()
        {
            const string defaultText =
                "Кот сидит на окне. Кот смотрит на улицу, а на улице — дождь. " +
                "Дождь стучит по окну, и кот засыпает.";

            Console.WriteLine("Введите текст для анализа (или нажмите Enter, чтобы использовать пример):");
            string? input = Console.ReadLine();

            string text = string.IsNullOrWhiteSpace(input) ? defaultText : input;

            Console.WriteLine();
            Console.WriteLine("Анализируемый текст:");
            Console.WriteLine(text);
            Console.WriteLine();

            Dictionary<string, int> counts = CountWords(text);

            if (counts.Count == 0)
            {
                Console.WriteLine("В тексте не найдено ни одного слова.");
                return;
            }

            // Сортировка по убыванию количества, при равенстве — по алфавиту
            var sorted = counts
                .OrderByDescending(pair => pair.Value)
                .ThenBy(pair => pair.Key)
                .ToList();

            Console.WriteLine("Частота слов (по убыванию):");
            Console.WriteLine(new string('-', 40));
            foreach (var pair in sorted)
            {
                Console.WriteLine($"{pair.Key,-15} → {pair.Value}");
            }

            Console.WriteLine(new string('-', 40));
            Console.WriteLine($"Всего уникальных слов: {counts.Count}");
            Console.WriteLine($"Всего слов в тексте:  {sorted.Sum(p => p.Value)}");
        }

        /// <summary>
        /// Подсчитывает частоту слов в тексте.
        /// Слова приводятся к нижнему регистру, знаки пунктуации игнорируются.
        /// </summary>
        private static Dictionary<string, int> CountWords(string text)
        {
            var result = new Dictionary<string, int>();
            if (string.IsNullOrWhiteSpace(text)) return result;

            // Разбиваем по пробелам и знакам пунктуации
            char[] separators = text
                .Where(c => !char.IsLetterOrDigit(c))
                .Distinct()
                .ToArray();

            string[] words = text.Split(separators, StringSplitOptions.RemoveEmptyEntries);

            foreach (string word in words)
            {
                string normalized = word.ToLowerInvariant();
                if (result.TryGetValue(normalized, out int current))
                {
                    result[normalized] = current + 1;
                }
                else
                {
                    result[normalized] = 1;
                }
            }

            return result;
        }
    }
}