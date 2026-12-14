using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using excel = Microsoft.Office.Interop.Excel;
using word = Microsoft.Office.Interop.Word;

namespace music_shop
{
    internal class Docs
    {
        public static void OrdersReportExcel(
            string fileAuthor,
            string newFilePath,
            DateTime dateStart,
            DateTime dateEnd,
            string employeeFilter,
            string sortOrder)
        {
            excel.Application exl = null;
            excel.Workbook xlWb = null;
            excel.Worksheet xlSh = null;
            bool isSuccess = false;

            try
            {
                string templatePath = Path.Combine(
                    System.Windows.Forms.Application.StartupPath,
                    "Docs",
                    "Отчет по заказам.xlsx");

                if (!File.Exists(templatePath))
                {
                    MessageBox.Show("Не найден шаблон для формирования документа: " + templatePath,
                        "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string query = @"
                    SELECT 
                        o.OrderID AS `Номер_заказа`,
                        o.OrderDate AS `Дата_заказа`,
                        CONCAT(TRIM(c.Surname), ' ', TRIM(c.Name), ' ', IFNULL(TRIM(c.Patronymic), '')) AS `ФИО_клиента`,
                        CONCAT(TRIM(u.UserSurname), ' ', TRIM(u.UserName), ' ', IFNULL(TRIM(u.UserPatronymic), '')) AS `ФИО_сотрудника`,
                        s.OrderStatusName AS `Статус`,
                        o.TotalAmount AS `Сумма_заказа`
                    FROM `order` o
                    LEFT JOIN `client` c ON o.OrderClient = c.ClientID
                    LEFT JOIN `user` u ON o.OrderUser = u.UserID
                    LEFT JOIN `orderstatus` s ON o.OrderStatus = s.OrderStatusID
                    WHERE o.OrderDate BETWEEN @dateStart AND @dateEnd ";

                bool hasEmployeeFilter = !string.IsNullOrEmpty(employeeFilter)
                                         && employeeFilter != "Без сортировки"
                                         && employeeFilter != "Все сотрудники";
                if (hasEmployeeFilter)
                {
                    query += " AND TRIM(CONCAT(TRIM(u.UserSurname), ' ', TRIM(u.UserName), ' ', IFNULL(TRIM(u.UserPatronymic), ''))) = @employee ";
                }

                if (sortOrder == "По возрастанию")
                {
                    query += " ORDER BY o.TotalAmount ASC;";
                }
                else if (sortOrder == "По убыванию")
                {
                    query += " ORDER BY o.TotalAmount DESC;";
                }
                else
                {
                    query += " ORDER BY o.OrderID DESC;";
                }

                if (DBConnection.con == null || DBConnection.con.State != ConnectionState.Open)
                {
                    DBConnection.setConnectionStr();
                    DBConnection.ConnectDB();
                }

                DBConnection.cmd.Parameters.Clear();
                DBConnection.cmd.CommandText = query;
                DBConnection.cmd.Parameters.AddWithValue("@dateStart", dateStart.ToString("yyyy-MM-dd"));
                DBConnection.cmd.Parameters.AddWithValue("@dateEnd", dateEnd.ToString("yyyy-MM-dd"));

                if (hasEmployeeFilter)
                {
                    DBConnection.cmd.Parameters.AddWithValue("@employee", employeeFilter.Trim());
                }

                DataTable dt = new DataTable();
                using (DBConnection.rdr = DBConnection.cmd.ExecuteReader())
                {
                    dt.Load(DBConnection.rdr);
                }
                DBConnection.cmd.Parameters.Clear();

                if (dt.Rows.Count == 0)
                {
                    MessageBox.Show("Заказы за выбранный период и с указанными фильтрами не найдены.",
                        "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                exl = new excel.Application();
                exl.DisplayAlerts = false;
                xlWb = exl.Workbooks.Open(templatePath, 0, false);
                xlSh = (excel.Worksheet)xlWb.Sheets[1];
                xlSh.Name = "Учёт заказов";

                xlSh.Cells[4, "B"] = $"Период: с {dateStart:dd.MM.yyyy} по {dateEnd:dd.MM.yyyy}";
                xlSh.Cells[5, "B"] = hasEmployeeFilter ? $"Сотрудник: {employeeFilter}" : "Сотрудник: Все сотрудники";

                int startRow = 8;
                int totalRows = dt.Rows.Count;

                if (totalRows > 1)
                {
                    excel.Range line = (excel.Range)xlSh.Rows[startRow + 1];
                    for (int i = 1; i < totalRows; i++)
                    {
                        line.Insert(excel.XlInsertShiftDirection.xlShiftDown,
                            excel.XlInsertFormatOrigin.xlFormatFromLeftOrAbove);
                    }
                    Marshal.ReleaseComObject(line);
                }

                int currentRow = startRow;
                foreach (DataRow row in dt.Rows)
                {
                    xlSh.Cells[currentRow, "B"] = row["Номер_заказа"].ToString();
                    xlSh.Cells[currentRow, "C"] = Convert.ToDateTime(row["Дата_заказа"]).ToString("dd.MM.yyyy");
                    xlSh.Cells[currentRow, "D"] = row["ФИО_клиента"].ToString().Trim();
                    xlSh.Cells[currentRow, "E"] = row["ФИО_сотрудника"].ToString().Trim();
                    xlSh.Cells[currentRow, "F"] = row["Статус"].ToString();
                    xlSh.Cells[currentRow, "G"] = Convert.ToDouble(row["Сумма_заказа"]);
                    currentRow++;
                }

                xlSh.Cells[currentRow, "B"] = "ИТОГО заказов:";
                xlSh.Cells[currentRow, "C"].Formula = $"=COUNTA(B{startRow}:B{currentRow - 1})";
                xlSh.Cells[currentRow, "F"] = "Общая выручка:";
                xlSh.Cells[currentRow, "G"].Formula = $"=SUM(G{startRow}:G{currentRow - 1})";

                excel.Range totalRange = xlSh.Range[$"B{currentRow}:G{currentRow}"];
                totalRange.Font.Bold = true;
                Marshal.ReleaseComObject(totalRange);

                excel.Range colG = xlSh.Range["G:G"];
                colG.NumberFormat = "#,##0.00";
                Marshal.ReleaseComObject(colG);

                excel.Range tableRange = xlSh.Range[$"B{startRow}:G{currentRow}"];
                tableRange.Borders.LineStyle = excel.XlLineStyle.xlContinuous;
                tableRange.Borders.Weight = excel.XlBorderWeight.xlThin;
                Marshal.ReleaseComObject(tableRange);

                excel.Range usedRange = xlSh.UsedRange;
                usedRange.Columns.AutoFit();
                Marshal.ReleaseComObject(usedRange);

                int footerRow = currentRow + 2;
                xlSh.Cells[footerRow, "B"] = "Дата формирования:";
                xlSh.Cells[footerRow, "C"] = DateTime.Now.ToString("dd.MM.yyyy");
                xlSh.Cells[footerRow + 1, "B"] = "Документ сформировал:";
                xlSh.Cells[footerRow + 1, "C"] = fileAuthor;

                xlWb.SaveAs(newFilePath);
                isSuccess = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при формировании отчета: " + ex.Message,
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (xlSh != null)
                {
                    Marshal.ReleaseComObject(xlSh);
                    xlSh = null;
                }
                if (xlWb != null)
                {
                    xlWb.Close(false);
                    Marshal.ReleaseComObject(xlWb);
                    xlWb = null;
                }
                if (exl != null)
                {
                    exl.Quit();
                    Marshal.ReleaseComObject(exl);
                    exl = null;
                }

                GC.Collect();
                GC.WaitForPendingFinalizers();
                GC.Collect();
                GC.WaitForPendingFinalizers();
            }

            if (isSuccess)
            {
                MessageBox.Show($"Документ успешно сформирован и сохранен.\n(Путь: {newFilePath})",
                    "Успешное создание документа",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
        }

        public static void OrderReceiptWord(int orderId, string fileAuthor)
        {
            word.Application wordApp = null;
            word.Document doc = null;

            try
            {
                string templatePath = Path.Combine(
                    System.Windows.Forms.Application.StartupPath,
                    "Docs",
                    "Чек заказа.docx");

                if (!File.Exists(templatePath))
                {
                    MessageBox.Show("Не найден шаблон чека: " + templatePath,
                        "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string query = @"
                            SELECT 
                                o.OrderID,
                                o.OrderDate,
                                o.TotalAmount,
                                s.OrderStatusName,
                                CONCAT(TRIM(c.Surname), ' ', TRIM(c.Name), ' ', IFNULL(TRIM(c.Patronymic), '')) AS ClientFIO,
                                IFNULL(c.PhoneNumber, 'Не указан') AS ClientPhone,
                                CONCAT(TRIM(u.UserSurname), ' ', TRIM(u.UserName), ' ', IFNULL(TRIM(u.UserPatronymic), '')) AS UserFIO,
                                p.ProductArticleNumber,
                                p.ProductName,
                                IFNULL(cat.CategoryName, 'Без категории') AS CategoryName,
                                p.ProductCost,
                                IFNULL(p.ProductDiscount, 0) AS ProductDiscount,
                                op.OrderProductQuantity
                            FROM `order` o
                            INNER JOIN `orderproduct` op ON o.OrderID = op.OrderID
                            INNER JOIN `product` p ON op.ProductArticleNumber = p.ProductArticleNumber
                            LEFT JOIN `category` cat ON p.ProductCategory = cat.CategoryID
                            LEFT JOIN `client` c ON o.OrderClient = c.ClientID
                            LEFT JOIN `user` u ON o.OrderUser = u.UserID
                            LEFT JOIN `orderstatus` s ON o.OrderStatus = s.OrderStatusID
                            WHERE o.OrderID = @orderId;";
                if (DBConnection.con == null || DBConnection.con.State != ConnectionState.Open)
                {
                    DBConnection.setConnectionStr();
                    DBConnection.ConnectDB();
                }

                DBConnection.cmd.Parameters.Clear();
                DBConnection.cmd.CommandText = query;
                DBConnection.cmd.Parameters.AddWithValue("@orderId", orderId);

                DataTable dt = new DataTable();
                using (MySqlDataReader reader = DBConnection.cmd.ExecuteReader())
                {
                    dt.Load(reader);
                }
                DBConnection.cmd.Parameters.Clear();

                if (dt.Rows.Count == 0)
                {
                    MessageBox.Show($"Заказ №{orderId} не найден или в нём нет товаров.",
                        "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                string fileName = $"Чек_заказа_№{orderId}_{DateTime.Now:ddMMyyyy_HHmmss}.docx";
                string newFilePath = Path.Combine(System.Windows.Forms.Application.StartupPath, fileName);

                wordApp = new word.Application();
                wordApp.Visible = false;
                wordApp.DisplayAlerts = word.WdAlertLevel.wdAlertsNone;

                doc = wordApp.Documents.Open(templatePath);
                word.Table itemsTable = doc.Tables[1];

                int totalItems = dt.Rows.Count;
                int totalQuantity = 0;
                decimal calculatedTotal = 0;

                for (int i = 1; i < totalItems; i++)
                {
                    itemsTable.Rows.Add(itemsTable.Rows[1]);
                }

                for (int i = 0; i < totalItems; i++)
                {
                    DataRow row = dt.Rows[i];
                    int rowIndex = i + 1;

                    string prodName = row["ProductName"].ToString().Trim();
                    string article = row["ProductArticleNumber"].ToString().Trim();
                    string category = row["CategoryName"].ToString().Trim();
                    decimal price = Convert.ToDecimal(row["ProductCost"]);
                    decimal discount = Convert.ToDecimal(row["ProductDiscount"]);
                    int qty = Convert.ToInt32(row["OrderProductQuantity"]);

                    decimal rowTotal = Math.Round(price * (1 - discount / 100m) * qty, 2);
                    totalQuantity += qty;
                    calculatedTotal += rowTotal;

                    string discountLine = discount > 0 ? $"\rСкидка: {discount:0}%" : "";

                    itemsTable.Cell(rowIndex, 1).Range.Text = $"{prodName}\rАрт: {article} | Кат: {category}";
                    itemsTable.Cell(rowIndex, 2).Range.Text = $"{qty} X {price:N2} ={rowTotal:N2}{discountLine}";
                }

                DataRow first = dt.Rows[0];
                decimal dbTotal = first["TotalAmount"] != DBNull.Value
                    ? Convert.ToDecimal(first["TotalAmount"])
                    : calculatedTotal;

                var replacements = new Dictionary<string, string>
                {
                    { "{OrderID}", first["OrderID"].ToString() },
                    { "{ItemsCount}", totalItems.ToString() },
                    { "{TotalQuantity}", totalQuantity.ToString() },
                    { "{TotalAmount}", dbTotal.ToString("N2") },
                    { "{OrderDate}", Convert.ToDateTime(first["OrderDate"]).ToString("dd.MM.yyyy") },
                    { "{OrderStatusName}", first["OrderStatusName"].ToString() },
                    { "{ClientFIO}", first["ClientFIO"].ToString().Trim() },
                    { "{ClientPhone}", first["ClientPhone"].ToString().Trim() },
                    { "{UserFIO}", first["UserFIO"].ToString().Trim() },
                    { "{FileAuthor}", fileAuthor },
                    { "{CreatedDateTime}", DateTime.Now.ToString("dd.MM.yyyy HH:mm") }
                };

                foreach (var item in replacements)
                {
                    word.Find find = doc.Content.Find;
                    find.ClearFormatting();
                    find.Replacement.ClearFormatting();
                    find.Execute(
                        FindText: item.Key,
                        ReplaceWith: item.Value ?? "",
                        Replace: word.WdReplace.wdReplaceAll);
                }

                doc.SaveAs(newFilePath);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при формировании чека: " + ex.Message,
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (doc != null)
                {
                    doc.Close(false);
                    Marshal.ReleaseComObject(doc);
                }
                if (wordApp != null)
                {
                    wordApp.NormalTemplate.Saved = true;
                    wordApp.Quit(false);
                    Marshal.ReleaseComObject(wordApp);
                }

                GC.Collect();
                GC.WaitForPendingFinalizers();
            }
        }

        public static void WriteOffActExcel(List<int> writeOffIds, string fileAuthor)
        {
            if (writeOffIds == null || writeOffIds.Count == 0) return;
            excel.Application exl = null;
            excel.Workbook xlWb = null;
            excel.Worksheet xlSh = null;

            try
            {

                string templatePath = Path.Combine(System.Windows.Forms.Application.StartupPath, "Docs", "Акт списания.xlsx");
                string ids = string.Join(",", writeOffIds);
                string query = $@"
                                SELECT w.WriteOffDate, w.WriteOffProduct, p.ProductName, p.ProductCost,
                                        w.WriteOffQuantity, w.WriteOffSum, w.WriteOffReason
                                    FROM writeoff w
                                    JOIN product p ON w.WriteOffProduct = p.ProductArticleNumber
                                    WHERE w.WriteOffID IN ({ids})
                                    ORDER BY w.WriteOffID;";

                if (DBConnection.con == null || DBConnection.con.State != ConnectionState.Open)
                {
                    DBConnection.setConnectionStr();
                    DBConnection.ConnectDB();
                }

                DBConnection.cmd.Parameters.Clear();
                DBConnection.cmd.CommandText = query;
                DataTable dt = new DataTable();

                using (DBConnection.rdr = DBConnection.cmd.ExecuteReader())
                {
                    dt.Load(DBConnection.rdr);
                }

                if (dt.Rows.Count == 0) return;

                int docNumber = writeOffIds[0];
                string newFilePath = Path.Combine(System.Windows.Forms.Application.StartupPath,
                        $"Акт списания_№{docNumber}_{DateTime.Now:ddMMyyyy_HHmmss}.xlsx");

                exl = new excel.Application { DisplayAlerts = false };
                xlWb = exl.Workbooks.Open(templatePath);
                xlSh = (excel.Worksheet)xlWb.Sheets[1];
                xlSh.Cells[3, "B"] = docNumber;
                xlSh.Cells[3, "E"] = Convert.ToDateTime(dt.Rows[0]["WriteOffDate"]).ToString("dd.MM.yyyy");
                int rowIdx = 6;

                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    if (i > 0)
                        ((excel.Range)xlSh.Rows[rowIdx]).Insert(excel.XlInsertShiftDirection.xlShiftDown);

                    DataRow r = dt.Rows[i];

                    xlSh.Cells[rowIdx, "A"] = r["WriteOffProduct"].ToString();
                    xlSh.Cells[rowIdx, "B"] = r["ProductName"].ToString();
                    xlSh.Cells[rowIdx, "C"] = Convert.ToInt32(r["WriteOffQuantity"]);
                    xlSh.Cells[rowIdx, "D"] = Convert.ToDecimal(r["ProductCost"]);
                    xlSh.Cells[rowIdx, "E"] = Convert.ToDecimal(r["WriteOffSum"]);
                    xlSh.Cells[rowIdx, "F"] = r["WriteOffReason"].ToString();
                    rowIdx++;

                }

                xlSh.Cells[rowIdx, "C"].Formula = $"=SUM(C6:C{rowIdx - 1})";
                xlSh.Cells[rowIdx, "E"].Formula = $"=SUM(E6:E{rowIdx - 1})";
                xlSh.Range[$"D6:E{rowIdx}"].NumberFormat = "#,##0.00";
                xlSh.Cells[rowIdx + 2, "B"] = fileAuthor;
                xlWb.SaveAs(newFilePath);

                MessageBox.Show($"Акт сохранен:\n{newFilePath}", "Готово", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            finally
            {
                if (xlSh != null) Marshal.ReleaseComObject(xlSh);
                if (xlWb != null) { xlWb.Close(false); Marshal.ReleaseComObject(xlWb); }
                if (exl != null) { exl.Quit(); Marshal.ReleaseComObject(exl); }
                GC.Collect();
            }
        }
    }
}
