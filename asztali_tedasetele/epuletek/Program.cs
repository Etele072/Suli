using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace epuletek
{
    class Program
    {
        static void Main(string[] args)
        {
            StreamReader sr = new StreamReader("Epuletek.csv");

            List<Epulet> epuletek = new List<Epulet>();

            while (!sr.EndOfStream)
            {
                string[] sor = sr.ReadLine().Split(';');
                Epulet ujepuletek = new Epulet();
                ujepuletek.Nev = sor[0];
                ujepuletek.Orszag = sor[1];
                ujepuletek.Varos = sor[2];
                sor[3] = sor[3].Replace('.', ',');
                ujepuletek.Magassag = Convert.ToDouble(sor[3]);
                ujepuletek.Emelet = Convert.ToInt32(sor[5]);
                ujepuletek.Epites = Convert.ToInt32(sor[6]);
                epuletek.Add(ujepuletek);
            }

            Console.WriteLine($"{epuletek.Count} Épület van a listában" );



            int i = 0;
            foreach (Epulet epulet in epuletek)
            {
                i += epulet.Emelet;
            }
            Console.WriteLine($"{i} Emelet van");



            double legnagyobb = 0;
            Epulet max = null;
            foreach (Epulet epulet in epuletek)
            {
                if(epulet.Magassag > legnagyobb)
                {
                    legnagyobb = epulet.Magassag;
                    max = epulet;
                }
            }
            Console.WriteLine("Nev: {0}\nOrszag: {1}\nVaros: {2}\nMagassag: {3}\nEmelet: {4}\nÉpítés: {5}",max.Nev,max.Orszag,max.Varos,max.Magassag,max.Emelet,max.Epites);


            Console.WriteLine("Kérem egy ország nevét: ");
            string orsz = Console.ReadLine();
            bool vanilyen = false;
            foreach (Epulet k in epuletek)
            {
                if(orsz == k.Orszag)
                {
                    vanilyen = true;

                }
            }

            if (vanilyen)
            {
                Console.WriteLine("Van ilyen épület");
            }
            else
            {
                Console.WriteLine("Nincs ilyen");
            }


            Console.ReadKey();
        }
    }
}
