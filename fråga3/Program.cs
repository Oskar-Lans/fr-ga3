using System;
namespace fråga3
{
    class Program
    {
        static void Main(string[] args)
        {
            int summa = 0;
            Console.WriteLine("Skriv in fem heltal");
            for (int i = 0; i < 5; i++)
            {
                summa += Int32.Parse(Console.ReadLine());
            }
            Console.WriteLine($"Summan är: {summa}");
        }
    }
}