using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace hotdog
{
    internal class Hotdog
    {
        private EVirsli virsli;
        private bool hagymas;
        private int darab;

        public EVirsli Virsli
        {
            get {  return virsli; }
            set 
            {
                if (value is EVirsli)
                {
                    Virsli = value;
                }
                else
                {
                    throw new Exception("Csak virsli lehet a virsli");
                }

            }
        }



        public bool Hagymas
        {
            get { return hagymas; }
            set
            {
                Hagymas = value;
            }
        }

        public int Darab
        {
            get { return darab; }
            set
            {
                if(value < 1 || value > 5)
                {
                    throw new Exception("Nem megfelelő érték");
                }
                Darab = value;
            }
        }

        public Hotdog(EVirsli Virsli, bool Hagymas, int Darab)
        {
            virsli = Virsli;
            hagymas = Hagymas;
            darab = Darab;
        }


        public int Ar()
        {
            int ar = 0;

            switch (virsli)
            {
                case EVirsli.Pulyka:
                    ar =  hagymas ? (450 * darab +200) : (450 * darab);
                    break;
                case EVirsli.Sertés:
                    ar =  hagymas ?  (400 * darab + 200) : (400 * darab);
                    break;
                case EVirsli.Baromfi:
                    ar =  hagymas ? (375 * darab + 200) : (375 * darab);
                    break;
                default:
                    break;
            }

            return ar;
        }
    }


}
