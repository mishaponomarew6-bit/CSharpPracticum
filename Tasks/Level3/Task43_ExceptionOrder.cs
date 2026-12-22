using System;
using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level3
{
    /// <summary>
    /// Задание 43. Демонстрация порядка обработки исключений.
    /// </summary>
    public class Task43_ExceptionOrder : ITask
    {
        /// <inheritdoc />
        public string Title => "Множественные типы исключений, порядок catch";

        /// <inheritdoc />
        public string Description =>
            "Продемонстрировать порядок catch-блоков (от частного к общему) " +
            "для FormatException, DivideByZeroException и собственного CustomException.";

        /// <inheritdoc />
        public string[] Requirements => new[]
        {
            "Метод, который может бросить FormatException, DivideByZeroException или свой CustomException",
            "Несколько catch-блоков в правильном порядке (от частного к общему)",
            "Продемонстрировать все три сценария",
            "В конце — finally с выводом «завершено»",
            "Объяснить в комментарии, почему порядок catch важен"
        };

        /// <inheritdoc />
        public void Run()
        {
            RunScenario("format", () => ParseAndDivide("abc", "2"));
            RunScenario("divide", () => ParseAndDivide("10", "0"));
            RunScenario("custom", () => ParseAndDivide("-5", "2"));
            RunScenario("ok", () => ParseAndDivide("10", "2"));
        }

        private static void RunScenario(string name, Action action)
        {
            Console.WriteLine($"--- Сценарий: {name} ---");
            try
            {
                action();
            }
            // Порядок catch важен: компилятор выбирает ПЕРВЫЙ подходящий блок.
            // Если поставить catch(Exception) выше — он перехватит всё,
            // и специфичные блоки станут недостижимыми (ошибка компиляции).
            catch (FormatException ex)
            {
                Console.WriteLine($"Поймано FormatException: {ex.Message}");
            }
            catch (DivideByZeroException ex)
            {
                Console.WriteLine($"Поймано DivideByZeroException: {ex.Message}");
            }
            catch (CustomException ex)
            {
                Console.WriteLine($"Поймано CustomException: {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Поймано общее Exception: {ex.Message}");
            }
            finally
            {
                Console.WriteLine("завершено");
            }
            Console.WriteLine();
        }

        /// <summary>
        /// Парсит два числа и делит первое на второе.
        /// Бросает FormatException при некорректном вводе,
        /// DivideByZeroException при делении на ноль,
        /// CustomException при отрицательном первом числе.
        /// </summary>
        private static void ParseAndDivide(string a, string b)
        {
            int x = int.Parse(a);   // FormatException, если a — не число
            int y = int.Parse(b);

            if (x < 0)
                throw new CustomException("Первое число не может быть отрицательным.");

            int result = x / y;     // DivideByZeroException, если y == 0
            Console.WriteLine($"Результат: {x} / {y} = {result}");
        }
    }

    /// <summary>Собственное исключение для демонстрации.</summary>
    public class CustomException : Exception
    {
        /// <summary>Создаёт исключение с сообщением.</summary>
        public CustomException(string message) : base(message) { }
    }
}
