using System;
using System.Collections.Generic;
using System.Diagnostics;
using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level3
{
    /// <summary>
    /// Задание 38. Сравнение вставки в середину List<T> и LinkedList<T>.
    /// </summary>
    public class Task38_ListVsLinkedList : ITask
    {
        /// <inheritdoc />
        public string Title => "List<T> vs LinkedList<T> (бенчмарк)";

        /// <inheritdoc />
        public string Description =>
            "Сравнить производительность вставки 1000 элементов в середину " +
            "List<int> и LinkedList<int> размером 100 000 элементов.";

        /// <inheritdoc />
        public string[] Requirements => new[]
        {
            "Создать List<int> и LinkedList<int> по 100 000 элементов",
            "Вставить 1000 элементов в середину каждой коллекции",
            "Замерить время через Stopwatch",
            "Вывести оба времени и объяснить результат в комментарии"
        };

        /// <inheritdoc />
        public void Run()
        {
            const int initialSize = 100_000;
            const int insertCount = 1_000;

            var list = new List<int>(initialSize);
            var linked = new LinkedList<int>();
            for (int i = 0; i < initialSize; i++)
            {
                list.Add(i);
                linked.AddLast(i);
            }

            var sw = new Stopwatch();

            // List<T>: вставка в середину — сдвиг хвоста массива (O(n))
            sw.Start();
            int middleList = list.Count / 2;
            for (int i = 0; i < insertCount; i++)
            {
                list.Insert(middleList + i, -i);
            }
            sw.Stop();
            TimeSpan listTime = sw.Elapsed;

            // LinkedList<T>: поиск середины — O(n), сама вставка — O(1).
            // Если каждый раз искать середину заново — будет O(n) на поиск.
            // Поэтому находим узел середины один раз и вставляем после него.
            sw.Restart();
            LinkedListNode<int>? middleNode = linked.First;
            for (int i = 0; i < linked.Count / 2; i++)
            {
                middleNode = middleNode!.Next;
            }
            for (int i = 0; i < insertCount; i++)
            {
                linked.AddAfter(middleNode!, -i);
                middleNode = middleNode!.Next;
            }
            sw.Stop();
            TimeSpan linkedTime = sw.Elapsed;

            Console.WriteLine($"Размер: {initialSize}, вставок: {insertCount}");
            Console.WriteLine($"List<int>:       {listTime.TotalMilliseconds:F2} мс");
            Console.WriteLine($"LinkedList<int>: {linkedTime.TotalMilliseconds:F2} мс");
            Console.WriteLine($"Разница (List/LinkedList): {listTime.TotalMilliseconds / Math.Max(linkedTime.TotalMilliseconds, 0.001):F1}x");

            // Вывод:
            // List<T> хранит элементы в непрерывном массиве. Вставка в середину
            // требует сдвига всех элементов справа от позиции — O(n) на каждую вставку.
            // LinkedList<T> хранит узлы, связанные указателями. Вставка после
            // известного узла — O(1). Но поиск узла по индексу — O(n).
            // В бенчмарке мы один раз нашли середину, поэтому LinkedList быстрее.
        }
    }
}
