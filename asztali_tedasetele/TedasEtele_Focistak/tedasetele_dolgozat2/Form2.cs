using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace tedasetele_dolgozat2
{




    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {


            string nemzet = textBox1.Text;
            richTextBox1.Text += $"\n5.Feladat \nIrjon be egy nemzetiseget:\n{nemzet}\n\n";


            foreach (var i in Focista.focistak)

            {
                if (nemzet == i.Nemzetiseg)
                {
                    richTextBox1.Text += $"\n {i}";
                }
            }

        }

        private void Form2_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            int legidosebb = 2000;
            foreach (var i in Focista.focistak)
            {
                if (i.SzuletesiEv < legidosebb)
                {
                    legidosebb = i.SzuletesiEv;
                }
            }
            foreach (var i in Focista.focistak)
            {
                if (i.SzuletesiEv == legidosebb)
                    richTextBox1.Text += $"3.feladat:  \nAz adatszerkezet {Focista.focistak.Count.ToString()} peldanyt tartalmaz\n4.Feladat \nA legidosebb jatekos: {i}\n";
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            string poszt = textBox2.Text;
            richTextBox1.Text += $"\n\n6.Feladat \nIrjon be egy posztot:\n{poszt}\n";


            foreach (var i in Focista.focistak)
            {
                if (poszt == i.Poszt)
                {
                    richTextBox1.Text += $"\n{i}";
                }
            }
        }
    }
}
