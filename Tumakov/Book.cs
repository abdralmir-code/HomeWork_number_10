using System;
namespace Tumakov
{
    internal class Book
    {
        public string name { get; set; }
        public string author {  get; set; }
        public string publisher { get; set; }
        public Book(string name, string author, string publisher)
        {
            this.name = name;
            this.author = author;
            this.publisher = publisher;
        }
        public override string ToString()
        {
            return "Название: " + name + ", Автор: " + author + ", Издательство: " + publisher;
        }
        public delegate int BookComparer(Book a, Book b);
        public static int CompareByName(Book a, Book b)
        {
            return a.name.CompareTo(b.name);
        }
        public static int CompareByAuthor(Book a, Book b)
        {
            return a.author.CompareTo(b.author);
        }
        public static int CompareByPublisher(Book a, Book b)
        {
            return a.publisher.CompareTo(b.publisher);
        }
    }
}
