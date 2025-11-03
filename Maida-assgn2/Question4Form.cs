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
    public partial class Question4Form : Form
    {

        private List<Student> students = new List<Student>();
        public Question4Form()
        {
            InitializeComponent();
            this.Text = "Student System by Maida";
        }

        private void Question4Form_Load(object sender, EventArgs e)
        {

        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            string name = txtName.Text;
            string age = txtAge.Text;
            string className = txtClass.Text;

            if (!string.IsNullOrEmpty(name) && !string.IsNullOrEmpty(age))
            {
                // New student add karo
                students.Add(new Student { Name = name, Age = age, Class = className });

                MessageBox.Show("Student added successfully!", "Success",
                              MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearFields();
            }
            else
            {
                MessageBox.Show("Please enter student name and age!", "Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

        }

        private void button2_Click(object sender, EventArgs e)
        {
            dataGridView1.DataSource = null;
            dataGridView1.DataSource = students;

        }
        private void ClearFields()
        {
            txtName.Clear();
            txtAge.Clear();
            txtClass.Clear();
        }
    }
    public class Student
    {
        public string Name { get; set; }
        public string Age { get; set; }
        public string Class { get; set; }
    }
}
