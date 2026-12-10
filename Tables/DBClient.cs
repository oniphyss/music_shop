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
    internal class DBClient
    {
        static public DataTable dtClient = new DataTable();
        static string sql = "";
        public static void ClientView()
        {
            try
            {
                DBConnection.cmd.CommandText = @"
                                                SELECT 
                                                    ClientID AS `ID`,
                                                    CONCAT(Surname, ' ', Name, ' ', Patronymic) AS `ФИО`,
                                                    PhoneNumber AS `Телефон`
                                                FROM client
                                                ORDER BY Surname";
                dtClient.Clear();
                DBConnection.da.Fill(dtClient);
            }
            catch
            {
                MessageBox.Show("Ошибка при загрузке списка клиентов.",
                "Ошибка загрузки",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
            }
        }

        public static bool AddClient(string surname, string name, string patronymic, string phone)
        {
            try
            {
                surname = surname.Trim();
                name = name.Trim();
                patronymic = patronymic.Trim();
                phone = phone.Trim();

                DBConnection.cmd.CommandText =
                    $@"SELECT COUNT(*) FROM client
                       WHERE PhoneNumber = '{phone}';";

                int res = Convert.ToInt32(
                    DBConnection.cmd.ExecuteScalar());

                if (res > 0)
                {
                    MessageBox.Show(
                        "Клиент с таким номером телефона уже существует!",
                        "Не удалось добавить",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Exclamation);

                    return false;
                }

                sql =
                    $@"INSERT INTO client 
                       (Surname, Name, Patronymic, PhoneNumber)
                       VALUES ('{surname}', '{name}', '{patronymic}', '{phone}');";

                DBConnection.cmd.CommandText = sql;

                int add = DBConnection.cmd.ExecuteNonQuery();

                if (add > 0)
                {
                    MessageBox.Show(
                        "Клиент успешно добавлен!",
                        "Добавление",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    return true;
                }

                MessageBox.Show(
                    "Не удалось добавить клиента.",
                    "Не удалось добавить",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return false;
            }
            catch (MySqlException ex)
            {
                MessageBox.Show(
                    $"Ошибка при добавлении клиента: {ex.Message}",
                    "Ошибка добавления",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                return false;
            }
        }

        public static bool EditClient(string id, string surname, string name, string patronymic, string phone)
        {
            try
            {
                surname = surname.Trim();
                name = name.Trim();
                patronymic = patronymic.Trim();
                phone = phone.Trim();

                DBConnection.cmd.CommandText =
                    $@"SELECT COUNT(*) FROM client
                       WHERE PhoneNumber = '{phone}'
                       AND ClientID != '{id}';";

                int res = Convert.ToInt32(
                    DBConnection.cmd.ExecuteScalar());

                if (res > 0)
                {
                    MessageBox.Show(
                        "Другой клиент с таким номером телефона уже существует!",
                        "Не удалось изменить",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Exclamation);

                    return false;
                }

                sql =
                    $@"UPDATE client
                       SET Surname = '{surname}',
                           Name = '{name}',
                           Patronymic = '{patronymic}',
                           PhoneNumber = '{phone}'
                       WHERE ClientID = '{id}';";

                DBConnection.cmd.CommandText = sql;

                int edit = DBConnection.cmd.ExecuteNonQuery();

                if (edit > 0)
                {
                    MessageBox.Show(
                        "Данные клиента обновлены!",
                        "Сохранение",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    return true;
                }

                MessageBox.Show(
                    "Не удалось изменить данные клиента.",
                    "Не удалось изменить",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return false;
            }
            catch (MySqlException ex)
            {
                MessageBox.Show(
                    "Ошибка при обновлении клиента: " + ex.Message,
                    "Ошибка обновления",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                return false;
            }
        }

        public static bool DeleteClient(string id)
        {
            try
            {
                DBConnection.cmd.CommandText =
                    $@"SELECT COUNT(*) FROM `order`
                       WHERE OrderClient = '{id}';";

                int countOrders = Convert.ToInt32(
                    DBConnection.cmd.ExecuteScalar());

                if (countOrders > 0)
                {
                    MessageBox.Show(
                        "Невозможно удалить клиента, так как он присутствует в заказах.",
                        "Ошибка удаления",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return false;
                }

                sql =
                    $@"DELETE FROM client
                       WHERE ClientID = '{id}';";

                DBConnection.cmd.CommandText = sql;

                int del = DBConnection.cmd.ExecuteNonQuery();

                if (del > 0)
                {
                    MessageBox.Show(
                        "Клиент успешно удален!",
                        "Удаление",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    return true;
                }

                MessageBox.Show(
                    "Не удалось удалить клиента.",
                    "Удаление",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return false;
            }
            catch (MySqlException ex)
            {
                MessageBox.Show(
                    "Ошибка при удалении клиента: " + ex.Message,
                    "Ошибка удаления",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                return false;
            }
        }
        public static DataTable ClientComboView()
        {
            DataTable dt = new DataTable();

            try
            {
                sql = @"
            SELECT
                ClientID,
                CONCAT(Surname, ' ', Name, ' ', Patronymic) AS ClientName
            FROM client
            ORDER BY Surname;";

                DBConnection.cmd.CommandText = sql;

                DBConnection.da.Fill(dt);

                return dt;
            }
            catch
            {
                MessageBox.Show(
                    "Ошибка при загрузке списка клиентов.",
                    "Ошибка загрузки",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                return dt;
            }
        }
    }
}
