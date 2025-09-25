using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace public_static_1
{
    internal class Banka
    {
        public string Naziv { get; set; }
        public string Adresa { get; set; }
        public List<Stedisa> _lstStedisa { get { return lstStedisa; } set { lstStedisa = value; } }
        List<Stedisa> lstStedisa=new List<Stedisa>();
        public int br {  get; set; }
        public Banka ()
        {
            Console.Write("Unesite naziv banke: ");
            Naziv = Console.ReadLine();
            Console.Write("Unesite adresu banke: ");
            Adresa = Console.ReadLine();
            Console.Write("Unesite broj stedisa: ");
            br=int.Parse(Console.ReadLine());
            for (int i = 0; i < br; i++)
            {
                Stedisa s = new Stedisa();
                lstStedisa.Add(s);
                
            }

        }
        public void NovaStedisa()
        {
            Stedisa m = new Stedisa();
            
        }
        public void Brisanje()
        {
            Console.Write("Unesite maticni broj: ");
            int x = int.Parse(Console.ReadLine());
            Stedisa z = null;
            foreach(Stedisa m in lstStedisa)
            {
                if (m.MaticniBroj==x)
                {
                    z = m; 
                    break;
                }
                if(z==null)
                {
                    Console.Write("Maticni broj nije pronaden : ");


                }
                else
                {
                    lstStedisa.Remove(z);
                }
            }

        }
        public double Najbogatiji()
        {
            Stedisa b = lstStedisa[0];
            foreach (Stedisa m in lstStedisa)
                {
               if(m.Stednja>b.Stednja)
                {
                    b = m;
                }

            }
            return b.Stednja;
        }
        public double Nagrada()
        {
            double nagrada = 0;
            foreach(Stedisa z in lstStedisa)
            {
                nagrada = nagrada + z.Dobitak();
            }
            return nagrada;
        }
        public void PodatciBanke()
        {
            Banka k=new Banka()            Console.WriteLine("{0} {1} {2} {3} {4} {5} ", z.ime,z.prezime,z.Datumrodenja,z.AktStednja,z.MaticniBroj,z.Maticnibroj
        }

}
}
