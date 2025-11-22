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
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        public static Model1 DB = new Model1();

        private void buttonAdd_Click(object sender, EventArgs e)
        {
            Form2 form = new Form2();
            this.Visible = false;
            form.Show();
        }

        private void buttonDel_Click(object sender, EventArgs e)
        {
            if (DB.Table_Motorbike.ToList().Count == 0)
            {
                MessageBox.Show("Данные отсутсвуют!");
                return;
            }
            Table_Motorbike CurrentMoto = DB.Table_Motorbike.Find((int)dataGridView1.CurrentRow.Cells[0].Value);
            DialogResult result = MessageBox.Show(
                $@"Вы действительно хотите удалить оьект с ID - {CurrentMoto.ID}",
                "Сообщение",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                try
                {
                    DB.Table_Motorbike.Remove(CurrentMoto);
                    DB.SaveChanges();
                    File.Delete($@"Pictures\{CurrentMoto.Picture}");
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
                finally
                {
                    tableMotorbikeBindingSource.DataSource = DB.Table_Motorbike.ToList();
                    pictureBox1.Image = null;
                }
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // TODO: данная строка кода позволяет загрузить данные в таблицу "motorbikeDBDataSet.Table_Motorbike". При необходимости она может быть перемещена или удалена.
            this.table_MotorbikeTableAdapter.Fill(this.motorbikeDBDataSet.Table_Motorbike);

            tableMotorbikeBindingSource.DataSource = DB.Table_Motorbike.ToList();

            if (DB.Table_Motorbike.ToList().Count == 0) return;
            int ID = (int)dataGridView1.CurrentRow.Cells[0].Value;
            pictureBox1.Image = Image.FromFile($@"Pictures\{DB.Table_Motorbike.Find(ID).Picture}");
        }

        private void dataGridView1_Click(object sender, EventArgs e)
        {
            if (DB.Table_Motorbike.ToList().Count == 0) return;
            int ID = (int)dataGridView1.CurrentRow.Cells[0].Value;
            pictureBox1.Image = Image.FromFile($@"Pictures\{DB.Table_Motorbike.Find(ID).Picture}");
        }
    }
}
