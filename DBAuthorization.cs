using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace music_shop
{
    internal class DBAuthorization
    {
        public static int userId = 0;
        public static string user = "", role = "", fio = "";

        public static string AuthName(string login)
        {
            try
            {
                DBConnection.cmd.CommandText =
                    $@"SELECT CONCAT(UserSurname, ' ',
                        LEFT(UserName, 1), '. ',
                        LEFT(UserPatronymic, 1), '.')
                       FROM user
                       WHERE UserLogin = '{login}';";

                object name = DBConnection.cmd.ExecuteScalar();

                return name.ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Ошибка при загрузке имени сотрудника: " + ex.Message,
                    "Ошибка загрузки",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                return "";
            }
        }

        public static void Authorization(string login, string password)
        {
            if (login == "admin" && password == "admin")
            {
                userId = -1;
                role = "Администратор";
                user = "admin";
                fio = "Системный администратор";

                Data.id = userId.ToString();
                Data.login = login;
                Data.password = password;
                return;
            }

            try
            {
                string hashedPassword = HashPassword(password);

                DBConnection.cmd.CommandText =
                    $@"SELECT u.UserID AS id, r.RoleName AS role
                       FROM user u
                       JOIN `role` r ON u.UserRole = r.RoleID
                       WHERE u.UserLogin = '{login}'
                       AND u.UserPassword = '{hashedPassword}';";

                using (MySqlDataReader reader =
                    DBConnection.cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        userId = Convert.ToInt32(reader["id"]);
                        role = reader["role"].ToString();
                        user = login;

                        Data.id = userId.ToString();
                        Data.login = login;
                        Data.password = password;

                        return;
                    }
                }

                userId = 0;
                user = role = null;
            }
            catch (Exception ex)
            {
                userId = 0;
                user = role = null;

                MessageBox.Show(
                    "Ошибка при авторизации: " + ex.Message,
                    "Не удалось войти",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        public static string HashPassword(string password)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
                StringBuilder sb = new StringBuilder();
                foreach (byte b in bytes)
                {
                    sb.Append(b.ToString("x2")); 
                }
                return sb.ToString();
            }
        }   
    }
}
