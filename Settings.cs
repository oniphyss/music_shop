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
    public partial class Settings : Form
    {
        public Settings()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (txtServer.Text != "" && txtUser.Text != "" && txtPassword.Text != "")
            {
                DBConnection.setConnectionStr(
                    txtServer.Text,
                    txtUser.Text,
                    txtPassword.Text);

                if (DBConnection.ConnectDB())
                {
                    MessageBox.Show("Подключение к базе данных успешно установлено!",
                        "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.Close();
                }
                else if (DBConnection.TestServerConnection())
                {
                    MessageBox.Show("Подключение к серверу MySQL установлено, но база данных отсутствует. " +
                        "Войдите под учетной записью admin для её восстановления.",
                        "Требуется восстановление БД", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Не удалось подключиться к серверу. Проверьте логин, пароль и адрес сервера.",
                        "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("Пожалуйста, заполните все поля для подключения.",
                    "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
        }
    }
}
