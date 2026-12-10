using music_shop.Tables;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace music_shop
{
    public partial class orderSelect : Form
    {
        int orderId;
        public orderSelect(int orderId)
        {
            InitializeComponent();
            this.orderId = orderId;
        }

        void FillHeader()
        {
            DBOrder.OrderInfo(orderId.ToString());

            if (DBOrder.dtOrderInfo.Rows.Count == 0)
                return;

            DataRow row = DBOrder.dtOrderInfo.Rows[0];

            lblNum.Text = "№ заказа: " + row["OrderID"];
            labelDate.Text = "Дата оформления заказа: " + row["OrderDate"];

            string surname = row["Surname"].ToString();
            string name = row["Name"].ToString();
            string patronymic = row["Patronymic"].ToString();

            lblClientFio.Text = "ФИО клиента: " +
                surname + " " + name + " " + patronymic;

            labelPhone.Text = "Телефон: " + row["PhoneNumber"];
            string currentStatus = row["OrderStatusName"].ToString().Trim();

            comboBox1.Items.Clear();
            DBOrder.OrderStatusView();
            foreach (DataRow statusRow in DBOrder.dtOrderStatus.Rows)
            {
                comboBox1.Items.Add(statusRow["OrderStatusName"].ToString().Trim());
            }

            comboBox1.SelectedItem = currentStatus;
            
            if (DBAuthorization.role == "Товаровед")
            {
                if (currentStatus == "Новый")
                {
                    comboBox1.Enabled = true;
                    button1.Enabled = true;
                }
                else
                {
                    comboBox1.Enabled = false;
                    button1.Enabled = false;
                }
            }
        }

        void FillDgv()
        {
            DBOrderProduct.OrderProductView(orderId.ToString());

            dataGridView1.DataSource = DBOrderProduct.dtOrderProduct;

            foreach (DataGridViewColumn col in dataGridView1.Columns)
            {
                col.SortMode = DataGridViewColumnSortMode.NotSortable;
            }

            if (dataGridView1.Columns.Contains("Номер заказа"))
                dataGridView1.Columns["Номер заказа"].Width = 75;
            if (dataGridView1.Columns.Contains("Артикул"))
                dataGridView1.Columns["Артикул"].Width = 95;
            if (dataGridView1.Columns.Contains("Количество"))
                dataGridView1.Columns["Количество"].Width = 95;
            if (dataGridView1.Columns.Contains("Цена"))
                dataGridView1.Columns["Цена"].Width = 125;
            if (dataGridView1.Columns.Contains("Скидка"))
                dataGridView1.Columns["Скидка"].Width = 75;
        }

        void FillTotals()
        {
            decimal total = 0;
            decimal discountTotal = 0;
            decimal finalTotal = 0;

            int count = 0;

            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                if (row.IsNewRow)
                    continue;

                decimal price = Convert.ToDecimal(row.Cells["Цена"].Value);
                decimal discount = Convert.ToDecimal(row.Cells["Скидка"].Value);
                int quantity = Convert.ToInt32(row.Cells["Количество"].Value);

                discount = Math.Max(0, Math.Min(100, discount));
                decimal rowTotal = price * quantity;
                decimal rowDiscount = rowTotal * discount / 100;
                decimal rowFinal = rowTotal - rowDiscount;

                total += rowTotal;
                discountTotal += rowDiscount;
                finalTotal += rowFinal;

                count++;
            }

            labelCount.Text = "Количество записей: " + count;

            labelSum.Text = "Сумма: " +
                total.ToString("N2") + " руб.";

            labelDiscount.Text = "Скидка: " +
                discountTotal.ToString("N2") + " руб.";

            labelTotal.Text = "Общая стоимость: " +
                finalTotal.ToString("N2") + " руб.";
        }

        private void orderSelect_Load(object sender, EventArgs e)
        {
            switch (DBAuthorization.role)
            {
                case "Товаровед":
                    label7.Visible = true;
                    comboBox1.Visible = true;
                    button1.Visible = true;
                    break;

                case "Продавец":
                    label7.Visible = false;
                    comboBox1.Visible = false;
                    button1.Visible = false;
                    break;
            }
            label1.Text = DBAuthorization.fio;
            label2.Text = DBAuthorization.role;
            FillHeader();
            FillDgv();
            FillTotals();
            foreach (DataGridViewColumn col in dataGridView1.Columns)
                col.SortMode = DataGridViewColumnSortMode.NotSortable;
        }

        private void orderSelect_Shown(object sender, EventArgs e)
        {
            this.ActiveControl = null;
            dataGridView1.ClearSelection();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (comboBox1.SelectedItem == null)
            {
                MessageBox.Show("Выберите статус заказа.", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string selectedStatus = comboBox1.SelectedItem.ToString();

            if (selectedStatus == "Новый")
            {
                MessageBox.Show("Заказ уже находится в статусе «Новый».", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (DBOrder.UpdateOrderStatus(orderId.ToString(), selectedStatus))
            {
                MessageBox.Show("Статус заказа успешно изменён!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK; 
            }
        }
    }
}
