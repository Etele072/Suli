using System.ComponentModel;

namespace filmek
{
    public class Film
    {
        public string Rendező;
        public string Cim;
        public DateTime Premier;
        public string Kategoria;
        public double Ertekeles;
        public int Korhatar;
        public bool Feliratos;
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Film> filmek = new List<Film>();
            StreamReader sr = new StreamReader("filmek.csv");


            while (!sr.EndOfStream)
            {
                string[] sor = sr.ReadLine().Split(';');
                Film ujfilm = new Film();

                ujfilm.Rendező = sor[0];
                ujfilm.Cim = sor[1];
                ujfilm.Premier = DateTime.Parse(sor[2] + "." + sor[3] + "." + sor[4]);
                ujfilm.Kategoria = sor[5];
                ujfilm.Ertekeles = double.Parse(sor[6]);
                ujfilm.Korhatar = int.Parse(sor[7]);
                ujfilm.Feliratos = sor[8] == "feliratos" ? true : false;
                filmek.Add(ujfilm);
            }

            DateTime JelenlegiDatum = DateTime.Parse("2021.12.01");

            foreach (var aktualis in filmek)
            {
              
                if(aktualis.Premier > JelenlegiDatum)
                {
                    Console.WriteLine($"{aktualis.Rendező} - {aktualis.Cim} premier:{aktualis.Premier}");
                }
            }
            Console.WriteLine("Add meg egy rendező nevét: ");
            string bekert = Console.ReadLine();

            Vane(filmek, bekert);

            foreach( var aktualis in filmek)
            {
                if(Vane(filmek,bekert) && aktualis.Rendező == bekert)
                {
                    Console.WriteLine($"{aktualis.Cim}  premier: {aktualis.Premier.Year}");
                }
           
            }
            if (Vane(filmek, bekert) == false)
            {
                Console.WriteLine("Nincs filmje a rendezőnek.");
            }



            static bool Vane(List<Film> lista, string rendezo)
            {
                bool van = false;
                foreach(var a in lista)
                {
                    if (a.Rendező == rendezo)
                    {
                        van = true;
                    }

                }
                return van;
            }


            static void eljaras(List<Film> lista,List<Film> aktualis,string kategoria)
            {
                foreach(var a in lista)
                {
                    if(a.Kategoria.Contains(kategoria))
                    {
                        aktualis.Add(a);
                    }
                }
            }

            List<Film> scifi = new List<Film>();
            eljaras(filmek,scifi, "sci-fi");

            Console.WriteLine("Sci-fi filmek: ");

            foreach (Film a in scifi)
            {
                if(a.Feliratos)
                Console.WriteLine($"{a.Rendező}  {a.Cim}  feliratos");
                else
                {
                    Console.WriteLine($"{a.Rendező}  {a.Cim}  szinkronos");
                }
            }


            Console.ReadKey();
        }
    }
}
