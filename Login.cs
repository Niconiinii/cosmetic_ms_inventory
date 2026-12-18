using System;
using System.Windows.Forms;

namespace Cosmetic_Shop_MS
{
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
        }

        

        private void CrossBtn_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void ResetBtn_Click(object sender, EventArgs e)
        {
            UNameTb.Text = " ";
            PasswordTb.Text = " ";
        }

        private void LogBtn_Click(object sender, EventArgs e)
        {
            if (UNameTb.Text == "admin" && PasswordTb.Text == "1234")
            {
                dashboard dash = new dashboard();
                dash.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Invalid Login");
            }
        }


    }

}

