using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dolgozat
{
    class Program
    {

        static void D1()
        {
            Console.WriteLine("Add meg a téglalap hosszabb és rövidebb oldalát: ");
            int tegla1 = Convert.ToInt32(Console.ReadLine());
            int tegla2 = Convert.ToInt32(Console.ReadLine());

            int KERULET = 2 * (tegla1 * tegla2);
            int TERULET = tegla1 * tegla2;
            Console.WriteLine(KERULET);
            Console.WriteLine(TERULET);


            List<int> szamok = new List<int>();
            Random random = new Random();
            int k = 0;
            while(k <= 10)
            {
                szamok.Add(random.Next(2, 106));
                k++;
            }

            int legkisebb = 1000000;
            int legnagyobb = 0;
            for (int i = 0; i < szamok.Count; i++)
            {
                if(szamok[i] < legkisebb)
                {
                    legkisebb = szamok[i];
                   
                }
                
            }
            Console.WriteLine("A legkisebb: ");
            Console.WriteLine(legkisebb);

            for (int i = 0; i < szamok.Count; i++)
            {
                if(szamok[i] > legnagyobb)
                {
                    legnagyobb = szamok[i];     
                }
               
            }
            Console.WriteLine("A legnagyobb: ");
            Console.WriteLine(legnagyobb);
            Console.WriteLine("Adj meg egy számot 1-7 között: ");
            string napok = Console.ReadLine(); 

            switch (napok)
            {
                case "1":
                    Console.WriteLine("A hét aktuális napja: Hétfő");
                    break;
                case "2":
                    Console.WriteLine("A hét aktuális napja: Kedd");
                    break;
                case "3":
                    Console.WriteLine("A hét aktuális napja: Szerda");
                    break;
                case "4":
                    Console.WriteLine("A hét aktuális napja: Csütörtök");
                    break;
                case "5":
                    Console.WriteLine("A hét aktuális napja: Péntek");
                    break;
                case "6":
                    Console.WriteLine("A hét aktuális napja: Szombat");
                    break;
                case "7":
                    Console.WriteLine("A hét aktuális napja: Vasárnap");
                    break;
                default:
                    Console.WriteLine("Rossz számot adtál meg");
                    break;

            }
        }
        static void Main(string[] args)
        {
            /*
             * I. Feladat)
             * 
             * Készíts egy Metódust a neve kezdődjön: D1_ -el!
             * 
             * A metódusba kerüljenek az alábbi feladatok:
             * - Kérj be két egész típusú értéket, amely egy téglalap oldalai
             * - Számítsd ki a Kerületét
             * - Számítsd ki a Területét
             * - Hozz létre egy egész típusokat tartalmazó listát, a neve legyen "D1_Egészek"!
             * - Töltsd fel 10 random számmal 1 és 106 között!
             * - Írd ki a lista legkisebb elemét!
             * - Írd ki a lista legnagyobb elemét!
             * - Kérj be egy számot 1 és 7 között, majd írd ki a hozzá tartozó napot a héten!
             */

            /*
             * II. Feladat
             * 
             * Készítse el a mellékelt PDF Feladatait a 3. Feladattal bezárólag!
             * 
             * Az osztályt külön elemként adja a Solution-hoz, ne ezen oldalra írja meg! (ctrl + a) 
             */

            //Jó munkát kívánok!

            List<Laptop> laptopok = new List<Laptop>();
            StreamReader sr = new StreamReader("MP1_2022_23_ZH2_A_input.csv");
            sr.ReadLine();

            while (!sr.EndOfStream)
            {
                string[] sor = sr.ReadLine().Split(';');
                Laptop ujlaptopok = new Laptop();
                ujlaptopok.Gyarto = sor[0];
                ujlaptopok.Processzor = sor[1];
                ujlaptopok.Beszerzés = DateTime.Parse(sor[2]);
                ujlaptopok.GPU = sor[3];
                ujlaptopok.RAM = int.Parse(sor[4]);
                ujlaptopok.tarhely = int.Parse(sor[5]);
                ujlaptopok.tarhelytipus = sor[6];
                if(sor[7] == "igen")
                {
                    ujlaptopok.Kiallitasi = true;
                }
                else{
                    ujlaptopok.Kiallitasi = false;
                }
                laptopok.Add(ujlaptopok);
            }

            foreach (var laptop in laptopok)
            {
                if (laptop.Beszerzés >= DateTime.Parse("2022.12.25") && laptop.Beszerzés <= DateTime.Parse("2022.12.27"))
                {
                    Console.WriteLine(laptop.Gyarto + laptop.Processzor + laptop.GPU + laptop.RAM + laptop.tarhely + laptop.tarhely + laptop.Ár);
                    int atlag = laptop.Ár;
                }
            }






            D1();
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            Console.ReadKey();

        }
    }
}
