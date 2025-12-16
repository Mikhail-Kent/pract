using System;

namespace PracticeTasks
{
    class Book
    {
        public string Title { get; }
        public string Author { get; }
        public int Pages { get; }

        public Book(string title, string author, int pages)
        {
            Title = title;
            Author = author;
            Pages = pages;
        }

        public void ShowInfo()
        {
            Console.WriteLine($"Название: {Title}, Автор: {Author}, Страниц: {Pages}");
        }
    }

    class Program
    {
        static void Main()
        {
            var b1 = new Book("Преступление и наказание", "Ф.М. Достоевский", 671);
            var b2 = new Book("Мастер и Маргарита", "М.А. Булгаков", 480);
            var b3 = new Book("Война и мир", "Л.Н. Толстой", 1225);

            b1.ShowInfo();
            b2.ShowInfo();
            b3.ShowInfo();
        }
    }
}
