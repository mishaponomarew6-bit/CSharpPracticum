using System;
using System.Text;
using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level2
{
    /// <summary>
    /// Задание 16. Методы расширения для строк.
    /// </summary>
    public class Task16_StringExtensions : ITask
    {
        /// <inheritdoc />
        public string Title => "Методы расширения для string";

        /// <inheritdoc />
        public string Description =>
            "Написать extension-методы для string: IsPalindrome, WordCount, ReverseString " +
            "и продемонстрировать их вызов.";

        /// <inheritdoc />
        public string[] Requirements => new[]
        {
            "Реализовать в статическом классе StringExtensions",
            "Методы: IsPalindrome(), WordCount(), ReverseString()",
            "Методы должны быть public static с this string первым параметром",
            "Продемонстрировать вызов на 2–3 строках"
        };

        /// <inheritdoc />
        public void Run()
        {
            string[] samples =
            {
                "А роза упала на лапу Азора",
                "hello world",
                "abc"
            };

            foreach (string s in samples)
            {
                Console.WriteLine($"Строка: \"{s}\"");
                Console.WriteLine($"  ReverseString: \"{s.ReverseString()}\"");
                Console.WriteLine($"  IsPalindrome:  {s.IsPalindrome()}");
                Console.WriteLine($"  WordCount:     {s.WordCount()}");
                Console.WriteLine();
            }
        }
    }

    /// <summary>
    /// Методы расширения для <see cref="string"/>.
    /// </summary>
    public static class StringExtensions
    {
        /// <summary>
        /// Возвращает перевёрнутую строку.
        /// </summary>
        public static string ReverseString(this string str)
        {
            if (string.IsNullOrEmpty(str)) return str;

            var sb = new StringBuilder(str.Length);
            for (int i = str.Length - 1; i >= 0; i--)
            {
                sb.Append(str[i]);
            }
            return sb.ToString();
        }

        /// <summary>
        /// Проверяет, является ли строка палиндромом (без учёта регистра,
        /// пробелов и знаков пунктуации).
        /// </summary>
        public static bool IsPalindrome(this string str)
        {
            if (string.IsNullOrEmpty(str)) return true;

            int left = 0;
            int right = str.Length - 1;

            while (left < right)
            {
                while (left < right && !char.IsLetterOrDigit(str[left])) left++;
                while (left < right && !char.IsLetterOrDigit(str[right])) right--;

                if (char.ToLowerInvariant(str[left]) != char.ToLowerInvariant(str[right]))
                {
                    return false;
                }

                left++;
                right--;
            }
            return true;
        }

        /// <summary>
        /// Считает количество слов в строке.
        /// Слова разделяются пробелами и знаками пунктуации.
        /// </summary>
        public static int WordCount(this string str)
        {
            if (string.IsNullOrWhiteSpace(str)) return 0;

            int count = 0;
            bool inWord = false;

            foreach (char c in str)
            {
                if (char.IsLetterOrDigit(c))
                {
                    if (!inWord)
                    {
                        count++;
                        inWord = true;
                    }
                }
                else
                {
                    inWord = false;
                }
            }
            return count;
        }
    }
}