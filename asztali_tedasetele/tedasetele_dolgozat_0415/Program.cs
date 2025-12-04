namespace Varosok
{
    internal class Program
    {
        static void Main(string[] args)
        {
           List<Varos> varosok = new List<Varos>();
            StreamReader sr = new StreamReader("Varosok.csv");
            sr.ReadLine();

            while (!sr.EndOfStream)
            {
                string[] sor = sr.ReadLine().Split(';');
                Varos ujvaros = new Varos();
                ujvaros.Nev = sor[0];
                ujvaros.AlapitasEve = ushort.Parse(sor[1]);
                ujvaros.Lakossag = ushort.Parse(sor[2]);
                ujvaros.Terulet = float.Parse(sor[3]);
                varosok.Add(ujvaros);
            }

            Console.WriteLine("2.A feladat: ");
            Console.WriteLine($"A lista elemeinek a száma: {varosok.Count}" );

            Console.WriteLine("2.B feladat: ");

            int lakok = 0;
            foreach(Varos item in varosok)
            {
                if(item.Lakossag > 0)
                {
                    lakok += item.Lakossag;
                }
            }
            Console.WriteLine(lakok);

            Console.WriteLine("2.C feladat: ");

            Varos legnepesebb = varosok[0];
            foreach (Varos item in varosok)
            {
                if(item.Lakossag > legnepesebb.Lakossag)
                {
                    legnepesebb = item;
                }
            }

            Console.WriteLine($"A legtöbb lakóval rendelkezik: {legnepesebb.Nev} {legnepesebb.Lakossag} fő" );

            Console.WriteLine("2.D feladat: ");
            sbyte a = 0;
            foreach(Varos item in varosok)
            {
                if(item.Lakossag < 10000)
                {
                    a++;
                }
            }
            Console.WriteLine($"10000 főnél kisebb lakosságúő városok száma: {a}");

            Console.WriteLine("2.E feladat");

            Console.WriteLine("Adjon meg egy várost!");
            string bekert = Console.ReadLine();

            bool b = false;
            foreach(Varos item in varosok)
            {
              if (item.Nev == bekert)
                {
                   Console.WriteLine($"{item.Nev}, alapitva: {item.AlapitasEve}, lakosság: {item.Lakossag}, területe: {item.Terulet} hektár");
                   b = true;
                }   
            }
            if(b == false)
            {
                Console.WriteLine("Nincs ilyen város a listában!");
            }




            Console.ReadKey();
        }
    }
}
