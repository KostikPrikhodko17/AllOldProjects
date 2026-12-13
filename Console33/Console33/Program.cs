using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Training
{
    struct Book
    {
        public Book(string title, string author, short pages)
        {
            this.author = author;
            this.title = title;
            this.pages = pages;
        }
        private string author;
        private string title;
        private short pages;

        public void Print()
        {
            Console.WriteLine($"{author} написал книгу: {title}. В. ней {pages} странниц.");
        }
    }
    class Program
    {
        static void Main(string[] argg)
        {
            Book book = new Book("Война и мир", "Лев Толстой", 2000);
            book.Print();
        }
    }
}