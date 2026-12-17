using System;
using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level1
{
    /// <summary>
    /// Задание 11. Сумма элементов главной диагонали матрицы N×N.
    /// </summary>
    public class Task11_MatrixDiagonal : ITask
    {
        /// <inheritdoc />
        public string Title => "Диагональ матрицы N×N";

        /// <inheritdoc />
        public string Description =>
            "Найти сумму элементов главной диагонали матрицы N×N. " +
            "Размер N вводится пользователем (минимум 2), матрица заполняется случайными числами.";

        /// <inheritdoc />
        public string[] Requirements => new[]
        {
            "Размер N вводится пользователем (минимум 2)",
            "Матрица заполняется случайными числами",
            "Сумма считается без LINQ, в одном цикле for",
            "Вывести саму матрицу и сумму"
        };

        /// <inheritdoc />
        public void Run()
        {
            Console.Write("Введите размер матрицы N (минимум 2): ");
            string? input = Console.ReadLine();

            if (!int.TryParse(input, out int n) || n < 2)
            {
                Console.WriteLine("Ошибка: N должно быть целым числом не меньше 2.");
                return;
            }

            var random = new Random();
            int[,] matrix = new int[n, n];

            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n; j++)
                {
                    matrix[i, j] = random.Next(1, 100);
                }
            }

            Console.WriteLine();
            Console.WriteLine($"Матрица {n}×{n}:");
            PrintMatrix(matrix, n);

            int diagonalSum = SumMainDiagonal(matrix, n);
            Console.WriteLine();
            Console.WriteLine($"Сумма элементов главной диагонали: {diagonalSum}");
        }

        /// <summary>
        /// Выводит матрицу в консоль.
        /// </summary>
        private static void PrintMatrix(int[,] matrix, int n)
        {
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n; j++)
                {
                    Console.Write($"{matrix[i, j],4}");
                }
                Console.WriteLine();
            }
        }

        /// <summary>
        /// Считает сумму элементов главной диагонали (i == j) в одном цикле for.
        /// </summary>
        private static int SumMainDiagonal(int[,] matrix, int n)
        {
            int sum = 0;
            for (int i = 0; i < n; i++)
            {
                sum += matrix[i, i];
            }
            return sum;
        }
    }
}