using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Maida_assgn2
{
    public partial class Question2Form : Form
    {
        public Question2Form()
        {
            InitializeComponent();
            txtPassword.PasswordChar = '*';
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text;
            string password = txtPassword.Text;

            if (username == "admin" && password == "1234")
            {
                // Login successful
                HomeForm home = new HomeForm(username);
                home.Show();
                this.Hide(); // Login form hide
            }
            else
            {
                lblError.Text = "Invalid username or password!";
                lblError.ForeColor = System.Drawing.Color.Red;
            }

        }

        private void Question2Form_Load(object sender, EventArgs e)
        {

        }
    }
}
