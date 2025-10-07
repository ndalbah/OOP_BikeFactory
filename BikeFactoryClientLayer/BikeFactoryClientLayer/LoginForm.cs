using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BikeFactoryClientLayer
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
        }

        private void buttonLogin_Click(object sender, EventArgs e)
        {
            if (this.textBoxUsername.Text == "user1" && this.textBoxPassword.Text == "123")
            {
                Form1 myMainForm = new Form1();
                this.Hide();

                myMainForm.ShowDialog();

                this.Dispose();
            }
            else
            {
                MessageBox.Show("Username or password incorrect. \n\tPlease try again");
                this.textBoxUsername.Clear();
                this.textBoxPassword.Clear();
                this.textBoxUsername.Focus();
            }
        }
    }
}
