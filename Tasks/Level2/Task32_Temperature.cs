using System;
using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level2
{
    /// <summary>
    /// Задание 32. Класс Temperature с валидацией в set.
    /// </summary>
    public class Task32_Temperature : ITask
    {
        /// <inheritdoc />
        public string Title => "Свойства с валидацией (Temperature)";

        /// <inheritdoc />
        public string Description =>
            "Реализовать класс Temperature со свойством Celsius (валидация в set) " +
            "и вычисляемым свойством Fahrenheit.";

        /// <inheritdoc />
        public string[] Requirements => new[]
        {
            "Свойство Celsius с проверкой в set: не ниже −273.15",
            "При некорректном значении — бросать ArgumentOutOfRangeException",
            "Вычисляемое свойство Fahrenheit (только get)",
            "Продемонстрировать корректное и некорректное присваивание"
        };

        /// <inheritdoc />
        public void Run()
        {
            var t = new Temperature();
            t.Celsius = 25;
            Console.WriteLine($"Celsius = {t.Celsius}, Fahrenheit = {t.Fahrenheit:F2}");

            t.Celsius = -273.15;
            Console.WriteLine($"Celsius = {t.Celsius}, Fahrenheit = {t.Fahrenheit:F2}");

            try
            {
                t.Celsius = -300;
            }
            catch (ArgumentOutOfRangeException ex)
            {
                Console.WriteLine($"Ожидаемая ошибка: {ex.Message}");
            }

            Console.WriteLine($"После ошибки Celsius = {t.Celsius}");
        }
    }

    /// <summary>
    /// Температура с валидацией абсолютного нуля.
    /// </summary>
    public class Temperature
    {
        private double _celsius;

        /// <summary>
        /// Температура в градусах Цельсия. Не может быть ниже абсолютного нуля (−273.15).
        /// </summary>
        /// <exception cref="ArgumentOutOfRangeException">Если значение ниже −273.15.</exception>
        public double Celsius
        {
            get => _celsius;
            set
            {
                if (value < -273.15)
                    throw new ArgumentOutOfRangeException(nameof(value),
                        "Температура не может быть ниже абсолютного нуля (−273.15 °C).");
                _celsius = value;
            }
        }

        /// <summary>Температура в градусах Фаренгейта (только чтение).</summary>
        public double Fahrenheit => _celsius * 9.0 / 5.0 + 32.0;
    }
}