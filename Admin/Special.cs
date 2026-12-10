using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace music_shop
{
    public partial class Special : Form
    {
        public Special()
        {
            InitializeComponent();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
        }

        private void LoadTablesToComboBoxes()
        {
            try
            {
                comboBox1.Items.Clear();
                comboBox2.Items.Clear();

                List<string> tables = DBImportExport.GetTables();

                foreach (string table in tables)
                {
                    comboBox1.Items.Add(table);
                    comboBox2.Items.Add(table);
                }

                if (comboBox1.Items.Count > 0)
                {
                    comboBox1.SelectedIndex = 0;
                    comboBox2.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Не удалось загрузить список таблиц:\n" + ex.Message,
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void Special_Load(object sender, EventArgs e)
        {
            LoadTablesToComboBoxes();
        }

        private void btnImport_Click(object sender, EventArgs e)
        {
            if (comboBox1.SelectedItem == null)
            {
                MessageBox.Show("Выберите таблицу для импорта.", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string tableName = comboBox1.SelectedItem.ToString();

            using (var ofd = new OpenFileDialog())
            {
                ofd.Filter = "CSV файлы (*.csv)|*.csv|Все файлы (*.*)|*.*";
                ofd.Title = $"Выберите CSV файл для импорта в таблицу «{tableName}»";

                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        int rowsInserted = DBImportExport.ImportTable(tableName, ofd.FileName);
                        MessageBox.Show(
                            $"Импорт завершён!\nТаблица: {tableName}\nДобавлено записей: {rowsInserted}",
                            "Успех",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(
                            "Ошибка при импорте таблицы:\n" + ex.Message,
                            "Ошибка импорта",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void btnExport_Click(object sender, EventArgs e)
        {
            if (comboBox2.SelectedItem == null)
            {
                MessageBox.Show("Выберите таблицу для экспорта.", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string tableName = comboBox2.SelectedItem.ToString();

            using (var sfd = new SaveFileDialog())
            {
                sfd.Filter = "CSV файлы (*.csv)|*.csv";
                sfd.FileName = $"{tableName}.csv";
                sfd.Title = $"Сохранить таблицу «{tableName}» как CSV";

                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        DBImportExport.ExportTable(tableName, sfd.FileName);
                        MessageBox.Show(
                            $"Экспорт таблицы «{tableName}» успешно выполнен!",
                            "Успех",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(
                            "Ошибка при экспорте таблицы:\n" + ex.Message,
                            "Ошибка экспорта",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void btnBackup_Click(object sender, EventArgs e)
        {
            using (var fbd = new FolderBrowserDialog())
            {
                fbd.Description = "Выберите папку для сохранения резервной копии базы данных";

                if (fbd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        // Создаем подпапку с текущей датой и временем, чтобы не перезаписывать старые бэкапы
                        string backupFolder = Path.Combine(
                            fbd.SelectedPath,
                            $"Backup_{Data.database}_{DateTime.Now:yyyy-MM-dd_HH-mm-ss}");

                        int tablesCount = DBImportExport.BackupDatabase(backupFolder);

                        MessageBox.Show(
                            $"Резервное копирование завершено!\nСохранено таблиц: {tablesCount}\nПуть: {backupFolder}",
                            "Успех",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(
                            "Ошибка при создании резервной копии:\n" + ex.Message,
                            "Ошибка резервного копирования",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void btnRecovery_Click(object sender, EventArgs e)
        {
            DialogResult confirm = MessageBox.Show(
                "Все текущие данные в базе будут удалены и заменены данными из резервной копии. Продолжить?",
                "Подтверждение восстановления",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (confirm != DialogResult.Yes) return;

            // Шаг 1: Выбор SQL-скрипта структуры БД
            string scriptPath = "";
            using (var ofd = new OpenFileDialog())
            {
                ofd.Filter = "SQL скрипты (*.sql)|*.sql|Все файлы (*.*)|*.*";
                ofd.Title = "Выберите SQL-скрипт структуры пустой базы данных";

                // Если в папке с программой есть папка Scripts, открываем её по умолчанию
                string defaultScriptsDir = Path.Combine(Directory.GetCurrentDirectory(), "Scripts");
                if (Directory.Exists(defaultScriptsDir))
                    ofd.InitialDirectory = defaultScriptsDir;

                if (ofd.ShowDialog() != DialogResult.OK) return;
                scriptPath = ofd.FileName;
            }

            // Шаг 2: Выбор папки с CSV-файлами резервной копии
            string backupFolder = "";
            using (var fbd = new FolderBrowserDialog())
            {
                fbd.Description = "Выберите папку с CSV-файлами резервной копии";
                if (fbd.ShowDialog() != DialogResult.OK) return;
                backupFolder = fbd.SelectedPath;
            }

            // Шаг 3: Выполнение восстановления
            try
            {
                DBImportExport.RestoreDatabase(scriptPath, backupFolder);
                LoadTablesToComboBoxes();

                MessageBox.Show(
                    "База данных успешно восстановлена из скрипта и резервной копии!",
                    "Восстановление завершено",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Ошибка при восстановлении базы данных:\n" + ex.Message,
                    "Ошибка восстановления",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}
