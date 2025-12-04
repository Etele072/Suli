using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ZH2_NAP_APP
{
    internal class Mosogep : Nagygep, IMosogep
    {
        private int maxtoltotomeg;
        private int maxfordulat;

        public Mosogep(string gyarto, string tipus) : base(gyarto, tipus)
        {
        }

        public override int Relevancia => throw new NotImplementedException();

        public int MaxToltotomeg
        {
            get => maxtoltotomeg;
            private set
            {
                if(value >= 5 && value <= 11)
                {
                    maxtoltotomeg = value;
                }
                else if(value > 11)
                {
                    throw new NagyMaximalisToltotomegException();
                }
            }
        }
        


        public int MaxFordulat
        {
            get => maxfordulat;

            private set
            {
                if(value % 100 == 0)
                {
                    if (value >= 800 && value <= 1400)
                    {
                        maxfordulat = value;
                    }
                }
                else
                {
                    throw new MaxialisFordulatSzamNemErvenyesException();
                }

            }
        }

        public override object Clone()
        {
            throw new NotImplementedException();
        }

        public override double Hatekonysag()
        {
            throw new NotImplementedException();
        }
    }
}
