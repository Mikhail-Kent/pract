using System;

namespace PracticeTasks
{
    class Calculator
    {
        public int Add(int a, int b) => a + b;
        public int Subtract(int a, int b) => a - b;
        public int Multiply(int a, int b) => a * b;
        public double Divide(int a, int b)
        {
            if (b == 0)
            {
                Console.WriteLine("Ошибка: деление на 0");
                return double.NaN;
            }
            return (double)a / b;
        }
    }

    class Program
    {
        static void Main()
        {
            var calc = new Calculator();
            Console.WriteLine("2 + 3 = " + calc.Add(2, 3));
            Console.WriteLine("10 - 4 = " + calc.Subtract(10, 4));
            Console.WriteLine("6 * 7 = " + calc.Multiply(6, 7));
            Console.WriteLine("8 / 2 = " + calc.Divide(8, 2));
            Console.WriteLine("8 / 0 = " + calc.Divide(8, 0));
        }
    }
}
