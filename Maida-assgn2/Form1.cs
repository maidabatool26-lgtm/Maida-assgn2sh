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
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnQuestion1_Click(object sender, EventArgs e)
        {
            Question1Form f1 = new Question1Form();
            f1.Show();
        }

        private void btnQuestion2_Click(object sender, EventArgs e)
        {
            Question2Form f2 = new Question2Form();
            f2.Show();
        }

        private void btnQuestion3_Click(object sender, EventArgs e)
        {
            Question3Form f3 = new Question3Form();
            f3.Show();
        }

        private void btnQuestion4_Click(object sender, EventArgs e)
        {
            Question4Form f4 = new Question4Form();
            f4.Show();
        }
    }
}
