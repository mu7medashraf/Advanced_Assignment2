using System;
using System.Collections.Generic;

namespace Assignment08
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // =========================
            // Part 01 - Calculator
            // =========================

            Console.WriteLine("Calculator Operations");

            int a = 10;
            int b = 5;

            Console.WriteLine($"Add: {a + b}");
            Console.WriteLine($"Subtract: {a - b}");
            Console.WriteLine($"Multiply: {a * b}");
            Console.WriteLine($"Divide: {a / b}");


            // =========================
            // Part 02 - Books + Delegates
            // =========================

            List<Book> books = new List<Book>()
            {
                new Book("111","C# Basics",
                    new string[]{"Ali","Omar"},
                    new DateTime(2020,1,1),
                    200),

                new Book("222","Advanced C#",
                    new string[]{"Mona"},
                    new DateTime(2022,5,10),
                    350)
            };


            Console.WriteLine("\nUser Defined Delegate:");
            LibraryEngine.ProcessBooks(books, BookFunctions.GetTitle);

            Console.WriteLine("\nBuilt-in Delegate (Func):");
            LibraryEngine.ProcessBooks(books, BookFunctions.GetAuthors);

            Console.WriteLine("\nAnonymous Method (ISBN):");
            LibraryEngine.ProcessBooks(books,
                delegate (Book B)
                {
                    return B.ISBN;
                });

            Console.WriteLine("\nLambda Expression (Publication Date):");
            LibraryEngine.ProcessBooks(books,
                B => B.PublicationDate.ToShortDateString());
        }
    }


    // =========================
    // Book Class
    // =========================

    public class Book
    {
        public string ISBN { get; set; }
        public string Title { get; set; }
        public string[] Authors { get; set; }
        public DateTime PublicationDate { get; set; }
        public decimal Price { get; set; }

        public Book(string _ISBN,
                    string _Title,
                    string[] _Authors,
                    DateTime _PublicationDate,
                    decimal _Price)
        {
            ISBN = _ISBN;
            Title = _Title;
            Authors = _Authors;
            PublicationDate = _PublicationDate;
            Price = _Price;
        }

        public override string ToString()
        {
            return $"ISBN: {ISBN}, Title: {Title}, Price: {Price}";
        }
    }


    // =========================
    // BookFunctions Class
    // =========================

    public class BookFunctions
    {
        public static string GetTitle(Book B)
        {
            return B.Title;
        }

        public static string GetAuthors(Book B)
        {
            return string.Join(",", B.Authors);
        }

        public static string GetPrice(Book B)
        {
            return B.Price.ToString();
        }
    }


    // =========================
    // Delegate
    // =========================

    public delegate string BookDelegate(Book B);


    // =========================
    // LibraryEngine
    // =========================

    public class LibraryEngine
    {
        public static void ProcessBooks(List<Book> blist, BookDelegate fPtr)
        {
            foreach (Book B in blist)
            {
                Console.WriteLine(fPtr(B));
            }
        }
    }
}