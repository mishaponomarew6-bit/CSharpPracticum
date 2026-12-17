using System;
using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level1
{
    /// <summary>
    /// Задание 7. Реверс строки без использования LINQ и Array.Reverse.
    /// </summary>
    public class Task07_ReverseString : ITask
    {
        /// <inheritdoc />
        public string Title => "Реверс строки без LINQ";

        /// <inheritdoc />
        public string Description =>
            "Перевернуть введённую строку через цикл for от конца к началу. " +
            "Пустая строка и строка из одного символа обрабатываются корректно.";

        /// <inheritdoc />
        public string[] Requirements => new[]
        {
            "Не использовать Array.Reverse и LINQ",
            "Реализовать через цикл for от конца к началу",
            "Пустая строка и строка из одного символа — обрабатываются корректно"
        };

        /// <inheritdoc />
        public void Run()
        {
            Console.Write("Введите строку: ");
            string? input = Console.ReadLine() ?? string.Empty;

            string reversed = ReverseString(input);
            Console.WriteLine($"Исходная строка: \"{input}\"");
            Console.WriteLine($"Перевёрнутая:    \"{reversed}\"");
        }

        /// <summary>
        /// Переворачивает строку через цикл for от конца к началу.
        /// </summary>
        private static string ReverseString(string s)
        {
            if (s.Length <= 1)
                return s;

            char[] result = new char[s.Length];
            for (int i = 0; i < s.Length; i++)
            {
                result[i] = s[s.Length - 1 - i];
            }
            return new string(result);
        }
    }
}