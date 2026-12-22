using System;
using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level2
{
    /// <summary>
    /// Задание 18. Сравнение TryParse и try/catch при разборе чисел.
    /// </summary>
    public class Task18_TryParseVsTryCatch : ITask
    {
        /// <inheritdoc />
        public string Title => "TryParse vs try/catch";

        /// <inheritdoc />
        public string Description =>
            "Сравнить два способа обработки некорректного ввода числа: " +
            "int.TryParse и int.Parse внутри try/catch.";

        /// <inheritdoc />
        public string[] Requirements => new[]
        {
            "Способ 1: int.TryParse — вернуть bool + значение через out",
            "Способ 2: int.Parse внутри try/catch — ловить FormatException",
            "Оба оформить отдельными методами",
            "Продемонстрировать на корректном и некорректном вводе"
        };

        /// <inheritdoc />
        public void Run()
        {
            string[] inputs = { "123", "abc", "-45", "3.14", "" };

            Console.WriteLine("Сравнение способов разбора целого числа:");
            Console.WriteLine(new string('-', 60));

            foreach (string input in inputs)
            {
                Console.WriteLine($"Ввод: \"{input}\"");

                bool ok1 = TryParseMethod(input, out int value1);
                Console.WriteLine($"  TryParse:   успех={ok1}, значение={(ok1 ? value1.ToString() : "—")}");

                bool ok2 = TryCatchMethod(input, out int value2);
                Console.WriteLine($"  try/catch:  успех={ok2}, значение={(ok2 ? value2.ToString() : "—")}");

                Console.WriteLine();
            }
        }

        /// <summary>
        /// Способ 1: разбор через <see cref="int.TryParse(string, out int)"/>.
        /// Не бросает исключений при некорректном вводе.
        /// </summary>
        private static bool TryParseMethod(string input, out int value)
        {
            return int.TryParse(input, out value);
        }

        /// <summary>
        /// Способ 2: разбор через <see cref="int.Parse(string)"/> внутри try/catch.
        /// Ловит <see cref="FormatException"/> и <see cref="OverflowException"/>.
        /// </summary>
        private static bool TryCatchMethod(string input, out int value)
        {
            try
            {
                value = int.Parse(input);
                return true;
            }
            catch (FormatException)
            {
                // Строка не является числом (например, "abc", "", "3.14")
                value = 0;
                return false;
            }
            catch (OverflowException)
            {
                // Число выходит за пределы int
                value = 0;
                return false;
            }
        }
    }
}
