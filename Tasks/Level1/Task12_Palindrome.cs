using System;
using System.Text;
using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level1
{
    /// <summary>
    /// Задание 12. Проверка строки на палиндром без учёта регистра,
    /// пробелов и знаков пунктуации.
    /// </summary>
    public class Task12_Palindrome : ITask
    {
        /// <inheritdoc />
        public string Title => "Палиндром (без учёта регистра/пробелов)";

        /// <inheritdoc />
        public string Description =>
            "Проверить, является ли введённая строка палиндромом. " +
            "Игнорировать регистр, пробелы и знаки пунктуации.";

        /// <inheritdoc />
        public string[] Requirements => new[]
        {
            "Игнорировать регистр (ToLower/ToUpper)",
            "Игнорировать пробелы и знаки пунктуации",
            "Не использовать LINQ Reverse",
            "Пустая строка и строка из одного символа — палиндром"
        };

        /// <inheritdoc />
        public void Run()
        {
            Console.WriteLine("Введите строку для проверки:");
            string? input = Console.ReadLine();

            if (input is null)
            {
                Console.WriteLine("Ошибка: строка не введена.");
                return;
            }

            bool result = IsPalindrome(input);

            Console.WriteLine($"Строка: \"{input}\"");
            Console.WriteLine($"Палиндром: {(result ? "да" : "нет")}");
        }

        /// <summary>
        /// Проверяет, является ли строка палиндромом.
        /// Регистр, пробелы и знаки пунктуации игнорируются.
        /// </summary>
        private static bool IsPalindrome(string input)
        {
            // Приводим к нижнему регистру и оставляем только буквы/цифры
            var cleaned = new StringBuilder(input.Length);
            foreach (char c in input)
            {
                if (char.IsLetterOrDigit(c))
                {
                    cleaned.Append(char.ToLowerInvariant(c));
                }
            }

            // Сравниваем символы с двух концов к центру
            int left = 0;
            int right = cleaned.Length - 1;

            while (left < right)
            {
                if (cleaned[left] != cleaned[right])
                {
                    return false;
                }
                left++;
                right--;
            }

            // Пустая строка и строка из одного символа попадают сюда — возвращаем true
            return true;
        }
    }
}