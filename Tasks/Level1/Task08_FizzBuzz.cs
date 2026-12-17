using System;
using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level1
{
    /// <summary>
    /// Задание 8. FizzBuzz для чисел от 1 до 100.
    /// </summary>
    public class Task08_FizzBuzz : ITask
    {
        /// <inheritdoc />
        public string Title => "FizzBuzz 1–100";

        /// <inheritdoc />
        public string Description =>
            "Вывести числа от 1 до 100 с заменами: кратно 3 → Fizz, " +
            "кратно 5 → Buzz, кратно 15 → FizzBuzz.";

        /// <inheritdoc />
        public string[] Requirements => new[]
        {
            "Кратно 3 → Fizz",
            "Кратно 5 → Buzz",
            "Кратно 15 → FizzBuzz",
            "Иначе — само число",
            "Порядок проверок: сначала 15, потом 3 и 5"
        };

        /// <inheritdoc />
        public void Run()
        {
            for (int i = 1; i <= 100; i++)
            {
                Console.WriteLine(GetFizzBuzzValue(i));
            }
        }

        /// <summary>
        /// Возвращает строковое представление числа по правилам FizzBuzz.
        /// </summary>
        /// <param name="n">Проверяемое число.</param>
        /// <returns>FizzBuzz, Fizz, Buzz или само число в виде строки.</returns>
        private static string GetFizzBuzzValue(int n)
        {
            // Сначала проверяем кратность 15, иначе число,
            // кратное и 3, и 5, попадёт в ветку Fizz или Buzz.
            if (n % 15 == 0) return "FizzBuzz";
            if (n % 3 == 0) return "Fizz";
            if (n % 5 == 0) return "Buzz";
            return n.ToString();
        }
    }
}