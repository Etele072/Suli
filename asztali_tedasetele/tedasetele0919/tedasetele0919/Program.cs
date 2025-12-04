using System.ComponentModel;
using System.Runtime.Intrinsics.Arm;

namespace tedasetele0919
{
    public class Laptop
    {
        public string Gyarto;
        public string Processzor;
        public DateTime Beszerzes;
        public string Gpu;
        public int Ram;
        public int Tarhely;
        public string Tarhelytipus;
        public bool Kiallitasi;
        public int Ar;


        public Laptop(string gyarto, string processzor, DateTime beszerzes, string gpu, int ram, int tarhely, string tarhelytipus, bool kiallitasi, int ar)
        {
            this.Gyarto = gyarto;
            this.Processzor = processzor;
            this.Beszerzes = beszerzes;
            this.Gpu = gpu;
            this.Ram = ram;
            this.Tarhely = tarhely;
            this.Tarhelytipus = tarhelytipus;
            this.Kiallitasi = kiallitasi;
            this.Ar = ar;
        }
    }

    internal class Program
    {
        static int F3_Akciosar(Laptop laptop)
        {
            double akciosar = laptop.Ar;
            if (laptop.Beszerzes < DateTime.Parse("2022.10.01"))
            {
                akciosar = (laptop.Ar * 0.75);
            }

            if(laptop.Tarhelytipus == "HDD" || laptop.Tarhelytipus == "SSHD")
            {
                akciosar = laptop.Ar - 12000;
            }

            if(laptop.Kiallitasi == true)
            {
                akciosar = laptop.Ar * 0.85;
            }



            return Convert.ToInt32(akciosar);

        }
        static void Main(string[] args)
        {
            List<Laptop> laptopok = new List<Laptop>();

            StreamReader sr = new StreamReader("MP1_2022_23_ZH2_A_input.csv");
            sr.ReadLine();

            while (!sr.EndOfStream)
            {
                string[] line = sr.ReadLine().Split(";");
                Laptop ujlaptop = new Laptop(line[0], line[1], DateTime.Parse(line[2]), line[3], int.Parse(line[4]), int.Parse(line[5]), line[6], line[7] == "igen" ? true : false, int.Parse(line[8]));
                laptopok.Add(ujlaptop);

            }

            int osszar = 0;
            int osszdb = 0;


            foreach(Laptop a in laptopok)
            {
                if(a.Beszerzes <= DateTime.Parse("2022.12.27") && a.Beszerzes >= DateTime.Parse("2022.12.25"))
                {
                    Console.WriteLine($"{a.Gyarto} - {a.Processzor} - {a.Ram} - {a.Tarhely} - {a.Gpu}");
                    osszdb++;
                    osszar += a.Ar;
                }


            }

            int atlag = osszar / osszdb;
            Console.WriteLine("Átlag ár: " + atlag);
            




        }
    }
}