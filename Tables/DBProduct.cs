using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Drawing;


namespace music_shop.Tables
{
    internal class DBProduct
    {
        static public DataTable dtProduct = new DataTable();
        static public DataTable dtCategory = new DataTable();
        static public DataTable dtSupplier = new DataTable();
        static string sql = "";

        public static void ProductView(string where = "", string category = "", int sort = 0)
        {
            try
            {
                sql = @"SELECT 
                        p.ProductArticleNumber AS `Артикул`,
                        p.ProductPhoto,
                        p.ProductQuantityInStock AS `На складе`,
                        CONCAT(
                            p.ProductName, ' | ', p.ProductArticleNumber, '\n',
                            'Описание товара: ', IFNULL(p.ProductDescription, '—'), '\n',
                            'Производитель: ', IFNULL(s.SupplierName, '—'), '\n',
                            'Цена: ', p.ProductCost, ' руб.',
                            IF(p.ProductDiscount IS NOT NULL AND p.ProductDiscount > 0, 
                               CONCAT(' (со скидкой: ', ROUND(p.ProductCost * (1 - p.ProductDiscount / 100.0), 2), ' руб.)'), 
                               '')
                        ) AS `Описание товара`,
                        IF(p.ProductDiscount IS NOT NULL AND p.ProductDiscount > 0, 
                           CONCAT('Скидка\n', p.ProductDiscount, '%'), 
                           'Без скидки') AS `Размер скидки`
                    FROM product p
                    LEFT JOIN category c ON c.CategoryID = p.ProductCategory
                    LEFT JOIN supplier s ON s.SupplierID = p.ProductSupplier";

                string search = where.Replace("'", "''");
                string cat = category.Replace("'", "''");

                if (!string.IsNullOrWhiteSpace(where))
                {
                    sql += $@" WHERE (
                        p.ProductName LIKE '%{search}%'
                        OR p.ProductArticleNumber LIKE '%{search}%'
                    )";
                }

                if (!string.IsNullOrWhiteSpace(category))
                {
                    if (sql.Contains("WHERE"))
                        sql += $" AND c.CategoryName = '{cat}'";
                    else
                        sql += $" WHERE c.CategoryName = '{cat}'";
                }

                if (sort == 1)
                    sql += " ORDER BY p.ProductCost ASC";
                else if (sort == 2)
                    sql += " ORDER BY p.ProductCost DESC";

                DBConnection.cmd.CommandText = sql;

                dtProduct.Clear();
                DBConnection.da.Fill(dtProduct);
            }
            catch
            {
                MessageBox.Show(
                    "Ошибка при загрузке товаров.",
                    "Ошибка загрузки",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
        public static void CategoryView()
        {
            try
            {
                DBConnection.cmd.CommandText = @"
                    SELECT CategoryID, CategoryName
                    FROM category
                    ORDER BY CategoryName;";

                dtCategory.Clear();
                DBConnection.da.Fill(dtCategory);
            }
            catch
            {
                MessageBox.Show(
                    "Ошибка при загрузке категорий.",
                    "Ошибка загрузки",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
        public static void SupplierView()
        {
            try
            {
                DBConnection.cmd.CommandText = @"
                    SELECT SupplierID, SupplierName
                    FROM supplier
                    ORDER BY SupplierName;";

                dtSupplier.Clear();
                DBConnection.da.Fill(dtSupplier);
            }
            catch
            {
                MessageBox.Show(
                    "Ошибка при загрузке поставщиков.",
                    "Ошибка загрузки",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
        public static DataTable ProductInfo(string article)
        {
            try
            {
                DataTable dt = new DataTable();

                DBConnection.cmd.CommandText =
                    $@"SELECT *
                       FROM product
                       WHERE ProductArticleNumber = '{article.Replace("'", "''")}';";

                DBConnection.da.Fill(dt);

                return dt;
            }
            catch (MySqlException ex)
            {
                MessageBox.Show(
                    "Ошибка при загрузке информации о товаре: " + ex.Message,
                    "Ошибка загрузки",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                return null;
            }
        }

        private static int CalculateDiscount(int qty)
        {
            if (qty > 1000)
            {
                return 20;
            }
            else if (qty > 500)
            {
                return 15;
            }
            else if (qty > 200)
            {
                return 10;
            }
            else
            {
                return 0;
            }
        }

        public static bool AddProduct(
            string article,
            string name,
            decimal price,
            int qty,
            string description,
            int categoryId,
            int supplierId,
            string photo)
        {
            try
            {
                article = article.Trim();
                name = name.Trim();
                description = description.Trim();
                int discount = CalculateDiscount(qty);

                DBConnection.cmd.CommandText =
                    $@"SELECT COUNT(*) FROM product
                       WHERE ProductArticleNumber = '{article.Replace("'", "''")}';";

                int res = Convert.ToInt32(
                    DBConnection.cmd.ExecuteScalar());

                if (res > 0)
                {
                    MessageBox.Show(
                        "Товар с таким артикулом уже существует!",
                        "Не удалось добавить",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Exclamation);

                    return false;
                }

                string photoValue = string.IsNullOrWhiteSpace(photo)
                    ? "NULL"
                    : $"'{photo.Replace("'", "''")}'";

                sql =
                    $@"INSERT INTO product
                       (ProductArticleNumber, ProductName, ProductCost,
                        ProductQuantityInStock, ProductDiscount, ProductDescription,
                        ProductCategory, ProductSupplier, ProductPhoto)
                       VALUES
                       ('{article.Replace("'", "''")}',
                        '{name.Replace("'", "''")}',
                        '{price.ToString(System.Globalization.CultureInfo.InvariantCulture)}',
                        '{qty}',
                        '{discount}',
                        '{description.Replace("'", "''")}',
                        '{categoryId}',
                        '{supplierId}',
                        {photoValue});";

                DBConnection.cmd.CommandText = sql;

                int add = DBConnection.cmd.ExecuteNonQuery();

                if (add > 0)
                {
                    MessageBox.Show(
                        "Товар успешно добавлен!",
                        "Добавление",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    return true;
                }

                MessageBox.Show(
                    "Не удалось добавить товар.",
                    "Не удалось добавить",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return false;
            }
            catch (MySqlException ex)
            {
                MessageBox.Show(
                    $"Ошибка при добавлении товара: {ex.Message}",
                    "Ошибка добавления",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                return false;
            }
        }
        public static bool EditProduct(
            string article,
            string name,
            decimal price,
            int qty,
            string description,
            int categoryId,
            int supplierId,
            string photo)
        {
            try
            {
                article = article.Trim();
                name = name.Trim();
                description = description.Trim();
                int discount = CalculateDiscount(qty);
                string photoValue = string.IsNullOrWhiteSpace(photo)
                    ? "NULL"
                    : $"'{photo.Replace("'", "''")}'";

                sql =
                    $@"UPDATE product
                       SET ProductName = '{name.Replace("'", "''")}',
                           ProductCost = '{price.ToString(System.Globalization.CultureInfo.InvariantCulture)}',
                           ProductQuantityInStock = '{qty}',
                           ProductDiscount = '{discount}',
                           ProductDescription = '{description.Replace("'", "''")}',
                           ProductCategory = '{categoryId}',
                           ProductSupplier = '{supplierId}',
                           ProductPhoto = {photoValue}
                       WHERE ProductArticleNumber = '{article.Replace("'", "''")}';";

                DBConnection.cmd.CommandText = sql;

                int edit = DBConnection.cmd.ExecuteNonQuery();

                if (edit > 0)
                {
                    MessageBox.Show(
                        "Товар успешно обновлён!",
                        "Сохранение",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    return true;
                }

                MessageBox.Show(
                    "Не удалось изменить товар.",
                    "Не удалось изменить",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return false;
            }
            catch (MySqlException ex)
            {
                MessageBox.Show(
                    "Ошибка при обновлении товара: " + ex.Message,
                    "Ошибка обновления",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                return false;
            }
        }
        public static bool DeleteProduct(string article)
        {
            try
            {
                article = article.Trim();

                DBConnection.cmd.CommandText =
                    $@"SELECT COUNT(*) FROM orderproduct
                       WHERE ProductArticleNumber = '{article.Replace("'", "''")}';";

                int countOrders = Convert.ToInt32(
                    DBConnection.cmd.ExecuteScalar());

                if (countOrders > 0)
                {
                    MessageBox.Show(
                        "Невозможно удалить товар, так как он уже присутствует в заказах. Сначала удалите его из заказов.",
                        "Ошибка удаления",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return false;
                }

                sql =
                    $@"DELETE FROM product
                       WHERE ProductArticleNumber = '{article.Replace("'", "''")}';";

                DBConnection.cmd.CommandText = sql;

                int del = DBConnection.cmd.ExecuteNonQuery();

                if (del > 0)
                {
                    MessageBox.Show(
                        "Товар успешно удалён!",
                        "Удаление",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    return true;
                }

                MessageBox.Show(
                    "Не удалось удалить товар.",
                    "Удаление",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return false;
            }
            catch (MySqlException ex)
            {
                MessageBox.Show(
                    "Ошибка при удалении товара: " + ex.Message,
                    "Ошибка удаления",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                return false;
            }
        }

        public static bool ProductViewGrid(DataGridView dgv, string filter = "", string search = "", int sort = 0)
        {
            try
            {
                sql = @"
            SELECT 
                p.ProductPhoto,
                p.ProductArticleNumber AS `Артикул`,
                p.ProductName AS `Наименование`,
                c.CategoryName AS `Категория`,
                s.SupplierName AS `Поставщик`,
                p.ProductCost AS `Цена`,
                p.ProductQuantityInStock AS `На складе`
            FROM product p
            LEFT JOIN category c ON c.CategoryID = p.ProductCategory
            LEFT JOIN supplier s ON s.SupplierID = p.ProductSupplier
            WHERE 1=1";

                if (filter != "" && filter != "Все" && filter != "Все категории")
                {
                    sql += $" AND c.CategoryName = '{filter.Replace("'", "''")}'";
                }

                if (search != "")
                {
                    sql += $@" AND (
                p.ProductName LIKE '%{search.Replace("'", "''")}%'
                OR p.ProductArticleNumber LIKE '%{search.Replace("'", "''")}%'
            )";
                }

                if (sort == 1)
                    sql += " ORDER BY p.ProductCost ASC";
                else if (sort == 2)
                    sql += " ORDER BY p.ProductCost DESC";

                DBConnection.cmd.CommandText = sql;
                DataTable dt = new DataTable();
                DBConnection.da.Fill(dt);

                // Добавляем колонку под реальную картинку (Image)
                dt.Columns.Add("Фото", typeof(Image));

                string photosDir = System.IO.Path.Combine(Application.StartupPath, "Photos");
                string defaultPhoto = System.IO.Path.Combine(Application.StartupPath, "picture.png");

                foreach (DataRow row in dt.Rows)
                {
                    string photoName = row["ProductPhoto"]?.ToString();
                    string fullPath = !string.IsNullOrWhiteSpace(photoName)
                        ? System.IO.Path.Combine(photosDir, photoName)
                        : "";

                    if (System.IO.File.Exists(fullPath))
                        row["Фото"] = Image.FromFile(fullPath);
                    else if (System.IO.File.Exists(defaultPhoto))
                        row["Фото"] = Image.FromFile(defaultPhoto);
                }

                dgv.DataSource = null;
                dgv.Columns.Clear();
                dgv.AutoGenerateColumns = true;
                dgv.DataSource = dt;

       
                if (dgv.Columns.Contains("ProductPhoto"))
                    dgv.Columns["ProductPhoto"].Visible = false;

                if (dgv.Columns.Contains("Фото"))
                {
                    dgv.Columns["Фото"].DisplayIndex = 0;
                    dgv.Columns["Фото"].Width = 70;
                    ((DataGridViewImageColumn)dgv.Columns["Фото"]).ImageLayout = DataGridViewImageCellLayout.Zoom;
                }

      

                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Ошибка при загрузке товаров:\n" + ex.Message,
                    "Ошибка загрузки",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                return false;
            }
        }

    }
}
