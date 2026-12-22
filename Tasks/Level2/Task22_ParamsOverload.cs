using System;
using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level2
{
    /// <summary>
    /// Задание 22. Метод суммы с params и его перегрузка.
    /// </summary>
    public class Task22_ParamsOverload : ITask
    {
        /// <inheritdoc />
        public string Title => "params-метод + перегрузка";

        /// <inheritdoc />
        public string Description =>
            "Написать метод суммы с params и его перегрузку для массива. " +
            "Продемонстрировать разные варианты вызова.";

        /// <inheritdoc />
        public string[] Requirements => new[]
        {
            "Sum(params int[] numbers) — сумма произвольного числа чисел",
            "Перегрузка Sum(int[] numbers) — та же логика для массива",
            "Продемонстрировать: Sum(1, 2, 3), Sum(new[] {1, 2, 3}), Sum()",
            "Пустой вызов — вернуть 0"
        };

        /// <inheritdoc />
        public void Run()
        {
            Console.WriteLine($"Sum(1, 2, 3)            = {Sum(1, 2, 3)}");
            Console.WriteLine($"Sum(10, 20, 30, 40)     = {Sum(10, 20, 30, 40)}");
            Console.WriteLine($"Sum(new[] {{1, 2, 3}})     = {Sum(new[] { 1, 2, 3 })}");
            Console.WriteLine($"Sum(new int[0])         = {Sum(new int[0])}");
            Console.WriteLine($"Sum()                   = {Sum()}");
            Console.WriteLine($"Sum(42)                 = {Sum(42)}");
        }

        /// <summary>
        /// Сумма произвольного числа чисел (params-версия).
        /// </summary>
        public static int Sum(params int[] numbers)
        {
            if (numbers == null || numbers.Length == 0) return 0;

            int total = 0;
            for (int i = 0; i < numbers.Length; i++)
            {
                total += numbers[i];
            }
            return total;
        }

        
    }
}