using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lesons
{
    class Book
    {
        public Book(int numberOfPages, int priceBook)
        {
            NumberOfPages = numberOfPages;
            PriceBook = priceBook;
        }
        public int NumberOfPages { get; set; }
        public int PriceBook { get; set; }

        public void Print()
        {
            Console.WriteLine($"Страниц в книге: {NumberOfPages}.\nЦена книги: {PriceBook}.");
        }
    }
    class Author : Book
    {
        public Author(int numberOfPages, int priceBook, string authorBook, string titleBook) : base(numberOfPages, priceBook)
        {
            AuthorBook = authorBook;
            TitleBook = titleBook;
        }
        public string AuthorBook { get; set; }
        public string TitleBook { get; set; }

        public void Print()
        {
            base.Print();
            Console.WriteLine($"Автор книги: {AuthorBook}.\nНазвание книги: {TitleBook}.");
        }
    }
    class Program
    {
        static void Main(string[] argg)
        {
            Author author = new Author(500, 2000, "Tolkin", "The Hobbit");
            author.Print();
        }
    }
}