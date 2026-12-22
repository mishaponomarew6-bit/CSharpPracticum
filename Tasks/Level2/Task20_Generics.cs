using System;
using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level2
{
    /// <summary>
    /// Задание 20. Обобщённые методы Swap и Max.
    /// </summary>
    public class Task20_Generics : ITask
    {
        /// <inheritdoc />
        public string Title => "Обобщения: Swap<T>, Max<T> с IComparable<T>";

        /// <inheritdoc />
        public string Description =>
            "Написать обобщённые методы Swap<T> и Max<T> с ограничением IComparable<T> " +
            "и продемонстрировать их на int, string, double.";

        /// <inheritdoc />
        public string[] Requirements => new[]
        {
            "Swap<T>(ref T a, ref T b) — меняет значения местами (без ограничений)",
            "Max<T>(T a, T b) where T : IComparable<T> — возвращает большее",
            "Продемонстрировать на int, string, double"
        };

        /// <inheritdoc />
        public void Run()
        {
            // --- Swap на int ---
            int x = 1, y = 2;
            Console.WriteLine($"До Swap: x={x}, y={y}");
            Swap(ref x, ref y);
            Console.WriteLine($"После Swap: x={x}, y={y}");
            Console.WriteLine();

            // --- Swap на string ---
            string s1 = "alpha", s2 = "beta";
            Console.WriteLine($"До Swap: s1={s1}, s2={s2}");
            Swap(ref s1, ref s2);
            Console.WriteLine($"После Swap: s1={s1}, s2={s2}");
            Console.WriteLine();

            // --- Max на int ---
            Console.WriteLine($"Max(10, 25) = {Max(10, 25)}");

            // --- Max на string ---
            Console.WriteLine($"Max(\"apple\", \"banana\") = {Max("apple", "banana")}");

            // --- Max на double ---
            Console.WriteLine($"Max(3.14, 2.71) = {Max(3.14, 2.71)}");
        }

        /// <summary>
        /// Меняет значения двух переменных местами.
        /// </summary>
        public static void Swap<T>(ref T a, ref T b)
        {
            (a, b) = (b, a);
        }

        /// <summary>
        /// Возвращает большее из двух значений.
        /// </summary>
        public static T Max<T>(T a, T b) where T : IComparable<T>
        {
            return a.CompareTo(b) >= 0 ? a : b;
        }
    }
}