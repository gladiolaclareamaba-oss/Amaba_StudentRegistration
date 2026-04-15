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
    public partial class Student_List : Form
    {
        public Student_List()
        {
            InitializeComponent();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            string path = Path.Combine(Application.StartupPath, "C:\\Users\\Gelay\\source\\repos\\TaskMaster3\\StudentRegistration\\StudentRegistration");

            if (File.Exists(path))
            {
                string json = File.ReadAllText(path);

                if (!string.IsNullOrEmpty(json))
                {
                    List<Student> students = JsonSerializer.Deserialize<List<Student>>(json);

                    dataGridView1.DataSource = students;
                    dataGridView1.AutoGenerateColumns = true;
                }
            }

        }
    }
}

