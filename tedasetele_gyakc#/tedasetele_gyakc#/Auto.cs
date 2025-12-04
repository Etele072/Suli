using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace tedasetele_gyakc_
{
    internal class Auto
    {
        public string Gyarto;
        public string Tipus;
        public string Szin;
        public int Ar;

        public Auto(string gyarto,string tipus,string szin,string ar)
        {
            Gyarto = gyarto;
            Tipus = tipus;
            Szin = szin;
            Ar = int.Parse(ar);
        }


        public override string ToString()
        {
            return $"Gyártó: {Gyarto} - Típus: {Tipus} Szín: {Szin} - Ár: {Ar}";
        }

    }
}
