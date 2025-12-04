namespace nepesseg
{
    public class Orszag
    {
        public string Orszagnev;
        public int Terulet;
        public int Nepesseg;
        public string Fovaros;
        public int FovarosNepesseg;
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            List<Orszag> orszagok = new List<Orszag>();
            StreamReader sr = new StreamReader("adatok.txt");
            sr.ReadLine();

            while (!sr.EndOfStream)
            {
                string[] sor = sr.ReadLine().Split(';');
                Orszag ujorszag = new Orszag();
                ujorszag.Orszagnev = sor[0];
                ujorszag.Terulet = int.Parse(sor[1]);
                ujorszag.Nepesseg = int.Parse(sor[2]);
                ujorszag.Fovaros = sor[3];
                ujorszag.FovarosNepesseg = int.Parse(sor[4]);
                orszagok.Add(ujorszag);
            }

            Console.WriteLine("A listában található országok száma: " + orszagok.Count);

            int nepsuruseg(int terulet,int nepesseg)
            {
                return nepesseg / terulet;
            }


            int kinanep = 0;
            int kina = 0;
            int india = 0;
            int harmadik = 0;
            string harmadiknev = "";
            foreach(var aktualis in  orszagok)
            {
                if(aktualis.Orszagnev == "Kína")
                {
                    kinanep = nepsuruseg(aktualis.Terulet, aktualis.Nepesseg);
                }
               
                if(aktualis.Orszagnev == "Kína")
                {
                    kina = aktualis.Nepesseg;
                }
                if (aktualis.Orszagnev == "India")
                {
                    india = aktualis.Nepesseg;
                }
                
            }

            




            foreach(var aktualis in orszagok)
            {
                if(aktualis.Nepesseg < india)
                {
                    harmadiknev = aktualis.Orszagnev;
                }
            }


            Console.WriteLine("5.feladat");
            Console.WriteLine($"Kína népsűrűsége: {kinanep}fő / km^2");


            Console.WriteLine("6.feladat");
            Console.WriteLine($"Kínában a lakosság {kina - india} fővel volt több");

            Console.WriteLine(harmadik);
            Console.WriteLine(harmadiknev);

        }
    }
}
