using System;
using System.Drawing;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace music_shop
{
    public partial class Authorization : Form
    {
        int failCount = 0;
        string textCaptcha;

        public Authorization()
        {
            InitializeComponent();
        }

        private void Authorization_Load(object sender, EventArgs e)
        {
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
                if (textBox3.Text != textCaptcha)
                {
                    MessageBox.Show(
                        "Неверно введена CAPTCHA!",
                        "Ошибка",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    ShowCaptcha();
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
                    ShowCaptcha();
                }
                else
                {
                    MessageBox.Show(
                        "Неверный логин или пароль. Попробуйте позже.",
                        "Ошибка авторизации",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    ShowCaptcha();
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

        private void ShowCaptcha()
        {
            groupBox1.Visible = true;
            pictureBox1.Image = CreateImage(pictureBox1.Width, pictureBox1.Height);
        }

        private Bitmap CreateImage(int Width, int Height)
        {
            Random rnd = new Random();

            //Создадим изображение
            Bitmap result = new Bitmap(Width, Height);

            //Вычислим позицию текста
            int Xpos = Width / 4; // примерно по центру
            int Ypos = Height / 4;

            //Добавим различные цвета ддя текста
            Brush[] colors = {
                                Brushes.Black,
                                Brushes.Red,
                                Brushes.RoyalBlue,
                                Brushes.Green,
                                Brushes.Yellow,
                                Brushes.White,
                                Brushes.Tomato,
                                Brushes.Sienna,
                                Brushes.Pink };

            //Добавим различные цвета линий
            Pen[] colorpens = {
                                Pens.Black,
                                Pens.Red,
                                Pens.RoyalBlue,
                                Pens.Green,
                                Pens.Yellow,
                                Pens.White,
                                Pens.Tomato,
                                Pens.Sienna,
                                Pens.Pink };

            //Делаем случайный стиль текста
            FontStyle[] fontstyle = {
                                FontStyle.Bold,
                                FontStyle.Italic,
                                FontStyle.Regular,
                                FontStyle.Strikeout,
                                FontStyle.Underline};

            //Добавим различные углы поворота текста
            Int16[] rotate = { 1, -1, 2, -2, -3, -3, 4, -4, 5, -5, 6, -6 };

            //Укажем где рисовать
            Graphics g = Graphics.FromImage((Image)result);

            //Пусть фон картинки будет серым
            g.Clear(Color.Gray);

            //Делаем случайный угол поворота текста
            g.RotateTransform(rnd.Next(rotate.Length));

            //Генерируем текст
            textCaptcha = String.Empty;
            string ALF = "0123456789ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz";
            for (int i = 0; i < 4; ++i)
            {
                textCaptcha += ALF[rnd.Next(ALF.Length)];
            }

            //Нарисуем сгенирируемый текст
            g.DrawString(textCaptcha,
                new Font("Arial", 35, fontstyle[rnd.Next(fontstyle.Length)]),
                colors[rnd.Next(colors.Length)],
                new PointF(Xpos, Ypos));

            //Добавим немного помех
            //Линии из углов
            g.DrawLine(colorpens[rnd.Next(colorpens.Length)],
                       new Point(0, 0),
                       new Point(Width - 1, Height - 1));

            g.DrawLine(colorpens[rnd.Next(colorpens.Length)],
                       new Point(0, Height - 1),
                       new Point(Width - 1, 0));


            //Белые точки
            for (int i = 0; i < Width; ++i)
                for (int j = 0; j < Height; ++j)
                    if (rnd.Next() % 20 == 0)
                        result.SetPixel(i, j, Color.White);

            return result;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            pictureBox1.Image = CreateImage(pictureBox1.Width, pictureBox1.Height);
        }
    }
}
