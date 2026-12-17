using System;
using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level1
{
    /// <summary>
    /// Задание 9. Поиск минимума, максимума, суммы и среднего в массиве без LINQ.
    /// </summary>
    public class Task09_ArrayStats : ITask
    {
        /// <inheritdoc />
        public string Title => "Массивы: min/max/sum/avg";

        /// <inheritdoc />
        public string Description =>
            "Для массива из 20 случайных чисел (1–100) найти минимум, максимум, " +
            "сумму и среднее без использования LINQ.";

        /// <inheritdoc />
        public string[] Requirements => new[]
        {
            "Заполнить массив случайными числами 1–100, размер 20",
            "Реализовать без LINQ (Min/Max/Sum/Average запрещены)",
            "Оформить 4 отдельных метода",
            "Пустой массив — обработать (вернуть ошибку или 0, но не падать)"
        };

        /// <inheritdoc />
        public void Run()
        {
            const int size = 20;
            int[] numbers = new int[size];
            var rnd = new Random();

            for (int i = 0; i < size; i++)
            {
                numbers[i] = rnd.Next(1, 101);
            }

            Console.WriteLine("Массив: " + string.Join(", ", numbers));

            if (numbers.Length == 0)
            {
                Console.WriteLine("Массив пуст — статистика недоступна.");
                return;
            }

            Console.WriteLine($"Минимум:  {FindMin(numbers)}");
            Console.WriteLine($"Максимум: {FindMax(numbers)}");
            Console.WriteLine($"Сумма:    {FindSum(numbers)}");
            Console.WriteLine($"Среднее:  {FindAverage(numbers):F2}");
        }

        /// <summary>
        /// Возвращает минимальный элемент массива.
        /// </summary>
        private static int FindMin(int[] array)
        {
            int min = array[0];
            for (int i = 1; i < array.Length; i++)
            {
                if (array[i] < min)
                {
                    min = array[i];
                }
            }
            return min;
        }

        /// <summary>
        /// Возвращает максимальный элемент массива.
        /// </summary>
        private static int FindMax(int[] array)
        {
            int max = array[0];
            for (int i = 1; i < array.Length; i++)
            {
                if (array[i] > max)
                {
                    max = array[i];
                }
            }
            return max;
        }

        /// <summary>
        /// Возвращает сумму элементов массива.
        /// </summary>
        private static int FindSum(int[] array)
        {
            int sum = 0;
            for (int i = 0; i < array.Length; i++)
            {
                sum += array[i];
            }
            return sum;
        }

        /// <summary>
        /// Возвращает среднее арифметическое элементов массива.
        /// </summary>
        private static double FindAverage(int[] array)
        {
            return (double)FindSum(array) / array.Length;
        }
    }
}