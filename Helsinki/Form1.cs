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

namespace Helsinki
{




    public class Versenyzo
    {
        public string name;
        public string countryCode;
        public double teknikai;
        public double komponens;
        public double hibapont;

        public Versenyzo(string[] adatok)
        {
            name = adatok[0];
            countryCode = adatok[1];
            teknikai = double.Parse(adatok[2]);
            komponens = double.Parse(adatok[3]);
            hibapont = double.Parse(adatok[4]);
        }
    }


    public partial class Form1 : Form
    {

        static List<Versenyzo> list;

        public Form1()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            StreamReader sr = null;
            string filepath = "rovidprogram.csv";

            sr.ReadLine();

        }
    }
}
