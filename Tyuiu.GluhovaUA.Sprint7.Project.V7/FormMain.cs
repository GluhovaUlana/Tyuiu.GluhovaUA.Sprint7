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
            // это для подъездов
            comboBoxEntranceNumber_GUA.Items.Clear();
            comboBoxEntranceNumber_GUA.Items.Add("Все");
            comboBoxEntranceNumber_GUA.Items.Add("1");
            comboBoxEntranceNumber_GUA.Items.Add("2");
            comboBoxEntranceNumber_GUA.Items.Add("3");
            comboBoxEntranceNumber_GUA.SelectedIndex = 0;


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
                // Заполняем ComboBox номерами квартир
                comboBoxApartmentNumber_GUA.Items.Clear();
                comboBoxApartmentNumber_GUA.Items.Add("Все");

                for (int i = 0; i < dataGridViewTable_GUA.Rows.Count; i++)
                {
                    string apartment = "";

                    if (dataGridViewTable_GUA.Rows[i].Cells[1].Value != null)
                        apartment = dataGridViewTable_GUA.Rows[i].Cells[1].Value.ToString().Trim();

                    if (apartment != "" && !comboBoxApartmentNumber_GUA.Items.Contains(apartment))
                    {
                        comboBoxApartmentNumber_GUA.Items.Add(apartment);
                    }
                }

                comboBoxApartmentNumber_GUA.SelectedIndex = 0;
                // Заполняем ComboBox значениями общей площади
                comboBoxSquare_GUA.Items.Clear();
                comboBoxSquare_GUA.Items.Add("Все");

                // Собираем уникальные значения из столбца 2 (Общая площадь)
                for (int i = 0; i < dataGridViewTable_GUA.Rows.Count; i++)
                {
                    string area = "";

                    if (dataGridViewTable_GUA.Rows[i].Cells[2].Value != null)
                        area = dataGridViewTable_GUA.Rows[i].Cells[2].Value.ToString().Trim();

                    if (area != "" && !comboBoxSquare_GUA.Items.Contains(area))
                    {
                        comboBoxSquare_GUA.Items.Add(area);
                    }
                }

                comboBoxSquare_GUA.SelectedIndex = 0;
                // Заполняем ComboBox значениями полезной площади
                comboBoxUsableArea_GUA.Items.Clear();
                comboBoxUsableArea_GUA.Items.Add("Все");

                // Собираем уникальные значения из столбца 3 (Полезная площадь)
                for (int i = 0; i < dataGridViewTable_GUA.Rows.Count; i++)
                {
                    string area = "";

                    if (dataGridViewTable_GUA.Rows[i].Cells[3].Value != null)
                        area = dataGridViewTable_GUA.Rows[i].Cells[3].Value.ToString().Trim();

                    if (area != "" && !comboBoxUsableArea_GUA.Items.Contains(area))
                    {
                        comboBoxUsableArea_GUA.Items.Add(area);
                    }
                }

                comboBoxUsableArea_GUA.SelectedIndex = 0;
                // Заполняем ComboBox количеством комнат
                comboBoxthenumberofrooms_GUA.Items.Clear();
                comboBoxthenumberofrooms_GUA.Items.Add("Все");

                // Собираем уникальные значения из столбца 4 (Комнат)
                for (int i = 0; i < dataGridViewTable_GUA.Rows.Count; i++)
                {
                    string rooms = "";

                    if (dataGridViewTable_GUA.Rows[i].Cells[4].Value != null)
                        rooms = dataGridViewTable_GUA.Rows[i].Cells[4].Value.ToString().Trim();

                    if (rooms != "" && !comboBoxthenumberofrooms_GUA.Items.Contains(rooms))
                    {
                        comboBoxthenumberofrooms_GUA.Items.Add(rooms);
                    }
                }

                comboBoxthenumberofrooms_GUA.SelectedIndex = 0;

                // Заполняем ComboBox фамилиями
                comboBoxsurname_GUA.Items.Clear();
                comboBoxsurname_GUA.Items.Add("Все");

                // Собираем уникальные фамилии из столбца 5 (Фамилия)
                for (int i = 0; i < dataGridViewTable_GUA.Rows.Count; i++)
                {
                    string surname = "";

                    if (dataGridViewTable_GUA.Rows[i].Cells[5].Value != null)
                        surname = dataGridViewTable_GUA.Rows[i].Cells[5].Value.ToString().Trim();

                    if (surname != "" && !comboBoxsurname_GUA.Items.Contains(surname))
                    {
                        comboBoxsurname_GUA.Items.Add(surname);
                    }
                }

                comboBoxsurname_GUA.SelectedIndex = 0;
                // Заполняем ComboBox датами прописки
                comboBoxdateofregistration_GUA.Items.Clear();
                comboBoxdateofregistration_GUA.Items.Add("Все");

                // Собираем уникальные даты из столбца 6 (Дата прописки)
                for (int i = 0; i < dataGridViewTable_GUA.Rows.Count; i++)
                {
                    string date = "";

                    if (dataGridViewTable_GUA.Rows[i].Cells[6].Value != null)
                        date = dataGridViewTable_GUA.Rows[i].Cells[6].Value.ToString().Trim();

                    if (date != "" && !comboBoxdateofregistration_GUA.Items.Contains(date))
                    {
                        comboBoxdateofregistration_GUA.Items.Add(date);
                    }
                }

                comboBoxdateofregistration_GUA.SelectedIndex = 0;
                // Заполняем ComboBox датами прописки
                comboBoxdateofregistration_GUA.Items.Clear();
                comboBoxdateofregistration_GUA.Items.Add("Все");

                // Собираем уникальные даты из столбца 6 (Дата прописки)
                for (int i = 0; i < dataGridViewTable_GUA.Rows.Count; i++)
                {
                    string date = "";

                    if (dataGridViewTable_GUA.Rows[i].Cells[6].Value != null)
                        date = dataGridViewTable_GUA.Rows[i].Cells[6].Value.ToString().Trim();

                    if (date != "" && !comboBoxdateofregistration_GUA.Items.Contains(date))
                    {
                        comboBoxdateofregistration_GUA.Items.Add(date);
                    }
                }

                comboBoxdateofregistration_GUA.SelectedIndex = 0;
                // === Количество членов семьи (столбец 7) ===
                comboBoxNumberofFamilyMembers_GUA.Items.Clear();
                comboBoxNumberofFamilyMembers_GUA.Items.Add("Все");

                for (int i = 0; i < dataGridViewTable_GUA.Rows.Count; i++)
                {
                    string value = "";
                    if (dataGridViewTable_GUA.Rows[i].Cells[7].Value != null)
                        value = dataGridViewTable_GUA.Rows[i].Cells[7].Value.ToString().Trim();

                    if (value != "" && !comboBoxNumberofFamilyMembers_GUA.Items.Contains(value))
                        comboBoxNumberofFamilyMembers_GUA.Items.Add(value);
                }
                comboBoxNumberofFamilyMembers_GUA.SelectedIndex = 0;

                // === Количество детей (столбец 8) ===
                comboBoxNumberofChildren_GUA.Items.Clear();
                comboBoxNumberofChildren_GUA.Items.Add("Все");

                for (int i = 0; i < dataGridViewTable_GUA.Rows.Count; i++)
                {
                    string value = "";
                    if (dataGridViewTable_GUA.Rows[i].Cells[8].Value != null)
                        value = dataGridViewTable_GUA.Rows[i].Cells[8].Value.ToString().Trim();

                    if (value != "" && !comboBoxNumberofChildren_GUA.Items.Contains(value))
                        comboBoxNumberofChildren_GUA.Items.Add(value);
                }
                comboBoxNumberofChildren_GUA.SelectedIndex = 0;

                // === Задолженность (столбец 9) ===
                comboBoxDebt_GUA.Items.Clear();
                comboBoxDebt_GUA.Items.Add("Все");

                for (int i = 0; i < dataGridViewTable_GUA.Rows.Count; i++)
                {
                    string value = "";
                    if (dataGridViewTable_GUA.Rows[i].Cells[9].Value != null)
                        value = dataGridViewTable_GUA.Rows[i].Cells[9].Value.ToString().Trim();

                    if (value != "" && !comboBoxDebt_GUA.Items.Contains(value))
                        comboBoxDebt_GUA.Items.Add(value);
                }
                comboBoxDebt_GUA.SelectedIndex = 0;

                // === Примечание (столбец 10) ===
                comboBoxNote_GUA.Items.Clear();
                comboBoxNote_GUA.Items.Add("Все");

                for (int i = 0; i < dataGridViewTable_GUA.Rows.Count; i++)
                {
                    string value = "";
                    if (dataGridViewTable_GUA.Rows[i].Cells[10].Value != null)
                        value = dataGridViewTable_GUA.Rows[i].Cells[10].Value.ToString().Trim();

                    if (value != "" && !comboBoxNote_GUA.Items.Contains(value))
                        comboBoxNote_GUA.Items.Add(value);
                }
                comboBoxNote_GUA.SelectedIndex = 0;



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
            // перечитываем файл, чтобы вернуть все строки
            if (currentFilePath_GUA != "")
            {
                dataGridViewTable_GUA.Rows.Clear();

                string[] lines = File.ReadAllLines(currentFilePath_GUA, System.Text.Encoding.GetEncoding("windows-1251"));

                for (int i = 1; i < lines.Length; i++)
                {
                    if (lines[i].Trim() == "") continue;

                    string[] parts = lines[i].Split(';');
                    string[] row = new string[11];

                    for (int j = 0; j < 11; j++)
                        row[j] = (j < parts.Length) ? parts[j].Trim() : "";

                    dataGridViewTable_GUA.Rows.Add(row);
                }
            }

            if (comboBoxApartmentNumber_GUA.SelectedIndex == 0)
            {
                return;
            }

            // фильтруем по выбранному номеру квартиры (столбец 1)
            string selected = comboBoxApartmentNumber_GUA.SelectedItem.ToString();

            for (int i = dataGridViewTable_GUA.Rows.Count - 1; i >= 0; i--)
            {
                string apartment = "";

                if (dataGridViewTable_GUA.Rows[i].Cells[1].Value != null)
                    apartment = dataGridViewTable_GUA.Rows[i].Cells[1].Value.ToString().Trim();

                if (apartment != selected)
                {
                    dataGridViewTable_GUA.Rows.RemoveAt(i);
                }
            }
        }

        private void выходToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void TextBoxVibor_GUA_Click(object sender, EventArgs e)
        {

        }

        private void оПрограммеToolStripMenuItem_Click(object sender, EventArgs e)
        {

            // Создание окошка
            Form about = new Form();
            about.Text = "О программе";
            about.Size = new Size(450, 220);
            about.StartPosition = FormStartPosition.CenterParent;
            about.FormBorderStyle = FormBorderStyle.FixedDialog;
            about.MaximizeBox = false;
            about.MinimizeBox = false;

            // Вставка картинки
            PictureBox pic = new PictureBox();
            pic.Image = Image.FromFile(@"C:\Users\Ульяна\Desktop\картинки\ua.jpg");
            pic.SizeMode = PictureBoxSizeMode.Zoom;
            pic.Location = new Point(10, 10);
            pic.Size = new Size(100, 120);
            about.Controls.Add(pic);

            // Текст для окошка
            Label lbl = new Label();
            lbl.Text = "Задание выполнила Глухова Ульяна Александровна,\n" +
                "группа ПИН6-26-1\n\n" +
                "Программа разработана в рамках изучения языка C#\n\n" +
                "Тюменский индустриальный университет (c) 2026\n" +
                "ИМЦТ 2026\n\n";
            lbl.Location = new Point(120, 10);
            lbl.Size = new Size(300, 120);
            about.Controls.Add(lbl);

            Button ok = new Button();
            ok.Text = "OK";
            ok.Location = new Point(330, 140);
            ok.Size = new Size(75, 25);
            ok.Click += (s, args) => about.Close();
            about.Controls.Add(ok);

            about.ShowDialog();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            // если поле поиска пустое — перечитываем файл
            if (textBoxSearch_GUA.Text.Trim() == "")
            {
                if (currentFilePath_GUA != "")
                {
                    dataGridViewTable_GUA.Rows.Clear();

                    string[] lines = File.ReadAllLines(currentFilePath_GUA, System.Text.Encoding.GetEncoding("windows-1251"));

                    for (int i = 1; i < lines.Length; i++)
                    {
                        if (lines[i].Trim() == "") continue;

                        string[] parts = lines[i].Split(';');
                        string[] row = new string[11];

                        for (int j = 0; j < 11; j++)
                            row[j] = (j < parts.Length) ? parts[j].Trim() : "";

                        dataGridViewTable_GUA.Rows.Add(row);
                    }
                }
                return;
            }

            // Текст для поиска
            string search = textBoxSearch_GUA.Text.Trim().ToLower();

            for (int i = dataGridViewTable_GUA.Rows.Count - 1; i >= 0; i--)
            {
                bool found = false;

                for (int j = 0; j < 11; j++)
                {
                    string cellText = "";

                    if (dataGridViewTable_GUA.Rows[i].Cells[j].Value != null)
                        cellText = dataGridViewTable_GUA.Rows[i].Cells[j].Value.ToString().ToLower();

                    if (cellText.Contains(search))
                    {
                        found = true;
                        break;
                    }
                }

                if (!found)
                {
                    dataGridViewTable_GUA.Rows.RemoveAt(i);
                }
            }
        }

        private void comboBoxEntranceNumber_GUA_SelectedIndexChanged(object sender, EventArgs e)
        {
            // перечитываем файл, чтобы вернуть все строки перед фильтром
            if (currentFilePath_GUA != "")
            {
                dataGridViewTable_GUA.Rows.Clear();

                string[] lines = File.ReadAllLines(currentFilePath_GUA, System.Text.Encoding.GetEncoding("windows-1251"));

                for (int i = 1; i < lines.Length; i++)
                {
                    if (lines[i].Trim() == "") continue;

                    string[] parts = lines[i].Split(';');
                    string[] row = new string[11];

                    for (int j = 0; j < 11; j++)
                        row[j] = (j < parts.Length) ? parts[j].Trim() : "";

                    dataGridViewTable_GUA.Rows.Add(row);
                }
            }

            if (comboBoxEntranceNumber_GUA.SelectedIndex == 0)
            {
                return;
            }

            // фильтруем по выбранному подъезду
            string selected = comboBoxEntranceNumber_GUA.SelectedItem.ToString();

            for (int i = dataGridViewTable_GUA.Rows.Count - 1; i >= 0; i--)
            {
                string entrance = "";

                if (dataGridViewTable_GUA.Rows[i].Cells[0].Value != null)
                    entrance = dataGridViewTable_GUA.Rows[i].Cells[0].Value.ToString().Trim();

                if (entrance != selected)
                {
                    dataGridViewTable_GUA.Rows.RemoveAt(i);
                }
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Перечитываем файл, чтобы вернуть все строки
            if (currentFilePath_GUA != "")
            {
                dataGridViewTable_GUA.Rows.Clear();

                string[] lines = File.ReadAllLines(currentFilePath_GUA, System.Text.Encoding.GetEncoding("windows-1251"));

                for (int i = 1; i < lines.Length; i++)
                {
                    if (lines[i].Trim() == "") continue;

                    string[] parts = lines[i].Split(';');
                    string[] row = new string[11];

                    for (int j = 0; j < 11; j++)
                        row[j] = (j < parts.Length) ? parts[j].Trim() : "";

                    dataGridViewTable_GUA.Rows.Add(row);
                }
            }

            // Если выбрано "Все" — выходим
            if (comboBoxSquare_GUA.SelectedIndex == 0)
            {
                return;
            }

            // Фильтруем по выбранной общей площади (столбец 2)
            string selected = comboBoxSquare_GUA.SelectedItem.ToString();

            for (int i = dataGridViewTable_GUA.Rows.Count - 1; i >= 0; i--)
            {
                string area = "";

                if (dataGridViewTable_GUA.Rows[i].Cells[2].Value != null)
                    area = dataGridViewTable_GUA.Rows[i].Cells[2].Value.ToString().Trim();

                if (area != selected)
                {
                    dataGridViewTable_GUA.Rows.RemoveAt(i);
                }
            }
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged_1(object sender, EventArgs e)
        {
            // Перечитываем файл, чтобы вернуть все строки
            if (currentFilePath_GUA != "")
            {
                dataGridViewTable_GUA.Rows.Clear();

                string[] lines = File.ReadAllLines(currentFilePath_GUA, System.Text.Encoding.GetEncoding("windows-1251"));

                for (int i = 1; i < lines.Length; i++)
                {
                    if (lines[i].Trim() == "") continue;

                    string[] parts = lines[i].Split(';');
                    string[] row = new string[11];

                    for (int j = 0; j < 11; j++)
                        row[j] = (j < parts.Length) ? parts[j].Trim() : "";

                    dataGridViewTable_GUA.Rows.Add(row);
                }
            }

            // Если выбрано "Все" — выходим
            if (comboBoxsurname_GUA.SelectedIndex == 0)
            {
                return;
            }

            // Фильтруем по выбранной фамилии (столбец 5)
            string selected = comboBoxsurname_GUA.SelectedItem.ToString();

            for (int i = dataGridViewTable_GUA.Rows.Count - 1; i >= 0; i--)
            {
                string surname = "";

                if (dataGridViewTable_GUA.Rows[i].Cells[5].Value != null)
                    surname = dataGridViewTable_GUA.Rows[i].Cells[5].Value.ToString().Trim();

                if (surname != selected)
                {
                    dataGridViewTable_GUA.Rows.RemoveAt(i);
                }
            }
        }

        private void textBoxSearch_GUA_KeyDown(object sender, KeyEventArgs e)
        {

        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {
            // перечитываем файл, чтобы вернуть все строки
            if (currentFilePath_GUA != "")
            {
                dataGridViewTable_GUA.Rows.Clear();

                string[] lines = File.ReadAllLines(currentFilePath_GUA, System.Text.Encoding.GetEncoding("windows-1251"));

                for (int i = 1; i < lines.Length; i++)
                {
                    if (lines[i].Trim() == "") continue;

                    string[] parts = lines[i].Split(';');
                    string[] row = new string[11];

                    for (int j = 0; j < 11; j++)
                        row[j] = (j < parts.Length) ? parts[j].Trim() : "";

                    dataGridViewTable_GUA.Rows.Add(row);
                }
            }

            if (comboBoxApartmentNumber_GUA.SelectedIndex == 0)
            {
                return;
            }
            // фильтруем по выбранному номеру квартиры (столбец 1)
            string selected = comboBoxApartmentNumber_GUA.SelectedItem.ToString();

            for (int i = dataGridViewTable_GUA.Rows.Count - 1; i >= 0; i--)
            {
                string apartment = "";

                if (dataGridViewTable_GUA.Rows[i].Cells[1].Value != null)
                    apartment = dataGridViewTable_GUA.Rows[i].Cells[1].Value.ToString().Trim();

                if (apartment != selected)
                {
                    dataGridViewTable_GUA.Rows.RemoveAt(i);
                }
            }
        }

        private void comboBoxUsableArea_GUA_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Перечитываем файл, чтобы вернуть все строки
            if (currentFilePath_GUA != "")
            {
                dataGridViewTable_GUA.Rows.Clear();

                string[] lines = File.ReadAllLines(currentFilePath_GUA, System.Text.Encoding.GetEncoding("windows-1251"));

                for (int i = 1; i < lines.Length; i++)
                {
                    if (lines[i].Trim() == "") continue;

                    string[] parts = lines[i].Split(';');
                    string[] row = new string[11];

                    for (int j = 0; j < 11; j++)
                        row[j] = (j < parts.Length) ? parts[j].Trim() : "";

                    dataGridViewTable_GUA.Rows.Add(row);
                }
            }

            // Если выбрано "Все" — выходим
            if (comboBoxUsableArea_GUA.SelectedIndex == 0)
            {
                return;
            }

            // Фильтруем по выбранной полезной площади (столбец 3)
            string selected = comboBoxUsableArea_GUA.SelectedItem.ToString();

            for (int i = dataGridViewTable_GUA.Rows.Count - 1; i >= 0; i--)
            {
                string area = "";

                if (dataGridViewTable_GUA.Rows[i].Cells[3].Value != null)
                    area = dataGridViewTable_GUA.Rows[i].Cells[3].Value.ToString().Trim();

                if (area != selected)
                {
                    dataGridViewTable_GUA.Rows.RemoveAt(i);
                }
            }
        }

        private void comboBoxthenumberofrooms_GUA_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Перечитываем файл, чтобы вернуть все строки
            if (currentFilePath_GUA != "")
            {
                dataGridViewTable_GUA.Rows.Clear();

                string[] lines = File.ReadAllLines(currentFilePath_GUA, System.Text.Encoding.GetEncoding("windows-1251"));

                for (int i = 1; i < lines.Length; i++)
                {
                    if (lines[i].Trim() == "") continue;

                    string[] parts = lines[i].Split(';');
                    string[] row = new string[11];

                    for (int j = 0; j < 11; j++)
                        row[j] = (j < parts.Length) ? parts[j].Trim() : "";

                    dataGridViewTable_GUA.Rows.Add(row);
                }
            }

            // Если выбрано "Все" — выходим
            if (comboBoxthenumberofrooms_GUA.SelectedIndex == 0)
            {
                return;
            }

            // Фильтруем по выбранному количеству комнат (столбец 4)
            string selected = comboBoxthenumberofrooms_GUA.SelectedItem.ToString();

            for (int i = dataGridViewTable_GUA.Rows.Count - 1; i >= 0; i--)
            {
                string rooms = "";

                if (dataGridViewTable_GUA.Rows[i].Cells[4].Value != null)
                    rooms = dataGridViewTable_GUA.Rows[i].Cells[4].Value.ToString().Trim();

                if (rooms != selected)
                {
                    dataGridViewTable_GUA.Rows.RemoveAt(i);
                }
            }
        }

        private void comboBoxdateofregistration_GUA_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Перечитываем файл, чтобы вернуть все строки
            if (currentFilePath_GUA != "")
            {
                dataGridViewTable_GUA.Rows.Clear();

                string[] lines = File.ReadAllLines(currentFilePath_GUA, System.Text.Encoding.GetEncoding("windows-1251"));

                for (int i = 1; i < lines.Length; i++)
                {
                    if (lines[i].Trim() == "") continue;

                    string[] parts = lines[i].Split(';');
                    string[] row = new string[11];

                    for (int j = 0; j < 11; j++)
                        row[j] = (j < parts.Length) ? parts[j].Trim() : "";

                    dataGridViewTable_GUA.Rows.Add(row);
                }
            }

            // Если выбрано "Все" — выходим
            if (comboBoxdateofregistration_GUA.SelectedIndex == 0)
            {
                return;
            }

            // Фильтруем по выбранной дате прописки (столбец 6)
            string selected = comboBoxdateofregistration_GUA.SelectedItem.ToString();

            for (int i = dataGridViewTable_GUA.Rows.Count - 1; i >= 0; i--)
            {
                string date = "";

                if (dataGridViewTable_GUA.Rows[i].Cells[6].Value != null)
                    date = dataGridViewTable_GUA.Rows[i].Cells[6].Value.ToString().Trim();

                if (date != selected)
                {
                    dataGridViewTable_GUA.Rows.RemoveAt(i);
                }
            }
        }

        private void comboBoxNumberofFamilyMembers_GUA_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (currentFilePath_GUA != "")
            {
                dataGridViewTable_GUA.Rows.Clear();
                string[] lines = File.ReadAllLines(currentFilePath_GUA, System.Text.Encoding.GetEncoding("windows-1251"));

                for (int i = 1; i < lines.Length; i++)
                {
                    if (lines[i].Trim() == "") continue;
                    string[] parts = lines[i].Split(';');
                    string[] row = new string[11];

                    for (int j = 0; j < 11; j++)
                        row[j] = (j < parts.Length) ? parts[j].Trim() : "";

                    dataGridViewTable_GUA.Rows.Add(row);
                }
            }

            if (comboBoxNumberofFamilyMembers_GUA.SelectedIndex == 0) return;

            string selected = comboBoxNumberofFamilyMembers_GUA.SelectedItem.ToString();

            for (int i = dataGridViewTable_GUA.Rows.Count - 1; i >= 0; i--)
            {
                string value = "";
                if (dataGridViewTable_GUA.Rows[i].Cells[7].Value != null)
                    value = dataGridViewTable_GUA.Rows[i].Cells[7].Value.ToString().Trim();

                if (value != selected)
                    dataGridViewTable_GUA.Rows.RemoveAt(i);
            }
        }

        private void comboBoxNumberofChildren_GUA_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (currentFilePath_GUA != "")
            {
                dataGridViewTable_GUA.Rows.Clear();
                string[] lines = File.ReadAllLines(currentFilePath_GUA, System.Text.Encoding.GetEncoding("windows-1251"));

                for (int i = 1; i < lines.Length; i++)
                {
                    if (lines[i].Trim() == "") continue;
                    string[] parts = lines[i].Split(';');
                    string[] row = new string[11];

                    for (int j = 0; j < 11; j++)
                        row[j] = (j < parts.Length) ? parts[j].Trim() : "";

                    dataGridViewTable_GUA.Rows.Add(row);
                }
            }

            if (comboBoxNumberofChildren_GUA.SelectedIndex == 0) return;

            string selected = comboBoxNumberofChildren_GUA.SelectedItem.ToString();

            for (int i = dataGridViewTable_GUA.Rows.Count - 1; i >= 0; i--)
            {
                string value = "";
                if (dataGridViewTable_GUA.Rows[i].Cells[8].Value != null)
                    value = dataGridViewTable_GUA.Rows[i].Cells[8].Value.ToString().Trim();

                if (value != selected)
                    dataGridViewTable_GUA.Rows.RemoveAt(i);
            }

        }

        private void comboBoxDebt_GUA_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (currentFilePath_GUA != "")
            {
                dataGridViewTable_GUA.Rows.Clear();
                string[] lines = File.ReadAllLines(currentFilePath_GUA, System.Text.Encoding.GetEncoding("windows-1251"));

                for (int i = 1; i < lines.Length; i++)
                {
                    if (lines[i].Trim() == "") continue;
                    string[] parts = lines[i].Split(';');
                    string[] row = new string[11];

                    for (int j = 0; j < 11; j++)
                        row[j] = (j < parts.Length) ? parts[j].Trim() : "";

                    dataGridViewTable_GUA.Rows.Add(row);
                }
            }

            if (comboBoxDebt_GUA.SelectedIndex == 0) return;

            string selected = comboBoxDebt_GUA.SelectedItem.ToString();

            for (int i = dataGridViewTable_GUA.Rows.Count - 1; i >= 0; i--)
            {
                string value = "";
                if (dataGridViewTable_GUA.Rows[i].Cells[9].Value != null)
                    value = dataGridViewTable_GUA.Rows[i].Cells[9].Value.ToString().Trim();

                if (value != selected)
                    dataGridViewTable_GUA.Rows.RemoveAt(i);
            }
        }

        private void comboBoxNote_GUA_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (currentFilePath_GUA != "")
            {
                dataGridViewTable_GUA.Rows.Clear();
                string[] lines = File.ReadAllLines(currentFilePath_GUA, System.Text.Encoding.GetEncoding("windows-1251"));

                for (int i = 1; i < lines.Length; i++)
                {
                    if (lines[i].Trim() == "") continue;
                    string[] parts = lines[i].Split(';');
                    string[] row = new string[11];

                    for (int j = 0; j < 11; j++)
                        row[j] = (j < parts.Length) ? parts[j].Trim() : "";

                    dataGridViewTable_GUA.Rows.Add(row);
                }
            }

            if (comboBoxNote_GUA.SelectedIndex == 0) return;

            string selected = comboBoxNote_GUA.SelectedItem.ToString();

            for (int i = dataGridViewTable_GUA.Rows.Count - 1; i >= 0; i--)
            {
                string value = "";
                if (dataGridViewTable_GUA.Rows[i].Cells[10].Value != null)
                    value = dataGridViewTable_GUA.Rows[i].Cells[10].Value.ToString().Trim();

                if (value != selected)
                    dataGridViewTable_GUA.Rows.RemoveAt(i);
            }

        }

        private void руководствоПользователяToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // Создаём окно
            Form guide = new Form();
            guide.Text = "Руководство пользователя";
            guide.Size = new Size(600, 500); // окно побольше
            guide.StartPosition = FormStartPosition.CenterParent;
            guide.FormBorderStyle = FormBorderStyle.FixedDialog;
            guide.MaximizeBox = false;
            guide.MinimizeBox = false;

            // Многострочное поле с прокруткой вместо Label
            TextBox txt = new TextBox();
            txt.Multiline = true;
            txt.ReadOnly = true;               // только для чтения
            txt.ScrollBars = ScrollBars.Vertical; // появляется полоса прокрутки
            txt.Location = new Point(15, 15);
            txt.Size = new Size(555, 400);
            txt.Font = new Font("Segoe UI", 10); // шрифт покрупнее

            txt.Text =
                "РУКОВОДСТВО ПОЛЬЗОВАТЕЛЯ\r\n\r\n" +
                "Программа «Домоуправление» предназначена для учёта квартир и жильцов.\r\n\r\n" +
                "1. ОТКРЫТИЕ ДАННЫХ\r\n" +
                "   Файл → Открыть CSV — выберите файл с данными (разделитель ;).\r\n" +
                "   После открытия таблица заполнится строками из файла.\r\n\r\n" +
                "2. РАБОТА С ТАБЛИЦЕЙ\r\n" +
                "   • Добавить — добавляет новую пустую строку в конец таблицы.\r\n" +
                "   • Изменить — включает/выключает режим редактирования.\r\n" +
                "   • Удалить — удаляет выделенные строки (можно несколько).\r\n" +
                "   • Обновить — перечитывает файл и возвращает все строки.\r\n\r\n" +
                "3. ПОИСК\r\n" +
                "   Введите текст в поле «Поиск» — таблица покажет строки,\r\n" +
                "   где этот текст встречается в любой ячейке.\r\n\r\n" +
                "4. ФИЛЬТРЫ\r\n" +
                "   Выпадающие списки под таблицей позволяют отфильтровать строки\r\n" +
                "   по подъезду, квартире, площади, комнатам, фамилии, дате,\r\n" +
                "   членам семьи, детям, задолженности и примечанию.\r\n" +
                "   «Все» — показать все строки.\r\n\r\n" +
                "5. СОХРАНЕНИЕ\r\n" +
                "   Файл → Сохранить CSV — сохраняет текущее содержимое таблицы в файл.\r\n\r\n" +
                "6. СПРАВКА\r\n" +
                "   Справка → О программе — сведения о разработчике.";

            guide.Controls.Add(txt);

            // Кнопка OK
            Button ok = new Button();
            ok.Text = "OK";
            ok.Location = new Point(495, 425);
            ok.Size = new Size(75, 25);
            ok.Click += (s, args) => guide.Close();
            guide.Controls.Add(ok);

            guide.ShowDialog();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // Сбрасываем все выпадающие списки на "Все"
            comboBoxEntranceNumber_GUA.SelectedIndex = 0;
            comboBoxApartmentNumber_GUA.SelectedIndex = 0;
            comboBoxSquare_GUA.SelectedIndex = 0;
            comboBoxUsableArea_GUA.SelectedIndex = 0;
            comboBoxthenumberofrooms_GUA.SelectedIndex = 0;
            comboBoxsurname_GUA.SelectedIndex = 0;
            comboBoxdateofregistration_GUA.SelectedIndex = 0;
            comboBoxNumberofFamilyMembers_GUA.SelectedIndex = 0;
            comboBoxNumberofChildren_GUA.SelectedIndex = 0;
            comboBoxDebt_GUA.SelectedIndex = 0;
            comboBoxNote_GUA.SelectedIndex = 0;

            // Очищаем поле поиска
            textBoxSearch_GUA.Text = "";

            // Перечитываем файл, чтобы вернуть все строки
            if (currentFilePath_GUA != "")
            {
                dataGridViewTable_GUA.Rows.Clear();

                string[] lines = File.ReadAllLines(currentFilePath_GUA, System.Text.Encoding.GetEncoding("windows-1251"));

                for (int i = 1; i < lines.Length; i++)
                {
                    if (lines[i].Trim() == "") continue;

                    string[] parts = lines[i].Split(';');
                    string[] row = new string[11];

                    for (int j = 0; j < 11; j++)
                        row[j] = (j < parts.Length) ? parts[j].Trim() : "";

                    dataGridViewTable_GUA.Rows.Add(row);
                }
            }
        }

        private void labeldateofregistration_GUA_Click(object sender, EventArgs e)
        {

        }

        private void toolStripButtonDiagramma_GUA_Click(object sender, EventArgs e)
        {
            // Считаем количество квартир по подъездам (1..5)
            int[] counts = new int[6]; // индексы 1..5

            for (int i = 0; i < dataGridViewTable_GUA.Rows.Count; i++)
            {
                string entrance = "";
                if (dataGridViewTable_GUA.Rows[i].Cells[0].Value != null)
                    entrance = dataGridViewTable_GUA.Rows[i].Cells[0].Value.ToString().Trim();

                int num = 0;
                if (int.TryParse(entrance, out num) && num >= 1 && num <= 5)
                    counts[num]++;
            }

            // Создаём окно с диаграммой
            Form chartForm = new Form();
            chartForm.Text = "Диаграмма: квартиры по подъездам";
            chartForm.Size = new Size(600, 450);
            chartForm.StartPosition = FormStartPosition.CenterParent;

            PictureBox pic = new PictureBox();
            pic.Dock = DockStyle.Fill;
            chartForm.Controls.Add(pic);

            Bitmap bmp = new Bitmap(580, 400);
            Graphics g = Graphics.FromImage(bmp);

            // Находим максимум для масштаба
            int maxCount = 1;
            for (int i = 1; i <= 3; i++)
                if (counts[i] > maxCount) maxCount = counts[i];

            int x = 50;

            for (int i = 1; i <= 3; i++)
            {
                int height = (int)((counts[i] / (double)maxCount) * 300);

                // Рисуем столбик
                g.FillRectangle(Brushes.SteelBlue, x, 350 - height, 50, height);
                g.DrawRectangle(Pens.Black, x, 350 - height, 50, height);

                // Подпись подъезда
                g.DrawString("Подъезд " + i, new Font("Segoe UI", 9), Brushes.Black, x, 355);

                // Число над столбиком
                g.DrawString(counts[i].ToString(), new Font("Segoe UI", 9), Brushes.Black, x + 15, 350 - height - 15);

                x += 100;
            }

            pic.Image = bmp;

            chartForm.ShowDialog();
        }

        private void toolStripButtonRascheti_GUA_Click(object sender, EventArgs e)
        {
            if (dataGridViewTable_GUA.Rows.Count == 0)
            {
                MessageBox.Show("Нет данных для статистики!");
                return;
            }

            // Собираем записи из таблицы
            List<HousingRecord_GUA> records = new List<HousingRecord_GUA>();

            for (int i = 0; i < dataGridViewTable_GUA.Rows.Count; i++)
            {
                HousingRecord_GUA rec = new HousingRecord_GUA();

                rec.Entrance = int.Parse(dataGridViewTable_GUA.Rows[i].Cells[0].Value.ToString());
                rec.Apartment = int.Parse(dataGridViewTable_GUA.Rows[i].Cells[1].Value.ToString());
                rec.TotalArea = double.Parse(dataGridViewTable_GUA.Rows[i].Cells[2].Value.ToString());
                rec.UsefulArea = double.Parse(dataGridViewTable_GUA.Rows[i].Cells[3].Value.ToString());
                rec.Rooms = int.Parse(dataGridViewTable_GUA.Rows[i].Cells[4].Value.ToString());
                rec.TenantName = dataGridViewTable_GUA.Rows[i].Cells[5].Value.ToString();
                rec.RegistrationDate = dataGridViewTable_GUA.Rows[i].Cells[6].Value.ToString();
                rec.FamilyMembers = int.Parse(dataGridViewTable_GUA.Rows[i].Cells[7].Value.ToString());
                rec.Children = int.Parse(dataGridViewTable_GUA.Rows[i].Cells[8].Value.ToString());
                rec.HasDebt = dataGridViewTable_GUA.Rows[i].Cells[9].Value.ToString().Trim().ToLower() == "да";
                rec.Note = dataGridViewTable_GUA.Rows[i].Cells[10].Value.ToString();

                records.Add(rec);
            }

            DataService_GUA service = new DataService_GUA();

            int count = service.GetCount(records);
            double sum = service.GetSumTotalArea(records);
            double avg = service.GetAverageTotalArea(records);
            double min = service.GetMinTotalArea(records);
            double max = service.GetMaxTotalArea(records);

            // Создаём новое окошко
            Form statForm = new Form();
            statForm.Text = "Статистика по общей площади";
            statForm.Size = new Size(400, 300);
            statForm.StartPosition = FormStartPosition.CenterParent;
            statForm.FormBorderStyle = FormBorderStyle.FixedDialog;
            statForm.MaximizeBox = false;
            statForm.MinimizeBox = false;

            // Текст статистики
            Label lbl = new Label();
            lbl.Text =
                "Статистика по общей площади:\n\n" +
                "Количество записей: " + count + "\n" +
                "Сумма: " + sum + "\n" +
                "Среднее: " + avg + "\n" +
                "Минимум: " + min + "\n" +
                "Максимум: " + max;
            lbl.Location = new Point(20, 20);
            lbl.Size = new Size(350, 180);
            lbl.Font = new Font("Segoe UI", 11);
            statForm.Controls.Add(lbl);

            // Кнопка OK
            Button ok = new Button();
            ok.Text = "OK";
            ok.Location = new Point(280, 220);
            ok.Size = new Size(75, 25);
            ok.Click += (s, args) => statForm.Close();
            statForm.Controls.Add(ok);

            statForm.ShowDialog();
        }

        private void panelleft_GUA_Paint(object sender, PaintEventArgs e)
        {

        }
    }

}
