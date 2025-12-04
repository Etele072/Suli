using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bank
{
    internal class Bankbetet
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
        public double Get_LekotesIdeje()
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

        int Hozam(int evek)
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
            return $"Azonosító: {this.azonosito}\nKezdőtőke: {this.Kezdotoke}\nKamatláb: {this.Kamatlab}\n Lekotes ideje: {this.Get_LekotesIdeje()}\n" + (this.Hosszutavu?"Hosszútávú":"Nem Hosszutavu");
        }
        #endregion
    }
}