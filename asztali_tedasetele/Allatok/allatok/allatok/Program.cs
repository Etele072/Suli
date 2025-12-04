namespace allatok
{
    internal class Program
    {

        static void Main(string[] args)
        {
            List<Allat> allatok = new List<Allat>();
            StreamReader sr = new StreamReader("allatok.csv");
            sr.ReadLine();
            while (!sr.EndOfStream)
            {
                string[] sor = sr.ReadLine().Split(';');
                Allat ujallat  = new Allat();
                ujallat.Nev = sor[0];
                ujallat.Emlos = sor[1] == "Igen" ? true : false;
                ujallat.Labak = int.Parse(sor[2]);
                ujallat.Szaporodas = sor[3];
                allatok.Add(ujallat);
            }

            Console.WriteLine("Állatok száma: " + allatok.Count);

            int labak = 0;
            foreach(Allat aktualis in allatok)
            {
                if(aktualis.Labak > 1)
                {
                    labak += aktualis.Labak;
                }
            }

            Console.WriteLine("Lábak száma: " +labak);

            int max_lab = 0;
            string nev = "";
            foreach(Allat i in allatok)
            {
                if (i.Labak > max_lab)
                {
                    max_lab = i.Labak;
                    nev = i.Nev;
                }
            }

            Console.WriteLine("A legtöbb lába a " + nev + "-nak van, Ennyi: " + max_lab);

            int nulla = 0;
            foreach(Allat i in allatok)
            {
                if(i.Labak == 0)
                {
                    nulla++;
                }
            }
            Console.WriteLine("Nulla lábúak: " + nulla);


            Console.WriteLine( "Írj be egy szaporodásiformát: ");
            string bekert = Console.ReadLine();
            Console.WriteLine("A következő állatok szaporodnak ezen a módon : ");
            foreach (Allat i in allatok)
            {
                if (i.Szaporodas == " " +bekert)
                {
                    Console.WriteLine(i.Nev);
                }
            }

            Console.ReadKey();

        }
    }
}
