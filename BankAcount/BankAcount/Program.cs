using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace STUDIES
{
    class BankAcount
    {
        public BankAcount(string nameAcount)
        {
            this.nameAcount = nameAcount;
        }
        private string nameAcount;
        private int balanseAcount;

        public int BalanseAcount
        {
            get
            {
                return balanseAcount;
            }
            set
            {
                if (value < 0)
                {
                    balanseAcount = 0;
                    return;
                }
                if (value > 0)
                {
                    balanseAcount = value;
                    return;
                }
            }
        }
        public void Print()
        {
            Console.WriteLine($"Имя владельца счета: {nameAcount}.\nБаланс: {balanseAcount} RUB.");
        }
    }
    class Program
    {
        static void Main(string[] argg)
        {
            Console.Write("Введите имя, на которое зарегистриован аккаунт: ");
            string name = Console.ReadLine();

            Console.WriteLine("\n");

            BankAcount bankAcount = new BankAcount(name);
            Console.Write($"Введите сумму, для пополнения: ");
            bankAcount.BalanseAcount = int.Parse(Console.ReadLine());

            Console.WriteLine("\n");

            bankAcount.Print();
        }
    }
}