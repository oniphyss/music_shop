using music_shop.Tables;
using MySql.Data.MySqlClient;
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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace music_shop
{
    public partial class insertProduct : Form
    {
        private string currentPhotoName = null;
        private string selectedPhotoSourcePath = null;
        public insertProduct()
        {
            InitializeComponent();
        }

        void FillCategoryCombo()
        {
            comboBox2.Items.Clear();
            comboBox2.Items.Add("Все категории");

            DBProduct.CategoryView();

            foreach (DataRow row in DBProduct.dtCategory.Rows)
                comboBox2.Items.Add(row["CategoryName"].ToString());

            comboBox2.SelectedIndex = 0;
        }

        private Image LoadImageWithoutLock(string path)
        {
            if (!File.Exists(path))
                return Properties.Resources.picture;

            byte[] bytes = File.ReadAllBytes(path);
            using (var ms = new MemoryStream(bytes))
            {
                return Image.FromStream(ms);
            }
        }

        private string SavePhotoToFolder()
        {
            if (string.IsNullOrEmpty(selectedPhotoSourcePath))
                return currentPhotoName;

            string photosDir = Path.Combine(Application.StartupPath, "Photos");
            if (!Directory.Exists(photosDir))
                Directory.CreateDirectory(photosDir);

            string fileName = Path.GetFileName(selectedPhotoSourcePath);
            string destPath = Path.Combine(photosDir, fileName);

            if (!string.Equals(Path.GetFullPath(selectedPhotoSourcePath), Path.GetFullPath(destPath), StringComparison.OrdinalIgnoreCase))
            {
                File.Copy(selectedPhotoSourcePath, destPath, true);
            }

            selectedPhotoSourcePath = null;
            return fileName;
        }

        void FillDT(string where = "")
        {
            string category = "";

            if (comboBox2.SelectedIndex > 0)
                category = comboBox2.SelectedItem.ToString();

            DBProduct.ProductView(
                where,
                category,
                comboBox3.SelectedIndex);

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
        void LoadCategoryCombo()
        {
            DBProduct.CategoryView();

            comboBox1.DataSource = DBProduct.dtCategory;
            comboBox1.DisplayMember = "CategoryName";
            comboBox1.ValueMember = "CategoryID";
            comboBox1.SelectedIndex = -1;
        }

        void LoadSupplierCombo()
        {
            DBProduct.SupplierView();

            comboBox4.DataSource = DBProduct.dtSupplier;
            comboBox4.DisplayMember = "SupplierName";
            comboBox4.ValueMember = "SupplierID";
            comboBox4.SelectedIndex = -1;
        }

        private void insertProduct_Load(object sender, EventArgs e)
        {
            label1.Text = DBAuthorization.fio;
            label2.Text = DBAuthorization.role;

            LoadCategoryCombo();
            LoadSupplierCombo();
            FillCategoryCombo();

            comboBox3.SelectedIndex = 0;

            FillDT();

            //dataGridView1.Columns["Наименование"].Width = 75;
            //dataGridView1.Columns["Категория"].Width = 75;
            //dataGridView1.Columns["Поставщик"].Width = 75;
            //dataGridView1.Columns["Цена"].Width = 75;
            //dataGridView1.Columns["На складе"].Width = 75;

            txtArticle.ReadOnly = false;
            ClearFields();
        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {
            FillDT(textBox3.Text);
        }

        private void comboBox3_SelectedIndexChanged(object sender, EventArgs e)
        {
            FillDT(textBox3.Text);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtArticle.Text) ||
                    string.IsNullOrWhiteSpace(txtName.Text) ||
                    comboBox1.SelectedValue == null ||
                    comboBox4.SelectedValue == null)
            {
                MessageBox.Show("Заполните все поля.");
                return;
            }

            string finalPhotoName = SavePhotoToFolder();

            if (DBProduct.AddProduct(
                txtArticle.Text,
                txtName.Text,
                Convert.ToDecimal(txtPrice.Text),
                (int)numericUpDown1.Value,
                txtDescription.Text,
                Convert.ToInt32(comboBox1.SelectedValue),
                Convert.ToInt32(comboBox4.SelectedValue),
                finalPhotoName))
            {
                FillDT();
                ClearFields();
            }
        }

        private void CheckFields()
        {
            bool isFilled =
                !string.IsNullOrWhiteSpace(txtArticle.Text) &&
                !string.IsNullOrWhiteSpace(txtName.Text) &&
                !string.IsNullOrWhiteSpace(txtPrice.Text) &&
                !string.IsNullOrWhiteSpace(txtDescription.Text) &&
                numericUpDown1.Value > 0 &&
                comboBox1.SelectedIndex != -1 &&
                comboBox4.SelectedIndex != -1; 

            button1.Enabled = isFilled && !txtArticle.ReadOnly;
            button2.Enabled = isFilled && txtArticle.ReadOnly;
        }

        private void ClearFields()
        {
            txtArticle.ReadOnly = false;
            txtArticle.Text = "";
            txtName.Text = "";
            txtDescription.Text = "";
            txtPrice.Text = "";
            numericUpDown1.Value = 0;
            comboBox1.SelectedIndex = -1;
            comboBox4.SelectedIndex = -1;
            selectedPhotoSourcePath = null;
            currentPhotoName = null;
            pictureBox1.Image = Properties.Resources.picture;
            CheckFields();
        }

        private void txtArticle_TextChanged(object sender, EventArgs e)
        {
            CheckFields();
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            CheckFields();
        }

        private void txtName_TextChanged(object sender, EventArgs e)
        {
            CheckFields();
        }

        private void txtPrice_TextChanged(object sender, EventArgs e)
        {
            CheckFields();
        }

        private void txtDescription_TextChanged(object sender, EventArgs e)
        {
            CheckFields();
        }

        private void numericUpDown1_ValueChanged(object sender, EventArgs e)
        {
            CheckFields();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (comboBox1.SelectedValue == null ||
        comboBox4.SelectedValue == null)
            {
                MessageBox.Show("Заполните все поля, включая категорию и поставщика.");
                return;
            }

            string finalPhotoName = SavePhotoToFolder();

            if (DBProduct.EditProduct(
                txtArticle.Text,
                txtName.Text,
                Convert.ToDecimal(txtPrice.Text),
                (int)numericUpDown1.Value,
                txtDescription.Text,
                Convert.ToInt32(comboBox1.SelectedValue),
                Convert.ToInt32(comboBox4.SelectedValue),
                finalPhotoName))
            {
                FillDT();
                ClearFields();
            }
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            string article = dataGridView1.Rows[e.RowIndex]
                .Cells["Артикул"].Value?.ToString();

            if (string.IsNullOrEmpty(article)) return;

            DataTable dt = DBProduct.ProductInfo(article);

            if (dt == null || dt.Rows.Count == 0) return;

            DataRow row = dt.Rows[0];

            txtArticle.Text = row["ProductArticleNumber"].ToString();
            txtArticle.ReadOnly = true;

            txtName.Text = row["ProductName"].ToString();
            txtDescription.Text = row["ProductDescription"].ToString();
            txtPrice.Text = row["ProductCost"].ToString();

            numericUpDown1.Value = Convert.ToInt32(row["ProductQuantityInStock"]);

            if (row["ProductCategory"] != DBNull.Value)
                comboBox1.SelectedValue = row["ProductCategory"];

            if (row["ProductSupplier"] != DBNull.Value)
                comboBox4.SelectedValue = row["ProductSupplier"];

            selectedPhotoSourcePath = null;
            currentPhotoName = row["ProductPhoto"] == DBNull.Value || string.IsNullOrWhiteSpace(row["ProductPhoto"].ToString())
                ? null
                : row["ProductPhoto"].ToString();

            if (!string.IsNullOrEmpty(currentPhotoName))
            {
                string path = Path.Combine(Application.StartupPath, "Photos", currentPhotoName);
                pictureBox1.Image = LoadImageWithoutLock(path);
            }
            else
            {
                pictureBox1.Image = Properties.Resources.picture;
            }

            button1.Enabled = false;
            button2.Enabled = true;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("Выберите товар для удаления.");
                return;
            }

            string article = dataGridView1.CurrentRow
                .Cells["Артикул"].Value?.ToString();

            if (string.IsNullOrEmpty(article)) return;

            DialogResult result = MessageBox.Show(
                $"Вы уверены, что хотите удалить товар с артикулом {article}?",
                "Подтверждение удаления",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result != DialogResult.Yes) return;

            if (DBProduct.DeleteProduct(article))
            {
                FillDT();
                ClearFields();
            }
        }

        private void button7_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {
            FillDT(textBox3.Text);
        }

        private void ValNumInput(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) &&
                e.KeyChar != (char)Keys.Back &&
                e.KeyChar != (char)Keys.Delete)
            {
                e.Handled = true;
            }
        }

        private void txtPrice_KeyPress(object sender, KeyPressEventArgs e)
        {
            ValNumInput(sender, e);
        }

        private void button6_Click(object sender, EventArgs e)
        {
            string article = dataGridView1.CurrentRow
                .Cells["Артикул"].Value?.ToString();
            DialogResult result = MessageBox.Show(
               $"Вы уверены, что хотите удалить фото товара с артикулом {article}?",
               "Подтверждение удаления",
               MessageBoxButtons.YesNo,
               MessageBoxIcon.Warning);

            if (result != DialogResult.Yes) return;
            selectedPhotoSourcePath = null;
            currentPhotoName = null;
            pictureBox1.Image = Properties.Resources.picture;
        }

        private void button5_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "Изображения (*.png;*.jpg;*.jpeg;*.bmp)|*.png;*.jpg;*.jpeg;*.bmp";
                ofd.Title = "Выберите изображение товара";

                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    selectedPhotoSourcePath = ofd.FileName;
                    currentPhotoName = Path.GetFileName(ofd.FileName);
                    pictureBox1.Image = LoadImageWithoutLock(ofd.FileName);
                    MessageBox.Show(
                        "Фото успешно обновлено!",
                        "Изменение",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
            }
        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void label13_Click(object sender, EventArgs e)
        {

        }

        private void comboBox4_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void insertProduct_Shown(object sender, EventArgs e)
        {
            this.ActiveControl = null; 
            dataGridView1.ClearSelection();
        }
    }
}
