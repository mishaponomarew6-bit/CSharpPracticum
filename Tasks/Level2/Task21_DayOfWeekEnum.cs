using System;
using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level2
{
    /// <summary>
    /// Задание 21. Перечисление дней недели и определение типа дня.
    /// </summary>
    public class Task21_DayOfWeekEnum : ITask
    {
        /// <inheritdoc />
        public string Title => "enum дни недели";

        /// <inheritdoc />
        public string Description =>
            "Описать дни недели через enum, определить, является ли день выходным, " +
            "и вернуть русское название дня.";

        /// <inheritdoc />
        public string[] Requirements => new[]
        {
            "enum DayOfWeek { Monday, ..., Sunday }",
            "IsWeekend(DayOfWeek day) — true для субботы и воскресенья",
            "GetRussianName(DayOfWeek day) — возвращает название на русском",
            "Продемонстрировать на всех 7 днях"
        };

        /// <inheritdoc />
        public void Run()
        {
            // Перебираем все значения enum
            foreach (DayOfWeek day in Enum.GetValues(typeof(DayOfWeek)))
            {
                string russianName = GetRussianName(day);
                bool weekend = IsWeekend(day);

                Console.WriteLine(
                    $"{day,-10} | {russianName,-12} | " +
                    $"{(weekend ? "выходной" : "рабочий день")}");
            }
        }

        /// <summary>
        /// Определяет, является ли день выходным (суббота или воскресенье).
        /// </summary>
        private static bool IsWeekend(DayOfWeek day)
        {
            return day == DayOfWeek.Saturday || day == DayOfWeek.Sunday;
        }

        /// <summary>
        /// Возвращает русское название дня недели.
        /// </summary>
        private static string GetRussianName(DayOfWeek day)
        {
            return day switch
            {
                DayOfWeek.Monday => "Понедельник",
                DayOfWeek.Tuesday => "Вторник",
                DayOfWeek.Wednesday => "Среда",
                DayOfWeek.Thursday => "Четверг",
                DayOfWeek.Friday => "Пятница",
                DayOfWeek.Saturday => "Суббота",
                DayOfWeek.Sunday => "Воскресенье",
                _ => "Неизвестный день"
            };
        }
    }

    /// <summary>
    /// Дни недели.
    /// </summary>
    public enum DayOfWeek
    {
        Monday,
        Tuesday,
        Wednesday,
        Thursday,
        Friday,
        Saturday,
        Sunday
    }
}