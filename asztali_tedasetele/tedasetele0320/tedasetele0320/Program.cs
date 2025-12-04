using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace tedasetele0320
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Animal> animals = new List<Animal>();

            Duck newDuck = new Duck("Duckie", 2, 0);
            animals.Add(newDuck);

            animals.Add(new Duck("Hipi", 1, 5));

            foreach(Animal animal in animals)
            {
                Console.WriteLine(animal);
            }

            newDuck.Fly();


            newDuck.Sound();

            Duck temp = animals[1] as Duck;
            temp.CanFly = false;


            foreach(Animal animal in animals)
            {
                Console.WriteLine(animal);
                if(animal is Duck)
                {

                    Duck thisduck = (Duck)animal;
                    thisduck.Sound();
                    thisduck.Walk();
                    thisduck.Fly();
                }
            }
        }

    }
}
