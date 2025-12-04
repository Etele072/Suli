using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace tedasetele125
{
    public partial class FormRegister : Form
    {
        public FormRegister()
        {
            InitializeComponent();
        }

        private void FormRegister_Load(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void Login2_Click(object sender, EventArgs e)
        {
            FormLogin login = new FormLogin();
            login.Show();
        }

        private void Register2_Click(object sender, EventArgs e)
        {
            if(UserName2 != null)
            {
                if(Password2.Text == Password3.Text)
                {
                    foreach(var i in User.users)
                    {
                        if(i.UserName == UserName2.Text)
                        {
                            MessageBox.Show("Ez nem jó", "Hiba");
                            
                        }
                    }
                    User ujUser = new User();
                    ujUser.UserName = UserName2.Text;
                    ujUser.Password = Password2.Text;
                    User.users.Add(ujUser);
                }
                else
                {
                    MessageBox.Show("Nem azonos", "Hiba");
                }
                   
            }
        }
    }
}
