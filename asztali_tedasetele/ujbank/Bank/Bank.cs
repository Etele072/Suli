using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bank
{
    internal class Bank
    {
        #region Mezők és propertyk


        protected List<Bankbetet> bankbetetek = new List<Bankbetet>();
        public List<Bankbetet> Bankbetetek
        {
            get
            {
                return bankbetetek;
            }
            set
            {
                bankbetetek = value;
            }
        }
        private string bankneve;

        public string Bankneve
        {
            get { return bankneve; }
            set { bankneve = value; }
        }



        #endregion


        #region Metódusok

        public void BankBetetHozzaad(Bankbetet bankbetet)
        {
            foreach (Bankbetet betet in Bankbetetek)
            {
                if (betet == bankbetet)
                {
                    throw new Exception("Már van ilyen bankbetét");
                }
            }

            List<Bankbetet> temp = Bankbetetek;
            temp.Add(bankbetet);
            Bankbetetek = temp;
        }

        #endregion

        #region Lekerdezesek

        public List<Bankbetet> MagasKezdotoke
        {
            get 
            {
                List<Bankbetet> temp = new List<Bankbetet>();
                foreach(Bankbetet bankbetet in Bankbetetek)
                {

                    if(bankbetet.Kezdotoke > 5000000)
                    {
                        temp.Add(bankbetet);
                    }
                }
                return temp;
            }
        }

        public List<Befektetesi_Jegy> BefektetesiJegyek(int ertek)
        {

            List<Befektetesi_Jegy> temp = new List<Befektetesi_Jegy>();

            foreach(Bankbetet bankbetet in Bankbetetek)
            {
                if(bankbetet is Befektetesi_Jegy)
                {
                    if (bankbetet.Hozam(1) > ertek)
                    {
                        temp.Add(bankbetet as Befektetesi_Jegy);
                    }
                }
            }








            return temp;

        }


        public Bankbetet Bankbetet(int id)
        {
            for(int  i = 0; i < Bankbetetek.Count; i++)
            {
                if(i == id)
                {
                    return Bankbetetek[id];
                }
            }
            throw new Exception("Nem létezik ilyen geci");
        }


        public Befektetesi_Jegy Legmagasabb
        {
            get
            {
                int legmagasabbhozam = 0;
                Befektetesi_Jegy legmagasabb = null;
                foreach(Bankbetet item in Bankbetetek)
                {
                    if(item is Befektetesi_Jegy)
                    {

                        Befektetesi_Jegy temp = item as Befektetesi_Jegy;
                        if(temp.Kockazat == Ekockazat.Magas)
                        {
                            int hozam = item.Hozam(1);
                            if (hozam > legmagasabbhozam)
                            {
                                legmagasabbhozam = hozam;
                                legmagasabb = item as Befektetesi_Jegy;
                            }
                        }       
                    }
                }
                return legmagasabb;
            }
        } 



        #endregion

    }
}
