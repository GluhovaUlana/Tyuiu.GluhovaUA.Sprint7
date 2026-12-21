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
            // Добавляем пустую строку
            dataGridViewTable_GUA.Rows.Add();

            // Можно сразу выделить последнюю строку и поставить курсор в первую ячейку
            int lastRow = dataGridViewTable_GUA.Rows.Count - 1;
            dataGridViewTable_GUA.CurrentCell = dataGridViewTable_GUA.Rows[lastRow].Cells[0];
            dataGridViewTable_GUA.BeginEdit(true);

        }

        private void toolStripButtonthechange_GUA_Click(object sender, EventArgs e)
        {

        }

        private void toolStripButtondelete_GUA_Click(object sender, EventArgs e)
        {

        }

        private void toolStripButtonupdata_GUA_Click(object sender, EventArgs e)
        {

        }

        private void открытьCSVToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog_GUA = new OpenFileDialog();
            openFileDialog_GUA.Filter = "CSV файлы (*.csv)|*.csv|Все файлы (*.*)|*.*";
            openFileDialog_GUA.Title = "Выберите CSV файл";

            if (openFileDialog_GUA.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    // Очищаем таблицу перед загрузкой новых данных
                    dataGridViewTable_GUA.Rows.Clear();

                    // Читаем строки. Если файл сохранён в UTF-8 — кодировка подхватится сама
                    string[] lines = File.ReadAllLines(openFileDialog_GUA.FileName, System.Text.Encoding.Default);


                    for (int i = 1; i < lines.Length; i++) // i = 1, пропускаем заголовок
                    {
                        if (string.IsNullOrWhiteSpace(lines[i])) continue;

                        // Разделитель — точка с запятой
                        string[] parts = lines[i].Split(';');

                        // Если в строке меньше 11 полей — дополним пустыми
                        string[] row = new string[11];
                        for (int j = 0; j < 11; j++)
                        {
                            row[j] = j < parts.Length ? parts[j].Trim() : "";
                        }

                        dataGridViewTable_GUA.Rows.Add(row);
                    }

                    MessageBox.Show("Файл успешно загружен!", "Готово",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка при чтении файла:\n" + ex.Message, "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }


        }

        private void сохранитьCSVToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "CSV files (*.csv)|*.csv";
            if (sfd.ShowDialog() == DialogResult.OK)
            {
                var lines = new List<string>();
                lines.Add("НомерПодъезда;НомерКвартиры;ОбщаяПлощадь;ПолезнаяПлощадь;КоличествоКомнат;Фамилия;ДатаПрописки;ЧленыСемьи;Дети;Задолженность;Примечание");

                foreach (DataGridViewRow row in dataGridViewTable_GUA.Rows)
                {
                    if (row.IsNewRow) continue;
                    var cells = new List<string>();
                    foreach (DataGridViewCell cell in row.Cells)
                        cells.Add(cell.Value?.ToString() ?? "");
                    lines.Add(string.Join(";", cells));
                }
                File.WriteAllLines(sfd.FileName, lines, System.Text.Encoding.UTF8);
            }
        }
    }

}
