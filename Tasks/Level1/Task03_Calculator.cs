using System;
using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level1
{
    /// <summary>
    /// Задание 3. Калькулятор с обработкой деления на ноль.
    /// </summary>
    public class Task03_Calculator : ITask
    {
        /// <inheritdoc />
        public string Title => "Калькулятор";

        /// <inheritdoc />
        public string Description =>
            "Принимает два числа и оператор (+, -, *, /), выводит результат. " +
            "Обработать деление на ноль.";

        /// <inheritdoc />
        public string[] Requirements => new[]
        {
            "Использовать switch для оператора",
            "Не допускать падения при делении на ноль",
            "Некорректный оператор — вывести «Неизвестная операция»",
            "Ввод чисел через double.TryParse"
        };

        /// <inheritdoc />
        public void Run()
        {
            double a = ReadNumber("Введите первое число: ");
            double b = ReadNumber("Введите второе число: ");

            Console.Write("Введите оператор (+, -, *, /): ");
            string? op = Console.ReadLine()?.Trim();

            double? result = Calculate(a, b, op, out string? error);

            if (error != null)
                Console.WriteLine($"Ошибка: {error}");
            else
                Console.WriteLine($"Результат: {a} {op} {b} = {result}");
        }

        /// <summary>
        /// Считывает число с консоли, пока пользователь не введёт корректное значение.
        /// </summary>
        private static double ReadNumber(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string? input = Console.ReadLine();

                if (double.TryParse(input, out double value))
                    return value;

                Console.WriteLine("Некорректное число, попробуйте снова.");
            }
        }

        /// <summary>
        /// Выполняет арифметическую операцию.
        /// Возвращает null и текст ошибки, если операция невозможна.
        /// </summary>
        public static double? Calculate(double a, double b, string? op, out string? error)
        {
            error = null;

            switch (op)
            {
                case "+":
                    return a + b;

                case "-":
                    return a - b;

                case "*":
                    return a * b;

                case "/":
                    if (b == 0)
                    {
                        error = "Деление на ноль невозможно.";
                        return null;
                    }
                    return a / b;

                default:
                    error = "Неизвестная операция.";
                    return null;
            }
        }
    }
}