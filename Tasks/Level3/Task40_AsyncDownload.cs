using System;
using System.Threading.Tasks;
using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level3
{
    /// <summary>
    /// Задание 40. Асинхронный метод с эмуляцией «скачивания» и обработкой исключений.
    /// </summary>
    public class Task40_AsyncDownload : ITask
    {
        /// <inheritdoc />
        public string Title => "async/await + обработка исключений";

        /// <inheritdoc />
        public string Description =>
            "Реализовать async-метод DownloadAsync с Task.Delay и имитацией ошибки " +
            "при пустом url, продемонстрировать успешный и ошибочный вызов через try/catch.";

        /// <inheritdoc />
        public string[] Requirements => new[]
        {
            "async Task<string> DownloadAsync(string url) — внутри Task.Delay(1000)",
            "Имитировать ошибку: если url пустой — бросить ArgumentException",
            "В Main вызвать через await внутри try/catch",
            "Продемонстрировать успешный и ошибочный вызов"
        };

        /// <inheritdoc />
        public void Run()
        {
            // Run не может быть async (интерфейс ITask), поэтому запускаем через GetAwaiter().GetResult()
            RunAsync().GetAwaiter().GetResult();
        }

        private async Task RunAsync()
        {
            try
            {
                Console.WriteLine("Успешный вызов DownloadAsync(\"https://example.com\")...");
                string result = await DownloadAsync("https://example.com");
                Console.WriteLine($"Результат: {result}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
            }

            Console.WriteLine();

            try
            {
                Console.WriteLine("Ошибочный вызов DownloadAsync(\"\")...");
                string result = await DownloadAsync("");
                Console.WriteLine($"Результат: {result}");
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Ожидаемая ошибка: {ex.Message}");
            }
        }

        /// <summary>
        /// Эмулирует асинхронное скачивание по URL.
        /// </summary>
        /// <param name="url">Адрес ресурса. Не может быть пустым.</param>
        /// <returns>Строка с «содержимым» ресурса.</returns>
        /// <exception cref="ArgumentException">Если <paramref name="url"/> пустой или null.</exception>
        public static async Task<string> DownloadAsync(string url)
        {
            if (string.IsNullOrWhiteSpace(url))
                throw new ArgumentException("URL не может быть пустым.", nameof(url));

            await Task.Delay(1000);
            return $"Содержимое {url} (эмуляция)";
        }
    }
}
