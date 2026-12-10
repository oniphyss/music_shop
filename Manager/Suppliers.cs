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

namespace music_shop.Manager
{
    public partial class Suppliers : Form
    {
        private int? currentSupplierId = null;
        public Suppliers()
        {
            InitializeComponent();
        }

        void Fill()
        {
            DBSupplier.SupplierView();
            dataGridView1.DataSource = DBSupplier.dtSupplier;

            if (dataGridView1.Columns.Contains("ID"))
                dataGridView1.Columns["ID"].Visible = false;

            foreach (DataGridViewColumn col in dataGridView1.Columns)
                col.SortMode = DataGridViewColumnSortMode.NotSortable;

            if (dataGridView1.Columns.Contains("Телефон"))
                dataGridView1.Columns["Телефон"].Width = 150;

            dataGridView1.ClearSelection();

            int count = 0;

            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                if (row.IsNewRow)
                    continue;
                count++;
            }

            labelCount.Text = "Количество записей: " + count;
        }

        private void Suppliers_Load(object sender, EventArgs e)
        {
            label1.Text = DBAuthorization.fio;
            label2.Text = DBAuthorization.role;

            Fill();
            ClearFields();
        }

        private void CheckFields()
        {
            bool isFilled =
                !string.IsNullOrWhiteSpace(txtName.Text) &&
                !string.IsNullOrWhiteSpace(txtContactPerson.Text) &&
                !string.IsNullOrWhiteSpace(maskedTxtPhone.Text) &&
                !maskedTxtPhone.Text.Contains("_") &&
                !string.IsNullOrWhiteSpace(txtAddress.Text);

            button1.Enabled = isFilled && (currentSupplierId == null);
            button2.Enabled = isFilled && (currentSupplierId != null);
        }

        private void ClearFields()
        {
            txtName.Text = "";
            txtContactPerson.Text = "";
            maskedTxtPhone.Text = "";
            txtAddress.Text = "";

            currentSupplierId = null;

            CheckFields();
            button3.Enabled = false;

            dataGridView1.ClearSelection();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text) ||
                string.IsNullOrWhiteSpace(txtContactPerson.Text) ||
                string.IsNullOrWhiteSpace(maskedTxtPhone.Text) ||
                maskedTxtPhone.Text.Contains("_") ||
                string.IsNullOrWhiteSpace(txtAddress.Text))
            {
                MessageBox.Show("Заполните все поля!");
                return;
            }

            if (DBSupplier.AddSupplier(
                txtName.Text,
                txtContactPerson.Text,
                maskedTxtPhone.Text,
                txtAddress.Text))
            {
                Fill();
                ClearFields();
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (currentSupplierId == null)
            {
                MessageBox.Show("Выберите поставщика из таблицы.");
                return;
            }

            if (maskedTxtPhone.Text.Contains("_"))
            {
                MessageBox.Show("Введите номер телефона полностью.");
                return;
            }

            if (DBSupplier.EditSupplier(
                currentSupplierId.ToString(),
                txtName.Text,
                txtContactPerson.Text,
                maskedTxtPhone.Text,
                txtAddress.Text))
            {
                Fill();
                ClearFields();
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("Выберите поставщика для удаления.");
                return;
            }

            string id = dataGridView1.CurrentRow
                .Cells["ID"].Value?.ToString();

            string supplierName = dataGridView1.CurrentRow
                .Cells["Название поставщика"].Value?.ToString();

            if (string.IsNullOrEmpty(id)) return;

            DialogResult result = MessageBox.Show(
                $"Вы уверены, что хотите удалить поставщика \"{supplierName}\"?",
                "Подтверждение удаления",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result != DialogResult.Yes) return;

            if (DBSupplier.DeleteSupplier(id))
            {
                Fill();
                ClearFields();
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
        }

        private void txtName_TextChanged(object sender, EventArgs e)
        {
            CheckFields();
        }

        private void txtContactPerson_TextChanged(object sender, EventArgs e)
        {
            CheckFields();
        }

        private void txtAddress_TextChanged(object sender, EventArgs e)
        {
            CheckFields();
        }

        private void maskedTxtPhone_TextChanged(object sender, EventArgs e)
        {
            CheckFields();
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            string idStr = dataGridView1.Rows[e.RowIndex]
                .Cells["ID"].Value?.ToString();

            if (string.IsNullOrEmpty(idStr)) return;

            currentSupplierId = Convert.ToInt32(idStr);

            txtName.Text =
                dataGridView1.Rows[e.RowIndex]
                .Cells["Название поставщика"].Value?.ToString();

            txtContactPerson.Text =
                dataGridView1.Rows[e.RowIndex]
                .Cells["Контактное лицо"].Value?.ToString();

            maskedTxtPhone.Text =
                dataGridView1.Rows[e.RowIndex]
                .Cells["Телефон"].Value?.ToString();

            txtAddress.Text =
                dataGridView1.Rows[e.RowIndex]
                .Cells["Адрес"].Value?.ToString();

            CheckFields();
            button3.Enabled = true;
        }

        private void dataGridView1_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dataGridView1.Columns[e.ColumnIndex].Name == "Контактное лицо" && e.Value != null)
            {
                string fullName = e.Value.ToString().Trim();
                string[] parts = fullName.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

                if (parts.Length >= 3)
                {
                    e.Value = $"{parts[0]} {parts[1][0]}. {parts[2][0]}.";
                    e.FormattingApplied = true;
                }
                else if (parts.Length == 2)
                {
                    e.Value = $"{parts[0]} {parts[1][0]}.";
                    e.FormattingApplied = true;
                }
            }
        }

        private void Suppliers_Shown(object sender, EventArgs e)
        {
            this.ActiveControl = null; 
            dataGridView1.ClearSelection();
        }
    }
}
