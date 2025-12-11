using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class Form1 : Form
    {
        private static List<Pilota> pilotak = new List<Pilota>();
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            StreamReader sr = new StreamReader("pilotak.csv");
            sr.ReadLine();

            try
            {
                while (!sr.EndOfStream)
                {
                    string[] line = sr.ReadLine().Split(';');
                    Pilota ujpilota = new Pilota(line);
                    pilotak.Add(ujpilota);
                }
                MessageBox.Show("Sikeres fájlbeolvasás");
            }
            catch
            {
                MessageBox.Show("Sikertelen fájlbeolvasás");
                throw;
            }
            button1.Enabled = false;

        }

        private void button2_Click(object sender, EventArgs e)
        {
            richTextBox1.Text += $"3.Feladat \n{pilotak.Count.ToString()} \n";
            button2.Enabled = false;
        }

        private void button3_Click(object sender, EventArgs e)
        {

            richTextBox1.Text += $"4.Feladat \n{pilotak.Last().Nev}\n";
            button3.Enabled = false;
        }

        private void button4_Click(object sender, EventArgs e)
        {
            richTextBox1.Text += "\n5.Feladat";
            foreach (var i in pilotak)
            {
                if(i.szuletesi_datum < DateTime.Parse("1901-01-01"))
                {
                    richTextBox1.Text += $"\n{i.nev} ({i.szuletesi_datum.ToShortDateString()})\n";
                }
            }
            button4.Enabled = false;
        }

        private void button5_Click(object sender, EventArgs e)
        {
            int legkisebb = 100;
            foreach(var i in pilotak)
            {
                if(i.rajtszam != 0)
                {
                    if(i.rajtszam < legkisebb)
                    {
                        legkisebb = i.rajtszam;
                    }
                }
            }

            foreach(var i in pilotak)
            {
                if(i.rajtszam == legkisebb)
                {
                    richTextBox1.Text += $"6.Feladat\n{i.Nemzetiseg}\n";
                }
            }

            button5.Enabled = false;
        }

        private void button6_Click(object sender, EventArgs e)
        {
            richTextBox1.Text += $"7.Feladat\n";
            var statisztika = pilotak
                .GroupBy(c => c.Rajtszam);

            foreach(var i in statisztika)
            {
                if(i.Count()>1 && i.Key != 0)
                {
                    richTextBox1.Text += $" {i.Key} ";
                }
            }
        }
    }

    class Pilota
    {
        public string nev;
        public DateTime szuletesi_datum;
        public string nemzetiseg;
        public int rajtszam;


        public string Nev { get { return nev; } set { nev = value; } }
        public DateTime Szuletesi_datum { get { return szuletesi_datum; } set { szuletesi_datum = value; }  }
        public string Nemzetiseg { get { return nemzetiseg; }set { nemzetiseg = value; }}
        public int Rajtszam { get { return rajtszam; } set { rajtszam = value; } }
        public Pilota(string[] adatok)
        {
            Nev = adatok[0];
            Szuletesi_datum = DateTime.Parse(adatok[1]);
            Nemzetiseg = adatok[2];
            if (adatok[3] != "")
            {
                Rajtszam = int.Parse(adatok[3]);
            }
            else
            {
                Rajtszam = 0;
            }
        }
    }
}
