using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace tedasetele_dolgozat2
{
    public partial class Form1 : Form
    {

        

        static List<Focista> Beolvas(string path)
        {
            StreamReader sr = new StreamReader(path);
            while (!sr.EndOfStream)
            {
                var sor = sr.ReadLine().Split(';');
                Focista ujfocista = new Focista(sor[0], sor[1], sor[2], sor[3]);
                Focista.focistak.Add(ujfocista);
            }



            return Focista.focistak;
        }



        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Beolvas("focistak.csv");

           
        }

        private void button2_Click(object sender, EventArgs e)
        {

        }

        private void richTextBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click_1(object sender, EventArgs e)
        {
            this.Visible = false;
            Form2 form2 = new Form2();
            form2.ShowDialog();

        }
    }
}
