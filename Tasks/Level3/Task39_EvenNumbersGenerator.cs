using System;
using System.Collections.Generic;
using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level3
{
    /// <summary>
    /// Задание 39. Генератор чётных чисел через yield return.
    /// </summary>
    public class Task39_EvenNumbersGenerator : ITask
    {
        /// <inheritdoc />
        public string Title => "yield return — генератор чётных чисел";

        /// <inheritdoc />
        public string Description =>
            "Реализовать генератор чётных чисел через yield return и продемонстрировать " +
            "ленивое выполнение при обходе в foreach.";

        /// <inheritdoc />
        public string[] Requirements => new[]
        {
            "Метод IEnumerable<int> GetEvenNumbers(int max) — возвращает чётные числа до max",
            "Реализовать именно через yield return, без промежуточного списка",
            "Продемонстрировать работу в foreach",
            "Дополнительно: показать ленивость — вывести сообщение внутри генератора"
        };

        /// <inheritdoc />
        public void Run()
        {
            Console.WriteLine("Обход генератора до 10:");
            foreach (int n in GetEvenNumbers(10))
            {
                Console.WriteLine($"  Получено: {n}");
            }

            Console.WriteLine();
            Console.WriteLine("Демонстрация ленивости — берём только первые 3 элемента:");
            int taken = 0;
            foreach (int n in GetEvenNumbers(100))
            {
                Console.WriteLine($"  Получено: {n}");
                if (++taken == 3) break;
            }
            Console.WriteLine("(Генератор остановился после 3 элементов — остальные не вычислялись.)");
        }

        /// <summary>
        /// Возвращает чётные числа от 0 до <paramref name="max"/> включительно.
        /// Использует yield return для ленивой генерации.
        /// </summary>
        public static IEnumerable<int> GetEvenNumbers(int max)
        {
            for (int i = 0; i <= max; i += 2)
            {
                Console.WriteLine($"    [генератор] готовлю {i}");
                yield return i;
            }
        }
    }
}
