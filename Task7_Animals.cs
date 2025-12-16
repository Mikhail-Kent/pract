using System;

namespace PracticeTasks
{
    class Animal
    {
        public string Name { get; }

        public Animal(string name)
        {
            Name = name;
        }

        public virtual void MakeSound()
        {
            Console.WriteLine("...звук животного...");
        }
    }

    class Dog : Animal
    {
        public Dog(string name) : base(name) { }
        public override void MakeSound() => Console.WriteLine("Гав-гав");
    }

    class Cat : Animal
    {
        public Cat(string name) : base(name) { }
        public override void MakeSound() => Console.WriteLine("Мяу-мяу");
    }

    class Cow : Animal
    {
        public Cow(string name) : base(name) { }
        public override void MakeSound() => Console.WriteLine("Мууу");
    }

    class Program
    {
        static void Main()
        {
            Animal[] animals = { new Dog("Бобик"), new Cat("Мурзик"), new Cow("Бурёнка") };
            foreach (var a in animals)
            {
                Console.Write(a.GetType().Name + " звук: ");
                a.MakeSound();
            }
        }
    }
}
