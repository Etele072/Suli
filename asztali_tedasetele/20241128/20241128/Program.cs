using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace _20241128
{
    internal class Program
    {
        static void Main(string[] args)
        {

            Console.WriteLine("Szeretne-e korlátlan hálózáton belüli és EU-s hívást?[igen/nem]");

            string szeretnee = Console.ReadLine();
            int adatforgalom = 0;
            string valasztott = "";
            string akare = "";
            int szamla = 0;


            if(szeretnee == "igen")
            {
                Console.WriteLine("Becslése szerint hány GB adatforgalomra lesz szöksége?[6/15]");
                adatforgalom = Convert.ToInt32(Console.ReadLine());                
                if (adatforgalom == 15 || adatforgalom == 6)
                {
                    switch (adatforgalom)
                    {
                        case 6:
                            Console.WriteLine("Normál, havi díj:8590, 20ft/sms, 6GB");
                            Console.WriteLine("Szeretne e havi plusz 1,5GB adatforgalmat 1600ft-ért?[igen/nem]");
                            akare = Console.ReadLine();
                            valasztott = "Normál";
                            break;
                        case 15:
                            Console.WriteLine("Fullos, havi díj:13990, korlátlan sms, 15GB");
                            valasztott = "Fullos";
                            break;
                    }
                }
                else {
                    Console.WriteLine("Adjon meg érvényes számot![5/15]");
                }
            }
            else if(szeretnee == "nem")
            {
                Console.WriteLine("Mini, havi díj: 4990, 25ft / perc, 25ft / sms, 1GB");
                Console.WriteLine("Szeretne e havi plusz 1,5GB adatforgalmat 1600ft-ért?[igen/nem]");
                akare = Console.ReadLine();
                valasztott = "Mini";
            }


            Random random = new Random();
            int hivas = random.Next(0, 360);
            int sms = random.Next(0, 100);
            int adathasznalat1 = random.Next(0, 75);
            double adathasznalat = adathasznalat1 / 10;




            if(valasztott == "Mini" || akare == "igen")
            {
                szamla = 1600 + 4990 + (hivas * 25) + (sms * 25);
                if (adathasznalat > 2.5)
                {
                    szamla = (int)(szamla + (Math.Floor(adathasznalat - 2.5) * 1250));
                }
            }
            else if(valasztott == "Mini" || akare == "nem")
            {
                szamla = 4990 + (hivas * 25) + (sms * 25);
                if (adathasznalat > 1)
                {
                    szamla = (int)(szamla + (Math.Floor(adathasznalat - 1) * 1250));
                }
            }
            else if (valasztott == "Normál" || akare == "igen")
            {
                szamla = 1600 + 8590 + (sms * 20);
                if (adathasznalat > 7.5)
                {
                    szamla = (int)(szamla + (Math.Floor(adathasznalat - 7.5) * 1050));
                }
            }
            else if(valasztott == "Normál" || akare == "nem")
            {
                szamla = 8590 + (sms * 20);
                if (adathasznalat > 6)
                {
                    szamla = (int)(szamla + (Math.Floor(adathasznalat - 6) * 1050));
                }
            }
            else if(valasztott == "Fullos")
            {
                szamla = 13990;
            }

            Console.WriteLine(hivas);
            Console.WriteLine(adathasznalat);
            Console.WriteLine(sms);



            Console.WriteLine("A fizetendő összeg: " + szamla);

            Console.ReadKey();
        }
    }
}
