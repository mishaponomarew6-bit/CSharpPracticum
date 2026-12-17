using System;
using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level1
{
    /// <summary>
    /// Задание 4. Определение чётности числа двумя способами.
    /// </summary>
    public class Task04_EvenOdd : ITask
    {
        /// <inheritdoc />
        public string Title => "Чётность числа (два способа)";

        /// <inheritdoc />
        public string Description =>
            "Определить, является ли введённое число чётным, двумя способами: " +
            "через оператор % и через тернарный оператор ?:.";

        /// <inheritdoc />
        public string[] Requirements => new[]
        {
            "Способ 1: через % 2 == 0",
            "Способ 2: через тернарный оператор ? :",
            "Оба способа реализовать отдельными методами",
            "Вывести результат обоих способов"
        };

        /// <inheritdoc />
        public void Run()
        {
            Console.Write("Введите целое число: ");
            string? input = Console.ReadLine();

            if (!int.TryParse(input, out int number))
            {
                Console.WriteLine("Ошибка: введите корректное целое число.");
                return;
            }

            bool evenByModulo = IsEvenModulo(number);
            bool evenByTernary = IsEvenTernary(number);

            Console.WriteLine($"Способ 1 (через %): число {number} — {(evenByModulo ? "чётное" : "нечётное")}");
            Console.WriteLine($"Способ 2 (через ?:): число {number} — {(evenByTernary ? "чётное" : "нечётное")}");
        }

        /// <summary>
        /// Способ 1: проверка чётности через оператор остатка.
        /// </summary>
        private static bool IsEvenModulo(int n) => n % 2 == 0;

        /// <summary>
        /// Способ 2: проверка чётности через тернарный оператор.
        /// </summary>
        private static bool IsEvenTernary(int n) => (n % 2 == 0) ? true : false;
    }
}