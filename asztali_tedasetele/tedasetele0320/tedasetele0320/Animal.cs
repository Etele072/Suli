using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace tedasetele0320
{
    internal abstract class Animal
    {
        public string name;
        public int age;

        public string Name
        {
            get { return name; }
            set 
            {
                if(value != null)
                {
                    name = value;
                }   
            }
        }

        public int Age
        {
            get { return age; }
            set
            {
                if (value is int)
                {
                    age = value;
                }
            }
        }

        public abstract void Bith();

        public Animal()
        {

        }

        protected Animal(string name, int age)
        {
            this.name = name;
            this.age = age;
        }
    }
}
