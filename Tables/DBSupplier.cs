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
    internal class DBSupplier
    {
        static public DataTable dtSupplier = new DataTable();
        static string sql = "";

        public static void SupplierView()
        {
            try
            {
                DBConnection.cmd.CommandText = @"
                    SELECT
                        SupplierID AS `ID`,
                        SupplierName AS `Название поставщика`,
                        SupplierContactPerson AS `Контактное лицо`,
                        SupplierPhone AS `Телефон`,
                        SupplierAddress AS `Адрес`
                    FROM supplier
                    ORDER BY SupplierName";

                dtSupplier.Clear();
                DBConnection.da.Fill(dtSupplier);
            }
            catch
            {
                MessageBox.Show(
                    "Ошибка при загрузке списка поставщиков.",
                    "Ошибка загрузки",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        public static bool AddSupplier(
            string name,
            string contactPerson,
            string phone,
            string address)
        {
            try
            {
                name = name.Trim().Replace("'", "''");
                contactPerson = contactPerson.Trim().Replace("'", "''");
                phone = phone.Trim().Replace("'", "''");
                address = address.Trim().Replace("'", "''");

                DBConnection.cmd.CommandText =
                    $@"SELECT COUNT(*) FROM supplier
                       WHERE SupplierPhone = '{phone}';";

                int res = Convert.ToInt32(
                    DBConnection.cmd.ExecuteScalar());

                if (res > 0)
                {
                    MessageBox.Show(
                        "Поставщик с таким номером телефона уже существует!",
                        "Не удалось добавить",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Exclamation);

                    return false;
                }

                sql =
                    $@"INSERT INTO supplier
                       (SupplierName, SupplierContactPerson,
                        SupplierPhone, SupplierAddress)
                       VALUES
                       ('{name}', '{contactPerson}',
                        '{phone}', '{address}');";

                DBConnection.cmd.CommandText = sql;

                int add = DBConnection.cmd.ExecuteNonQuery();

                if (add > 0)
                {
                    MessageBox.Show(
                        "Поставщик успешно добавлен!",
                        "Добавление",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    return true;
                }

                MessageBox.Show(
                    "Не удалось добавить поставщика.",
                    "Не удалось добавить",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return false;
            }
            catch (MySqlException ex)
            {
                MessageBox.Show(
                    $"Ошибка при добавлении поставщика: {ex.Message}",
                    "Ошибка добавления",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                return false;
            }
        }

        public static bool EditSupplier(
            string id,
            string name,
            string contactPerson,
            string phone,
            string address)
        {
            try
            {
                id = id.Trim().Replace("'", "''");
                name = name.Trim().Replace("'", "''");
                contactPerson = contactPerson.Trim().Replace("'", "''");
                phone = phone.Trim().Replace("'", "''");
                address = address.Trim().Replace("'", "''");

                DBConnection.cmd.CommandText =
                    $@"SELECT COUNT(*) FROM supplier
                       WHERE SupplierPhone = '{phone}'
                       AND SupplierID != '{id}';";

                int res = Convert.ToInt32(
                    DBConnection.cmd.ExecuteScalar());

                if (res > 0)
                {
                    MessageBox.Show(
                        "Другой поставщик с таким номером телефона уже существует!",
                        "Не удалось изменить",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Exclamation);

                    return false;
                }

                sql =
                    $@"UPDATE supplier
                       SET SupplierName = '{name}',
                           SupplierContactPerson = '{contactPerson}',
                           SupplierPhone = '{phone}',
                           SupplierAddress = '{address}'
                       WHERE SupplierID = '{id}';";

                DBConnection.cmd.CommandText = sql;

                int edit = DBConnection.cmd.ExecuteNonQuery();

                if (edit > 0)
                {
                    MessageBox.Show(
                        "Данные поставщика обновлены!",
                        "Сохранение",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    return true;
                }

                MessageBox.Show(
                    "Не удалось изменить данные поставщика.",
                    "Не удалось изменить",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return false;
            }
            catch (MySqlException ex)
            {
                MessageBox.Show(
                    "Ошибка при обновлении поставщика: " + ex.Message,
                    "Ошибка обновления",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                return false;
            }
        }

        public static bool DeleteSupplier(string id)
        {
            try
            {
                DBConnection.cmd.CommandText =
                    $@"SELECT COUNT(*) FROM product
                       WHERE ProductSupplier = '{id}';";

                int countProducts = Convert.ToInt32(
                    DBConnection.cmd.ExecuteScalar());

                if (countProducts > 0)
                {
                    MessageBox.Show(
                        "Невозможно удалить поставщика, так как он используется в товарах.",
                        "Ошибка удаления",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return false;
                }

                sql =
                    $@"DELETE FROM supplier
                       WHERE SupplierID = '{id}';";

                DBConnection.cmd.CommandText = sql;

                int del = DBConnection.cmd.ExecuteNonQuery();

                if (del > 0)
                {
                    MessageBox.Show(
                        "Поставщик успешно удален!",
                        "Удаление",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    return true;
                }

                MessageBox.Show(
                    "Не удалось удалить поставщика.",
                    "Удаление",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return false;
            }
            catch (MySqlException ex)
            {
                MessageBox.Show(
                    "Ошибка при удалении поставщика: " + ex.Message,
                    "Ошибка удаления",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                return false;
            }
        }
    }
}
