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
    internal class DBCategory
    {
        static public DataTable dtCategory = new DataTable();
        static string sql = "";

        public static void CategoryView()
        {
            try
            {
                DBConnection.cmd.CommandText = @"
                                                    SELECT 
                                                        CategoryID AS `ID`,
                                                        CategoryName AS `Название категории`
                                                    FROM Category
                                                    ORDER BY CategoryID;";
                dtCategory.Clear();
                DBConnection.da.Fill(dtCategory);
            }
            catch
            {
                MessageBox.Show("Ошибка при загрузке категорий товаров.",
                "Ошибка загрузки",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
            }
        }

        public static bool AddCategory(string name)
        {
            try
            {
                name = name.Trim();

                DBConnection.cmd.CommandText =
                                        $@"SELECT COUNT(*) FROM category
                                   WHERE CategoryName = '{name}';";

                int res = Convert.ToInt32(
                    DBConnection.cmd.ExecuteScalar());

                if (res > 0)
                {
                    MessageBox.Show(
                        "Категория с таким названием уже существует!",
                        "Не удалось добавить",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Exclamation);

                    return false;
                }

                sql =
                                $@"INSERT INTO category (CategoryName)
                           VALUES ('{name}');";

                DBConnection.cmd.CommandText = sql;

                int add = DBConnection.cmd.ExecuteNonQuery();

                if (add > 0)
                {
                    MessageBox.Show(
                        "Категория добавлена!",
                        "Добавление",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    return true;
                }

                MessageBox.Show(
                    "Не удалось добавить категорию.",
                    "Не удалось добавить",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return false;
            }
            catch (MySqlException ex)
            {
                MessageBox.Show(
                    $"Ошибка при добавлении категории: {ex.Message}",
                    "Ошибка добавления",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                return false;
            }
        }

        public static bool EditCategory(string id, string name)
        {
            try
            {
                name = name.Trim();

                DBConnection.cmd.CommandText =
                                    $@"SELECT COUNT(*) FROM category
                               WHERE CategoryName = '{name}'
                               AND CategoryID != '{id}';";

                int res = Convert.ToInt32(
                    DBConnection.cmd.ExecuteScalar());

                if (res > 0)
                {
                    MessageBox.Show(
                        "Другая категория с таким названием уже существует!",
                        "Не удалось изменить",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Exclamation);

                    return false;
                }

                sql =
                                $@"UPDATE category
                           SET CategoryName = '{name}'
                           WHERE CategoryID = '{id}';";

                DBConnection.cmd.CommandText = sql;

                int edit = DBConnection.cmd.ExecuteNonQuery();

                if (edit > 0)
                {
                    MessageBox.Show(
                        "Категория обновлена!",
                        "Сохранение",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    return true;
                }

                MessageBox.Show(
                    "Не удалось изменить категорию.",
                    "Не удалось изменить",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return false;
            }
            catch (MySqlException ex)
            {
                MessageBox.Show(
                    "Ошибка при обновлении категории: " + ex.Message,
                    "Ошибка обновления",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                return false;
            }
        }

        public static bool DeleteCategory(string id)
        {
            try
            {
                DBConnection.cmd.CommandText =
                                        $@"SELECT COUNT(*) FROM product
                                   WHERE ProductCategory = '{id}';";

                int countProducts = Convert.ToInt32(
                    DBConnection.cmd.ExecuteScalar());

                if (countProducts > 0)
                {
                    MessageBox.Show(
                        $"Невозможно удалить категорию, так как к ней привязаны товары: {countProducts} шт.",
                        "Ошибка удаления",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return false;
                }

                sql =
                                        $@"DELETE FROM category
                                   WHERE CategoryID = '{id}';";
                DBConnection.cmd.CommandText = sql;
                int del = DBConnection.cmd.ExecuteNonQuery();

                if (del > 0)
                {
                    MessageBox.Show(
                        "Категория успешно удалена!",
                        "Удаление",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    return true;
                }

                MessageBox.Show(
                    "Не удалось удалить категорию.",
                    "Удаление",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return false;
            }
            catch (MySqlException ex)
            {
                MessageBox.Show(
                    "Ошибка при удалении категории: " + ex.Message,
                    "Ошибка удаления",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                return false;
            }
        }
    }
}
