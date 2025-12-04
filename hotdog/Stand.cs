using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace hotdog
{
    internal class Stand
    {
        static void Vasarol(Hotdog hotdog)
        {
            Console.WriteLine($"Ár: {hotdog.Ar()} Darab: {hotdog.Darab} Hagymás: {hotdog.Hagymas}  Virsli típusa: {hotdog.Virsli}");
        }
       
        static List<Hotdog> hotdogs = new List<Hotdog>();
    }
}
