using Tyuiu.GluhovaUA.Sprint7.Project.V7.Lib;
using System;
using System.Windows.Forms;
using System.IO;
namespace Tyuiu.GluhovaUA.Sprint7.Project.V7
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();


        }
        private string currentFilePath_GUA = "";
        private void FormMain_Load(object sender, EventArgs e)
        {


            dataGridViewTable_GUA.ColumnCount = 11;

            dataGridViewTable_GUA.Columns[0].Name = "Подъезд";
            dataGridViewTable_GUA.Columns[1].Name = "Квартира";
            dataGridViewTable_GUA.Columns[2].Name = "Общая площадь";
            dataGridViewTable_GUA.Columns[3].Name = "Полезная площадь";
            dataGridViewTable_GUA.Columns[4].Name = "Комнат";
            dataGridViewTable_GUA.Columns[5].Name = "Фамилия";
            dataGridViewTable_GUA.Columns[6].Name = "Дата прописки";
            dataGridViewTable_GUA.Columns[7].Name = "Членов семьи";
            dataGridViewTable_GUA.Columns[8].Name = "Детей";
            dataGridViewTable_GUA.Columns[9].Name = "Задолженность";
            dataGridViewTable_GUA.Columns[10].Name = "Примечание";

            dataGridViewTable_GUA.AllowUserToAddRows = false;


        }

        private void toolStripButton1_Click(object sender, EventArgs e)
        {
            // добавила пустую строку в таблицу
            dataGridViewTable_GUA.Rows.Add();

            // находим номер последней строки
            int lastRow = dataGridViewTable_GUA.Rows.Count - 1;

            // это курсор! он в первой ячейке
            dataGridViewTable_GUA.CurrentCell = dataGridViewTable_GUA.Rows[lastRow].Cells[0];

        }

        private void toolStripButtonthechange_GUA_Click(object sender, EventArgs e)
        {
            // если таблица сейчас доступна для редактирования — запрещаем!!!
            if (dataGridViewTable_GUA.ReadOnly == false)
            {
                dataGridViewTable_GUA.ReadOnly = true;


            }
            // разрешаем редактировать
            else
            {
                dataGridViewTable_GUA.ReadOnly = false;

            }
        }

        private void toolStripButtondelete_GUA_Click(object sender, EventArgs e)
        {
            // провереям выбраны ли строки вообще
            if (dataGridViewTable_GUA.SelectedRows.Count == 0)
            {
                MessageBox.Show("Сначала выберите одну или несколько строк!");
                return;
            }

            DialogResult answer = MessageBox.Show("Удалить выбранные строки?", "Подтверждение", MessageBoxButtons.YesNo);


            if (answer == DialogResult.Yes)
            {
                // идём с конца, чтобы индексы не сбивались
                for (int i = dataGridViewTable_GUA.SelectedRows.Count - 1; i >= 0; i--)
                {
                    int rowIndex = dataGridViewTable_GUA.SelectedRows[i].Index;
                    dataGridViewTable_GUA.Rows.RemoveAt(rowIndex);
                }
            }
        }

        private void toolStripButtonupdata_GUA_Click(object sender, EventArgs e)
        {
            // проверяем есть ли этот файл
            if (currentFilePath_GUA == "")
            {
                MessageBox.Show("Сначала откройте файл!");
                return;
            }

            dataGridViewTable_GUA.Rows.Clear();
            string[] lines = File.ReadAllLines(currentFilePath_GUA, System.Text.Encoding.GetEncoding("windows-1251"));

            // пропускаем первую строку с заголовками
            for (int i = 1; i < lines.Length; i++)
            {
                if (lines[i].Trim() == "") continue;

                string[] parts = lines[i].Split(';');

                string[] row = new string[11];
                for (int j = 0; j < 11; j++)
                {
                    row[j] = (j < parts.Length) ? parts[j].Trim() : "";
                }

                dataGridViewTable_GUA.Rows.Add(row);
            }
            MessageBox.Show("Данные обновлены!");
        }

        private void открытьCSVToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // здесь регистрирую поддержку windows-1251 
            System.Text.Encoding.RegisterProvider(System.Text.CodePagesEncodingProvider.Instance);

            OpenFileDialog dialog = new OpenFileDialog();
            dialog.Filter = "CSV файлы (*.csv)|*.csv";

            if (dialog.ShowDialog() == DialogResult.OK)
            {
                currentFilePath_GUA = dialog.FileName;

                dataGridViewTable_GUA.Rows.Clear();

                // UTF-8 не поддерживает кирилицу, так как считается устаревшей, подключается отдельно
                // в таблице без этого вместо русских букв появлялись символы
                string[] lines = File.ReadAllLines(currentFilePath_GUA, System.Text.Encoding.GetEncoding("windows-1251"));

                for (int i = 1; i < lines.Length; i++)
                {
                    if (lines[i].Trim() == "") continue;

                    string[] parts = lines[i].Split(';');

                    string[] row = new string[11];
                    for (int j = 0; j < 11; j++)
                    {
                        row[j] = (j < parts.Length) ? parts[j].Trim() : "";
                    }

                    dataGridViewTable_GUA.Rows.Add(row);
                }



            }
        }

        private void сохранитьCSVToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SaveFileDialog dialog = new SaveFileDialog();
            dialog.Filter = "CSV файлы (*.csv)|*.csv";
            dialog.Title = "Сохранить как CSV";

            if (dialog.ShowDialog() == DialogResult.OK)
            {
                string text = "НомерПодъезда;НомерКвартиры;ОбщаяПлощадь;ПолезнаяПлощадь;КоличествоКомнат;Фамилия;ДатаПрописки;ЧленыСемьи;Дети;Задолженность;Примечание\n";

                for (int i = 0; i < dataGridViewTable_GUA.Rows.Count; i++)
                {
                    string line = "";

                    for (int j = 0; j < 11; j++)
                    {
                        string value = "";

                        if (dataGridViewTable_GUA.Rows[i].Cells[j].Value != null)
                        {
                            value = dataGridViewTable_GUA.Rows[i].Cells[j].Value.ToString();
                        }

                        line = line + value;

                        if (j < 10)
                        {
                            line = line + ";";
                        }
                    }

                    text = text + line + "\n";
                }

                File.WriteAllText(dialog.FileName, text, System.Text.Encoding.UTF8);

                currentFilePath_GUA = dialog.FileName;

                MessageBox.Show("Файл сохранён!");
            }

        }

        private void открытьПапкуCSVToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FolderBrowserDialog dialog = new FolderBrowserDialog();
            dialog.Description = "Выберите папку с CSV файлами";

            if (dialog.ShowDialog() == DialogResult.OK)
            {
                string folderPath = dialog.SelectedPath;
                string[] csvFiles = Directory.GetFiles(folderPath, "*.csv");

                MessageBox.Show("Найдено CSV файлов: " + csvFiles.Length);
            }
        }

        private void выходToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }

}
