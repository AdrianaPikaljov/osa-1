using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _1.osaC_
{
    internal class StartClass
    {
        public static void Main(string[] args)
        {
            //1. osa andmetüübid, alamfunktsioon
            Console.OutputEncoding = Encoding.UTF8;

            Console.BackgroundColor = ConsoleColor.Green;//vahetab teksti tausta 
            Console.ForegroundColor = ConsoleColor.Blue;

            Console.WriteLine("tere bebe nastja loh, nis on sinu nimi?");
            string tekst=Console.ReadLine(); //str naitame andmed
            Console.WriteLine($"{tekst}, loh!");
            int a = 1000;
            char taht = 'A'; //kui me tahame kirjutada uhe tahe kasutame uhekorralised sulud
            Console.Write($"esimene arv on {a}, sisesta b=...");
            int b = int.Parse(Console.ReadLine());
            int c = a + b;
            Console.WriteLine($"{a} + {b} = {c}");
            Console.WriteLine("ujukomaarv");
            double d = double.Parse(Console.ReadLine());
            Console.WriteLine(d);
            float f = float.Parse(Console.ReadLine());
            Console.WriteLine(f);
            bool t = true;

            Random random = new Random();
            a = random.Next(-100,300);
            Console.WriteLine(a);
            float vastus = osa1_funktsioonid.kalkulaator(f,a);
            Console.WriteLine($"tulemus:{vastus}");


            Console.ReadLine();
        }
    }
}
