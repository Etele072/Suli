using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace tedasetele_gyakc_
{
    internal class Program
    {

        public static List<Auto> autok = new List<Auto>();


        static void Main(string[] args)
        {


            
            StreamReader sr = null;
            #region 1.Feladat
            try
            {
                sr = new StreamReader("autok.csv");
                sr.ReadLine();
                while (!sr.EndOfStream)
                {
                    string[] sor = sr.ReadLine().Split(';');
                    Auto ujauto = new Auto(sor[0], sor[1], sor[2], sor[3]);
                    autok.Add(ujauto);
                }

            }
            catch (Exception)
            {

                Console.Error.WriteLine("HIBA! A kértfájl nem található");
            }
            finally
            {
                if (sr != null) sr.Close();
            }
            #endregion
            #region 2.Feladat
            Console.WriteLine("A rekordok száma: " + autok.Count);
            #endregion
            #region 3.Feladat

            Console.Write("Adjon meg egy gyáró nevet: ");
            string gyartoNev = Console.ReadLine();

            foreach (var i in autok)
            {
                if (gyartoNev == i.Gyarto)
                {
                    Console.WriteLine(i);
                }
            }
            #endregion


            Console.ReadKey();
        }
    }
}
