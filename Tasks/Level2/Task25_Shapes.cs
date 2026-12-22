using System;
using System.Collections.Generic;
using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level2
{
    /// <summary>
    /// Задание 25. Интерфейс IShape и сортировка фигур по площади.
    /// </summary>
    public class Task25_Shapes : ITask
    {
        /// <inheritdoc />
        public string Title => "Интерфейс IShape + сортировка фигур";

        /// <inheritdoc />
        public string Description =>
            "Реализовать интерфейс IShape с методами Area и Perimeter, " +
            "классы Circle, Rectangle, Triangle и отсортировать список фигур по площади.";

        /// <inheritdoc />
        public string[] Requirements => new[]
        {
            "IShape с методами Area() и Perimeter()",
            "Классы Circle, Rectangle, Triangle — реализуют IShape",
            "Создать List<IShape> из 5+ фигур",
            "Отсортировать по площади (List.Sort с лямбдой или OrderBy)",
            "Вывести фигуры с площадями до и после сортировки"
        };

        /// <inheritdoc />
        public void Run()
        {
            var shapes = new List<IShape>
            {
                new Circle(5),
                new Rectangle(4, 6),
                new Triangle(3, 4, 5),
                new Circle(2),
                new Rectangle(10, 2)
            };

            Console.WriteLine("=== До сортировки ===");
            PrintShapes(shapes);

            // Сортировка по возрастанию площади через List.Sort с лямбдой
            shapes.Sort((a, b) => a.Area().CompareTo(b.Area()));

            Console.WriteLine();
            Console.WriteLine("=== После сортировки (по возрастанию площади) ===");
            PrintShapes(shapes);
        }

        /// <summary>
        /// Выводит фигуры с их площадью и периметром.
        /// </summary>
        private static void PrintShapes(IEnumerable<IShape> shapes)
        {
            foreach (IShape shape in shapes)
            {
                Console.WriteLine(
                    $"{shape.GetType().Name,-10} " +
                    $"Area = {shape.Area(),8:F2}  " +
                    $"Perimeter = {shape.Perimeter(),8:F2}");
            }
        }
    }

    /// <summary>
    /// Интерфейс геометрической фигуры.
    /// </summary>
    public interface IShape
    {
        /// <summary>Площадь фигуры.</summary>
        double Area();

        /// <summary>Периметр фигуры.</summary>
        double Perimeter();
    }

    /// <summary>
    /// Круг.
    /// </summary>
    public class Circle : IShape
    {
        /// <summary>Радиус круга.</summary>
        public double Radius { get; }

        /// <summary>Создаёт круг с заданным радиусом.</summary>
        public Circle(double radius)
        {
            if (radius <= 0) throw new ArgumentOutOfRangeException(nameof(radius));
            Radius = radius;
        }

        /// <inheritdoc />
        public double Area() => Math.PI * Radius * Radius;

        /// <inheritdoc />
        public double Perimeter() => 2 * Math.PI * Radius;
    }

    /// <summary>
    /// Прямоугольник.
    /// </summary>
    public class Rectangle : IShape
    {
        /// <summary>Ширина.</summary>
        public double Width { get; }

        /// <summary>Высота.</summary>
        public double Height { get; }

        /// <summary>Создаёт прямоугольник с заданными сторонами.</summary>
        public Rectangle(double width, double height)
        {
            if (width <= 0) throw new ArgumentOutOfRangeException(nameof(width));
            if (height <= 0) throw new ArgumentOutOfRangeException(nameof(height));
            Width = width;
            Height = height;
        }

        /// <inheritdoc />
        public double Area() => Width * Height;

        /// <inheritdoc />
        public double Perimeter() => 2 * (Width + Height);
    }

    /// <summary>
    /// Треугольник (по трём сторонам).
    /// </summary>
    public class Triangle : IShape
    {
        /// <summary>Сторона a.</summary>
        public double A { get; }

        /// <summary>Сторона b.</summary>
        public double B { get; }

        /// <summary>Сторона c.</summary>
        public double C { get; }

        /// <summary>Создаёт треугольник с заданными сторонами.</summary>
        public Triangle(double a, double b, double c)
        {
            if (a <= 0 || b <= 0 || c <= 0)
                throw new ArgumentOutOfRangeException("Стороны должны быть положительными.");
            if (a + b <= c || a + c <= b || b + c <= a)
                throw new ArgumentException("Стороны не образуют треугольник.");
            A = a;
            B = b;
            C = c;
        }

        /// <inheritdoc />
        public double Area()
        {
            double p = Perimeter() / 2.0;
            return Math.Sqrt(p * (p - A) * (p - B) * (p - C));
        }

        /// <inheritdoc />
        public double Perimeter() => A + B + C;
    }
}