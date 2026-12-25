namespace Tyuiu.GluhovaUA.Sprint7.Project.V7
{
    partial class FormMain
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormMain));
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            menuStripMenu_GUA = new MenuStrip();
            ToolStripMenuItem = new ToolStripMenuItem();
            открытьCSVToolStripMenuItem = new ToolStripMenuItem();
            открытьПапкуCSVToolStripMenuItem = new ToolStripMenuItem();
            сохранитьCSVToolStripMenuItem = new ToolStripMenuItem();
            выходToolStripMenuItem = new ToolStripMenuItem();
            справкаToolStripMenuItem = new ToolStripMenuItem();
            руководствоПользователяToolStripMenuItem = new ToolStripMenuItem();
            оПрограммеToolStripMenuItem = new ToolStripMenuItem();
            toolStripKnopki_GUA = new ToolStrip();
            toolStripSeparator_GUA = new ToolStripSeparator();
            toolStripButtonAdd_GUA = new ToolStripButton();
            toolStripButtonthechange_GUA = new ToolStripButton();
            toolStripButtondelete_GUA = new ToolStripButton();
            toolStripSeparator2_GUA = new ToolStripSeparator();
            toolStripButtonupdata_GUA = new ToolStripButton();
            toolStripSeparator3_GUA = new ToolStripSeparator();
            toolStripButtonRascheti_GUA = new ToolStripButton();
            toolStripButtonDIADRAMMA_GUA = new ToolStripButton();
            toolTipMarks_GUA = new ToolTip(components);
            buttonSrosit_GUA = new Button();
            dataGridViewTable_GUA = new DataGridView();
            textBoxSearch_GUA = new TextBox();
            labelSearch_GUA = new Label();
            groupBoxSearch_GUA = new GroupBox();
            panelright_GUA = new Panel();
            labelNumberofChildren_GUA = new Label();
            comboBoxNumberofChildren_GUA = new ComboBox();
            labelDebt_GUA = new Label();
            labelNote_GUA = new Label();
            comboBoxNote_GUA = new ComboBox();
            comboBoxDebt_GUA = new ComboBox();
            panelseredina_GUA = new Panel();
            labelthenumberofrooms_GUA = new Label();
            comboBoxthenumberofrooms_GUA = new ComboBox();
            comboBoxsurname_GUA = new ComboBox();
            labelsurname_GUA = new Label();
            labeldateofregistration_GUA = new Label();
            comboBoxdateofregistration_GUA = new ComboBox();
            labelNumberofFamilyMembers_GUA = new Label();
            comboBoxNumberofFamilyMembers_GUA = new ComboBox();
            panelleft_GUA = new Panel();
            labelEntranceNumber_GUA = new Label();
            labelApartmentNumber_GUA = new Label();
            comboBoxEntranceNumber_GUA = new ComboBox();
            comboBoxApartmentNumber_GUA = new ComboBox();
            labelSquare_GUA = new Label();
            comboBoxSquare_GUA = new ComboBox();
            lableUsableArea_GUA = new Label();
            comboBoxUsableArea_GUA = new ComboBox();
            chartDIAGRAMMA_GUA = new System.Windows.Forms.DataVisualization.Charting.Chart();
            menuStripMenu_GUA.SuspendLayout();
            toolStripKnopki_GUA.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewTable_GUA).BeginInit();
            groupBoxSearch_GUA.SuspendLayout();
            panelright_GUA.SuspendLayout();
            panelseredina_GUA.SuspendLayout();
            panelleft_GUA.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)chartDIAGRAMMA_GUA).BeginInit();
            SuspendLayout();
            // 
            // menuStripMenu_GUA
            // 
            menuStripMenu_GUA.Items.AddRange(new ToolStripItem[] { ToolStripMenuItem, справкаToolStripMenuItem });
            menuStripMenu_GUA.Location = new Point(0, 0);
            menuStripMenu_GUA.Name = "menuStripMenu_GUA";
            menuStripMenu_GUA.Size = new Size(894, 24);
            menuStripMenu_GUA.TabIndex = 0;
            menuStripMenu_GUA.Text = "menuStrip1";
            // 
            // ToolStripMenuItem
            // 
            ToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { открытьCSVToolStripMenuItem, открытьПапкуCSVToolStripMenuItem, сохранитьCSVToolStripMenuItem, выходToolStripMenuItem });
            ToolStripMenuItem.Name = "ToolStripMenuItem";
            ToolStripMenuItem.Size = new Size(48, 20);
            ToolStripMenuItem.Text = "Файл";
            // 
            // открытьCSVToolStripMenuItem
            // 
            открытьCSVToolStripMenuItem.Name = "открытьCSVToolStripMenuItem";
            открытьCSVToolStripMenuItem.Size = new Size(180, 22);
            открытьCSVToolStripMenuItem.Text = "Открыть CSV";
            открытьCSVToolStripMenuItem.Click += открытьCSVToolStripMenuItem_Click;
            // 
            // открытьПапкуCSVToolStripMenuItem
            // 
            открытьПапкуCSVToolStripMenuItem.Name = "открытьПапкуCSVToolStripMenuItem";
            открытьПапкуCSVToolStripMenuItem.Size = new Size(180, 22);
            открытьПапкуCSVToolStripMenuItem.Text = "Открыть папку CSV";
            открытьПапкуCSVToolStripMenuItem.Click += открытьПапкуCSVToolStripMenuItem_Click;
            // 
            // сохранитьCSVToolStripMenuItem
            // 
            сохранитьCSVToolStripMenuItem.Name = "сохранитьCSVToolStripMenuItem";
            сохранитьCSVToolStripMenuItem.Size = new Size(180, 22);
            сохранитьCSVToolStripMenuItem.Text = "Сохранить CSV";
            сохранитьCSVToolStripMenuItem.Click += сохранитьCSVToolStripMenuItem_Click;
            // 
            // выходToolStripMenuItem
            // 
            выходToolStripMenuItem.Name = "выходToolStripMenuItem";
            выходToolStripMenuItem.Size = new Size(180, 22);
            выходToolStripMenuItem.Text = "Выход";
            выходToolStripMenuItem.Click += выходToolStripMenuItem_Click;
            // 
            // справкаToolStripMenuItem
            // 
            справкаToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { руководствоПользователяToolStripMenuItem, оПрограммеToolStripMenuItem });
            справкаToolStripMenuItem.Name = "справкаToolStripMenuItem";
            справкаToolStripMenuItem.Size = new Size(65, 20);
            справкаToolStripMenuItem.Text = "Справка";
            // 
            // руководствоПользователяToolStripMenuItem
            // 
            руководствоПользователяToolStripMenuItem.Name = "руководствоПользователяToolStripMenuItem";
            руководствоПользователяToolStripMenuItem.Size = new Size(221, 22);
            руководствоПользователяToolStripMenuItem.Text = "Руководство пользователя";
            руководствоПользователяToolStripMenuItem.Click += руководствоПользователяToolStripMenuItem_Click;
            // 
            // оПрограммеToolStripMenuItem
            // 
            оПрограммеToolStripMenuItem.Name = "оПрограммеToolStripMenuItem";
            оПрограммеToolStripMenuItem.Size = new Size(221, 22);
            оПрограммеToolStripMenuItem.Text = "О программе";
            оПрограммеToolStripMenuItem.Click += оПрограммеToolStripMenuItem_Click;
            // 
            // toolStripKnopki_GUA
            // 
            toolStripKnopki_GUA.AutoSize = false;
            toolStripKnopki_GUA.ImageScalingSize = new Size(48, 48);
            toolStripKnopki_GUA.Items.AddRange(new ToolStripItem[] { toolStripSeparator_GUA, toolStripButtonAdd_GUA, toolStripButtonthechange_GUA, toolStripButtondelete_GUA, toolStripSeparator2_GUA, toolStripButtonupdata_GUA, toolStripSeparator3_GUA, toolStripButtonRascheti_GUA, toolStripButtonDIADRAMMA_GUA });
            toolStripKnopki_GUA.Location = new Point(0, 24);
            toolStripKnopki_GUA.Name = "toolStripKnopki_GUA";
            toolStripKnopki_GUA.Size = new Size(894, 49);
            toolStripKnopki_GUA.TabIndex = 1;
            toolStripKnopki_GUA.Text = "toolStrip1";
            toolStripKnopki_GUA.ItemClicked += toolStripKnopki_GUA_ItemClicked;
            // 
            // toolStripSeparator_GUA
            // 
            toolStripSeparator_GUA.Name = "toolStripSeparator_GUA";
            toolStripSeparator_GUA.Size = new Size(6, 49);
            // 
            // toolStripButtonAdd_GUA
            // 
            toolStripButtonAdd_GUA.AutoSize = false;
            toolStripButtonAdd_GUA.DisplayStyle = ToolStripItemDisplayStyle.Image;
            toolStripButtonAdd_GUA.Image = (Image)resources.GetObject("toolStripButtonAdd_GUA.Image");
            toolStripButtonAdd_GUA.ImageTransparentColor = Color.Magenta;
            toolStripButtonAdd_GUA.Name = "toolStripButtonAdd_GUA";
            toolStripButtonAdd_GUA.Size = new Size(70, 48);
            toolStripButtonAdd_GUA.Text = "toolStripButton1";
            toolStripButtonAdd_GUA.ToolTipText = "Добавить новую строку в таблицу";
            toolStripButtonAdd_GUA.Click += toolStripButton1_Click;
            // 
            // toolStripButtonthechange_GUA
            // 
            toolStripButtonthechange_GUA.AutoSize = false;
            toolStripButtonthechange_GUA.DisplayStyle = ToolStripItemDisplayStyle.Image;
            toolStripButtonthechange_GUA.Image = (Image)resources.GetObject("toolStripButtonthechange_GUA.Image");
            toolStripButtonthechange_GUA.ImageTransparentColor = Color.Magenta;
            toolStripButtonthechange_GUA.Name = "toolStripButtonthechange_GUA";
            toolStripButtonthechange_GUA.Size = new Size(70, 48);
            toolStripButtonthechange_GUA.Text = "toolStripButton2";
            toolStripButtonthechange_GUA.ToolTipText = "Включить или выключить режим редактирования";
            toolStripButtonthechange_GUA.Click += toolStripButtonthechange_GUA_Click;
            // 
            // toolStripButtondelete_GUA
            // 
            toolStripButtondelete_GUA.AutoSize = false;
            toolStripButtondelete_GUA.DisplayStyle = ToolStripItemDisplayStyle.Image;
            toolStripButtondelete_GUA.Image = (Image)resources.GetObject("toolStripButtondelete_GUA.Image");
            toolStripButtondelete_GUA.ImageTransparentColor = Color.Magenta;
            toolStripButtondelete_GUA.Name = "toolStripButtondelete_GUA";
            toolStripButtondelete_GUA.Size = new Size(70, 48);
            toolStripButtondelete_GUA.Text = "toolStripButton3";
            toolStripButtondelete_GUA.ToolTipText = "Удаление выбранных строк";
            toolStripButtondelete_GUA.Click += toolStripButtondelete_GUA_Click;
            // 
            // toolStripSeparator2_GUA
            // 
            toolStripSeparator2_GUA.Name = "toolStripSeparator2_GUA";
            toolStripSeparator2_GUA.Size = new Size(6, 49);
            // 
            // toolStripButtonupdata_GUA
            // 
            toolStripButtonupdata_GUA.AutoSize = false;
            toolStripButtonupdata_GUA.DisplayStyle = ToolStripItemDisplayStyle.Image;
            toolStripButtonupdata_GUA.Image = (Image)resources.GetObject("toolStripButtonupdata_GUA.Image");
            toolStripButtonupdata_GUA.ImageTransparentColor = Color.Magenta;
            toolStripButtonupdata_GUA.Name = "toolStripButtonupdata_GUA";
            toolStripButtonupdata_GUA.Size = new Size(70, 48);
            toolStripButtonupdata_GUA.Text = "toolStripButton4";
            toolStripButtonupdata_GUA.ToolTipText = "Перезагрузить текущий CSV файл ";
            toolStripButtonupdata_GUA.Click += toolStripButtonupdata_GUA_Click;
            // 
            // toolStripSeparator3_GUA
            // 
            toolStripSeparator3_GUA.Name = "toolStripSeparator3_GUA";
            toolStripSeparator3_GUA.Size = new Size(6, 49);
            // 
            // toolStripButtonRascheti_GUA
            // 
            toolStripButtonRascheti_GUA.DisplayStyle = ToolStripItemDisplayStyle.Image;
            toolStripButtonRascheti_GUA.Image = (Image)resources.GetObject("toolStripButtonRascheti_GUA.Image");
            toolStripButtonRascheti_GUA.ImageTransparentColor = Color.Magenta;
            toolStripButtonRascheti_GUA.Name = "toolStripButtonRascheti_GUA";
            toolStripButtonRascheti_GUA.Size = new Size(52, 46);
            toolStripButtonRascheti_GUA.Text = "Статистика:  (количество, сумма, среднее, min, max и т.д.)";
            toolStripButtonRascheti_GUA.Click += toolStripButtonRascheti_GUA_Click;
            // 
            // toolStripButtonDIADRAMMA_GUA
            // 
            toolStripButtonDIADRAMMA_GUA.DisplayStyle = ToolStripItemDisplayStyle.Image;
            toolStripButtonDIADRAMMA_GUA.Image = (Image)resources.GetObject("toolStripButtonDIADRAMMA_GUA.Image");
            toolStripButtonDIADRAMMA_GUA.ImageTransparentColor = Color.Magenta;
            toolStripButtonDIADRAMMA_GUA.Name = "toolStripButtonDIADRAMMA_GUA";
            toolStripButtonDIADRAMMA_GUA.Size = new Size(52, 46);
            toolStripButtonDIADRAMMA_GUA.Text = "toolStripButton1";
            toolStripButtonDIADRAMMA_GUA.ToolTipText = "Диаграмма";
            toolStripButtonDIADRAMMA_GUA.Click += toolStripButtonDIADRAMMA_GUA_Click;
            // 
            // buttonSrosit_GUA
            // 
            buttonSrosit_GUA.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            buttonSrosit_GUA.BackColor = Color.FromArgb(255, 128, 128);
            buttonSrosit_GUA.Location = new Point(52, 4);
            buttonSrosit_GUA.Name = "buttonSrosit_GUA";
            buttonSrosit_GUA.Size = new Size(121, 23);
            buttonSrosit_GUA.TabIndex = 24;
            buttonSrosit_GUA.Text = "Сбросить";
            toolTipMarks_GUA.SetToolTip(buttonSrosit_GUA, "Сбрасывает все используемые фильтры");
            buttonSrosit_GUA.UseVisualStyleBackColor = false;
            buttonSrosit_GUA.Click += button1_Click;
            // 
            // dataGridViewTable_GUA
            // 
            dataGridViewTable_GUA.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dataGridViewTable_GUA.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewTable_GUA.Location = new Point(1, 87);
            dataGridViewTable_GUA.Name = "dataGridViewTable_GUA";
            dataGridViewTable_GUA.Size = new Size(580, 294);
            dataGridViewTable_GUA.TabIndex = 2;
            // 
            // textBoxSearch_GUA
            // 
            textBoxSearch_GUA.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            textBoxSearch_GUA.Location = new Point(57, 12);
            textBoxSearch_GUA.Name = "textBoxSearch_GUA";
            textBoxSearch_GUA.Size = new Size(112, 23);
            textBoxSearch_GUA.TabIndex = 0;
            textBoxSearch_GUA.TextChanged += textBox1_TextChanged;
            textBoxSearch_GUA.KeyDown += textBoxSearch_GUA_KeyDown;
            // 
            // labelSearch_GUA
            // 
            labelSearch_GUA.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            labelSearch_GUA.AutoSize = true;
            labelSearch_GUA.Location = new Point(3, 15);
            labelSearch_GUA.Name = "labelSearch_GUA";
            labelSearch_GUA.Size = new Size(48, 15);
            labelSearch_GUA.TabIndex = 1;
            labelSearch_GUA.Text = "Поиск :";
            // 
            // groupBoxSearch_GUA
            // 
            groupBoxSearch_GUA.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            groupBoxSearch_GUA.BackColor = Color.FromArgb(192, 255, 192);
            groupBoxSearch_GUA.Controls.Add(panelright_GUA);
            groupBoxSearch_GUA.Controls.Add(panelseredina_GUA);
            groupBoxSearch_GUA.Controls.Add(panelleft_GUA);
            groupBoxSearch_GUA.Location = new Point(1, 387);
            groupBoxSearch_GUA.Name = "groupBoxSearch_GUA";
            groupBoxSearch_GUA.Size = new Size(893, 172);
            groupBoxSearch_GUA.TabIndex = 3;
            groupBoxSearch_GUA.TabStop = false;
            groupBoxSearch_GUA.Text = "Ввод";
            // 
            // panelright_GUA
            // 
            panelright_GUA.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            panelright_GUA.Controls.Add(labelNumberofChildren_GUA);
            panelright_GUA.Controls.Add(comboBoxNumberofChildren_GUA);
            panelright_GUA.Controls.Add(buttonSrosit_GUA);
            panelright_GUA.Controls.Add(labelDebt_GUA);
            panelright_GUA.Controls.Add(labelNote_GUA);
            panelright_GUA.Controls.Add(comboBoxNote_GUA);
            panelright_GUA.Controls.Add(comboBoxDebt_GUA);
            panelright_GUA.Location = new Point(576, 19);
            panelright_GUA.Name = "panelright_GUA";
            panelright_GUA.Size = new Size(314, 150);
            panelright_GUA.TabIndex = 18;
            // 
            // labelNumberofChildren_GUA
            // 
            labelNumberofChildren_GUA.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            labelNumberofChildren_GUA.AutoSize = true;
            labelNumberofChildren_GUA.Location = new Point(52, 47);
            labelNumberofChildren_GUA.Name = "labelNumberofChildren_GUA";
            labelNumberofChildren_GUA.Size = new Size(111, 15);
            labelNumberofChildren_GUA.TabIndex = 18;
            labelNumberofChildren_GUA.Text = "Количество детей :";
            // 
            // comboBoxNumberofChildren_GUA
            // 
            comboBoxNumberofChildren_GUA.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            comboBoxNumberofChildren_GUA.FormattingEnabled = true;
            comboBoxNumberofChildren_GUA.Location = new Point(169, 44);
            comboBoxNumberofChildren_GUA.Name = "comboBoxNumberofChildren_GUA";
            comboBoxNumberofChildren_GUA.Size = new Size(66, 23);
            comboBoxNumberofChildren_GUA.TabIndex = 19;
            comboBoxNumberofChildren_GUA.SelectedIndexChanged += comboBoxNumberofChildren_GUA_SelectedIndexChanged;
            // 
            // labelDebt_GUA
            // 
            labelDebt_GUA.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            labelDebt_GUA.AutoSize = true;
            labelDebt_GUA.Location = new Point(52, 78);
            labelDebt_GUA.Name = "labelDebt_GUA";
            labelDebt_GUA.Size = new Size(99, 15);
            labelDebt_GUA.TabIndex = 20;
            labelDebt_GUA.Text = "Задолженность :";
            // 
            // labelNote_GUA
            // 
            labelNote_GUA.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            labelNote_GUA.AutoSize = true;
            labelNote_GUA.Location = new Point(52, 104);
            labelNote_GUA.Name = "labelNote_GUA";
            labelNote_GUA.Size = new Size(84, 15);
            labelNote_GUA.TabIndex = 22;
            labelNote_GUA.Text = "Примечание :";
            // 
            // comboBoxNote_GUA
            // 
            comboBoxNote_GUA.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            comboBoxNote_GUA.FormattingEnabled = true;
            comboBoxNote_GUA.Location = new Point(142, 99);
            comboBoxNote_GUA.Name = "comboBoxNote_GUA";
            comboBoxNote_GUA.Size = new Size(93, 23);
            comboBoxNote_GUA.TabIndex = 23;
            comboBoxNote_GUA.SelectedIndexChanged += comboBoxNote_GUA_SelectedIndexChanged;
            // 
            // comboBoxDebt_GUA
            // 
            comboBoxDebt_GUA.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            comboBoxDebt_GUA.FormattingEnabled = true;
            comboBoxDebt_GUA.Location = new Point(157, 72);
            comboBoxDebt_GUA.Name = "comboBoxDebt_GUA";
            comboBoxDebt_GUA.Size = new Size(78, 23);
            comboBoxDebt_GUA.TabIndex = 21;
            comboBoxDebt_GUA.SelectedIndexChanged += comboBoxDebt_GUA_SelectedIndexChanged;
            // 
            // panelseredina_GUA
            // 
            panelseredina_GUA.Controls.Add(labelthenumberofrooms_GUA);
            panelseredina_GUA.Controls.Add(comboBoxthenumberofrooms_GUA);
            panelseredina_GUA.Controls.Add(comboBoxsurname_GUA);
            panelseredina_GUA.Controls.Add(labelsurname_GUA);
            panelseredina_GUA.Controls.Add(labeldateofregistration_GUA);
            panelseredina_GUA.Controls.Add(comboBoxdateofregistration_GUA);
            panelseredina_GUA.Controls.Add(labelNumberofFamilyMembers_GUA);
            panelseredina_GUA.Controls.Add(comboBoxNumberofFamilyMembers_GUA);
            panelseredina_GUA.Location = new Point(292, 19);
            panelseredina_GUA.Name = "panelseredina_GUA";
            panelseredina_GUA.Size = new Size(278, 150);
            panelseredina_GUA.TabIndex = 26;
            // 
            // labelthenumberofrooms_GUA
            // 
            labelthenumberofrooms_GUA.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            labelthenumberofrooms_GUA.AutoSize = true;
            labelthenumberofrooms_GUA.Location = new Point(13, 47);
            labelthenumberofrooms_GUA.Name = "labelthenumberofrooms_GUA";
            labelthenumberofrooms_GUA.Size = new Size(121, 15);
            labelthenumberofrooms_GUA.TabIndex = 10;
            labelthenumberofrooms_GUA.Text = "Количество комнат :";
            // 
            // comboBoxthenumberofrooms_GUA
            // 
            comboBoxthenumberofrooms_GUA.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            comboBoxthenumberofrooms_GUA.FormattingEnabled = true;
            comboBoxthenumberofrooms_GUA.Location = new Point(140, 41);
            comboBoxthenumberofrooms_GUA.Name = "comboBoxthenumberofrooms_GUA";
            comboBoxthenumberofrooms_GUA.Size = new Size(122, 23);
            comboBoxthenumberofrooms_GUA.TabIndex = 11;
            comboBoxthenumberofrooms_GUA.SelectedIndexChanged += comboBoxthenumberofrooms_GUA_SelectedIndexChanged;
            // 
            // comboBoxsurname_GUA
            // 
            comboBoxsurname_GUA.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            comboBoxsurname_GUA.FormattingEnabled = true;
            comboBoxsurname_GUA.Location = new Point(83, 70);
            comboBoxsurname_GUA.Name = "comboBoxsurname_GUA";
            comboBoxsurname_GUA.Size = new Size(179, 23);
            comboBoxsurname_GUA.TabIndex = 13;
            comboBoxsurname_GUA.SelectedIndexChanged += comboBox1_SelectedIndexChanged_1;
            // 
            // labelsurname_GUA
            // 
            labelsurname_GUA.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            labelsurname_GUA.AutoSize = true;
            labelsurname_GUA.Location = new Point(13, 78);
            labelsurname_GUA.Name = "labelsurname_GUA";
            labelsurname_GUA.Size = new Size(64, 15);
            labelsurname_GUA.TabIndex = 12;
            labelsurname_GUA.Text = "Фамилия :";
            labelsurname_GUA.Click += label2_Click;
            // 
            // labeldateofregistration_GUA
            // 
            labeldateofregistration_GUA.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            labeldateofregistration_GUA.AutoSize = true;
            labeldateofregistration_GUA.Location = new Point(13, 105);
            labeldateofregistration_GUA.Name = "labeldateofregistration_GUA";
            labeldateofregistration_GUA.Size = new Size(95, 15);
            labeldateofregistration_GUA.TabIndex = 14;
            labeldateofregistration_GUA.Text = "Дата прописки :";
            labeldateofregistration_GUA.Click += labeldateofregistration_GUA_Click;
            // 
            // comboBoxdateofregistration_GUA
            // 
            comboBoxdateofregistration_GUA.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            comboBoxdateofregistration_GUA.FormattingEnabled = true;
            comboBoxdateofregistration_GUA.Location = new Point(114, 97);
            comboBoxdateofregistration_GUA.Name = "comboBoxdateofregistration_GUA";
            comboBoxdateofregistration_GUA.Size = new Size(148, 23);
            comboBoxdateofregistration_GUA.TabIndex = 15;
            comboBoxdateofregistration_GUA.SelectedIndexChanged += comboBoxdateofregistration_GUA_SelectedIndexChanged;
            // 
            // labelNumberofFamilyMembers_GUA
            // 
            labelNumberofFamilyMembers_GUA.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            labelNumberofFamilyMembers_GUA.AutoSize = true;
            labelNumberofFamilyMembers_GUA.Location = new Point(13, 130);
            labelNumberofFamilyMembers_GUA.Name = "labelNumberofFamilyMembers_GUA";
            labelNumberofFamilyMembers_GUA.Size = new Size(152, 15);
            labelNumberofFamilyMembers_GUA.TabIndex = 16;
            labelNumberofFamilyMembers_GUA.Text = "Количетво членов семьи :";
            // 
            // comboBoxNumberofFamilyMembers_GUA
            // 
            comboBoxNumberofFamilyMembers_GUA.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            comboBoxNumberofFamilyMembers_GUA.FormattingEnabled = true;
            comboBoxNumberofFamilyMembers_GUA.Location = new Point(171, 127);
            comboBoxNumberofFamilyMembers_GUA.Name = "comboBoxNumberofFamilyMembers_GUA";
            comboBoxNumberofFamilyMembers_GUA.Size = new Size(91, 23);
            comboBoxNumberofFamilyMembers_GUA.TabIndex = 17;
            comboBoxNumberofFamilyMembers_GUA.SelectedIndexChanged += comboBoxNumberofFamilyMembers_GUA_SelectedIndexChanged;
            // 
            // panelleft_GUA
            // 
            panelleft_GUA.Controls.Add(labelEntranceNumber_GUA);
            panelleft_GUA.Controls.Add(labelApartmentNumber_GUA);
            panelleft_GUA.Controls.Add(comboBoxEntranceNumber_GUA);
            panelleft_GUA.Controls.Add(comboBoxApartmentNumber_GUA);
            panelleft_GUA.Controls.Add(labelSquare_GUA);
            panelleft_GUA.Controls.Add(comboBoxSquare_GUA);
            panelleft_GUA.Controls.Add(lableUsableArea_GUA);
            panelleft_GUA.Controls.Add(comboBoxUsableArea_GUA);
            panelleft_GUA.Controls.Add(labelSearch_GUA);
            panelleft_GUA.Controls.Add(textBoxSearch_GUA);
            panelleft_GUA.Dock = DockStyle.Left;
            panelleft_GUA.Location = new Point(3, 19);
            panelleft_GUA.Name = "panelleft_GUA";
            panelleft_GUA.Size = new Size(283, 150);
            panelleft_GUA.TabIndex = 25;
            panelleft_GUA.Paint += panelleft_GUA_Paint;
            // 
            // labelEntranceNumber_GUA
            // 
            labelEntranceNumber_GUA.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            labelEntranceNumber_GUA.AutoSize = true;
            labelEntranceNumber_GUA.Location = new Point(3, 47);
            labelEntranceNumber_GUA.Name = "labelEntranceNumber_GUA";
            labelEntranceNumber_GUA.Size = new Size(104, 15);
            labelEntranceNumber_GUA.TabIndex = 2;
            labelEntranceNumber_GUA.Text = "Номер подъезда :";
            // 
            // labelApartmentNumber_GUA
            // 
            labelApartmentNumber_GUA.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            labelApartmentNumber_GUA.AutoSize = true;
            labelApartmentNumber_GUA.Location = new Point(3, 78);
            labelApartmentNumber_GUA.Name = "labelApartmentNumber_GUA";
            labelApartmentNumber_GUA.Size = new Size(107, 15);
            labelApartmentNumber_GUA.TabIndex = 4;
            labelApartmentNumber_GUA.Text = "Номер квартиры :";
            labelApartmentNumber_GUA.Click += label1_Click;
            // 
            // comboBoxEntranceNumber_GUA
            // 
            comboBoxEntranceNumber_GUA.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            comboBoxEntranceNumber_GUA.AutoCompleteCustomSource.AddRange(new string[] { "1 подъезд", "2 подъезд", "3 подъезд" });
            comboBoxEntranceNumber_GUA.FormattingEnabled = true;
            comboBoxEntranceNumber_GUA.Location = new Point(112, 41);
            comboBoxEntranceNumber_GUA.Name = "comboBoxEntranceNumber_GUA";
            comboBoxEntranceNumber_GUA.Size = new Size(83, 23);
            comboBoxEntranceNumber_GUA.TabIndex = 3;
            comboBoxEntranceNumber_GUA.SelectedIndexChanged += comboBoxEntranceNumber_GUA_SelectedIndexChanged;
            // 
            // comboBoxApartmentNumber_GUA
            // 
            comboBoxApartmentNumber_GUA.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            comboBoxApartmentNumber_GUA.FormattingEnabled = true;
            comboBoxApartmentNumber_GUA.Location = new Point(112, 70);
            comboBoxApartmentNumber_GUA.Name = "comboBoxApartmentNumber_GUA";
            comboBoxApartmentNumber_GUA.Size = new Size(83, 23);
            comboBoxApartmentNumber_GUA.TabIndex = 7;
            comboBoxApartmentNumber_GUA.SelectedIndexChanged += comboBox2_SelectedIndexChanged;
            // 
            // labelSquare_GUA
            // 
            labelSquare_GUA.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            labelSquare_GUA.AutoSize = true;
            labelSquare_GUA.Location = new Point(3, 105);
            labelSquare_GUA.Name = "labelSquare_GUA";
            labelSquare_GUA.Size = new Size(105, 15);
            labelSquare_GUA.TabIndex = 6;
            labelSquare_GUA.Text = "Общая площадь :";
            // 
            // comboBoxSquare_GUA
            // 
            comboBoxSquare_GUA.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            comboBoxSquare_GUA.FormattingEnabled = true;
            comboBoxSquare_GUA.Location = new Point(112, 99);
            comboBoxSquare_GUA.Name = "comboBoxSquare_GUA";
            comboBoxSquare_GUA.Size = new Size(83, 23);
            comboBoxSquare_GUA.TabIndex = 5;
            comboBoxSquare_GUA.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
            // 
            // lableUsableArea_GUA
            // 
            lableUsableArea_GUA.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lableUsableArea_GUA.AutoSize = true;
            lableUsableArea_GUA.Location = new Point(3, 130);
            lableUsableArea_GUA.Name = "lableUsableArea_GUA";
            lableUsableArea_GUA.Size = new Size(119, 15);
            lableUsableArea_GUA.TabIndex = 8;
            lableUsableArea_GUA.Text = "Полезная площадь :";
            // 
            // comboBoxUsableArea_GUA
            // 
            comboBoxUsableArea_GUA.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            comboBoxUsableArea_GUA.FormattingEnabled = true;
            comboBoxUsableArea_GUA.Location = new Point(122, 127);
            comboBoxUsableArea_GUA.Name = "comboBoxUsableArea_GUA";
            comboBoxUsableArea_GUA.Size = new Size(73, 23);
            comboBoxUsableArea_GUA.TabIndex = 9;
            comboBoxUsableArea_GUA.SelectedIndexChanged += comboBoxUsableArea_GUA_SelectedIndexChanged;
            // 
            // chartDIAGRAMMA_GUA
            // 
            chartDIAGRAMMA_GUA.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            chartArea1.Name = "ChartArea1";
            chartDIAGRAMMA_GUA.ChartAreas.Add(chartArea1);
            legend1.Name = "Legend1";
            chartDIAGRAMMA_GUA.Legends.Add(legend1);
            chartDIAGRAMMA_GUA.Location = new Point(611, 87);
            chartDIAGRAMMA_GUA.Name = "chartDIAGRAMMA_GUA";
            series1.ChartArea = "ChartArea1";
            series1.IsXValueIndexed = true;
            series1.Legend = "Legend1";
            series1.Name = "Series1";
            chartDIAGRAMMA_GUA.Series.Add(series1);
            chartDIAGRAMMA_GUA.Size = new Size(280, 294);
            chartDIAGRAMMA_GUA.TabIndex = 4;
            chartDIAGRAMMA_GUA.Text = "chart1";
            chartDIAGRAMMA_GUA.Click += chartDIAGRAMMA_GUA_Click;
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(192, 192, 255);
            ClientSize = new Size(894, 571);
            Controls.Add(chartDIAGRAMMA_GUA);
            Controls.Add(groupBoxSearch_GUA);
            Controls.Add(dataGridViewTable_GUA);
            Controls.Add(toolStripKnopki_GUA);
            Controls.Add(menuStripMenu_GUA);
            Location = new Point(2, 6);
            MainMenuStrip = menuStripMenu_GUA;
            Name = "FormMain";
            Text = "Домоуправление - Вариант 7";
            Load += FormMain_Load;
            menuStripMenu_GUA.ResumeLayout(false);
            menuStripMenu_GUA.PerformLayout();
            toolStripKnopki_GUA.ResumeLayout(false);
            toolStripKnopki_GUA.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewTable_GUA).EndInit();
            groupBoxSearch_GUA.ResumeLayout(false);
            panelright_GUA.ResumeLayout(false);
            panelright_GUA.PerformLayout();
            panelseredina_GUA.ResumeLayout(false);
            panelseredina_GUA.PerformLayout();
            panelleft_GUA.ResumeLayout(false);
            panelleft_GUA.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)chartDIAGRAMMA_GUA).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStripMenu_GUA;
        private ToolStripMenuItem ToolStripMenuItem;
        private ToolStripMenuItem открытьCSVToolStripMenuItem;
        private ToolStripMenuItem открытьПапкуCSVToolStripMenuItem;
        private ToolStripMenuItem сохранитьCSVToolStripMenuItem;
        private ToolStripMenuItem выходToolStripMenuItem;
        private ToolStripMenuItem справкаToolStripMenuItem;
        private ToolStripMenuItem руководствоПользователяToolStripMenuItem;
        private ToolStripMenuItem оПрограммеToolStripMenuItem;
        private ToolStrip toolStripKnopki_GUA;
        private ToolStripButton toolStripButtonAdd_GUA;
        private ToolStripSeparator toolStripSeparator_GUA;
        private ToolStripButton toolStripButtonthechange_GUA;
        private ToolStripButton toolStripButtondelete_GUA;
        private ToolStripSeparator toolStripSeparator2_GUA;
        private ToolStripButton toolStripButtonupdata_GUA;
        private ToolTip toolTipMarks_GUA;
        private DataGridView dataGridViewTable_GUA;
        private ToolStripSeparator toolStripSeparator3_GUA;
        private TextBox textBoxSearch_GUA;
        private Label labelSearch_GUA;
        private GroupBox groupBoxSearch_GUA;
        private Label labelEntranceNumber_GUA;
        private ComboBox comboBoxEntranceNumber_GUA;
        private ComboBox comboBoxSquare_GUA;
        private Label labelApartmentNumber_GUA;
        private ComboBox comboBoxApartmentNumber_GUA;
        private Label labelSquare_GUA;
        private Label lableUsableArea_GUA;
        private ComboBox comboBoxUsableArea_GUA;
        private Label labelthenumberofrooms_GUA;
        private ComboBox comboBoxthenumberofrooms_GUA;
        private Label labelsurname_GUA;
        private ComboBox comboBoxsurname_GUA;
        private ComboBox comboBoxdateofregistration_GUA;
        private Label labeldateofregistration_GUA;
        private ComboBox comboBoxNumberofFamilyMembers_GUA;
        private Label labelNumberofFamilyMembers_GUA;
        private ComboBox comboBoxNumberofChildren_GUA;
        private Label labelNumberofChildren_GUA;
        private Label labelDebt_GUA;
        private ComboBox comboBoxNote_GUA;
        private Label labelNote_GUA;
        private ComboBox comboBoxDebt_GUA;
        private Button buttonSrosit_GUA;
        private ToolStripButton toolStripButtonRascheti_GUA;
        private Panel panelleft_GUA;
        private Panel panelright_GUA;
        private Panel panelseredina_GUA;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartDIAGRAMMA_GUA;
        private ToolStripButton toolStripButtonDIADRAMMA_GUA;
    }
}
