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
    public partial class WriteOff : Form
    {
        public WriteOff()
        {
            InitializeComponent();
        }

        private void WriteOff_Load(object sender, EventArgs e)
        {
            SetupWriteOffGrid();
            LoadProducts();
            comboBox1.SelectedIndex = -1;
        }
        private void SetupWriteOffGrid()
        {
            dgvWriteOff.Columns.Clear();
            dgvWriteOff.Columns.Add("Article", "Артикул");
            dgvWriteOff.Columns.Add("Name", "Наименование");
            dgvWriteOff.Columns.Add("Price", "Цена");
            dgvWriteOff.Columns.Add("Quantity", "Кол-во");
            dgvWriteOff.Columns.Add("Sum", "Сумма");
            dgvWriteOff.Columns.Add("Reason", "Причина списания");
        }

        private void LoadProducts()
        {
            dgvProducts.DataSource = DBWriteOff.GetProductsForWriteOff();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (dgvProducts.CurrentRow == null) return;

            string article = dgvProducts.CurrentRow.Cells["Артикул"].Value.ToString();
            string name = dgvProducts.CurrentRow.Cells["Наименование"].Value.ToString();
            decimal price = Convert.ToDecimal(dgvProducts.CurrentRow.Cells["Цена"].Value);
            int stock = Convert.ToInt32(dgvProducts.CurrentRow.Cells["Остаток"].Value);
            int qtyToWriteOff = (int)numericUpDown1.Value;
            string reason = comboBox1.SelectedItem.ToString();
            if (qtyToWriteOff <= 0 || qtyToWriteOff > stock)
            {
                MessageBox.Show($"Укажите корректное количество (доступно на складе: {stock}).",
                        "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            foreach (DataGridViewRow row in dgvWriteOff.Rows)
            {
                if (row.Cells["Article"].Value.ToString() == article)
                {
                    int currentQty = Convert.ToInt32(row.Cells["Quantity"].Value);
                    if (currentQty + qtyToWriteOff > stock)
                    {
                        MessageBox.Show("Суммарное количество превышает остаток на складе.",
                                "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    row.Cells["Quantity"].Value = currentQty + qtyToWriteOff;
                    row.Cells["Sum"].Value = (currentQty + qtyToWriteOff) * price;
                    row.Cells["Reason"].Value = reason;
                    return;
                }
            }
            dgvWriteOff.Rows.Add(article, name, price, qtyToWriteOff, price * qtyToWriteOff, reason);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (dgvWriteOff.CurrentRow != null)
            {
                dgvWriteOff.Rows.Remove(dgvWriteOff.CurrentRow);
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (dgvWriteOff.Rows.Count == 0)
            {
                MessageBox.Show("Добавьте товары для списания.", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int currentUserId = DBAuthorization.userId;
            string currentUserName = DBAuthorization.fio;
            List<int> createdIds = DBWriteOff.ExecuteWriteOff(currentUserId, dgvWriteOff);

            if (createdIds.Count > 0)
            {
                Docs.WriteOffActExcel(createdIds, currentUserName);
                dgvWriteOff.Rows.Clear();
                LoadProducts();
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
        }
    }
}
