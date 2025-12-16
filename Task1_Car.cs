using System;

namespace PracticeTasks
{
    class Car
    {
        public string Brand { get; }
        public string Model { get; }
        public int Year { get; }

        public Car(string brand, string model, int year)
        {
            Brand = brand;
            Model = model;
            Year = year;
        }

        public void ShowInfo()
        {
            Console.WriteLine($"Марка: {Brand}, Модель: {Model}, Год: {Year}");
        }
    }

    class Program
    {
        static void Main()
        {
            var car = new Car("Toyota", "Camry", 2020);
            car.ShowInfo();
        }
    }
}
