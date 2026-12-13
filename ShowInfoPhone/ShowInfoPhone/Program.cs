using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace STUDIES
{
    class iPhone
    {
        public iPhone(int valueiPhone, string modeliPhone, int memoryiPhone, int priceiPhone, Guid Id)
        {
            this.valueiPhone = valueiPhone;
            this.modeliPhone = modeliPhone;
            this.memoryiPhone = memoryiPhone;
            this.priceiPhone = priceiPhone;
            this.Id = Id;
        }
        public iPhone(int valueiPhone, string modeliPhone, int priceiPhone)
        {
            this.valueiPhone = valueiPhone;
            this.modeliPhone = modeliPhone;
            this.priceiPhone = priceiPhone;
        }
        private int valueiPhone;
        private string modeliPhone;
        private int memoryiPhone;
        private int priceiPhone;
        private Guid Id;

        public void Print()
        {
            Console.WriteLine($"iPhone: {valueiPhone} {modeliPhone}.\nПамять: {memoryiPhone} GB.\nСирийный номер: {Id}\nЦена: {priceiPhone} RUB");
        }
    }
    class Program
    {
        static void Main(string[] argg)
        {
            iPhone iphone = new iPhone(14, "Pro", 128, 70000, Guid.NewGuid());
            iphone.Print();
        }
    }
}