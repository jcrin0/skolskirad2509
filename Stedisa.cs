using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace public_static_1
{
    internal class Stedisa : Osoba
    {
        public double Stednja { get; set; }
        public DateTime AktStednja { get; set; }
        public Stedisa()
        {
            Console.Write("Unesite ime osobe: ");
            ime = Console.ReadLine();
            Console.Write("Unesite prezime osobe: ");
            prezime = Console.ReadLine();
            Console.Write("Unesite datum rodenja osobe: ");
            DatumRodenja = DateTime.Parse(Console.ReadLine());
            Console.Write("Unesite maticni broj: ");
            MaticniBroj=int.Parse(Console.ReadLine());
            Console.WriteLine("Unesite iznos stednje : ");
            Stednja= double.Parse(Console.ReadLine());
            Console.Write("Unesite datum aktiviranja stednje: ");
            AktStednja=DateTime.Parse(Console.ReadLine());
        }
        public double Dobitak()
        {
            double d = 0;
            Stedisa m = new Stedisa();
            if(DateTime.Now.Year-m.AktStednja>20)
            {
                d=d+(0.02*m.Stednja);
            }
            return d;
        }
    }
}
