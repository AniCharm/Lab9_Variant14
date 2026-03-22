using StudentsApp.Model;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace StudentsApp
{
    public partial class Form2AddData : Form
    {
        public Form2AddData()
        {
            InitializeComponent();
        }

        private void buttonSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBoxName.Text) ||
                string.IsNullOrWhiteSpace(textBoxGroup.Text))
            {
                MessageBox.Show("Заполните имя и группу!");
                return;
            }

            using (var db = new ModelEF())
            {
                var newStudent = new Student
                {
                    Name = textBoxName.Text,
                    Group_ = textBoxGroup.Text,
                    Photo = pictureBoxPhoto.Image != null ? ImageToByteArray(pictureBoxPhoto.Image) : null
                };

                db.Students.Add(newStudent);
                db.SaveChanges();
            }

            MessageBox.Show("Данные сохранены!");
            Close();
        }

        private void buttonBack_Click(object sender, EventArgs e)
        {
            Form1 form1 = new Form1();
            form1.Show();
            Hide();
        }

        private void pictureBoxPhoto_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp";
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    pictureBoxPhoto.Image = Image.FromFile(ofd.FileName);
                    pictureBoxPhoto.SizeMode = PictureBoxSizeMode.Zoom;
                }
            }
        }

        private byte[] ImageToByteArray(Image img)
        {
            using (var ms = new MemoryStream())
            {
                img.Save(ms, img.RawFormat);
                return ms.ToArray();
            }
        }
    }
}
