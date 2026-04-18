using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace StudentInfo
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // Simple validation
            if (txtStudentID.Text == "" || txtFirstName.Text == "" || txtLastName.Text == "")
            {
                MessageBox.Show("Please fill in all fields.");
                return;
            }

         StudentInfo student = new StudentInfo(
         textBox1.Text, // Student ID
         textBox2.Text, // First Name
         textBox3.Text  // Last Name
         
         );


            listBox1.Items.Add(student.StudentID);
            listBox2.Items.Add(student.FirstName);
            listBox3.Items.Add(student.LastName);
           
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
        }
    }
}