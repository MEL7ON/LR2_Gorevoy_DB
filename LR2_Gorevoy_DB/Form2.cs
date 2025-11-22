using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using LR2_Gorevoy_DB.ModelEF;
using System.IO;

namespace LR2_Gorevoy_DB
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        Table_Motorbike NMotorbike = new Table_Motorbike();
        private string Pic_Name;
        private List<Table_Motorbike> vsMotorbike = Form1.DB.Table_Motorbike.ToList();

        private void Form2_Load(object sender, EventArgs e)
        {
            List<string> dictBrand = new List<string>();
            foreach (Table_Motorbike TB in vsMotorbike)
                dictBrand.Add(TB.Model);
            dictBrand = dictBrand.Distinct().ToList();
            comboBox1.DataSource = dictBrand;
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "Файлы изображений (*.bmp, *.jpg, *.png)|*.bmp;*.jpg;*.png";
            DialogResult result = openFileDialog.ShowDialog();
            if (DialogResult.OK == result )
            {
                Pic_Name = openFileDialog.FileName;
                pictureBox1.Image = Image.FromFile(openFileDialog.FileName);
            }
        }

        private void buttonAdd_Click(object sender, EventArgs e)
        {
            if (String.IsNullOrEmpty(comboBox1.Text) || String.IsNullOrEmpty(textBox2.Text))
            {
                MessageBox.Show("Заполните все поля Модель и Марка!");
                return;
            }

            try
            {
                Convert.ToInt32(textBox5.Text);
                Convert.ToInt32(textBox4.Text);
            }
            catch (Exception)
            {
                MessageBox.Show("В поле Л/С и Пробег могут быть только целочисленные данные");
                return;
            }
            try
            {
                Convert.ToSingle(textBox3.Text);
            }
            catch (Exception)
            {
                MessageBox.Show("В поле Цена могут быть числа только с плавающей точкой!");
                return;
            }
            if (!File.Exists(Pic_Name))
            {
                MessageBox.Show("Невозможно найти файл!");
                return;
            }

            NMotorbike.ID = FLplus1();
            NMotorbike.Brand = comboBox1.Text;
            NMotorbike.Model = textBox2.Text;
            NMotorbike.Price = Convert.ToSingle(textBox3.Text);
            NMotorbike.Horcepower = Convert.ToInt32(textBox4.Text);
            NMotorbike.Mileage = Convert.ToInt32(textBox5.Text);
            NMotorbike.Picture = $@"{FLplus1()}{Path.GetExtension(Pic_Name)}";

            File.Copy(Pic_Name, $@"Pictures\{FLplus1()}{Path.GetExtension(Pic_Name)}"); // Горевой 46ИС

            try
            {
                Form1.DB.Table_Motorbike.Add(NMotorbike);
                Form1.DB.SaveChanges();
            }
            catch (Exception ex) 
            {
                MessageBox.Show(ex.Message);
                return;
            }

        }

        private void buttonBack_Click(object sender, EventArgs e)
        {
            Form1 form = new Form1();
            form.Visible = true;
            this.Close();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox3_TextChanged(object sender, KeyPressEventArgs e)
        {
            if (!Char.IsDigit(e.KeyChar) && e.KeyChar !=8 && e.KeyChar != ',')
                e.Handled = true;
        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox5_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox4_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!Char.IsDigit(e.KeyChar) && e.KeyChar != 8 && e.KeyChar != 46)
                e.Handled = true;
        }

        private void textBox5_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!Char.IsDigit(e.KeyChar) && e.KeyChar != 8 && e.KeyChar != 46)
                e.Handled = true;
        }
        private int FLplus1()
        {
            int max = 1;
            foreach (Table_Motorbike TB in vsMotorbike)
                if (max < TB.ID) max = TB.ID;
            return ++max;
        }
    }
}
