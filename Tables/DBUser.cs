using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace music_shop.Tables
{
    internal class DBUser
    {
        static public DataTable dtUser = new DataTable();
        static public DataTable dtRole = new DataTable();
        static string sql = "";

        public static void UserView()
        {
            if (DBConnection.ConnectDB())
            {
                try
                {
                    DBConnection.cmd.CommandText = @"
                    SELECT 
                        u.UserID AS `ID`,
                        CONCAT(u.UserSurname, ' ', u.UserName, ' ', u.UserPatronymic) AS `ФИО`,
                        u.UserLogin AS `Логин`,
                        u.UserPassword,
                        r.RoleName AS `Роль`
                    FROM user u
                    INNER JOIN `role` r ON r.RoleID = u.UserRole
                    ORDER BY u.UserID;";

                    DBConnection.da.Fill(dtUser);

                    DataRow admin = dtUser.NewRow();
                    admin["Логин"] = "admin";
                    admin["ФИО"] = "Системный администратор";
                    dtUser.Rows.InsertAt(admin, 0);
                }
                catch
                {
                    MessageBox.Show(
                        "Ошибка при загрузке пользователей.",
                        "Ошибка загрузки",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }
            else
            {
                dtUser.Columns.Add("Логин");
                dtUser.Columns.Add("ФИО");
                DataRow admin = dtUser.NewRow();
                admin["Логин"] = "admin";
                admin["ФИО"] = "Системный администратор";
                dtUser.Rows.InsertAt(admin, 0);
            }
        }

        public static void RoleView()
        {
            try
            {
                DBConnection.cmd.CommandText = @"
                    SELECT RoleID, RoleName
                    FROM `role`
                    ORDER BY RoleID;";

                dtRole.Clear();
                DBConnection.da.Fill(dtRole);
            }
            catch
            {
                MessageBox.Show(
                    "Ошибка при загрузке ролей.",
                    "Ошибка загрузки",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        public static bool AddUser(
            string surname,
            string name,
            string patronymic,
            string login,
            string password,
            int roleId)
        {
            try
            {
                surname = surname.Trim();
                name = name.Trim();
                patronymic = patronymic.Trim();
                login = login.Trim();
                password = password.Trim();

                DBConnection.cmd.CommandText =
                    $@"SELECT COUNT(*) FROM user
                       WHERE UserLogin = '{login}';";

                int res = Convert.ToInt32(
                    DBConnection.cmd.ExecuteScalar());

                if (res > 0)
                {
                    MessageBox.Show(
                        "Пользователь с таким логином уже существует!",
                        "Не удалось добавить",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Exclamation);

                    return false;
                }

                string hashedPassword = DBAuthorization.HashPassword(password);

                sql =
                    $@"INSERT INTO user
                       (UserSurname, UserName, UserPatronymic,
                        UserLogin, UserPassword, UserRole)
                       VALUES
                       ('{surname}', '{name}', '{patronymic}',
                        '{login}', '{hashedPassword}', '{roleId}');";

                DBConnection.cmd.CommandText = sql;

                int add = DBConnection.cmd.ExecuteNonQuery();

                if (add > 0)
                {
                    MessageBox.Show(
                        "Пользователь успешно добавлен!",
                        "Добавление",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    return true;
                }

                MessageBox.Show(
                    "Не удалось добавить пользователя.",
                    "Не удалось добавить",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return false;
            }
            catch (MySqlException ex)
            {
                MessageBox.Show(
                    $"Ошибка при добавлении пользователя: {ex.Message}",
                    "Ошибка добавления",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                return false;
            }
        }

        public static bool EditUser(
            string id,
            string surname,
            string name,
            string patronymic,
            string login,
            string password,
            int roleId)
        {
            try
            {
                surname = surname.Trim();
                name = name.Trim();
                patronymic = patronymic.Trim();
                login = login.Trim();
                password = password.Trim();

                DBConnection.cmd.CommandText =
                    $@"SELECT COUNT(*) FROM user
                       WHERE UserLogin = '{login}'
                       AND UserID != '{id}';";

                int res = Convert.ToInt32(
                    DBConnection.cmd.ExecuteScalar());

                if (res > 0)
                {
                    MessageBox.Show(
                        "Другой пользователь с таким логином уже существует!",
                        "Не удалось изменить",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Exclamation);

                    return false;
                }

                if (!string.IsNullOrWhiteSpace(password))
                {
                    string hashedPassword = DBAuthorization.HashPassword(password);

                    sql =
                        $@"UPDATE user
                           SET UserSurname = '{surname}',
                               UserName = '{name}',
                               UserPatronymic = '{patronymic}',
                               UserLogin = '{login}',
                               UserPassword = '{hashedPassword}',
                               UserRole = '{roleId}'
                           WHERE UserID = '{id}';";
                }
                else
                {
                    sql =
                        $@"UPDATE user
                           SET UserSurname = '{surname}',
                               UserName = '{name}',
                               UserPatronymic = '{patronymic}',
                               UserLogin = '{login}',
                               UserRole = '{roleId}'
                           WHERE UserID = '{id}';";
                }

                DBConnection.cmd.CommandText = sql;

                int edit = DBConnection.cmd.ExecuteNonQuery();

                if (edit > 0)
                {
                    MessageBox.Show(
                        "Данные пользователя обновлены!",
                        "Сохранение",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    return true;
                }

                MessageBox.Show(
                    "Не удалось изменить данные пользователя.",
                    "Не удалось изменить",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return false;
            }
            catch (MySqlException ex)
            {
                MessageBox.Show(
                    "Ошибка при обновлении пользователя: " + ex.Message,
                    "Ошибка обновления",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                return false;
            }
        }

        public static bool DeleteUser(string id)
        {
            try
            {
                if (id == Data.id)
                {
                    MessageBox.Show(
                        "Вы не можете удалить собственную учётную запись!",
                        "Ошибка удаления",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return false;
                }

                DBConnection.cmd.CommandText =
                    $@"SELECT COUNT(*) FROM `order`
                       WHERE OrderClient = '{id}'
                       OR OrderUser = '{id}';";

                int countOrders = Convert.ToInt32(
                    DBConnection.cmd.ExecuteScalar());

                if (countOrders > 0)
                {
                    MessageBox.Show(
                        "Невозможно удалить пользователя, так как он присутствует в заказах.",
                        "Ошибка удаления",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return false;
                }

                sql =
                    $@"DELETE FROM user
                       WHERE UserID = '{id}';";

                DBConnection.cmd.CommandText = sql;

                int del = DBConnection.cmd.ExecuteNonQuery();

                if (del > 0)
                {
                    MessageBox.Show(
                        "Пользователь успешно удален!",
                        "Удаление",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    return true;
                }

                MessageBox.Show(
                    "Не удалось удалить пользователя.",
                    "Удаление",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return false;
            }
            catch (MySqlException ex)
            {
                MessageBox.Show(
                    "Ошибка при удалении пользователя: " + ex.Message,
                    "Ошибка удаления",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                return false;
            }
        }

        public static void EmployeeView()
        {
            try
            {
                DBConnection.cmd.CommandText = @"
            SELECT 
                u.UserID,
                CONCAT(TRIM(u.UserSurname), ' ', TRIM(u.UserName), ' ', TRIM(u.UserPatronymic)) AS `ФИО`
            FROM user u
            INNER JOIN `role` r ON r.RoleID = u.UserRole
            WHERE r.RoleName IN ('Продавец')
            ORDER BY u.UserSurname, u.UserName;";

                dtUser.Clear();
                DBConnection.da.Fill(dtUser);
            }
            catch
            {
                MessageBox.Show(
                    "Ошибка при загрузке списка сотрудников.",
                    "Ошибка загрузки",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

    }
}
