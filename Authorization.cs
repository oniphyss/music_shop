using music_shop.Tables;
using MySql.Data.MySqlClient;
using System;
using System.Data;
using System.Drawing;
using System.Security.Cryptography;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace music_shop
{
    public partial class Authorization : Form
    {
        int index = 0;
        Image[] images;
        string[] textCaptcha = {"28iW", "k4ez", "e5Hb", "Gne3", "jD7a" };
        int failCount = 0;

        public Authorization()
        {
            InitializeComponent();
        }

        private void Authorization_Load(object sender, EventArgs e)
        {
            images = new Image[]
            {
                Properties.Resources.captcha01,
                Properties.Resources.captcha02,
                Properties.Resources.captcha03,
                Properties.Resources.captcha04,
                Properties.Resources.captcha05
            };
            groupBox1.Visible = false;

            DBConnection.setConnectionStr();

            if (!DBConnection.ConnectDB())
            {
                MessageBox.Show(
                    "База данных не найдена или недоступна. Проверьте настройки подключения. " +
                    "После настройки вы сможете войти под администратором (admin) для восстановления БД.",
                    "База данных не найдена",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                Settings settingsForm = new Settings();
                settingsForm.ShowDialog();
            }

            LoadUsers();
        }

        private void LoadUsers()
        {
            DBUser.UserView();

            comboBox1.DataSource = DBUser.dtUser;
            comboBox1.DisplayMember = "ФИО";
            comboBox1.ValueMember = "Логин";
            
            comboBox1.SelectedIndex = -1;
        }
        private void button1_Click(object sender, EventArgs e)
        {
            if (comboBox1.SelectedIndex == -1 ||
                string.IsNullOrWhiteSpace(textBox2.Text))
            {
                MessageBox.Show("Введите логин и пароль!");
                return;
            }

            if (groupBox1.Visible && failCount == 1)
            {
                if (textBox3.Text != textCaptcha[index])
                {
                    MessageBox.Show(
                        "Неверно введена CAPTCHA!",
                        "Ошибка",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    BlockFor10Seconds();
                    ShowCaptcha(index);
                    return;
                }
            }

            DBAuthorization.Authorization(
                comboBox1.SelectedValue.ToString(),
                textBox2.Text);

            if (DBAuthorization.role != null)
            {
                if (DBAuthorization.userId != -1)
                {
                    DBAuthorization.fio = DBAuthorization.AuthName(comboBox1.SelectedValue.ToString());
                }

                MessageBox.Show(
                    $"Добро пожаловать, {DBAuthorization.role} {DBAuthorization.fio}!",
                    "УСПЕХ",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                this.Hide();

                switch (DBAuthorization.role)
                {
                    case "Администратор":
                        adminMenu am = new adminMenu();
                        am.ShowDialog();
                        break;

                    case "Товаровед":
                        managerMenu mm = new managerMenu();
                        mm.ShowDialog();
                        break;

                    case "Продавец":
                        sellerMenu sm = new sellerMenu();
                        sm.ShowDialog();
                        break;

                    default:
                        MessageBox.Show("Неизвестная роль пользователя.");
                        break;
                }

                this.Show();

                comboBox1.SelectedIndex = -1;
                textBox2.Clear();
                textBox3.Clear();
                groupBox1.Visible = false;
                failCount = 0;
            }
            else
            {
                failCount++;

                if (failCount == 1)
                {
                    MessageBox.Show(
                        "Неверный логин или пароль. Введите CAPTCHA.");

                    groupBox1.Visible = true;
                    ShowCaptcha(index);
                } 
                else
                {
                    MessageBox.Show(
                        "Неверный логин или пароль. Попробуйте позже.",
                        "Ошибка авторизации",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    ShowCaptcha(index);
                    BlockFor10Seconds();
                }
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                    "Вы уверены, что хотите выйти?",
                    "Подтверждение выхода",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                this.Close();
            }
        }

        private void BlockFor10Seconds()
        {
            comboBox1.Enabled = false;
            textBox2.Enabled = false;
            textBox3.Enabled = false;
            button3.Enabled = false;
            button2.Enabled = false;
            button1.Enabled = false;
            timer1.Start();
        }

        private void ShowCaptcha(int i)
        {
            groupBox1.Visible = true;
            Random rnd = new Random();
            do
            {
                i = rnd.Next(images.Length);
            }
            while (i == index);
            index = i;
            pictureBox1.Image = images[i];
        }

        private void button3_Click(object sender, EventArgs e)
        {
            ShowCaptcha(index);
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            timer1.Stop();
            comboBox1.Enabled = true;
            textBox2.Enabled = true;
            textBox3.Enabled = true;
            button1.Enabled = true;
            button2.Enabled = true;
            button3.Enabled = true;
            ShowCaptcha(index);
        }
    }
}
