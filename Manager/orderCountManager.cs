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
    public partial class orderCountManager : Form
    {
        private int pageSize = 17;
        private int currentPage = 1;
        private int totalPages = 1;
        public orderCountManager()
        {
            InitializeComponent();
        }

        void Fill()
        {
            string search = textBox1.Text.Trim();
            string employee = comboBox1.Text;
            string status = comboBox2.Text;

            int sort = 0;

            if (comboBox3.SelectedIndex == 1)
                sort = 1;
            else if (comboBox3.SelectedIndex == 2)
                sort = 2;

            DBOrder.OrderView(
                search,
                employee,
                status,
                sort);

            DateTime start = dateTimePicker1.Value.Date;
            DateTime end = dateTimePicker2.Value.Date.AddDays(1).AddSeconds(-1);

            DBOrder.dtOrder.DefaultView.RowFilter = string.Format(
                "[Дата заказа] >= #{0:MM/dd/yyyy HH:mm:ss}# AND [Дата заказа] <= #{1:MM/dd/yyyy HH:mm:ss}#",
                start,
                end
            );

            dataGridView1.DataSource = DBOrder.dtOrder;

            foreach (DataGridViewColumn col in dataGridView1.Columns)
                col.SortMode = DataGridViewColumnSortMode.NotSortable;

            if (dataGridView1.Columns.Contains("Номер заказа"))
                dataGridView1.Columns["Номер заказа"].Width = 75;

            if (dataGridView1.Columns.Contains("Дата заказа"))
                dataGridView1.Columns["Дата заказа"].Width = 75;

            if (dataGridView1.Columns.Contains("Статус"))
                dataGridView1.Columns["Статус"].Width = 75;

            if (dataGridView1.Columns.Contains("Сумма заказа"))
                dataGridView1.Columns["Сумма заказа"].Width = 125;

            currentPage = 1;
            ApplyPagination();
        }

        void FillEmployeeCombo()
        {
            comboBox1.Items.Clear();
            comboBox1.Items.Add("Все сотрудники");

            DBUser.EmployeeView();

            foreach (DataRow row in DBUser.dtUser.Rows)
            {
                string fio = row["ФИО"].ToString().Trim();

                if (!string.IsNullOrEmpty(fio))
                    comboBox1.Items.Add(fio);
            }

            comboBox1.SelectedIndex = 0;
        }

        void FillStatusCombo()
        {
            comboBox2.Items.Clear();
            comboBox2.Items.Add("Все статусы");

            DBOrder.OrderStatusView();

            foreach (DataRow row in DBOrder.dtOrderStatus.Rows)
            {
                comboBox2.Items.Add(
                    row["OrderStatusName"].ToString());
            }

            comboBox2.SelectedIndex = 0;
        }


        void ApplyPagination()
        {
            if (dataGridView1.Rows.Count == 0) return;

            totalPages = (int)Math.Ceiling((double)dataGridView1.Rows.Count / pageSize);
            if (totalPages == 0) totalPages = 1;

            if (currentPage < 1) currentPage = 1;
            if (currentPage > totalPages) currentPage = totalPages;

            int start = (currentPage - 1) * pageSize;
            int stop = Math.Min(start + pageSize, dataGridView1.Rows.Count);

            dataGridView1.CurrentCell = null;  
            for (int i = 0; i < dataGridView1.Rows.Count; i++)
            {
                if (dataGridView1.Rows[i].IsNewRow) continue;
                dataGridView1.Rows[i].Visible = (i >= start && i < stop);
            }

            if (start < dataGridView1.Rows.Count)
                dataGridView1.FirstDisplayedScrollingRowIndex = start;

            lblPage.Text = $"Страница {currentPage} из {totalPages}";
            textBox2.Text = currentPage.ToString();

            btnPrev.Enabled = (currentPage > 1);
            btnNext.Enabled = (currentPage < totalPages);

            int count = 0;

            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                if (row.IsNewRow)
                    continue;
                count++;
            }

            labelCount.Text = "Количество записей: " + count;
        }

        private void btnPrev_Click(object sender, EventArgs e)
        {
            if (currentPage > 1)
            {
                currentPage--;
                ApplyPagination();
            }
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            if (currentPage < totalPages)
            {
                currentPage++;
                ApplyPagination();
            }
        }

        private void textBox2_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != (char)Keys.Back)
                e.Handled = true;

            if (e.KeyChar == (char)Keys.Enter)
            {
                int page;
                if (int.TryParse(textBox2.Text, out page))
                {
                    if (page >= 1 && page <= totalPages)
                    {
                        currentPage = page;
                        ApplyPagination();
                    }
                    else
                    {
                        MessageBox.Show("Номер страницы вне диапазона.");
                        textBox2.Text = currentPage.ToString();
                    }
                }
                else
                {
                    textBox2.Text = currentPage.ToString();
                }
            }
        }

        private void orderCountManager_Load(object sender, EventArgs e)
        {
            switch (DBAuthorization.role)
            {
                case "Товаровед":
                    button6.Visible = true;
                    break;

                case "Продавец":
                    button6.Visible = false;
                    break;
            }
            label1.Text = DBAuthorization.fio;
            label2.Text = DBAuthorization.role;

            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.ReadOnly = true;
            dataGridView1.AllowUserToAddRows = false;
            FillEmployeeCombo(); 
            FillStatusCombo();   
            Fill();
            comboBox3.SelectedIndex = 0;
        }

        private void comboBox3_SelectedIndexChanged(object sender, EventArgs e)
        {
            currentPage = 1;  
            Fill();
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            currentPage = 1;   
            Fill();
        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {
            currentPage = 1;   
            Fill();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("Выберите заказ из списка.");
                return;
            }
            int orderId = Convert.ToInt32(dataGridView1.CurrentRow.Cells["Номер заказа"].Value);

            orderSelect form = new orderSelect(orderId);
            this.Hide();
            if (form.ShowDialog() == DialogResult.OK)
            {
                Fill(); 
            }
            this.Show();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
        }

        private void button6_Click(object sender, EventArgs e)
        {
            SaveFileDialog sfd = new SaveFileDialog
            {
                Filter = "Excel файлы (*.xlsx)|*.xlsx",
                FileName = $"Отчет_по_заказам_{dateTimePicker1.Value:dd.MM.yyyy}-{dateTimePicker2.Value:dd.MM.yyyy}_{DateTime.Now:ddMMyyyy_HHmmss}.xlsx"
            };

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                string currentAuthor = DBAuthorization.AuthName(DBAuthorization.user);

                Docs.OrdersReportExcel(
                    fileAuthor: currentAuthor,
                    newFilePath: sfd.FileName,
                    dateStart: dateTimePicker1.Value,        
                    dateEnd: dateTimePicker2.Value,            
                    employeeFilter: comboBox1.Text,       
                    sortOrder: comboBox3.Text          
                );
            }
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            currentPage = 1;
            Fill();
        }

        private void orderCountManager_Shown(object sender, EventArgs e)
        {
            this.ActiveControl = null;
            dataGridView1.ClearSelection();
        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {
            if (dateTimePicker1.Value.Date > dateTimePicker2.Value.Date)
            {
                dateTimePicker2.Value = dateTimePicker1.Value;
                return; 
            }

            currentPage = 1;
            Fill();
        }

        private void dateTimePicker2_ValueChanged(object sender, EventArgs e)
        {
            if (dateTimePicker1.Value.Date > dateTimePicker2.Value.Date)
            {
                dateTimePicker2.Value = dateTimePicker1.Value;
                return;
            }

            currentPage = 1;
            Fill();
        }
    }
}
