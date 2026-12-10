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
    internal class DBOrderProduct
    {
        static public DataTable dtOrderProduct = new DataTable();
        static public DataTable dtOrderInfo = new DataTable();
        static string sql = "";

        public static void OrderProductView(string orderId)
        {
            try
            {
                orderId = orderId.Trim().Replace("'", "''");

                DBConnection.cmd.CommandText = $@"
                            SELECT
                                op.OrderID AS `Номер заказа`,
                                op.ProductArticleNumber AS `Артикул`,
                                p.ProductName AS `Товар`,
                                op.OrderProductQuantity AS `Количество`,
                                p.ProductCost AS `Цена`,
                                IFNULL(p.ProductDiscount, 0) AS `Скидка`
                            FROM orderproduct op
                            JOIN product p
                                ON op.ProductArticleNumber = p.ProductArticleNumber
                            WHERE op.OrderID = '{orderId}';";

                dtOrderProduct.Clear();
                DBConnection.da.Fill(dtOrderProduct);
            }
            catch
            {
                MessageBox.Show(
                    "Ошибка при загрузке товаров заказа.",
                    "Ошибка загрузки",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        public static bool AddOrderProduct(
            string orderId,
            string article,
            int quantity)
        {
            try
            {
                if (quantity <= 0)
                    return false;

                orderId = orderId.Trim().Replace("'", "''");
                article = article.Trim().Replace("'", "''");

                sql = $@"
                    INSERT INTO orderproduct
                        (OrderID, ProductArticleNumber, OrderProductQuantity)
                    VALUES
                        ('{orderId}', '{article}', '{quantity}');";

                DBConnection.cmd.CommandText = sql;

                return DBConnection.cmd.ExecuteNonQuery() > 0;
            }
            catch (MySqlException ex)
            {
                MessageBox.Show(
                    "Ошибка при добавлении товара в заказ: " + ex.Message,
                    "Ошибка добавления",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                return false;
            }
        }

        public static bool EditOrderProduct(
            string orderId,
            string article,
            int quantity)
        {
            try
            {
                if (quantity <= 0)
                    return false;

                orderId = orderId.Trim().Replace("'", "''");
                article = article.Trim().Replace("'", "''");

                sql = $@"
                    UPDATE orderproduct
                    SET OrderProductQuantity = '{quantity}'
                    WHERE OrderID = '{orderId}'
                    AND ProductArticleNumber = '{article}';";

                DBConnection.cmd.CommandText = sql;

                int edit = DBConnection.cmd.ExecuteNonQuery();

                if (edit > 0)
                {
                    MessageBox.Show(
                        "Количество товара обновлено!",
                        "Сохранение",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    return true;
                }

                return false;
            }
            catch (MySqlException ex)
            {
                MessageBox.Show(
                    "Ошибка при обновлении товара заказа: " + ex.Message,
                    "Ошибка обновления",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                return false;
            }
        }

        public static bool DeleteOrderProduct(
            string orderId,
            string article)
        {
            try
            {
                orderId = orderId.Trim().Replace("'", "''");
                article = article.Trim().Replace("'", "''");

                sql = $@"
                    DELETE FROM orderproduct
                    WHERE OrderID = '{orderId}'
                    AND ProductArticleNumber = '{article}';";

                DBConnection.cmd.CommandText = sql;

                int del = DBConnection.cmd.ExecuteNonQuery();

                if (del > 0)
                {
                    MessageBox.Show(
                        "Товар удалён из заказа!",
                        "Удаление",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    return true;
                }

                return false;
            }
            catch (MySqlException ex)
            {
                MessageBox.Show(
                    "Ошибка при удалении товара из заказа: " + ex.Message,
                    "Ошибка удаления",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                return false;
            }
        }

        public static bool DeleteOrderProducts(string orderId)
        {
            try
            {
                orderId = orderId.Trim().Replace("'", "''");

                sql = $@"
                    DELETE FROM orderproduct
                    WHERE OrderID = '{orderId}';";

                DBConnection.cmd.CommandText = sql;

                DBConnection.cmd.ExecuteNonQuery();

                return true;
            }
            catch (MySqlException ex)
            {
                MessageBox.Show(
                    "Ошибка при удалении товаров заказа: " + ex.Message,
                    "Ошибка удаления",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                return false;
            }
        }

        public static DataTable CartView(
            Dictionary<string, int> cart)
        {
            DataTable dt = new DataTable();

            try
            {
                if (cart == null || cart.Count == 0)
                    return dt;

                string articles = "";

                foreach (string article in cart.Keys)
                {
                    articles += "'" +
                        article.Replace("'", "''") + "',";
                }

                articles = articles.TrimEnd(',');

                DBConnection.cmd.CommandText = $@"
                    SELECT
                        p.ProductArticleNumber,
                        p.ProductName,
                        c.CategoryName,
                        p.ProductCost,
                        IFNULL(p.ProductDiscount, 0) AS ProductDiscount,
                        p.ProductQuantityInStock
                    FROM product p
                    LEFT JOIN category c
                        ON p.ProductCategory = c.CategoryID
                    WHERE p.ProductArticleNumber IN ({articles});";

                DBConnection.da.Fill(dt);

                if (!dt.Columns.Contains("OrderProductQuantity"))
                    dt.Columns.Add("OrderProductQuantity", typeof(int));

                foreach (DataRow row in dt.Rows)
                {
                    string article =
                        row["ProductArticleNumber"].ToString();

                    if (cart.ContainsKey(article))
                    {
                        row["OrderProductQuantity"] =
                            cart[article];
                    }
                }

                return dt;
            }
            catch (MySqlException ex)
            {
                MessageBox.Show(
                    "Ошибка при загрузке корзины: " + ex.Message,
                    "Ошибка загрузки",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                return dt;
            }
        }
    }
}
