using music_shop.Tables;
using MySql.Data.MySqlClient;
using System;
using System.Data;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace music_shop
{
    public partial class Clients : Form
    {
        private bool selectForOrder = false;
        public int? SelectedClientId { get; private set; }
        private int? currentUserId = null;
        private bool showPersonal = false;
        public Clients()
        {
            InitializeComponent();
        }

        public Clients(bool selectForOrder)
        {
            InitializeComponent();
            this.selectForOrder = selectForOrder;
        }

        void Fill()
        {
            DBClient.ClientView();
            dataGridView1.DataSource = DBClient.dtClient;

            showPersonal = false;

            if (dataGridView1.Columns.Contains("ID"))
                dataGridView1.Columns["ID"].Visible = false;

            foreach (DataGridViewColumn col in dataGridView1.Columns)
                col.SortMode = DataGridViewColumnSortMode.NotSortable;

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

        private void dataGridView1_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (showPersonal || e.Value == null) return;
            string val = e.Value.ToString();
            string colName = dataGridView1.Columns[e.ColumnIndex].Name;

            if (colName == "ФИО")
            {
                string[] parts = val.Split(' ');
                if (parts.Length >= 3)
                {
                    e.Value = $"{parts[0]} {parts[1][0]}. {parts[2][0]}.";
                }
                else
                {
                    e.Value = parts[0];
                }
            }
            else if (colName == "Телефон")
            {
                if (val.Length > 4) e.Value = "***" + val.Substring(val.Length - 5);
            }
        }

        private void Clients_Load(object sender, EventArgs e)
        {
            label1.Text = DBAuthorization.fio;
            label2.Text = DBAuthorization.role;
            button5.Visible = selectForOrder;
            button5.Enabled = false;
            Fill();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
        }


        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            string fullName = dataGridView1.Rows[e.RowIndex].Cells["ФИО"].Value?.ToString();

            string idStr = dataGridView1.Rows[e.RowIndex].Cells["ID"].Value?.ToString();
            if (string.IsNullOrEmpty(idStr)) return;

            currentUserId = Convert.ToInt32(idStr);
            string[] parts = fullName.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            txtSurname.Text = parts[0];
            txtName.Text = parts[1];
            txtPatronymic.Text = parts[2];
            maskedTxtPhone.Text = dataGridView1.Rows[e.RowIndex].Cells["Телефон"].Value?.ToString();
            CheckFields();
            button3.Enabled = true;
            button5.Enabled = selectForOrder;
        }

        private void CheckFields()
        {
            bool isFilled =
                !string.IsNullOrWhiteSpace(txtSurname.Text) &&
                !string.IsNullOrWhiteSpace(txtName.Text) &&
                !string.IsNullOrWhiteSpace(txtPatronymic.Text) &&
                !string.IsNullOrWhiteSpace(maskedTxtPhone.Text);
            
            button1.Enabled = isFilled && (currentUserId == null);
            button2.Enabled = isFilled && (currentUserId != null);
        }

        private void ClearFields()
        {
            txtSurname.Text = "";
            txtName.Text = "";
            txtPatronymic.Text = "";
            maskedTxtPhone.Text = "";
            currentUserId = null;
            CheckFields();
            button3.Enabled = false;
        }

        private void button6_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtSurname.Text) ||
                    string.IsNullOrWhiteSpace(txtName.Text) ||
                    string.IsNullOrWhiteSpace(txtPatronymic.Text) ||
                    string.IsNullOrWhiteSpace(maskedTxtPhone.Text) ||
                    maskedTxtPhone.Text.Contains("_"))
            {
                MessageBox.Show("Заполните все поля!");
                return;
            }

            if (DBClient.AddClient(
                txtSurname.Text,
                txtName.Text,
                txtPatronymic.Text,
                maskedTxtPhone.Text))
            {
                Fill();
                ClearFields();
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (currentUserId == null)
            {
                MessageBox.Show("Выберите клиента из таблицы.");
                return;
            }

            if (maskedTxtPhone.Text.Contains("_"))
            {
                MessageBox.Show("Введите номер телефона полностью.");
                return;
            }

            if (DBClient.EditClient(
                currentUserId.ToString(),
                txtSurname.Text,
                txtName.Text,
                txtPatronymic.Text,
                maskedTxtPhone.Text))
            {
                Fill();
                ClearFields();
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("Выберите клиента для удаления.");
                return;
            }

            string id = dataGridView1.CurrentRow.Cells["ID"].Value?.ToString();
            string fullName = dataGridView1.CurrentRow.Cells["ФИО"].Value?.ToString();

            if (string.IsNullOrEmpty(id)) return;

            DialogResult result = MessageBox.Show(
                $"Вы уверены, что хотите удалить клиента \"{fullName}\"?",
                "Подтверждение удаления",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result != DialogResult.Yes) return;

            if (DBClient.DeleteClient(id))
            {
                Fill();
                ClearFields();
            }
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            CheckFields();
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {
            CheckFields();
        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {
            CheckFields();
        }

        private void maskedTextBox1_TextChanged(object sender, EventArgs e)
        {
            CheckFields();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            if (currentUserId == null)
            {
                MessageBox.Show("Выберите клиента из таблицы.");
                return;
            }

            SelectedClientId = currentUserId;

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void Clients_Shown(object sender, EventArgs e)
        {
            this.ActiveControl = null; 
            dataGridView1.ClearSelection();
        }
    }
}
