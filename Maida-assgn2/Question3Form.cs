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
    public partial class Question3Form : Form
    {
        public Question3Form()
        {
            InitializeComponent();
            this.Text = "Quiz Application-Maida";
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void Question3Form_Load(object sender, EventArgs e)
        {

        }

        private void btnSubmit_Click(object sender, EventArgs e)
        {
            int score = 0;

            // Question 1: What is 2+2? (Correct: 4 - radioButton2)
            if (radioButton2.Checked)
                score++;

            // Question 2: Capital of France? (Correct: Paris - radioButton5)  
            if (radioButton5.Checked)
                score++;

            // Question 3: Largest planet? (Correct: Jupiter - radioButton9)
            if (radioButton9.Checked)
                score++;

            // Show result
            string resultMessage = $"Quiz Completed!\n\n" +
                                 $"Your Score: {score}/3\n" +
                                 $"Percentage: {(score * 100) / 3}%\n\n";

            if (score == 3)
                resultMessage += "Excellent! Perfect score! 🎉";
            else if (score == 2)
                resultMessage += "Good job! 👍";
            else if (score == 1)
                resultMessage += "Keep practicing! 💪";
            else
                resultMessage += "Don't worry, try again! 😊";

            MessageBox.Show(resultMessage, "Quiz Result",
                          MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
