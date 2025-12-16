using System;
using System.Linq;

namespace PracticeTasks
{
    abstract class Shape
    {
        public abstract double GetArea();
    }

    class Circle : Shape
    {
        public double Radius { get; }
        public Circle(double radius) => Radius = radius;
        public override double GetArea() => Math.PI * Radius * Radius;
    }

    class Rectangle : Shape
    {
        public double Width { get; }
        public double Height { get; }
        public Rectangle(double width, double height)
        {
            Width = width; Height = height;
        }
        public override double GetArea() => Width * Height;
    }

    class Program
    {
        static void Main()
        {
            Shape[] shapes = { new Circle(2.5), new Rectangle(3, 4), new Circle(1.2), new Rectangle(5,2) };
            foreach (var s in shapes) Console.WriteLine($"Фигура: {s.GetType().Name}, Площадь: {s.GetArea():F2}");

            var max = shapes.OrderByDescending(s => s.GetArea()).First();
            Console.WriteLine($"Самая большая фигура: {max.GetType().Name}, Площадь: {max.GetArea():F2}");
        }
    }
}
