using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace gyakorlás
{
    class Program
    {
        static void Main(string[] args)
        {
            List<int> szamok = new List<int>();
            StreamReader sr = new StreamReader("adatok.csv");
            while(!sr.EndOfStream)
            {
                szamok.Add(int.Parse(sr.ReadLine()));
            }

            int Legkisebb()
            {
                int alegkisebbszam = 1000000;
                for (int i = 0; i < szamok.Count; i++)
                {
                    if(szamok[i] < alegkisebbszam)
                    {
                        szamok[i] = alegkisebbszam;
                    }

                }
               



                return alegkisebbszam;

            }

            int Atlag()
            {
                int atlag = 0;
                int osszeg = 0;
                foreach (var i in szamok)
                {
                    osszeg += i;
                }
                

                return atlag;
            }

            
        }
    }
}
