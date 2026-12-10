using music_shop.Tables;
using MySql.Data.MySqlClient;
using System;
using System.Data;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace music_shop
{
    public partial class Users : Form
    {
        string conStr = $"server={Data.host};uid={Data.uid};pwd={Data.pwd};database={Data.database};";
        private int? currentUserId = null;
        public Users()
        {
            InitializeComponent();
        }

        void Fill()
        {
            DBUser.UserView();
            dataGridView1.DataSource = DBUser.dtUser;


            dataGridView1.Columns["ID"].Visible = false;
            dataGridView1.Columns["UserPassword"].Visible = false;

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

        void LoadCombo()
        {
            DBUser.RoleView();

            comboBox1.DataSource = DBUser.dtRole;
            comboBox1.DisplayMember = "RoleName";
            comboBox1.ValueMember = "RoleID";
            comboBox1.SelectedIndex = -1;
        }

        private void Users_Load(object sender, EventArgs e)
        {
            label1.Text = DBAuthorization.fio;
            label2.Text = DBAuthorization.role;
            LoadCombo();
            Fill();
            button3.Enabled = false;
        }

        private void CheckFields()
        {
            bool isFilled =
                !string.IsNullOrWhiteSpace(textBox1.Text) &&
                !string.IsNullOrWhiteSpace(textBox4.Text) &&
                !string.IsNullOrWhiteSpace(textBox5.Text) &&
                !string.IsNullOrWhiteSpace(textBox2.Text) &&
                comboBox1.SelectedIndex != -1;

            button1.Enabled = isFilled && (currentUserId == null);

            button2.Enabled = isFilled && (currentUserId != null);
        }

        private void ClearFields()
        {
            textBox1.Text = "";
            textBox4.Text = "";
            textBox5.Text = "";
            textBox2.Text = "";
            textBox3.Text = "";
            comboBox1.SelectedIndex = -1;
            currentUserId = null; 
            CheckFields();
            button3.Enabled = false;
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            CheckFields();
        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {
            CheckFields();
        }

        private void textBox5_TextChanged(object sender, EventArgs e)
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

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            CheckFields();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (comboBox1.SelectedValue == null) return;

            if (DBUser.AddUser(
                textBox1.Text,
                textBox4.Text,
                textBox5.Text,
                textBox2.Text,
                textBox3.Text,
                Convert.ToInt32(comboBox1.SelectedValue)))
            {
                Fill();
                ClearFields();
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (currentUserId == null || comboBox1.SelectedValue == null)
                return;

            if (DBUser.EditUser(
                currentUserId.ToString(),
                textBox1.Text,
                textBox4.Text,
                textBox5.Text,
                textBox2.Text,
                textBox3.Text,
                Convert.ToInt32(comboBox1.SelectedValue)))
            {
                Fill();
                ClearFields();
            }
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            string fullName = dataGridView1.Rows[e.RowIndex].Cells["ФИО"].Value?.ToString();
            string idStr = dataGridView1.Rows[e.RowIndex].Cells["ID"].Value?.ToString();
            if (string.IsNullOrEmpty(idStr)) return;

            currentUserId = Convert.ToInt32(idStr);

            string[] parts = fullName.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            textBox1.Text = parts[0];
            textBox4.Text = parts[1];
            textBox5.Text = parts[2];
            textBox2.Text = dataGridView1.Rows[e.RowIndex].Cells["Логин"].Value?.ToString();
            textBox3.Text = "";
            string roleName = dataGridView1.Rows[e.RowIndex].Cells["Роль"].Value?.ToString();
            if (!string.IsNullOrEmpty(roleName))
            {
                comboBox1.SelectedIndex = comboBox1.FindStringExact(roleName);
            }

            CheckFields();
            button3.Enabled = true;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("Выберите пользователя для удаления.");
                return;
            }

            string id = dataGridView1.CurrentRow.Cells["ID"].Value?.ToString();
            string login = dataGridView1.CurrentRow.Cells["Логин"].Value?.ToString();

            if (string.IsNullOrEmpty(id)) return;

            DialogResult result = MessageBox.Show(
                $"Вы уверены, что хотите удалить пользователя \"{login}\"?",
                "Подтверждение удаления",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result != DialogResult.Yes) return;

            if (DBUser.DeleteUser(id))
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

        private void ValRusInput(object sender, KeyPressEventArgs e)
        {
            if (char.IsControl(e.KeyChar)) return;

            Regex regex = new Regex(@"[^а-яА-ЯёЁ\-]");

            if (regex.IsMatch(e.KeyChar.ToString()))
                e.Handled = true;
        }

        private void OnlyLatinAndSymbols_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsControl(e.KeyChar)) return;

            Regex regex = new Regex(@"[^a-zA-Z0-9!@#$%^&*()_\-+=.]");

            if (regex.IsMatch(e.KeyChar.ToString()))
            {
                e.Handled = true;
            }
        }

        private void textBox1_KeyPress(object sender, KeyPressEventArgs e)
        {
            ValRusInput(sender, e);
        }

        private void textBox4_KeyPress(object sender, KeyPressEventArgs e)
        {
            ValRusInput(sender, e);
        }

        private void textBox5_KeyPress(object sender, KeyPressEventArgs e)
        {
            ValRusInput(sender, e);
        }

        private void textBox2_KeyPress(object sender, KeyPressEventArgs e)
        {
            OnlyLatinAndSymbols_KeyPress(sender, e);
        }

        private void textBox3_KeyPress(object sender, KeyPressEventArgs e)
        {
            OnlyLatinAndSymbols_KeyPress(sender, e);
        }

        private void dataGridView1_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.Value == null) return;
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
        }

        private void Users_Shown(object sender, EventArgs e)
        {
            this.ActiveControl = null; 
            dataGridView1.ClearSelection();
        }
    }
}
