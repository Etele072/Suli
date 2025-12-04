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
            Console.WriteLine("Egyszerű ramen recept: ");
            double szezámolaj = 5;
            double gerezd_fokhagyma = 15;
            double gyomber = 2.5;
            double shitake_gomba = 20;
            double csirkemell = 200;
            double viz = 500;
            double szojaszosz = 3.2;
            double cukor = 3.5;
            double só = 3.5;
            double teszta = 67;
            double hagyma = 27;
            double tojas = 65;
            double kaloria = 500;

            Console.WriteLine("Hány adagot szeretnél főzni?");
            double szorzo = Double.Parse(Console.ReadLine());

            Console.WriteLine(gerezd_fokhagyma * szorzo + " " + "Gramm" +  " " + "Fokhagyma");
            Console.WriteLine(gyomber * szorzo + " " + "Gramm" + " " + "Reszelt gyömbér");
            Console.WriteLine(shitake_gomba * szorzo + " " + "Gramm" + " " + "Szárított shiitake gomba");
            Console.WriteLine(csirkemell * szorzo + " " + "Gramm" + " " + "Csirkemell");
            Console.WriteLine(viz * szorzo + " " + "Gramm" + " " + "Víz");
            Console.WriteLine(szojaszosz * szorzo + " " + "Gramm" + " " + "Szójaszósz");
            Console.WriteLine(cukor * szorzo + " " + "Gramm" + " " + "Cukor");
            Console.WriteLine(szezámolaj * szorzo + " " + "Gramm" + " " + "Szezámolaj");
            Console.WriteLine(só * szorzo + " " + "Gramm" + " " + "Só");
            Console.WriteLine(teszta * szorzo + " " + "Gramm" + " " + "Tészta");
            Console.WriteLine(hagyma * szorzo + " " + "Gramm" + " " + "Újhagyma");
            Console.WriteLine(tojas * szorzo + " " + "Gramm" + " " + "Tojás");
            Console.WriteLine("Az ételed " + kaloria * szorzo  + " kalória lesz");


            Console.ReadKey();

        }
    }
}
