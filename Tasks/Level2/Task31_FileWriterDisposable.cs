using System;
using System.IO;
using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level2
{
    /// <summary>
    /// Задание 31. Реализация IDisposable для класса, работающего с файлом.
    /// </summary>
    public class Task31_FileWriterDisposable : ITask
    {
        /// <inheritdoc />
        public string Title => "IDisposable + using";

        /// <inheritdoc />
        public string Description =>
            "Реализовать IDisposable для класса FileWriter с полем StreamWriter " +
            "и продемонстрировать использование через using и using-декларацию.";

        /// <inheritdoc />
        public string[] Requirements => new[]
        {
            "Класс FileWriter с полем StreamWriter",
            "Реализовать Dispose() (закрыть StreamWriter)",
            "Продемонстрировать использование через using",
            "Дополнительно: продемонстрировать using-декларацию (C# 8+, using var)"
        };

        /// <inheritdoc />
        public void Run()
        {
            string path1 = Path.Combine(Path.GetTempPath(), "task31_using_block.txt");
            string path2 = Path.Combine(Path.GetTempPath(), "task31_using_declaration.txt");

            // 1) Классический using-блок
            using (var writer = new FileWriter(path1))
            {
                writer.WriteLine("Строка 1 из using-блока");
                writer.WriteLine("Строка 2 из using-блока");
            }
            Console.WriteLine($"Файл 1 записан и закрыт: {path1}");
            Console.WriteLine($"Содержимое:\n{File.ReadAllText(path1)}");

            // 2) using-декларация (C# 8+)
            WriteWithUsingDeclaration(path2);
            Console.WriteLine($"Файл 2 записан и закрыт: {path2}");
            Console.WriteLine($"Содержимое:\n{File.ReadAllText(path2)}");

            // 3) Повторная запись не должна падать — файл точно закрыт
            using (var writer = new FileWriter(path1))
            {
                writer.WriteLine("Перезапись после закрытия — ок");
            }
            Console.WriteLine("Повторная запись в файл 1 прошла успешно.");

            // Убираем временные файлы
            File.Delete(path1);
            File.Delete(path2);
        }

        private static void WriteWithUsingDeclaration(string path)
        {
            using var writer = new FileWriter(path);
            writer.WriteLine("Строка 1 из using-декларации");
            writer.WriteLine("Строка 2 из using-декларации");
            // Dispose вызовется автоматически при выходе из метода
        }
    }

    /// <summary>
    /// Обёртка над <see cref="StreamWriter"/>, реализующая <see cref="IDisposable"/>.
    /// </summary>
    public class FileWriter : IDisposable
    {
        private readonly StreamWriter _writer;
        private bool _disposed;

        /// <summary>Открывает файл для записи.</summary>
        public FileWriter(string path)
        {
            _writer = new StreamWriter(path, append: false);
        }

        /// <summary>Записывает строку в файл.</summary>
        /// <exception cref="ObjectDisposedException">Если объект уже освобождён.</exception>
        public void WriteLine(string line)
        {
            if (_disposed) throw new ObjectDisposedException(nameof(FileWriter));
            _writer.WriteLine(line);
        }

        /// <inheritdoc />
        public void Dispose()
        {
            if (_disposed) return;
            _writer.Dispose();
            _disposed = true;
        }
    }
}