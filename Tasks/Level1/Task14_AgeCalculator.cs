using System;
using System.Globalization;
using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level1
{
    /// <summary>
    /// Задание 14. Вычисление точного возраста по дате рождения.
    /// </summary>
    public class Task14_AgeCalculator : ITask
    {
        /// <inheritdoc />
        public string Title => "Возраст по дате рождения";

        /// <inheritdoc />
        public string Description =>
            "По введённой дате рождения вычислить точный возраст в годах, месяцах и днях, " +
            "учитывая, что день рождения в текущем году мог ещё не наступить.";

        /// <inheritdoc />
        public string[] Requirements => new[]
        {
            "Ввод даты через DateTime.TryParse (или TryParseExact)",
            "Учесть, что день рождения в этом году мог ещё не наступить",
            "Вывести «X лет, Y месяцев, Z дней»",
            "Некорректная дата — сообщение об ошибке, не падать"
        };

        /// <inheritdoc />
        public void Run()
        {
            Console.Write("Введите дату рождения (дд.мм.гггг): ");
            string? input = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(input))
            {
                Console.WriteLine("Ошибка: дата не введена.");
                return;
            }

            // Пробуем распарсить дату в формате дд.мм.гггг
            DateTime birthDate;
            bool parsed = DateTime.TryParseExact(
                input,
                "dd.MM.yyyy",
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out birthDate);

            if (!parsed)
            {
                // На всякий случай пробуем общий парсер
                parsed = DateTime.TryParse(input, out birthDate);
            }

            if (!parsed)
            {
                Console.WriteLine("Ошибка: некорректная дата. Ожидается формат дд.мм.гггг.");
                return;
            }

            DateTime today = DateTime.Today;

            if (birthDate > today)
            {
                Console.WriteLine("Ошибка: дата рождения не может быть в будущем.");
                return;
            }

            if (birthDate.Year < 1900)
            {
                Console.WriteLine("Ошибка: год рождения слишком старый.");
                return;
            }

            (int years, int months, int days) = CalculateAge(birthDate, today);

            Console.WriteLine($"Дата рождения: {birthDate:dd.MM.yyyy}");
            Console.WriteLine($"Сегодня:       {today:dd.MM.yyyy}");
            Console.WriteLine($"Возраст: {years} лет, {months} месяцев, {days} дней");
        }

        /// <summary>
        /// Вычисляет точный возраст между датой рождения и текущей датой.
        /// </summary>
        private static (int Years, int Months, int Days) CalculateAge(DateTime birthDate, DateTime today)
        {
            int years = today.Year - birthDate.Year;
            int months = today.Month - birthDate.Month;
            int days = today.Day - birthDate.Day;

            // Если день текущего месяца ещё не наступил — занимаем месяц
            if (days < 0)
            {
                months--;
                // Количество дней в предыдущем месяце относительно today
                DateTime previousMonth = today.AddMonths(-1);
                days += DateTime.DaysInMonth(previousMonth.Year, previousMonth.Month);
            }

            // Если месяц не наступил — занимаем год
            if (months < 0)
            {
                years--;
                months += 12;
            }

            return (years, months, days);
        }
    }
}