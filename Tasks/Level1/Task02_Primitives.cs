using System;
using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level1
{
    /// <summary>
    /// Задание 2. Демонстрация переменных примитивных типов.
    /// </summary>
    public class Task02_Primitives : ITask
    {
        /// <inheritdoc />
        public string Title => "Переменные примитивных типов";

        /// <inheritdoc />
        public string Description =>
            "Объявить переменные всех примитивных типов и вывести их значения и типы.";

        /// <inheritdoc />
        public string[] Requirements => new[]
        {
            "Объявить минимум: int, long, double, float, decimal, bool, char, string",
            "Для каждой переменной вывести значение и GetType().Name",
            "decimal — с суффиксом m, float — с f"
        };

        /// <inheritdoc />
        public void Run()
        {
            int intVar = 42;
            long longVar = 9_000_000_000L;
            double doubleVar = 3.14159;
            float floatVar = 2.71828f;
            decimal decimalVar = 12345.6789m;
            bool boolVar = true;
            char charVar = 'A';
            string stringVar = "Привет, C#!";

            Print(intVar);
            Print(longVar);
            Print(doubleVar);
            Print(floatVar);
            Print(decimalVar);
            Print(boolVar);
            Print(charVar);
            Print(stringVar);
        }

        /// <summary>
        /// Выводит имя переменной, значение и тип.
        /// </summary>
        private static void Print<T>(T value)
        {
            if (value is null)
            {
                Console.WriteLine("(null) (null)");
                return;
            }
            Console.WriteLine($"{GetName(value)} = {value} ({value.GetType().Name})");
        }

        /// <summary>
        /// Возвращает осмысленное имя для переменной (упрощённый вариант).
        /// </summary>
        private static string GetName<T>(T value) => typeof(T).Name.ToLower() + "Var";
    }
}