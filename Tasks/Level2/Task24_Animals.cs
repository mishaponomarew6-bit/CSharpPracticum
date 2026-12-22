using System;
using System.Collections.Generic;
using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level2
{
    /// <summary>
    /// Задание 24. Иерархия животных и демонстрация полиморфизма.
    /// </summary>
    public class Task24_Animals : ITask
    {
        /// <inheritdoc />
        public string Title => "ООП: Animal → Dog/Cat/Bird";

        /// <inheritdoc />
        public string Description =>
            "Построить иерархию животных: абстрактный класс Animal и наследники " +
            "Dog, Cat, Bird. Продемонстрировать полиморфизм через List<Animal>.";

        /// <inheritdoc />
        public string[] Requirements => new[]
        {
            "Абстрактный класс Animal: свойство Name, абстрактный MakeSound(), переопределённый ToString()",
            "Классы Dog, Cat, Bird — наследники, реализуют MakeSound()",
            "Bird дополнительно имеет метод Fly()",
            "Продемонстрировать полиморфизм: List<Animal> с разными животными, вызов MakeSound() в цикле"
        };

        /// <inheritdoc />
        public void Run()
        {
            var animals = new List<Animal>
            {
                new Dog("Рекс"),
                new Cat("Мурка"),
                new Bird("Кеша"),
                new Dog("Шарик"),
                new Cat("Барсик")
            };

            Console.WriteLine("=== Полиморфный вызов MakeSound() ===");
            foreach (Animal animal in animals)
            {
                Console.WriteLine($"{animal} говорит: {animal.MakeSound()}");
            }

            Console.WriteLine();
            Console.WriteLine("=== Bird.Fly() ===");
            foreach (Animal animal in animals)
            {
                if (animal is Bird bird)
                {
                    Console.WriteLine($"{bird.Name}: {bird.Fly()}");
                }
            }
        }
    }

    /// <summary>
    /// Абстрактный базовый класс животного.
    /// </summary>
    public abstract class Animal
    {
        /// <summary>
        /// Имя животного.
        /// </summary>
        public string Name { get; }

        /// <summary>
        /// Конструктор с именем.
        /// </summary>
        protected Animal(string name)
        {
            Name = name;
        }

        /// <summary>
        /// Издать звук. Реализуется в наследниках.
        /// </summary>
        public abstract string MakeSound();

        /// <summary>
        /// Строковое представление животного.
        /// </summary>
        public override string ToString() => $"{GetType().Name} по имени {Name}";
    }

    /// <summary>
    /// Собака.
    /// </summary>
    public class Dog : Animal
    {
        /// <summary>
        /// Конструктор собаки.
        /// </summary>
        public Dog(string name) : base(name) { }

        /// <inheritdoc />
        public override string MakeSound() => "Гав-гав!";
    }

    /// <summary>
    /// Кошка.
    /// </summary>
    public class Cat : Animal
    {
        /// <summary>
        /// Конструктор кошки.
        /// </summary>
        public Cat(string name) : base(name) { }

        /// <inheritdoc />
        public override string MakeSound() => "Мяу!";
    }

    /// <summary>
    /// Птица.
    /// </summary>
    public class Bird : Animal
    {
        /// <summary>
        /// Конструктор птицы.
        /// </summary>
        public Bird(string name) : base(name) { }

        /// <inheritdoc />
        public override string MakeSound() => "Чирик-чирик!";

        /// <summary>
        /// Полёт птицы.
        /// </summary>
        public string Fly() => "Лечу над облаками!";
    }
}
