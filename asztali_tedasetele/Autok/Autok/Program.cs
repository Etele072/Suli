namespace Autok
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Auto> autok = new List<Auto>();
            StreamReader sr = new StreamReader("Autok.csv");
            sr.ReadLine();

            while(!sr.EndOfStream)
            {
                string[] sor = sr.ReadLine().Split(';');
                Auto ujauto = new Auto();

                ujauto.Marka = sor[0];
                ujauto.Tipus = sor[1];
                ujauto.Rendszam = sor[2];
                ujauto.Forgalmi = DateTime.Parse(sor[3]);
                ujauto.GyartasiEV = ushort.Parse(sor[4]);
                ujauto.AjtokSzama = byte.Parse(sor[5]);
                autok.Add(ujauto);
            }

            Console.WriteLine($"Lista elemeinek a száma: {autok.Count}");


            int ajtok = 0;
            foreach(Auto i in autok)
            {
                if(i.AjtokSzama >= 1)
                {
                    ajtok += i.AjtokSzama;
                }
            }
            Console.WriteLine($"Az ajtók száma összesen: {ajtok}");


            Console.WriteLine("2.feladat");

            Auto legkevesebb = autok[0];
            foreach(Auto i in autok)
            {
                if(i.AjtokSzama <= legkevesebb.AjtokSzama)
                {
                    legkevesebb = i;
                }
            }

            Console.WriteLine($"A legkevesebb ajtóval rendelkezik :  {legkevesebb.Marka} {legkevesebb.Tipus}");
            Console.WriteLine($"Ajtok száma: {legkevesebb.AjtokSzama}");

            int lejart = 0;
            foreach(Auto item in autok)
            {
                if(item.Forgalmi < DateTime.Now)
                {
                    lejart++;
                }
            }
            Console.WriteLine($"Ennyi autónak járt le a forgalmija: {lejart}");


            Console.WriteLine("Adjon meg egy márkát!");

            string marka = Console.ReadLine();
            Console.WriteLine("Autók ebben a márkában: ");
            foreach(Auto item in autok)
            {
                if (item.Forgalmi > DateTime.Now && item.Marka == marka)
                {
                    Console.WriteLine(item.Tipus,Convert.ToByte(item.AjtokSzama));
                }
            }


            int counter = 0;
            while (true)
            {
                if (autok[counter].Rendszam == "fasz")
                {

                }
                counter++;
            }

            Console.ReadKey();
        }
    }
}
