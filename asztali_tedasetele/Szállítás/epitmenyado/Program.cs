using System.Xml.Linq;

namespace epitmenyado
{
    
    internal class Program
    {
        public class Utca
        {
            public int Adoszam;
            public string Utcanev;
            public string Hazszam;
            public string Sav;
            public int Terulet;
        }
        static void Main(string[] args)
        {
            List<Utca> utcak = new List<Utca>();
            StreamReader sr = new StreamReader("utca.txt");

            sr.ReadLine();

            while (!sr.EndOfStream)
            {
                string[] sor = sr.ReadLine().Split(' ');
                Utca ujutca = new Utca();
                ujutca.Adoszam = int.Parse(sor[0]);
                ujutca.Utcanev = sor[1];
                ujutca.Hazszam = sor[2];
                ujutca.Sav = sor[3];
                ujutca.Terulet = int.Parse(sor[4]);
                utcak.Add(ujutca);
            }

            Console.Write("2.feladat. ");

            Console.WriteLine($"A mintában {utcak.Count} telek szerepel.");

            Console.Write("Egy tulajdonos adószáma: ");
            int be = int.Parse(Console.ReadLine());


            bool vanilyen = false;
            foreach (var aktualis in utcak)
            {
                if (be == aktualis.Adoszam)
                {
                    Console.Write(aktualis.Utcanev + " utca");
                    Console.WriteLine(" " + aktualis.Hazszam);
                    vanilyen = true;
                }
            }
            if (!vanilyen)
            {
                Console.WriteLine("Nincs ilyen az adatállományban");
            }



            int ado(string sav, int terulet)
            {
                int ertek = 0;

                if (sav == "A")
                {
                    ertek = terulet * 800;
                }
                else if (sav == "B")
                {
                    ertek = terulet * 600;
                }
                else if (sav == "C")
                {
                    ertek = terulet * 100;
                }
                if(ertek < 10000)
                {
                    ertek = 0;
                }

                return ertek;
            }


            int asav = 0;
            int bsav = 0;
            int csav = 0;
            int aado = 0;
            int bado = 0;
            int cado = 0;

            foreach (var aktualis in utcak)
            {
               if(aktualis.Sav == "A")
               {
                    asav++;
                    aado += ado(aktualis.Sav, aktualis.Terulet);
                }
               else if (aktualis.Sav == "B")
               {
                    bsav++;
                    bado += ado(aktualis.Sav, aktualis.Terulet);
                }
               else
               {
                    csav++;
                    cado += ado(aktualis.Sav, aktualis.Terulet);
                }

                

            }

            Console.WriteLine($"A sávba {asav} telek esik, az adó  {aado}Ft.");

            Console.WriteLine($"B sávba {bsav} telek esik, az adó {bado}Ft.");

            Console.WriteLine($"C sávba {csav} telek esik, az adó {cado}Ft.");


            Console.ReadKey();
        }
    }
}
