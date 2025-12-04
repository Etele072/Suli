using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace tedasetele_dolgozat2
{
    internal class Focista
    {
        public string Nev;
        public int SzuletesiEv;
        public string Poszt;
        public string Nemzetiseg;



        public Focista(string nev, string szuletesiev, string poszt, string nemzetiseg)
        {
            Nev = nev;
            SzuletesiEv = int.Parse(szuletesiev);
            Poszt = poszt;
            Nemzetiseg = nemzetiseg;
        }

        public override string ToString()
        {
            return $"{Nev} ({SzuletesiEv}), {Poszt} - {Nemzetiseg}";
        }


        public static List<Focista> focistak = new List<Focista>();
    }

}
