using music_shop.Tables;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Runtime.CompilerServices.RuntimeHelpers;

namespace music_shop
{
    public partial class Category : Form
    {
        private int? currentCategoryId = null;
        public Category()
        {
            InitializeComponent();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            CheckFields();
        }

        void Fill()
        {
            DBCategory.CategoryView();

            dataGridView1.DataSource = DBCategory.dtCategory;

            if (dataGridView1.Columns.Contains("ID"))
                dataGridView1.Columns["ID"].Visible = false;

            dataGridView1.ClearSelection();
            currentCategoryId = null;

            int count = 0;

            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                if (row.IsNewRow)
                    continue;
                count++;
            }

            labelCount.Text = "Количество записей: " + count;
        }

        private void Category_Load(object sender, EventArgs e)
        {
            label1.Text = DBAuthorization.fio;
            label2.Text = DBAuthorization.role;
            Fill();
            txtName.ReadOnly = false;
            button3.Enabled = false;
        }

        private void CheckFields()
        {
            bool isFilled = !string.IsNullOrWhiteSpace(txtName.Text);

            btnAdd.Enabled = isFilled && (currentCategoryId == null);
            button2.Enabled = isFilled && (currentCategoryId != null);

            button3.Enabled = false;
        }

        private void ClearFields()
        {
            txtName.ReadOnly = false;
            txtName.Text = "";
            currentCategoryId = null;
            CheckFields();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show(
                    "Заполните все поля!",
                    "Внимание",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            string name = txtName.Text.Trim();

            if (DBCategory.AddCategory(name))
            {
                Fill();
                ClearFields();
            }
            ClearFields();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (currentCategoryId == null || string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Выберите категорию из таблицы.");
                return;
            }

            string id = currentCategoryId.Value.ToString();
            string name = txtName.Text.Trim();

            if (DBCategory.EditCategory(id, name))
            {
                Fill();
                ClearFields();
            }
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            string idStr = dataGridView1.Rows[e.RowIndex].Cells["ID"].Value?.ToString();
            if (string.IsNullOrEmpty(idStr)) return;

            currentCategoryId = Convert.ToInt32(idStr);

            txtName.Text = dataGridView1.Rows[e.RowIndex].Cells["Название категории"].Value?.ToString();

            CheckFields();
            button3.Enabled = true;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (currentCategoryId == null)
            {
                MessageBox.Show("Выберите категорию для удаления.");
                return;
            }

            DialogResult result = MessageBox.Show(
                "Вы уверены, что хотите удалить категорию?",
                "Подтверждение удаления",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result != DialogResult.Yes)
                return;

            string id = currentCategoryId.Value.ToString();

            if (DBCategory.DeleteCategory(id))
            {
                Fill();
                ClearFields();
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
        }

        private void ValInput(object sender, KeyPressEventArgs e)
        {
            if (char.IsControl(e.KeyChar)) return;

            Regex regex = new Regex(@"[^а-яА-ЯёЁa-zA-Z\-]");

            if (regex.IsMatch(e.KeyChar.ToString()))
                e.Handled = true;
        }

        private void textBox1_KeyPress(object sender, KeyPressEventArgs e)
        {
            ValInput(sender, e);
        }

        private void dataGridView1_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            dataGridView1.ClearSelection();
            dataGridView1.CurrentCell = null;

            foreach (DataGridViewColumn column in dataGridView1.Columns)
            {
                column.SortMode = DataGridViewColumnSortMode.NotSortable;
            }
        }

        private void Category_Shown(object sender, EventArgs e)
        {
            this.ActiveControl = null; 
            dataGridView1.ClearSelection();
        }
    }
}
