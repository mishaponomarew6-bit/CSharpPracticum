using System;
using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level2
{
    /// <summary>
    /// Задание 26. Калькулятор скидок через паттерн «Стратегия».
    /// </summary>
    public class Task26_DiscountStrategy : ITask
    {
        /// <inheritdoc />
        public string Title => "Паттерн «Стратегия» (скидки)";

        /// <inheritdoc />
        public string Description =>
            "Реализовать калькулятор скидок через паттерн «Стратегия»: " +
            "интерфейс IDiscountStrategy и три реализации — без скидки, VIP 10%, промо 20%.";

        /// <inheritdoc />
        public string[] Requirements => new[]
        {
            "Интерфейс IDiscountStrategy с методом Apply(decimal price)",
            "Реализации: NoDiscount, VipDiscount (10%), PromoDiscount (20%)",
            "Класс PriceCalculator, принимающий стратегию в конструкторе",
            "Продемонстрировать расчёт цены с каждой стратегией"
        };

        /// <inheritdoc />
        public void Run()
        {
            decimal basePrice = 1000m;

            var strategies = new (string Name, IDiscountStrategy Strategy)[]
            {
                ("Без скидки", new NoDiscount()),
                ("VIP 10%",    new VipDiscount()),
                ("Промо 20%",  new PromoDiscount())
            };

            Console.WriteLine($"Базовая цена: {basePrice:F2}");
            Console.WriteLine();

            foreach (var (name, strategy) in strategies)
            {
                var calculator = new PriceCalculator(strategy);
                decimal finalPrice = calculator.Calculate(basePrice);
                Console.WriteLine($"{name,-15} → итог: {finalPrice:F2}");
            }
        }
    }

    /// <summary>
    /// Стратегия расчёта скидки.
    /// </summary>
    public interface IDiscountStrategy
    {
        /// <summary>Применяет скидку к цене и возвращает итоговую стоимость.</summary>
        decimal Apply(decimal price);
    }

    /// <summary>Стратегия без скидки.</summary>
    public class NoDiscount : IDiscountStrategy
    {
        /// <inheritdoc />
        public decimal Apply(decimal price) => price;
    }

    /// <summary>VIP-скидка 10%.</summary>
    public class VipDiscount : IDiscountStrategy
    {
        /// <inheritdoc />
        public decimal Apply(decimal price) => price * 0.9m;
    }

    /// <summary>Промо-скидка 20%.</summary>
    public class PromoDiscount : IDiscountStrategy
    {
        /// <inheritdoc />
        public decimal Apply(decimal price) => price * 0.8m;
    }

    /// <summary>
    /// Калькулятор цены, использующий выбранную стратегию скидки.
    /// </summary>
    public class PriceCalculator
    {
        private readonly IDiscountStrategy _strategy;

        /// <summary>Создаёт калькулятор с заданной стратегией.</summary>
        public PriceCalculator(IDiscountStrategy strategy)
        {
            _strategy = strategy ?? throw new ArgumentNullException(nameof(strategy));
        }

        /// <summary>Считает итоговую цену с учётом стратегии.</summary>
        public decimal Calculate(decimal price) => _strategy.Apply(price);
    }
}