using music_shop.Tables;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace music_shop
{
    public partial class selectProduct : Form
    {
        public selectProduct()
        {
            InitializeComponent();
        }

        void FillCategoryCombo()
        {
            comboBox1.Items.Clear();
            comboBox1.Items.Add("Все категории");

            DBProduct.CategoryView();

            foreach (DataRow row in DBProduct.dtCategory.Rows)
                comboBox1.Items.Add(row["CategoryName"].ToString());

            comboBox1.SelectedIndex = 0;
        }

        void FillDT(string where = "")
        {
            string category = "";
            comboBox2.SelectedIndex = 0;

            if (comboBox1.SelectedIndex > 0)
                category = comboBox1.SelectedItem.ToString();

            DBProduct.ProductView(
                where,
                category,
                comboBox2.SelectedIndex);

            dataGridView1.DataSource = DBProduct.dtProduct;

            dataGridView1.Columns["Артикул"].Visible = false;
            dataGridView1.Columns["ProductPhoto"].Visible = false;
            dataGridView1.Columns["На складе"].Visible = false;

            foreach (DataGridViewColumn col in dataGridView1.Columns)
                col.SortMode = DataGridViewColumnSortMode.NotSortable;

            if (!dataGridView1.Columns.Contains("Фото"))
            {
                var imageColumn = new DataGridViewImageColumn();
                imageColumn.Name = "Фото";
                imageColumn.ImageLayout = DataGridViewImageCellLayout.Zoom;
                dataGridView1.Columns.Insert(0, imageColumn);
                dataGridView1.Columns["Фото"].Width = 50;
            }

            dataGridView1.Columns["Фото"].Width = 90;
            dataGridView1.Columns["Описание товара"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            dataGridView1.Columns["Описание товара"].DefaultCellStyle.WrapMode = DataGridViewTriState.True;

            dataGridView1.Columns["Размер скидки"].Width = 100;
            dataGridView1.Columns["Размер скидки"].DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            dataGridView1.Columns["Размер скидки"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            dataGridView1.RowTemplate.Height = 86;

            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                if (row.IsNewRow) continue;

                string name = row.Cells["ProductPhoto"].Value?.ToString() ?? "";

                if (string.IsNullOrEmpty(name))
                    name = "picture.png";

                string path = @"./Photos/" + name;

                row.Cells["Фото"].Value = System.IO.File.Exists(path)
                    ? Image.FromFile(path)
                    : Properties.Resources.picture;
            }

            int count = 0;

            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                if (row.IsNewRow)
                    continue;
                count++;
            }

            labelCount.Text = "Количество записей: " + count;
        }

        private void button4_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
        }

        private void selectProduct_Load(object sender, EventArgs e)
        {
            label1.Text = DBAuthorization.fio;
            label2.Text = DBAuthorization.role;

            FillCategoryCombo();
            FillDT();

            if (dataGridView1.Columns.Contains("Фото"))
            {
                dataGridView1.Columns["Фото"].AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
                dataGridView1.Columns["Фото"].Width = 80;
            }
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            FillDT(textBox1.Text);
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            FillDT(textBox1.Text);
        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {
            FillDT(textBox1.Text);
        }

        private void button3_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
            comboBox1.SelectedIndex = 0;
            comboBox2.SelectedIndex = 0;
            FillDT();
        }

        private void selectProduct_Shown(object sender, EventArgs e)
        {
            this.ActiveControl = null; 
            dataGridView1.ClearSelection();
        }
    }
}
