using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security;
using System.Text;
using System.Threading.Tasks;

namespace Bank
{
    public class Bankbetet
    {
        #region Mezők és property-k

        private string azonosito;
        private int kezdotoke;
        private bool kezdotokeIsSet=false;
        private double kamatlab;
        private int lekotesIdeje;

        public string Azonosito
        {
            get { return azonosito; }
            private set
            {
                if (value is null)
                {
                    throw new Exception("Az azonosito nem lejet null");
                }
                else if (value == "")
                {
                    throw new Exception("Az azonosito nem lehet 0");
                }
                azonosito = value;
            }



        }
        public int Kezdotoke
        {
            get { return kezdotoke; }
            private set
            {
                if (value<50000 || value>100000000)
                {
                    throw new Exception("Nem megengedett kezdotoke");
                }
                if (!kezdotokeIsSet)
                {
                    kezdotoke = value;
                    kezdotokeIsSet = true;
                }
                if (kezdotokeIsSet)
                {
                    throw new Exception("A kezdotoke mar be van alllitva");
                }
            }
        }
        public double Kamatlab
        {
            get { return kamatlab; }
            private set
            {
                if (value < 0.1 || value > 0.99)
                {
                    throw new Exception("Nem megfelelo kamatláb");
                }
                kamatlab = value;
            }
        }
        public virtual double Get_LekotesIdeje()
        {
            return lekotesIdeje;
        }
        private void Set_LekotesIdeje(int value)
        {
            if (value<1 || value>20)
            {
                throw new Exception("Ervenytelen bekotesi ido");
            }
        }
        public bool Hosszutavu
        {
            get
            {
                if (Get_LekotesIdeje()>10)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
        }
        #endregion

        #region Konstruktorok

        public Bankbetet(string azonosito, int kezdotoke,double kamatlab, int lekotesIdeje)
        {
            this.Kamatlab = kamatlab;
            this.Kezdotoke = kezdotoke;
            this.Kamatlab = kamatlab;
            this.Set_LekotesIdeje(lekotesIdeje);
        }

        public Bankbetet(string azonosito, int kezdotoke, double kamatlab)
        {
            new Bankbetet(azonosito, kezdotoke, kamatlab );
        }
        #endregion

        #region Metódusok

        public virtual int Hozam(int evek)
        {
            if (evek>this.Get_LekotesIdeje())
            {
              return Convert.ToInt32(this.Kezdotoke * (Math.Pow(1+(Kamatlab/100),evek)));
            }
            else
            {
              return Convert.ToInt32(this.Kezdotoke * (Math.Pow(1 + (Kamatlab / 100), evek)) - (this.Get_LekotesIdeje()-evek)*this.Kezdotoke/100);
            }
        }

        public override string ToString()
        {
            return $"Azonosító: {this.Azonosito}\nKezdőtőke: {this.Kezdotoke}\nKamatláb: {this.Kamatlab}\n Lekotes ideje: {this.Get_LekotesIdeje()}\n" + (this.Hosszutavu?"Hosszútávú":"Nem Hosszutavu");
        }

        public override bool Equals(object obj)
        {
            if (obj == null) return false;
            if (obj.GetType() != this.GetType()) return false;
            Bankbetet bankbetet = obj as Bankbetet;
            if (bankbetet.Azonosito != this.Azonosito) return false;
            return true;
        }
        #endregion
    }
    public class Befektetesi_Jegy:Bankbetet
    {
        #region Mezők és propertyk
        private string reszvenyAlap;
        private float minimumHozam;
        private float maximumHozam;
        private Ekockazat kockazat;

        public Befektetesi_Jegy(string azonosito, int kezdotoke, double kamatlab, int lekotesIdeje) : base(azonosito, kezdotoke, kamatlab, lekotesIdeje)
        {
        }

        public string ReszvenyAlap
        {
            get { return reszvenyAlap; }
            private set
            {
                if (value == null)
                {
                    throw new Exception("A reszevenyalap nem lehet null");
                }
                else if (value == " ")
                {
                    throw new Exception("A reszvenyalap nem lehet ures");
                }
            }
        }

        public float Minimumhozam
        {
            get { return minimumHozam; }
            set
            {
                if (value < 0.01 || value > 0.5)
                {
                    throw new Exception("A minimum hozam nem lehet 0.01 nel kisebb es 0.5 nel nagyobb");
                }
            }
        }
        public float Maximumhozam
        {
            get { return maximumHozam; }
            set
            {
                if (value < minimumHozam || value > 0.99)
                {
                    throw new Exception("A maximum hozam nem lehet a minimumhozamnal kisebb es 0.99 nel nagyobb");
                }
            }
        }

        public Ekockazat Kockazat
        {
            get { return kockazat; }
            set 
            {
                switch (value) 
                {
                    case Ekockazat.Alacsony:
                        this.kockazat = Ekockazat.Alacsony;
                        return;
                    case Ekockazat.Mersekelt:
                        this.kockazat = Ekockazat.Mersekelt;
                        return;
                    case Ekockazat.Magas:
                        this.kockazat = Ekockazat.Magas;
                        return;
                    default: throw new Exception("Nincs ilyen kockázati faktor");
                }

            }
        }

        #endregion

        // region Metódusok

        public override double Get_LekotesIdeje()
        {
            throw new Exception("Nem értelmezhetŐ");
        }

        public override int Hozam(int evek)
        {
            Random rnd = new Random();

            int vegosszeg = 0;
            for (int i = 0; i < evek; i++)
            {
                float hozam = rnd.NextSingle() * minimumHozam - maximumHozam;
                vegosszeg += Convert.ToInt32(this.Kezdotoke * (Math.Pow(1 + (hozam / 100), evek)));
            }
            return vegosszeg;
        }


    }
}