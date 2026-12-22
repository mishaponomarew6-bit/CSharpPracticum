using System;
using System.Collections.Generic;
using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level2
{
    /// <summary>
    /// Задание 28. Переопределение Equals и GetHashCode для класса Point.
    /// </summary>
    public class Task28_Point : ITask
    {
        /// <inheritdoc />
        public string Title => "Equals / GetHashCode для Point";

        /// <inheritdoc />
        public string Description =>
            "Переопределить Equals и GetHashCode для класса Point(x, y), " +
            "реализовать IEquatable<Point> и проверить работу в HashSet<Point>.";

        /// <inheritdoc />
        public string[] Requirements => new[]
        {
            "Переопределить Equals(object) и GetHashCode()",
            "Реализовать IEquatable<Point>",
            "Проверить: две точки с одинаковыми координатами равны",
            "Проверить в HashSet<Point>: добавление дубликата не увеличивает Count"
        };

        /// <inheritdoc />
        public void Run()
        {
            var p1 = new Point(1, 2);
            var p2 = new Point(1, 2);
            var p3 = new Point(3, 4);

            Console.WriteLine($"p1 = {p1}, p2 = {p2}, p3 = {p3}");
            Console.WriteLine($"p1.Equals(p2) = {p1.Equals(p2)}");
            Console.WriteLine($"p1.Equals(p3) = {p1.Equals(p3)}");
            Console.WriteLine($"p1 == p2      = {p1 == p2}");
            Console.WriteLine($"p1 == p3      = {p1 == p3}");
            Console.WriteLine($"p1.GetHashCode() == p2.GetHashCode(): {p1.GetHashCode() == p2.GetHashCode()}");

            var set = new HashSet<Point> { p1, p2, p3 };
            Console.WriteLine($"HashSet Count после добавления p1, p2, p3: {set.Count}");
            Console.WriteLine("Ожидается 2 (дубликат p2 не добавлен).");
        }
    }

    /// <summary>
    /// Точка на плоскости.
    /// </summary>
    public class Point : IEquatable<Point>
    {
        /// <summary>Координата X.</summary>
        public int X { get; }

        /// <summary>Координата Y.</summary>
        public int Y { get; }

        /// <summary>Создаёт точку с заданными координатами.</summary>
        public Point(int x, int y)
        {
            X = x;
            Y = y;
        }

        /// <inheritdoc />
        public bool Equals(Point? other)
        {
            if (other is null) return false;
            if (ReferenceEquals(this, other)) return true;
            return X == other.X && Y == other.Y;
        }

        /// <inheritdoc />
        public override bool Equals(object? obj) => Equals(obj as Point);

        /// <inheritdoc />
        public override int GetHashCode() => HashCode.Combine(X, Y);

        /// <summary>Оператор равенства.</summary>
        public static bool operator ==(Point? a, Point? b)
        {
            if (ReferenceEquals(a, b)) return true;
            if (a is null || b is null) return false;
            return a.Equals(b);
        }

        /// <summary>Оператор неравенства.</summary>
        public static bool operator !=(Point? a, Point? b) => !(a == b);

        /// <inheritdoc />
        public override string ToString() => $"Point({X}, {Y})";
    }
}