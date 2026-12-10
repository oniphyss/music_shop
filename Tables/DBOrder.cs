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
    internal class DBOrder
    {
        static public DataTable dtOrder = new DataTable();
        static public DataTable dtOrderStatus = new DataTable();
        static public DataTable dtOrderInfo = new DataTable();
        static string sql = "";

        public static void OrderView(
                string search = "",
                string employee = "",
                string status = "",
                int sort = 0)
        {
            try
            {
                sql = @"
                        SELECT
                            o.OrderID AS `Номер заказа`,
                            DATE_FORMAT(o.OrderDate, '%d.%m.%Y') AS `Дата заказа`,
                            CONCAT(
                                TRIM(c.Surname), ' ',
                                TRIM(c.Name), ' ',
                                IFNULL(TRIM(c.Patronymic), '')
                            ) AS `ФИО клиента`,
                            CONCAT(
                                TRIM(e.UserSurname), ' ',
                                TRIM(e.UserName), ' ',
                                IFNULL(TRIM(e.UserPatronymic), '')
                            ) AS `ФИО сотрудника`,
                            s.OrderStatusName AS `Статус`,
                            o.TotalAmount AS `Сумма заказа`
                        FROM `order` o
                        LEFT JOIN `client` c ON c.ClientID = o.OrderClient
                        LEFT JOIN `user` e ON e.UserID = o.OrderUser
                        LEFT JOIN `orderstatus` s ON s.OrderStatusID = o.OrderStatus
                        WHERE 1=1";

                if (!string.IsNullOrWhiteSpace(search))
                {
                    string str = search.Trim().Replace("'", "''");

                    sql += $" AND CAST(o.OrderID AS CHAR) LIKE '%{str}%'";
                }

                if (!string.IsNullOrWhiteSpace(employee) &&
                    employee != "Все сотрудники")
                {
                    string fio = employee.Trim().Replace("'", "''");

                    sql += $@"
                AND CONCAT(
                    TRIM(e.UserSurname), ' ',
                    TRIM(e.UserName), ' ',
                    IFNULL(TRIM(e.UserPatronymic), '')
                ) = '{fio}'";
                }

                if (!string.IsNullOrWhiteSpace(status) &&
                    status != "Все статусы")
                {
                    string orderStatus = status.Trim().Replace("'", "''");

                    sql += $" AND s.OrderStatusName = '{orderStatus}'";
                }

                if (sort == 1)
                    sql += " ORDER BY o.TotalAmount ASC";
                else if (sort == 2)
                    sql += " ORDER BY o.TotalAmount DESC";
                else
                    sql += " ORDER BY o.OrderID DESC";

                DBConnection.cmd.CommandText = sql;

                dtOrder.Clear();
                DBConnection.da.Fill(dtOrder);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Ошибка при загрузке списка заказов:\n" + ex.Message,
                    "Ошибка загрузки",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        public static void OrderStatusView()
        {
            try
            {
                DBConnection.cmd.CommandText = @"
                                                SELECT OrderStatusName
                                                FROM orderstatus
                                                ORDER BY OrderStatusID;";

                dtOrderStatus.Clear();
                DBConnection.da.Fill(dtOrderStatus);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Ошибка при загрузке статусов заказов:\n" + ex.Message,
                    "Ошибка загрузки",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        public static int CreateOrder(
            string clientId,
            string userId,
            Dictionary<string, int> cart,
            DateTime orderDate,
            out decimal total)
        {
            total = 0;
            MySqlTransaction transaction = null;

            try
            {
                if (DBConnection.con == null ||
                    DBConnection.con.State != ConnectionState.Open)
                {
                    throw new Exception("Нет открытого подключения к базе данных.");
                }

                if (cart == null || cart.Count == 0)
                    throw new Exception("Корзина пуста.");

                int parsedClientId;
                int parsedUserId;

                if (!int.TryParse(clientId, out parsedClientId) ||
                    !int.TryParse(userId, out parsedUserId))
                {
                    throw new Exception("Некорректный ID клиента или сотрудника.");
                }

                transaction = DBConnection.con.BeginTransaction();
                DBConnection.cmd.Transaction = transaction;

                DBConnection.cmd.CommandText = @"
                    SELECT OrderStatusID
                    FROM orderstatus
                    WHERE OrderStatusName = 'Новый'
                    LIMIT 1;";

                object status = DBConnection.cmd.ExecuteScalar();

                if (status == null || status == DBNull.Value)
                    throw new Exception("Не найден статус «Новый».");

                string statusId = status.ToString();

                decimal orderTotal = 0;

                foreach (KeyValuePair<string, int> item in cart)
                {
                    if (item.Value <= 0)
                        throw new Exception("Количество товара должно быть больше нуля.");

                    string article = item.Key.Replace("'", "''");

                    DBConnection.cmd.CommandText = $@"
                        SELECT
                            ProductCost,
                            IFNULL(ProductDiscount, 0) AS ProductDiscount,
                            ProductQuantityInStock
                        FROM product
                        WHERE ProductArticleNumber = '{article}'
                        FOR UPDATE;";

                    decimal price;
                    decimal discount;
                    int stock;

                    using (MySqlDataReader reader =
                        DBConnection.cmd.ExecuteReader())
                    {
                        if (!reader.Read())
                            throw new Exception(
                                $"Товар с артикулом {item.Key} не найден.");

                        price = Convert.ToDecimal(reader["ProductCost"]);
                        discount = Convert.ToDecimal(reader["ProductDiscount"]);
                        stock = Convert.ToInt32(reader["ProductQuantityInStock"]);
                    }

                    if (item.Value > stock)
                    {
                        throw new Exception(
                            $"Недостаточно товара с артикулом {item.Key} на складе.");
                    }

                    if (discount < 0) discount = 0;
                    if (discount > 100) discount = 100;

                    orderTotal += price * item.Value *
                        (100m - discount) / 100m;
                }

                DBConnection.cmd.CommandText = $@"
                                                    INSERT INTO `order`
                                                        (OrderDate, OrderClient, OrderUser, OrderStatus, TotalAmount)
                                                    VALUES
                                                        ('{orderDate.ToString("yyyy-MM-dd HH:mm:ss")}',
                                                         '{parsedClientId}',
                                                         '{parsedUserId}',
                                                         '{statusId}',
                                                         '{orderTotal.ToString(CultureInfo.InvariantCulture)}');";

                int add = DBConnection.cmd.ExecuteNonQuery();

                if (add <= 0)
                    throw new Exception("Не удалось создать заказ.");

                DBConnection.cmd.CommandText = "SELECT LAST_INSERT_ID();";

                int orderId = Convert.ToInt32(
                    DBConnection.cmd.ExecuteScalar());

                foreach (KeyValuePair<string, int> item in cart)
                {
                    if (!DBOrderProduct.AddOrderProduct(
                        orderId.ToString(),
                        item.Key,
                        item.Value))
                    {
                        throw new Exception(
                            "Не удалось добавить товар в заказ.");
                    }

                    string article = item.Key.Replace("'", "''");

                    DBConnection.cmd.CommandText = $@"
                        UPDATE product
                        SET ProductQuantityInStock =
                            ProductQuantityInStock - {item.Value}
                        WHERE ProductArticleNumber = '{article}'
                        AND ProductQuantityInStock >= {item.Value};";

                    int update = DBConnection.cmd.ExecuteNonQuery();

                    if (update <= 0)
                    {
                        throw new Exception(
                            $"Не удалось обновить остаток товара {item.Key}.");
                    }
                }

                transaction.Commit();

                total = orderTotal;

                return orderId;
            }
            catch (Exception ex)
            {
                if (transaction != null)
                {
                    try
                    {
                        transaction.Rollback();
                    }
                    catch { }
                }

                MessageBox.Show(
                    "Не удалось оформить заказ:\n" + ex.Message,
                    "Ошибка оформления",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                return 0;
            }
            finally
            {
                if (DBConnection.cmd != null)
                    DBConnection.cmd.Transaction = null;

                if (transaction != null)
                    transaction.Dispose();
            }
        }

        public static bool DeleteOrder(string id)
        {
            try
            {
                DBConnection.cmd.CommandText = $@"
                    DELETE FROM orderproduct
                    WHERE OrderID = '{id}';";

                DBConnection.cmd.ExecuteNonQuery();

                DBConnection.cmd.CommandText = $@"
                    DELETE FROM `order`
                    WHERE OrderID = '{id}';";

                int del = DBConnection.cmd.ExecuteNonQuery();

                if (del > 0)
                {
                    MessageBox.Show(
                        "Заказ успешно удалён!",
                        "Удаление",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    return true;
                }

                MessageBox.Show(
                    "Не удалось удалить заказ.",
                    "Удаление",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return false;
            }
            catch (MySqlException ex)
            {
                MessageBox.Show(
                    "Ошибка при удалении заказа: " + ex.Message,
                    "Ошибка удаления",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                return false;
            }
        }

        public static void OrderInfo(string orderId)
        {
            try
            {
                orderId = orderId.Trim().Replace("'", "''");

                DBConnection.cmd.CommandText = $@"
                                                SELECT
                                                    o.OrderID,
                                                    DATE_FORMAT(o.OrderDate, '%d.%m.%Y') AS OrderDate,
                                                    c.Surname,
                                                    c.Name,
                                                    c.Patronymic,
                                                    c.PhoneNumber,
                                                    s.OrderStatusName
                                                FROM `order` o
                                                LEFT JOIN client c ON c.ClientID = o.OrderClient
                                                LEFT JOIN orderstatus s ON s.OrderStatusID = o.OrderStatus
                                                WHERE o.OrderID = '{orderId}';";

                dtOrderInfo.Clear();
                DBConnection.da.Fill(dtOrderInfo);
            }
            catch (MySqlException ex)
            {
                MessageBox.Show(
                    "Ошибка при загрузке информации о заказе: " + ex.Message,
                    "Ошибка загрузки",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        public static bool UpdateOrderStatus(string orderId, string statusName)
        {
            try
            {
                orderId = orderId.Trim().Replace("'", "''");
                statusName = statusName.Trim().Replace("'", "''");

                DBConnection.cmd.CommandText = $@"
                                                UPDATE `order`
                                                SET OrderStatus = (
                                                    SELECT OrderStatusID 
                                                    FROM orderstatus 
                                                    WHERE OrderStatusName = '{statusName}' 
                                                    LIMIT 1
                                                )
                                                WHERE OrderID = '{orderId}';";

                return DBConnection.cmd.ExecuteNonQuery() > 0;
            }
            catch (MySqlException ex)
            {
                MessageBox.Show(
                    "Ошибка при обновлении статуса заказа: " + ex.Message,
                    "Ошибка сохранения",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return false;
            }
        }
    }
}
