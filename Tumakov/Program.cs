using System;
namespace Tumakov
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Домашнее задание 12.1
            Console.WriteLine("Домашнее задание 12.1");
            Complex num1 = new Complex(20, 25);
            Complex num2 = new Complex(19, 24);
            Console.WriteLine(num1 + num2);
            Console.WriteLine(num1 - num2);
            Console.WriteLine(num1 * num2);
            Console.WriteLine(num1 / num2);
            Console.WriteLine(num1 == num2);
            Console.WriteLine(num1 != num2);
            // Упражнение 12.2
            Console.WriteLine("Упражнение 12.2");
            Rational_Numbers number1 = new Rational_Numbers(45, 2);
            Rational_Numbers number2 = new Rational_Numbers(23, 34);
            Rational_Numbers summa = number1 + number2;
            Console.WriteLine(summa.ToString());
            // Домашнее задание 12.2
            Console.WriteLine("Домашнее задание 12.2");
            Book[] books = new Book[] { new Book("Война и мир", "Лев Толстой", "Эксмо"), new Book("Анна Каренина", "Лев Толстой", "Азбука"), new Book("Герой нашего времени", "Михаил Лермонтов", "Просвещение"), new Book("Евгений Онегин", "Александр Пушкин", "Наука"), new Book("Преступление и наказание", "Фёдор Достоевский", "Эксмо"), new Book("Идиот", "Фёдор Достоевский", "Азбука"), new Book("Мёртвые души", "Николай Гоголь", "Просвещение"), new Book("Капитанская дочка", "Александр Пушкин", "Наука") };
            Library library = new Library(books);
            Console.WriteLine("До сортировки:");
            library.PrintBooks();
            library.SortBooks(Book.CompareByName);
            Console.WriteLine("\nСортировка по названию:");
            library.PrintBooks();
            library.SortBooks(Book.CompareByAuthor);
            Console.WriteLine("\nСортировка по автору:");
            library.PrintBooks();
            library.SortBooks(Book.CompareByPublisher);
            Console.WriteLine("\nСортировка по издательству:");
            library.PrintBooks();
        }
    }
} 
