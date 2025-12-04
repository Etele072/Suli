namespace Orszagok
{
    internal class Program
    {

        static Ekontinens SetKontinens(string input)
        {
            switch (input)
            {
                case "Ázsia":
                    return Ekontinens.Ázsia;
                case "Európa":
                    return Ekontinens.Európa;
                case "Afrika":
                    return Ekontinens.Afrika;
                case "Észak-Amerika":
                    return Ekontinens.Észak_Amerika;
                case "Dél-Amerika":
                    return Ekontinens.Dél_Amerika;
                case "Ausztrália és Óceánia":
                    return Ekontinens.Ausztrália_és_Óceánia;
                case "Európa és Ázsia":
                    return Ekontinens.Európa_és_Ázsia;
                default:
                    throw new Exception("Hibás Kontinens");
            }
        }
        static void Main(string[] args)
        {

            List<Orszag> orszagok = new List<Orszag>();
            StreamReader sr = new StreamReader("Orszagok.csv");

            while (!sr.EndOfStream)
            {
                string[] sor = sr.ReadLine().Split(';');
                Orszag ujorszag = new Orszag();
                ujorszag.Nev = sor[0];
                ujorszag.Terulet = Convert.ToDouble(sor[1]);
                ujorszag.Lakossag = Convert.ToInt32(sor[2]);
                ujorszag.Kontinens = SetKontinens(sor[3]);
                ujorszag.Alapitaseve = int.Parse(sor[4]);
                orszagok.Add(ujorszag);
            }

            Console.WriteLine("Az országok száma: ",orszagok.Count);


            long ossz = 0;
            foreach (Orszag orszag in orszagok)
            {
                ossz += orszag.Lakossag;
            }
            Console.WriteLine("Összlakosságg:" + ossz);


            Orszag legnagyobb = orszagok[0];
            foreach (Orszag aktualis in orszagok)
            {
                if (aktualis.Terulet >= legnagyobb.Terulet) 
                {
                    legnagyobb = aktualis;
                }
            }
            Console.WriteLine("A legnagyobb ország: " + legnagyobb.Nev);


            Orszag legnepesebb = orszagok[0];
            foreach (Orszag aktualis in orszagok)
            {
                if (aktualis.Lakossag >= legnepesebb.Lakossag)
                {
                    legnepesebb = aktualis;
                }
            }
            Console.WriteLine($"A legnépesebb ország:  {legnepesebb.Nev} \nNépessége:{legnepesebb.Lakossag}fő");

            Console.WriteLine("Adjon meg egy kontinenst: ");
            Ekontinens kontinens = SetKontinens(Console.ReadLine());

            foreach(Orszag aktualis in orszagok)
            {
                if (aktualis.Kontinens == kontinens)
                {
                    Console.WriteLine($"{aktualis.Nev}, {aktualis.Terulet}km2, {aktualis.Lakossag}Fő     ");
                }
            }




            Console.ReadKey();
        }
    }
}
