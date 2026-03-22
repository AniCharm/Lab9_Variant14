using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using StudentsApp.Model; 

namespace StudentsApp
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            using (var db = new ModelEF())
            {
                var students = db.Students.ToList();
                dataGridView1.DataSource = students;
                dataGridView1.Columns["Photo"].Visible = false; // скрываем фото в таблице
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form2AddData form2 = new Form2AddData();
            form2.Show();
            Hide();
        }
    }
}
