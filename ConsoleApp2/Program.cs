using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Númerp de elementos: ");
            int n = int.Parse(Console.ReadLine());
            int suma = 0;
            for (int i = 1; i < 10; i++) 
            {
                suma += i * i;
            }
            Console.WriteLine("Suma:" + suma);
            Console.ReadLine();
        }

    }
}
