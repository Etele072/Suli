namespace Benzinkut
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        public void button2_Click(object sender, EventArgs e)
        {
            string jarmutipus = richTextBox1.Text;
            string vane = richTextBox3.Text;
            int uzemenyagtipus = int.Parse(richTextBox4.Text);
            int mennyiseg = int.Parse(richTextBox2.Text);

            int eredmeny = 0;
            int husegpontok = 0;
            if (jarmutipus == "magán" && uzemenyagtipus == 100)
            {
                eredmeny = mennyiseg * 830;
                label12.Text = eredmeny.ToString();

                if(vane == "van")
                {
                    husegpontok = mennyiseg * 5;
                    label11.Text = husegpontok.ToString();
                }
            }
            else if (jarmutipus == "magán" && uzemenyagtipus == 95)
            {
                eredmeny = mennyiseg * 480;
                label12.Text = eredmeny.ToString();

                if (vane == "van")
                {
                    husegpontok = mennyiseg;
                    label11.Text = husegpontok.ToString();
                }
            }
            else if(jarmutipus == "céges" && uzemenyagtipus == 95)
            {
                eredmeny = mennyiseg * 800;
                label12.Text = eredmeny.ToString();

                if (vane == "van")
                {
                    husegpontok = mennyiseg;
                    label11.Text = husegpontok.ToString();
                }
            }
            else if (jarmutipus == "céges" && uzemenyagtipus == 100)
            {
                eredmeny = mennyiseg * 830;
                label12.Text = eredmeny.ToString();
                if(vane == "van")
                {
                    husegpontok = mennyiseg * 5;
                    label11.Text = husegpontok.ToString();
                }

            }

        }

        public void button6_Click(object sender, EventArgs e)
        {

        }

        public void button4_Click(object sender, EventArgs e)
        {

        }

        public void button5_Click(object sender, EventArgs e)
        {

        }


    }
}
