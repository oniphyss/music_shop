using System;
using System.Drawing;
using System.Security.Cryptography;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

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
                    "Не удалось подключиться к базе данных.",
                    "Ошибка подключения",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                this.Close();
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (groupBox1.Visible)
            {
                if (textBox3.Text != textCaptcha[index])
                {
                    MessageBox.Show(
                        "Неверно введена CAPTCHA!",
                        "Ошибка",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    ShowCaptcha(index);
                    return;
                }
            }

            if (string.IsNullOrWhiteSpace(textBox1.Text) ||
                string.IsNullOrWhiteSpace(textBox2.Text))
            {
                MessageBox.Show("Введите логин и пароль!");
                return;
            }

            DBAuthorization.Authorization(
                textBox1.Text.Trim(),
                textBox2.Text);

            if (DBAuthorization.role != null)
            {
                DBAuthorization.fio = DBAuthorization.AuthName(textBox1.Text.Trim());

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

                textBox1.Clear();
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
    }
}
