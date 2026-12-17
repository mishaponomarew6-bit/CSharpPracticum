using System;
using System.Diagnostics;
using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level1
{
    /// <summary>
    /// Задание 10. Сортировка массива пузырьком и вставками с замером времени.
    /// </summary>
    public class Task10_Sorting : ITask
    {
        /// <inheritdoc />
        public string Title => "Сортировка пузырьком + вставками";

        /// <inheritdoc />
        public string Description =>
            "Отсортировать массив двумя алгоритмами — пузырьком и вставками — " +
            "и замерить время каждого на массиве из 10 000 элементов.";

        /// <inheritdoc />
        public string[] Requirements => new[]
        {
            "Реализовать BubbleSort и InsertionSort отдельными методами",
            "Оба — без LINQ и Array.Sort",
            "Замерить время каждого через Stopwatch на массиве 10 000 элементов",
            "Вывести оба времени"
        };

        /// <inheritdoc />
        public void Run()
        {
            const int size = 10_000;
            var random = new Random();

            // Генерируем один исходный массив и делаем две копии,
            // чтобы оба алгоритма сортировали одинаковые данные.
            int[] original = new int[size];
            for (int i = 0; i < size; i++)
            {
                original[i] = random.Next(1, 100_000);
            }

            int[] arrayForBubble = (int[])original.Clone();
            int[] arrayForInsertion = (int[])original.Clone();

            var sw = new Stopwatch();

            sw.Start();
            BubbleSort(arrayForBubble);
            sw.Stop();
            TimeSpan bubbleTime = sw.Elapsed;

            sw.Restart();
            InsertionSort(arrayForInsertion);
            sw.Stop();
            TimeSpan insertionTime = sw.Elapsed;

            Console.WriteLine($"Размер массива: {size}");
            Console.WriteLine($"BubbleSort:    {bubbleTime.TotalMilliseconds:F2} мс");
            Console.WriteLine($"InsertionSort: {insertionTime.TotalMilliseconds:F2} мс");

            bool sameResult = AreEqual(arrayForBubble, arrayForInsertion);
            Console.WriteLine($"Результаты совпадают: {(sameResult ? "да" : "нет")}");

            // Проверка, что массив действительно отсортирован
            Console.WriteLine($"BubbleSort отсортирован:    {IsSorted(arrayForBubble)}");
            Console.WriteLine($"InsertionSort отсортирован: {IsSorted(arrayForInsertion)}");
        }

        /// <summary>
        /// Сортировка пузырьком (по возрастанию).
        /// </summary>
        private static void BubbleSort(int[] array)
        {
            int n = array.Length;
            for (int i = 0; i < n - 1; i++)
            {
                bool swapped = false;
                for (int j = 0; j < n - 1 - i; j++)
                {
                    if (array[j] > array[j + 1])
                    {
                        (array[j], array[j + 1]) = (array[j + 1], array[j]);
                        swapped = true;
                    }
                }

                // Если за проход не было обменов — массив уже отсортирован
                if (!swapped) break;
            }
        }

        /// <summary>
        /// Сортировка вставками (по возрастанию).
        /// </summary>
        private static void InsertionSort(int[] array)
        {
            for (int i = 1; i < array.Length; i++)
            {
                int key = array[i];
                int j = i - 1;

                while (j >= 0 && array[j] > key)
                {
                    array[j + 1] = array[j];
                    j--;
                }

                array[j + 1] = key;
            }
        }

        /// <summary>
        /// Проверяет, что два массива поэлементно равны.
        /// </summary>
        private static bool AreEqual(int[] a, int[] b)
        {
            if (a.Length != b.Length) return false;
            for (int i = 0; i < a.Length; i++)
            {
                if (a[i] != b[i]) return false;
            }
            return true;
        }

        /// <summary>
        /// Проверяет, что массив отсортирован по возрастанию.
        /// </summary>
        private static bool IsSorted(int[] array)
        {
            for (int i = 1; i < array.Length; i++)
            {
                if (array[i - 1] > array[i]) return false;
            }
            return true;
        }
    }
}