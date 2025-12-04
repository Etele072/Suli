using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace tedasetele2470
{


    public class Csoki
    {
        public string Azonosito;
        public string Marka;
        public bool Tipus;
        public string Izesites;
        public DateTime Szavatossag;
        public int Ar;
        public int Tomeg;
        public int Mennyiseg;
    } 
    internal class Program
    {
        static void feladat2(List<Csoki> csokik)
        {
            double mennyiseg = 0;
            foreach (var aktualis in csokik)
            {
                if (aktualis.Szavatossag <= DateTime.Parse("2022.12.15"))
                {
                    Console.WriteLine($"{aktualis.Azonosito} : {aktualis.Marka} - {aktualis.Izesites}" + (aktualis.Tipus == true ? "tej" : "ét") +  $"  {aktualis.Szavatossag.ToShortDateString()}");
                    mennyiseg = mennyiseg + aktualis.Tomeg;                   
                }
            }
            Console.WriteLine("Ennyi járt le : " +  mennyiseg / 1000);
        } 

        static bool vane(List<Csoki> csokik, string izesites, string gyarto)
        {

            bool valtozo = false;
            foreach(var aktualis in csokik)
            {

                if(aktualis.Izesites == izesites && aktualis.Marka == gyarto)
                {
                    valtozo = true;
                }
            }
            return valtozo;
        }

        static List<Csoki> ujcsokik = new List<Csoki>();

        static void feladat5(List<Csoki> csokik, int arhatar)
        {
            foreach (Csoki aktualis in csokik)
            {
                if(aktualis.Ar > arhatar)
                {
                    ujcsokik.Add(aktualis);
                }
            }
        }




        static double feladat6(Csoki csoki)
        {
            double ujar = 0;
            foreach(Csoki aktualis in ujcsokik)
            {
                if(aktualis.Szavatossag < DateTime.Parse("2022.12.15"))
                {
                    aktualis.Ar = 0;
                    ujar = aktualis.Ar;
                    break;
                }
                if(aktualis.Tipus == true)
                {
                    Convert.ToDouble(aktualis.Ar);
                    aktualis.Ar = aktualis.Ar / 100 * 75;
                    ujar = aktualis.Ar;
                }
                if(aktualis.Tipus == false)
                {
                    Convert.ToDouble(aktualis.Ar);
                    aktualis.Ar = aktualis.Ar / 100 * 70;
                    ujar = aktualis.Ar;
                }
                if(aktualis.Mennyiseg >= 60)
                {
                    Convert.ToDouble(aktualis.Ar);
                    aktualis.Ar = aktualis.Ar / 100 * 94;
                    ujar = aktualis.Ar;
                }
            }
            return ujar;
        }





        static void Main(string[] args)
        {
            bool valtozo = true;

            StreamReader sr = new StreamReader("MP1_ZH2_minta02_csokiraktar.csv");
            sr.ReadLine();

            List<Csoki> csokik = new List<Csoki>();

            while (!sr.EndOfStream)
            {
                string[] sor = sr.ReadLine().Split(';');
                Csoki ujcsoki = new Csoki();
                ujcsoki.Azonosito = sor[0];
                ujcsoki.Marka = sor[1];
                ujcsoki.Tipus = sor[2] == "tej" ? true : false;
                ujcsoki.Izesites = sor[3];
                ujcsoki.Szavatossag = Convert.ToDateTime(sor[4]);
                ujcsoki.Ar = Convert.ToInt32(sor[5]);
                ujcsoki.Tomeg = Convert.ToInt32(sor[6]);
                ujcsoki.Mennyiseg = Convert.ToInt32(sor[7]);
                csokik.Add(ujcsoki);
            }

            feladat2(csokik);


            Console.WriteLine("Adj meg egy gyártót");

            string gyarto = Console.ReadLine();

            Console.WriteLine("Adj meg egy ízesítést");

            string izesites = Console.ReadLine();

            if(vane(csokik, izesites, gyarto) == true)
            {
                Console.WriteLine("Van ilyen csoki");
            }
            else
            {
                Console.WriteLine("Nincs ilyen csoki");
            }


            feladat5(csokik, 650);

            foreach(Csoki aktualis in ujcsokik)
            {
                if(aktualis.Szavatossag > DateTime.Parse("2022.12.15"))
                {
                    Console.WriteLine($"{aktualis.Azonosito} - {aktualis.Marka} - {aktualis.Izesites} {aktualis.Ar} - {feladat6(aktualis)}");
                }
            }

        }
    }
}
