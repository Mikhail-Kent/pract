using System;
using System.Collections.Generic;

namespace PracticeTasks
{
    class Product
    {
        public string Name { get; }
        public decimal Price { get; }
        public int Quantity { get; }

        public Product(string name, decimal price, int quantity)
        {
            Name = name;
            Price = price;
            Quantity = quantity;
        }

        public decimal GetTotalCost() => Price * Quantity;

        public void ShowInfo()
        {
            Console.WriteLine($"Товар: {Name}, Цена: {Price:C}, Кол-во: {Quantity}, Стоимость: {GetTotalCost():C}");
        }
    }

    class Program
    {
        static void Main()
        {
            var products = new List<Product>
            {
                new Product("Хлеб", 1.20m, 3),
                new Product("Молоко", 0.99m, 2),
                new Product("Яблоки", 2.50m, 5)
            };

            decimal total = 0m;
            foreach (var p in products)
            {
                p.ShowInfo();
                total += p.GetTotalCost();
            }

            Console.WriteLine($"Общая стоимость: {total:C}");
        }
    }
}
