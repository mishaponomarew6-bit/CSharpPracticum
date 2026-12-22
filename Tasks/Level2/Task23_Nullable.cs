using System;
using System.Collections.Generic;
using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level2
{
    /// <summary>
    /// Задание 23. Демонстрация работы с nullable-типами и операторами ?? и ?.
    /// </summary>
    public class Task23_Nullable : ITask
    {
        /// <inheritdoc />
        public string Title => "Nullable-типы, ??, ?.";

        /// <inheritdoc />
        public string Description =>
            "Продемонстрировать работу с nullable-типами: возврат int?, " +
            "оператор ?? для значения по умолчанию, оператор ?. для безопасного доступа, " +
            "HasValue/Value с проверкой.";

        /// <inheritdoc />
        public string[] Requirements => new[]
        {
            "Метод int? FindValue(string key) — возвращает null, если ключа нет",
            "Использовать ?? для значения по умолчанию",
            "Использовать ?. для безопасного доступа к свойству объекта",
            "Использовать HasValue / Value с проверкой",
            "Продемонстрировать на найденном и ненайденном ключе"
        };

        /// <inheritdoc />
        public void Run()
        {
            // Словарь с данными
            var data = new Dictionary<string, int>
            {
                ["apple"] = 10,
                ["banana"] = 20
            };

            // 1. Найденный ключ
            int? found = FindValue(data, "apple");
            Console.WriteLine($"[1] FindValue(\"apple\") = {found}");

            // 2. Ненайденный ключ
            int? notFound = FindValue(data, "cherry");
            Console.WriteLine($"[2] FindValue(\"cherry\") = {(notFound.HasValue ? notFound.Value.ToString() : "null")}");

            // 3. Оператор ?? — значение по умолчанию
            int defaultValue = 99;
            Console.WriteLine($"[3] ?? для \"apple\":    {found ?? defaultValue}");
            Console.WriteLine($"[3] ?? для \"cherry\":   {notFound ?? defaultValue}");

            // 4. HasValue / Value с проверкой
            if (notFound.HasValue)
            {
                Console.WriteLine($"[4] HasValue = true, Value = {notFound.Value}");
            }
            else
            {
                Console.WriteLine("[4] HasValue = false, значение отсутствует");
            }

            // 5. Оператор ?. — безопасный доступ к объекту, который может быть null
            Person? person = null;
            Console.WriteLine($"[5] person?.Name = {person?.Name ?? "(объект null)"}");

            person = new Person { Name = "Алиса" };
            Console.WriteLine($"[5] person?.Name = {person?.Name ?? "(объект null)"}");

            // 6. Дополнительно: цепочка ?. с методом
            Console.WriteLine($"[6] person?.GetGreeting() = {person?.GetGreeting() ?? "(null)"}");
            person = null;
            Console.WriteLine($"[6] person?.GetGreeting() = {person?.GetGreeting() ?? "(null)"}");
        }

        /// <summary>
        /// Возвращает значение по ключу или null, если ключа нет.
        /// </summary>
        private static int? FindValue(Dictionary<string, int> data, string key)
        {
            return data.TryGetValue(key, out int value) ? value : (int?)null;
        }

        /// <summary>
        /// Класс для демонстрации оператора ?.
        /// </summary>
        private class Person
        {
            public string? Name { get; set; }

            public string GetGreeting() => $"Привет, {Name}!";
        }
    }
}