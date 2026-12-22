using System;
using System.Collections.Generic;
using System.Diagnostics;
using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level3
{
    /// <summary>
    /// Задание 37. Мемоизированная функция Фибоначчи через Dictionary.
    /// </summary>
    public class Task37_FibonacciMemo : ITask
    {
        /// <inheritdoc />
        public string Title => "Мемоизация Фибоначчи через Dictionary";

        /// <inheritdoc />
        public string Description =>
            "Реализовать обычную рекурсивную и мемоизированную версии Фибоначчи " +
            "и сравнить время их выполнения на N = 30–35.";

        /// <inheritdoc />
        public string[] Requirements => new[]
        {
            "Обычная рекурсивная версия (для сравнения на маленьком N)",
            "Мемоизированная версия с Dictionary<int, long>",
            "Замерить время обеих на N = 30–35 через Stopwatch",
            "Вывести оба времени и разницу"
        };

        /// <inheritdoc />
        public void Run()
        {
            const int n = 35;

            var sw = new Stopwatch();

            sw.Start();
            long plainResult = FibonacciPlain(n);
            sw.Stop();
            TimeSpan plainTime = sw.Elapsed;

            sw.Restart();
            long memoResult = FibonacciMemo(n);
            sw.Stop();
            TimeSpan memoTime = sw.Elapsed;

            Console.WriteLine($"N = {n}");
            Console.WriteLine($"Обычная рекурсия:  {plainResult} за {plainTime.TotalMilliseconds:F2} мс");
            Console.WriteLine($"Мемоизация:        {memoResult} за {memoTime.TotalMilliseconds:F4} мс");
            Console.WriteLine($"Ускорение:         {(memoTime.TotalMilliseconds > 0 ? plainTime.TotalMilliseconds / memoTime.TotalMilliseconds : double.PositiveInfinity):F0}x");
            Console.WriteLine($"Результаты совпадают: {plainResult == memoResult}");
        }

        /// <summary>
        /// Обычная рекурсивная версия Фибоначчи (экспоненциальная сложность).
        /// </summary>
        private static long FibonacciPlain(int n)
        {
            if (n <= 1) return n;
            return FibonacciPlain(n - 1) + FibonacciPlain(n - 2);
        }

        /// <summary>
        /// Мемоизированная версия Фибоначчи (линейная сложность).
        /// </summary>
        private static long FibonacciMemo(int n)
        {
            var cache = new Dictionary<int, long>();
            return FibonacciMemo(n, cache);
        }

        private static long FibonacciMemo(int n, Dictionary<int, long> cache)
        {
            if (n <= 1) return n;
            if (cache.TryGetValue(n, out long cached)) return cached;

            long result = FibonacciMemo(n - 1, cache) + FibonacciMemo(n - 2, cache);
            cache[n] = result;
            return result;
        }
    }
}
