using System;
using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level2
{
    /// <summary>
    /// Задание 29. Паттерн «Фабрика» для уведомлений.
    /// </summary>
    public class Task29_NotificationFactory : ITask
    {
        /// <inheritdoc />
        public string Title => "Паттерн «Фабрика» (уведомления)";

        /// <inheritdoc />
        public string Description =>
            "Реализовать фабрику уведомлений: интерфейс INotification, " +
            "реализации Email/Sms/Push и фабрику NotificationFactory.Create(type).";

        /// <inheritdoc />
        public string[] Requirements => new[]
        {
            "Интерфейс INotification с методом Send(string message)",
            "Реализации: EmailNotification, SmsNotification, PushNotification",
            "NotificationFactory.Create(NotificationType type) — возвращает нужную реализацию",
            "enum NotificationType { Email, Sms, Push }",
            "Продемонстрировать создание и отправку через фабрику"
        };

        /// <inheritdoc />
        public void Run()
        {
            foreach (NotificationType type in Enum.GetValues(typeof(NotificationType)))
            {
                INotification notification = NotificationFactory.Create(type);
                notification.Send($"Тестовое сообщение через {type}");
                Console.WriteLine();
            }

            // Демонстрация обработки неизвестного типа
            try
            {
                NotificationFactory.Create((NotificationType)999);
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Ожидаемая ошибка: {ex.Message}");
            }
        }
    }

    /// <summary>Тип уведомления.</summary>
    public enum NotificationType
    {
        /// <summary>Электронная почта.</summary>
        Email,

        /// <summary>SMS.</summary>
        Sms,

        /// <summary>Push-уведомление.</summary>
        Push
    }

    /// <summary>Интерфейс уведомления.</summary>
    public interface INotification
    {
        /// <summary>Отправить сообщение.</summary>
        void Send(string message);
    }

    /// <summary>Уведомление по электронной почте.</summary>
    public class EmailNotification : INotification
    {
        /// <inheritdoc />
        public void Send(string message) => Console.WriteLine($"[Email] {message}");
    }

    /// <summary>SMS-уведомление.</summary>
    public class SmsNotification : INotification
    {
        /// <inheritdoc />
        public void Send(string message) => Console.WriteLine($"[SMS] {message}");
    }

    /// <summary>Push-уведомление.</summary>
    public class PushNotification : INotification
    {
        /// <inheritdoc />
        public void Send(string message) => Console.WriteLine($"[Push] {message}");
    }

    /// <summary>Фабрика уведомлений.</summary>
    public static class NotificationFactory
    {
        /// <summary>
        /// Создаёт уведомление нужного типа.
        /// </summary>
        /// <param name="type">Тип уведомления.</param>
        /// <returns>Экземпляр <see cref="INotification"/>.</returns>
        /// <exception cref="ArgumentException">Если тип неизвестен.</exception>
        public static INotification Create(NotificationType type)
        {
            return type switch
            {
                NotificationType.Email => new EmailNotification(),
                NotificationType.Sms => new SmsNotification(),
                NotificationType.Push => new PushNotification(),
                _ => throw new ArgumentException($"Неизвестный тип уведомления: {type}", nameof(type))
            };
        }
    }
}