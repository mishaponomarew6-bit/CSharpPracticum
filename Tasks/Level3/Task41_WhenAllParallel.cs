using System;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level3
{
    /// <summary>
    /// Задание 41. Параллельный запуск 10 задач через Task.WhenAll.
    /// </summary>
    public class Task41_WhenAllParallel : ITask
    {
        /// <inheritdoc />
        public string Title => "Task.WhenAll — параллельно 10 задач";

        /// <inheritdoc />
        public string Description =>
            "Запустить 10 задач параллельно через Task.WhenAll и сравнить время " +
            "с последовательным выполнением.";

        /// <inheritdoc />
        public string[] Requirements => new[]
        {
            "Метод Task<int> WorkAsync(int id) — Task.Delay(500), возвращает id",
            "Последовательный запуск 10 задач в цикле с await",
            "Параллельный запуск через Task.WhenAll",
            "Замерить время обоих вариантов через Stopwatch",
            "Вывести оба времени и объяснить разницу"
        };

        /// <inheritdoc />
        public void Run()
        {
            RunAsync().GetAwaiter().GetResult();
        }

        private static async Task RunAsync()
        {
            const int taskCount = 10;
            var sw = new Stopwatch();

            // Последовательный запуск
            sw.Start();
            int[] sequentialResults = new int[taskCount];
            for (int i = 0; i < taskCount; i++)
            {
                sequentialResults[i] = await WorkAsync(i);
            }
            sw.Stop();
            TimeSpan sequentialTime = sw.Elapsed;

            // Параллельный запуск
            sw.Restart();
            Task<int>[] tasks = Enumerable.Range(0, taskCount)
                .Select(WorkAsync)
                .ToArray();
            int[] parallelResults = await Task.WhenAll(tasks);
            sw.Stop();
            TimeSpan parallelTime = sw.Elapsed;

            Console.WriteLine($"Последовательно: {sequentialTime.TotalMilliseconds:F0} мс");
            Console.WriteLine($"Параллельно:     {parallelTime.TotalMilliseconds:F0} мс");
            Console.WriteLine($"Результаты совпадают: {sequentialResults.SequenceEqual(parallelResults)}");
            Console.WriteLine();
            Console.WriteLine("Почему параллельно быстрее:");
            Console.WriteLine("  В последовательном варианте каждый Task.Delay(500) ждёт своей очереди —");
            Console.WriteLine("  итого ~5000 мс. В параллельном все 10 задач запускаются одновременно,");
            Console.WriteLine("  поэтому общее время ~500 мс (по самой долгой задаче).");
        }

        /// <summary>
        /// Имитация работы: ждёт 500 мс и возвращает id.
        /// </summary>
        public static async Task<int> WorkAsync(int id)
        {
            await Task.Delay(500);
            return id;
        }
    }
}
