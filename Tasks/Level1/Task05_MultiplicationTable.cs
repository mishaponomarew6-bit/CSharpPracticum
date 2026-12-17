using System;
using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level1
{
    /// <summary>
    /// Задание 5. Вывод таблицы умножения 10×10.
    /// </summary>
    public class Task05_MultiplicationTable : ITask
    {
        /// <inheritdoc />
        public string Title => "Таблица умножения 10×10";

        /// <inheritdoc />
        public string Description =>
            "Вывести таблицу умножения 10×10 с выровненными столбцами " +
            "и заголовками строк и столбцов.";

        /// <inheritdoc />
        public string[] Requirements => new[]
        {
            "Использовать вложенные циклы for",
            "Выровнять столбцы",
            "Заголовки строк/столбцов — приветствуются"
        };

        /// <inheritdoc />
        public void Run()
        {
            const int size = 10;

            // Заголовок столбцов
            Console.Write("    ");
            for (int col = 1; col <= size; col++)
            {
                Console.Write($"{col,5}");
            }
            Console.WriteLine();
            Console.WriteLine(new string('-', 4 + size * 5));

            // Строки таблицы
            for (int row = 1; row <= size; row++)
            {
                Console.Write($"{row,3}|");
                for (int col = 1; col <= size; col++)
                {
                    Console.Write($"{row * col,5}");
                }
                Console.WriteLine();
            }
        }
    }
}