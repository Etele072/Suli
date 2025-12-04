using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace tedasetele_1120
{






    public partial class Form1 : Form
    {
        public class EU
        {
            public string Orszag;
            public DateTime Csatlakozas;


            public EU(string osz, string csat)
            {
                Orszag = osz;
                Csatlakozas = DateTime.Parse(csat);
            }
        }

        public static List<EU> eusok = new List<EU>();
        public Form1()
        {
            InitializeComponent();
        }

        static void Beolvas()
        {
            StreamReader sr = new StreamReader("eusok.txt");
            while (!sr.EndOfStream)
            {
                string[] line = sr.ReadLine().Split(';');
                EU eusorszagok = new EU(line[0], line[1]);
                eusok.Add(eusorszagok);
                
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Beolvas();

            foreach (var item in eusok)
            {
                richTextBox1.Text += $"{item.Orszag} - {item.Csatlakozas.ToShortDateString()} \n";
                richTextBox1.Enabled = false;
            }
            button1.Enabled = false;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            label1.Text = $"Tagállamok száma: {eusok.Count} db";
        }

        private void button3_Click(object sender, EventArgs e)
        {
            int db = 0;
            foreach (var item in eusok)
            {
                if (item.Csatlakozas.Year == 2007)
                {
                    db++;
                }
            }
            label2.Text = $"2007-ben {db} ország csatlakozott";
        }

        private void button4_Click(object sender, EventArgs e)
        {
            foreach (var item in eusok)
            {
                if (item.Orszag == "Magyarország")
                {
                    label3.Text = $"Magyarország csatlakozásának dátuma: {item.Csatlakozas.ToShortDateString()}";
                }
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            foreach(var item in eusok)
            {
                bool volte = false;
                if(item.Csatlakozas.Month == 5)
                {
                    volte = true;
                }
                if (volte)
                {
                    label4.Text = $"Volt májusban csatlakozás";
                }
            }
        }

        private void button6_Click(object sender, EventArgs e)
        {
            DateTime legkesobbi = DateTime.Parse("1950.01.01");

            foreach (var item in eusok)
            {
                if(item.Csatlakozas > legkesobbi)
                {
                    legkesobbi = item.Csatlakozas;
                }
            }
            foreach (var item in eusok)
            {
                if(item.Csatlakozas == legkesobbi)
                {
                    label5.Text = $"Legutoljára csatlakozott ország: {item.Orszag}";
                }
            }
        }

        private void button7_Click(object sender, EventArgs e)
        {
            var statisztika = eusok
                .GroupBy(c => c.Csatlakozas.Year)
                .OrderBy(g => g.Key);

            foreach (var ev in statisztika)
            {
                label6.Text += $"{ev.Key}: {ev.Count()} ország\n";
            }
            button7.Enabled = false;
        }
    }
}
