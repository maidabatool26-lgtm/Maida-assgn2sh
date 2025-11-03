using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace Maida_assgn2
{
    public partial class HomeForm : Form
    {
        public HomeForm(string username)
        {
            InitializeComponent();
            lblWelcome.Text = "Welcome, " + username + "!";
            this.BackColor = System.Drawing.Color.LightBlue;
        }
        private void btnProfile_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Profile button clicked!");
        }

        private void btnSettings_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Settings button clicked!");
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            // Return to login form
            Question2Form login = new Question2Form();
            login.Show();
            this.Close();
        }

        private void HomeForm_Load(object sender, EventArgs e)
        {

        }
    }
}
