using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace tedasetele0320
{
    internal class Duck : Animal,ISound,IWalk,Ifly
    {
        private int numberOfEggs;
        private string sound = "Quack";
        
        public int NumberOfEggs
        {
            get => numberOfEggs;
            set => numberOfEggs = value;
        }
        public bool CanFly
        {
            get => CanFly;
            set => CanFly = value;
        }

        public override void Bith()
        {
            Console.WriteLine("The duck is breeding with eggs");
        }

        public void Sound()
        {
            Console.WriteLine("Duck said: " + sound);
        }

        public void Walk()
        {
            Console.WriteLine("The duck walked");
        }

        public void Fly()
        {
            if (this.CanFly)
            {
                Console.WriteLine("The duck flies");
            }
        }

        public Duck(string name, int age, int eggs):base(name,age)
        {
            this.numberOfEggs = eggs;
        }

        public override string ToString()
        {
            return $"Duck: {name} - {age}";
        }

       
    }
}

