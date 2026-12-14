using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace music_shop.Tables
{
    internal class DBWriteOff
    {
        public static DataTable GetProductsForWriteOff()
        {
            DataTable dt = new DataTable();
            try
            {
                if (DBConnection.con == null || DBConnection.con.State != ConnectionState.Open)
                {
                    DBConnection.setConnectionStr();
                    DBConnection.ConnectDB();
                }
                string query = @"
                                SELECT
                                        ProductArticleNumber AS 'Артикул',
                                        ProductName AS 'Наименование',
                                        ProductCost AS 'Цена',
                                        ProductQuantityInStock AS 'Остаток'
                                    FROM product
                                    WHERE ProductQuantityInStock > 0
                                    ORDER BY ProductName ASC;";

                DBConnection.cmd.CommandText = query;

                using (MySqlDataReader reader = DBConnection.cmd.ExecuteReader())
                {
                    dt.Load(reader);
                }
            }

            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки товаров: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            return dt;
        }

        public static List<int> ExecuteWriteOff(int userId, DataGridView dgvItems)
        {
            List<int> createdIds = new List<int>();

            if (DBConnection.con == null || DBConnection.con.State != ConnectionState.Open)
            {
                DBConnection.setConnectionStr();
                DBConnection.ConnectDB();
            }

            MySqlTransaction transaction = DBConnection.con.BeginTransaction();

            try
            {
                DBConnection.cmd.Transaction = transaction;
                DBConnection.cmd.Parameters.Clear();

                foreach (DataGridViewRow row in dgvItems.Rows)
                {
                    if (row.IsNewRow) continue;

                    string article = row.Cells["Article"].Value.ToString().Replace("'", "''");
                    int qty = Convert.ToInt32(row.Cells["Quantity"].Value);
                    decimal sum = Convert.ToDecimal(row.Cells["Sum"].Value);
                    string reason = row.Cells["Reason"].Value.ToString().Replace("'", "''");
                    DBConnection.cmd.CommandText = $"SELECT ProductQuantityInStock FROM product WHERE ProductArticleNumber = '{article}';";

                    int stock = Convert.ToInt32(DBConnection.cmd.ExecuteScalar());

                    if (stock < qty)
                    {
                        throw new Exception($"Недостаточно товара (арт. {article}) на складе. Доступно: {stock} шт.");
                    }
                    string sumSql = sum.ToString("0.00", CultureInfo.InvariantCulture);

                    DBConnection.cmd.CommandText = $@"
                                        INSERT INTO writeoff 
                                (WriteOffUser, WriteOffProduct, WriteOffQuantity, 
                                WriteOffSum, WriteOffReason, WriteOffDate)
                                VALUES (
                                        {userId}, 
                                        '{article}', 
                                        {qty}, 
                                        {sumSql}, 
                                        '{reason}', 
                                        NOW());
                                SELECT LAST_INSERT_ID();";

                    int newId = Convert.ToInt32(DBConnection.cmd.ExecuteScalar());
                    createdIds.Add(newId);

                    DBConnection.cmd.CommandText = $@"
                                                    UPDATE product
                                                    SET ProductQuantityInStock = ProductQuantityInStock - {qty}
                                                    WHERE ProductArticleNumber = '{article}';";
                    DBConnection.cmd.ExecuteNonQuery();
                }
                transaction.Commit();
            }

            catch (Exception ex)
            { 
                transaction.Rollback();
                createdIds.Clear();
                MessageBox.Show("Ошибка при списании: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            finally
            {
                DBConnection.cmd.Transaction = null;
            }
            return createdIds;
        }
    }
}
