using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lesons
{
    class Poem
    {
        protected string author;
        protected int numberOfRows;
    }
    class TitlePoem : Poem
    {
        public TitlePoem(string titlePoem, string author, int numberOfRows)
        {
            this.titlePoem = titlePoem;
            this.author = author;
            this.numberOfRows = numberOfRows;
        }
        public void Print()
        {
            Console.WriteLine($"Название стиха: {titlePoem}.");
            Console.WriteLine($"Автор стиха: {author}");
            Console.WriteLine($"Количество строк: {numberOfRows}");
        }
        private string titlePoem;
    }
    class Program
    {
        static void Main(string[] argg)
        {
            TitlePoem titlePoem = new TitlePoem("Под треск костра", "Михеев.Д.О", 16);
            titlePoem.Print();
        }
    }
}