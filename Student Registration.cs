using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Student_Registration_Form
{
    public partial class Student_Registration : Form
    {
        public Student_Registration()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {

            Student student = new Student()
            {
                FirstName = textBox1.Text,
                LastName = textBox2.Text,
                Address = textBox4.Text,
                Gender = comboBox1.Text,
                Course = comboBox2.Text,
                BirthDate = dateTimePicker1.Value.ToShortDateString()
            };

            string path = Path.Combine(Application.StartupPath, "C:\\Users\\Gelay\\source\\repos\\TaskMaster3\\StudentRegistration\\StudentRegistration.txt");

            

            string json = JsonSerializer.Serialize(student, new JsonSerializerOptions { WriteIndented = true });

            File.WriteAllText(path, json);

            MessageBox.Show("Student successfully registered!");

            Student_List list = new Student_List();
            list.Show();

            this.Hide();
        }



        private void button2_Click(object sender, EventArgs e)
        {

        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void comboBox3_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void textBox5_TextChanged(object sender, EventArgs e)
        {

        }

        private void button5_Click(object sender, EventArgs e)
        {

        }
    }
}
