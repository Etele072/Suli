using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace tedasetele20250206
{

    public class Dij
    {
        public int Ev;
        public string Nev;
        public string Elethossz;
        public string Orszagkod;



        public Dij(int ev, string nev, string elethossz, string orszagkod)
        {
            Ev = ev;
            Nev = nev;
            Elethossz = elethossz;
            Orszagkod = orszagkod;
        }   
    }





    internal class Program
    {

        static List<Dij> dijak = new List<Dij>();


        static void legnagyobb()
        {
            int aktualis = 1000;
            foreach(Dij i in dijak)
            {
                if (i.Ev > 1000)
                {

                }
            }
        }



        static void Main(string[] args)
        {
            StreamReader sr = new StreamReader("feladat.txt");
          
            sr.ReadLine();

            while (!sr.EndOfStream)
            {
                string[] line = sr.ReadLine().Split(';');
                Dij ujdij = new Dij(int.Parse(line[0]), line[1], line[2], line[3]);
                dijak.Add(ujdij);
            }


            Console.WriteLine("1.Feladat");

            Console.WriteLine($"A Nóbel-díjasok száma a listában: {dijak.Count}");



            Console.ReadLine();

        }
    }
}
