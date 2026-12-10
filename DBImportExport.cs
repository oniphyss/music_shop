using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static Mysqlx.Resultset.ColumnMetaData.Types;

namespace music_shop
{
    internal class DBImportExport
    {
        public static List<string> GetTables()
        {
            List<string> tables = new List<string>();
            using (var con = new MySqlConnection(DBConnection.conStr))
            {
                con.Open();
                DataTable dt = con.GetSchema("Tables");
                foreach (DataRow row in dt.Rows)
                {
                    tables.Add(row["TABLE_NAME"].ToString());
                }
            }
            return tables;
        }

        public static void ExportTable(string tableName, string filePath)
        {
            using (var con = new MySqlConnection(DBConnection.conStr))
            {
                con.Open();
                using (var cmd = new MySqlCommand($"SELECT * FROM `{tableName}`", con))
                using (var da = new MySqlDataAdapter(cmd))
                {
                    var dt = new DataTable();
                    da.Fill(dt);

                    var sb = new StringBuilder();

                    for (int i = 0; i < dt.Columns.Count; i++)
                    {
                        sb.Append(dt.Columns[i].ColumnName);
                        if (i < dt.Columns.Count - 1) sb.Append(";");
                    }
                    sb.AppendLine();

                    foreach (DataRow row in dt.Rows)
                    {
                        for (int i = 0; i < dt.Columns.Count; i++)
                        {
                            string val;
                            if (row[i] == DBNull.Value)
                            {
                                val = "";
                            }
                            else if (row[i] is DateTime dateTime)
                            {
                                val = dateTime.TimeOfDay == TimeSpan.Zero
                                    ? dateTime.ToString("yyyy-MM-dd")
                                    : dateTime.ToString("yyyy-MM-dd HH:mm:ss");
                            }
                            else
                            {
                                val = Convert.ToString(row[i], CultureInfo.InvariantCulture);
                            }

                            sb.Append(val);
                            if (i < dt.Columns.Count - 1) sb.Append(";");
                        }
                        sb.AppendLine();
                    }

                    File.WriteAllText(filePath, sb.ToString(), Encoding.UTF8);
                }
            }
        }
        public static int ImportTable(string tableName, string csvPath)
        {
            using (var con = new MySqlConnection(DBConnection.conStr))
            {
                con.Open();
                return ImportTable(tableName, csvPath, con);
            }
        }
        public static int ImportTable(string tableName, string csvPath, MySqlConnection con)
        {
            string[] readText = File.ReadAllLines(csvPath, Encoding.UTF8);
            if (readText.Length <= 1) return 0; 

            string[] titleField = readText[0].Split(';');
            string columns = string.Join(",", titleField.Select(c => $"`{c.Trim()}`"));
            StringBuilder strCmd = new StringBuilder($"INSERT INTO `{tableName}` ({columns}) VALUES ");

            int validRows = 0;

            foreach (string str in readText.Skip(1))
            {
                if (string.IsNullOrWhiteSpace(str)) continue;

                string[] valField = str.Split(';');
                if (valField.Length != titleField.Length)
                {
                    throw new Exception(
                        $"Несоответствие количества столбцов!\n" +
                        $"В файле: {valField.Length}, таблица «{tableName}» ожидает {titleField.Length}.\n" +
                        $"Строка: {str}");
                }

                strCmd.Append("(");
                for (int i = 0; i < valField.Length; i++)
                {
                    if (string.IsNullOrEmpty(valField[i]))
                    {
                        strCmd.Append("NULL");
                    }
                    else
                    {
                        string escapedVal = MySqlHelper.EscapeString(valField[i]);
                        strCmd.Append($"'{escapedVal}'");
                    }

                    if (i < valField.Length - 1) strCmd.Append(",");
                }
                strCmd.Append("),");
                validRows++;
            }

            if (validRows == 0) return 0;

            strCmd[strCmd.Length - 1] = ';';

            using (var cmd = new MySqlCommand(strCmd.ToString(), con))
            {
                return cmd.ExecuteNonQuery();
            }
        }

        public static int BackupDatabase(string folderPath)
        {
            Directory.CreateDirectory(folderPath);
            List<string> tables = GetTables();

            foreach (string table in tables)
            {
                string filePath = Path.Combine(folderPath, $"{table}.csv");
                ExportTable(table, filePath);
            }

            return tables.Count;
        }

        public static void RestoreDatabase(string sqlScriptPath, string backupFolderPath)
        {
            if (!File.Exists(sqlScriptPath))
                throw new FileNotFoundException("SQL-скрипт структуры БД не найден.", sqlScriptPath);

            string serverConStr = $"server={Data.host};uid={Data.uid};pwd={Data.pwd};";
            string scriptText = File.ReadAllText(sqlScriptPath, Encoding.UTF8);

            using (var con = new MySqlConnection(serverConStr))
            {
                con.Open();
                var script = new MySqlScript(con, scriptText);
                script.Execute();
            }

            string[] csvFiles = Directory.GetFiles(backupFolderPath, "*.csv");

            using (var con = new MySqlConnection(DBConnection.conStr))
            {
                con.Open();

                using (var cmdDisableFK = new MySqlCommand("SET FOREIGN_KEY_CHECKS = 0;", con))
                {
                    cmdDisableFK.ExecuteNonQuery();
                }

                try
                {
                    foreach (string file in csvFiles)
                    {
                        string tableName = Path.GetFileNameWithoutExtension(file);
                        ImportTable(tableName, file, con);
                    }
                }
                finally
                {
                    using (var cmdEnableFK = new MySqlCommand("SET FOREIGN_KEY_CHECKS = 1;", con))
                    {
                        cmdEnableFK.ExecuteNonQuery();
                    }
                }
            }
        }
    }
}
