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
    public partial class Question1Form : Form
    {
        public Question1Form()
        {
            InitializeComponent();
            this.Text = "Calculator - Maida";
        }

        private void Question1Form_Load(object sender, EventArgs e)
        {
        }
            private void btnAdd_Click_1(object sender, EventArgs e)
        {
            Calculate("+");
        }

        private void btnSubtract_Click(object sender, EventArgs e)
        {
            Calculate("-");
        }

        private void btnMultiply_Click(object sender, EventArgs e)
        {
            Calculate("*");
        }

        private void btnDivide_Click(object sender, EventArgs e)
        {
            Calculate("/");
        }
        

        private void Calculate(string operation)
        {
            if (string.IsNullOrEmpty(txtNum1.Text) || string.IsNullOrEmpty(txtNum2.Text))
            {
                MessageBox.Show("Please enter both numbers!");
                return;
            }

            try
            {
                double num1 = double.Parse(txtNum1.Text);
                double num2 = double.Parse(txtNum2.Text);
                double result = 0;
                string calculation = "";

                if (operation == "+")
                    result = num1 + num2;
                else if (operation == "-")
                    result = num1 - num2;
                else if (operation == "*")
                    result = num1 * num2;
                else if (operation == "/")
                {
                    if (num2 == 0)
                    {
                        MessageBox.Show("Cannot divide by zero!");
                        return;
                    }
                    result = num1 / num2;
                }

                calculation = $"{num1} {operation} {num2} = {result}";
                lblResult.Text = $"Result: {result}";
                listBoxHistory.Items.Add(calculation);
            }
            catch (Exception)
            {
                MessageBox.Show("Please enter valid numbers!");
            }
        }

        private void btnClear_Click_1(object sender, EventArgs e)
        {
            txtNum1.Text = "";
            txtNum2.Text = "";
            lblResult.Text = "Result: ";
            listBoxHistory.Items.Clear();
        }

        
    }
}


