using System;
using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level1
{
    /// <summary>
    /// Задание 6. Сумма цифр числа двумя способами: через строку и через арифметику.
    /// </summary>
    public class Task06_DigitSum : ITask
    {
        /// <inheritdoc />
        public string Title => "Сумма цифр числа (строка + арифметика)";

        /// <inheritdoc />
        public string Description =>
            "Найти сумму цифр введённого числа двумя способами: через строку и через арифметику. " +
            "Отрицательные числа — брать по модулю.";

        /// <inheritdoc />
        public string[] Requirements => new[]
        {
            "Способ 1 (строка): число → ToString() → пройти по символам → int.Parse каждой цифры",
            "Способ 2 (арифметика): while (n > 0) { sum += n % 10; n /= 10; }",
            "Оба способа оформить отдельными методами",
            "Отрицательные числа — брать модуль"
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

            int sumByString = DigitSumByString(number);
            int sumByArithmetic = DigitSumByArithmetic(number);

            Console.WriteLine($"Число: {number}");
            Console.WriteLine($"Способ 1 (строка):      сумма цифр = {sumByString}");
            Console.WriteLine($"Способ 2 (арифметика):  сумма цифр = {sumByArithmetic}");
            Console.WriteLine($"Результаты совпадают:   {(sumByString == sumByArithmetic ? "да" : "нет")}");
        }

        /// <summary>
        /// Способ 1: сумма цифр через строковое представление числа.
        /// </summary>
        private static int DigitSumByString(int n)
        {
            // Берём модуль, чтобы корректно обработать отрицательные числа
            string text = Math.Abs(n).ToString();
            int sum = 0;

            foreach (char c in text)
            {
                sum += int.Parse(c.ToString());
            }

            return sum;
        }

        /// <summary>
        /// Способ 2: сумма цифр через арифметические операции.
        /// </summary>
        private static int DigitSumByArithmetic(int n)
        {
            int value = Math.Abs(n);
            int sum = 0;

            while (value > 0)
            {
                sum += value % 10;
                value /= 10;
            }

            return sum;
        }
    }
}