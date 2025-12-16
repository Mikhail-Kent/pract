using System;
using System.Linq;

namespace PracticeTasks
{
    class Student
    {
        public string Name { get; }
        public int Age { get; }
        public double[] Grades { get; }

        public Student(string name, int age, double[] grades)
        {
            Name = name;
            Age = age;
            Grades = grades ?? new double[0];
        }

        public double GetAverageGrade()
        {
            if (Grades.Length == 0) return 0.0;
            return Grades.Average();
        }

        public void ShowInfo()
        {
            Console.WriteLine($"Студент: {Name}, Возраст: {Age}, Средний балл: {GetAverageGrade():F2}");
        }
    }

    class Program
    {
        static void Main()
        {
            var students = new[]
            {
                new Student("Анна", 20, new double[]{4.5, 5.0, 4.0}),
                new Student("Иван", 22, new double[]{3.0, 3.5, 4.0}),
                new Student("Ольга", 19, new double[]{5.0, 5.0, 4.8})
            };

            foreach (var s in students) s.ShowInfo();

            var best = students.OrderByDescending(s => s.GetAverageGrade()).First();
            Console.WriteLine($"Лучший студент: {best.Name} со средним {best.GetAverageGrade():F2}");
        }
    }
}
