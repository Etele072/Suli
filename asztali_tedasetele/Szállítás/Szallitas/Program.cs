namespace Szallitas
{
    internal class Program
    {
        static void Main(string[] args)
        {
            
            int[] tomeg = { 16, 8, 9, 4, 3, 2, 4, 7, 7, 12, 3, 5, 4, 3, 2 };


            int osszes = 0;
            foreach(int i in tomeg)
            {
                osszes += i;
            }

            Console.WriteLine("2. feladat");
            Console.WriteLine($"A tárgyak tömegének összege: {osszes}kg");


            int dobozokszama = 0;
            int max = 0;


            Console.WriteLine("3.feladat");
            Console.Write("A dobozok tartalmának tömege(kg): ");
            foreach (int j in tomeg)
            {
                max += j;
                if(max + j >= 20)
                {
                    Console.Write(max + " ");
                    dobozokszama++;
                    max = 0;
                }
            }

            Console.WriteLine(max);
            dobozokszama++;
            max = 0;

            Console.WriteLine("A szükséges dobozok száma: " + dobozokszama);










            Console.ReadKey();
        }
    }
}
