using System;
using System.Threading;
using System.Threading.Tasks;
using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level3
{
    /// <summary>
    /// Задание 42. Долгая операция с поддержкой отмены через CancellationToken.
    /// </summary>
    public class Task42_Cancellation : ITask
    {
        /// <inheritdoc />
        public string Title => "CancellationToken — отмена через 2 сек";

        /// <inheritdoc />
        public string Description =>
            "Реализовать долгую операцию с поддержкой отмены через CancellationToken " +
            "и отменить её через 2 секунды.";

        /// <inheritdoc />
        public string[] Requirements => new[]
        {
            "async Task LongOperationAsync(CancellationToken token) — цикл с Task.Delay(500, token) 10 раз",
            "В Main создать CancellationTokenSource, запустить операцию, отменить через 2 секунды",
            "Обработать OperationCanceledException",
            "Вывести «операция отменена»"
        };

        /// <inheritdoc />
        public void Run()
        {
            // Запускаем синхронно, чтобы дождаться завершения до возврата в меню
            RunAsync().GetAwaiter().GetResult();
        }

        private static async Task RunAsync()
        {
            using var cts = new CancellationTokenSource();

            // Отменяем через 2 секунды
            cts.CancelAfter(TimeSpan.FromSeconds(2));

            try
            {
                Console.WriteLine("Запуск долгой операции (отмена через 2 сек)...");
                await LongOperationAsync(cts.Token);
                Console.WriteLine("Операция завершилась без отмены.");
            }
            catch (OperationCanceledException)
            {
                Console.WriteLine("Операция отменена.");
            }
        }

        /// <summary>
        /// Долгая операция: 10 шагов по 500 мс с поддержкой отмены.
        /// </summary>
        public static async Task LongOperationAsync(CancellationToken token)
        {
            for (int i = 1; i <= 10; i++)
            {
                token.ThrowIfCancellationRequested();
                Console.WriteLine($"  Шаг {i}/10...");
                await Task.Delay(500, token);
            }
        }
    }
}
