namespace Tyuiu.BaturinaSA.Sprint7.V8
{
    partial class FormMain_BSA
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
            groupBoxTap_BSA = new GroupBox();
            buttonAbout_BSA = new Button();
            buttonLoadDriver_BSA = new Button();
            buttonDeleteDriver_BSA = new Button();
            buttonSaveDriver_BSA = new Button();
            buttonAddDriver_BSA = new Button();
            buttonEditDriver_BSA = new Button();
            buttonSearchDriver_BSA = new Button();
            buttonSortDriver_BSA = new Button();
            buttonFilterDriver_BSA = new Button();
            buttonStatistics_BSA = new Button();
            groupBoxFilter_BSA = new GroupBox();
            textBoxMaxExperience_BSA = new TextBox();
            textBoxMinExperience_BSA = new TextBox();
            labelMax_BSA = new Label();
            labelMin_BSA = new Label();
            labelLa_BSA = new Label();
            textBoxSearch_BSA = new TextBox();
            labelWhat_BSA = new Label();
            textBoxStatistics_BSA = new TextBox();
            dataGridViewDrivers_BSA = new DataGridView();
            groupBoxTap_BSA.SuspendLayout();
            groupBoxFilter_BSA.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewDrivers_BSA).BeginInit();
            SuspendLayout();
            // 
            // groupBoxTap_BSA
            // 
            groupBoxTap_BSA.Controls.Add(buttonAbout_BSA);
            groupBoxTap_BSA.Controls.Add(buttonLoadDriver_BSA);
            groupBoxTap_BSA.Controls.Add(buttonDeleteDriver_BSA);
            groupBoxTap_BSA.Controls.Add(buttonSaveDriver_BSA);
            groupBoxTap_BSA.Controls.Add(buttonAddDriver_BSA);
            groupBoxTap_BSA.Controls.Add(buttonEditDriver_BSA);
            groupBoxTap_BSA.Location = new Point(0, -3);
            groupBoxTap_BSA.Name = "groupBoxTap_BSA";
            groupBoxTap_BSA.Size = new Size(1231, 114);
            groupBoxTap_BSA.TabIndex = 0;
            groupBoxTap_BSA.TabStop = false;
            groupBoxTap_BSA.Text = "Действия";
            groupBoxTap_BSA.Enter += groupBoxTap_BSA_Enter;
            // 
            // buttonAbout_BSA
            // 
            buttonAbout_BSA.Location = new Point(1085, 25);
            buttonAbout_BSA.Name = "buttonAbout_BSA";
            buttonAbout_BSA.Size = new Size(140, 76);
            buttonAbout_BSA.TabIndex = 9;
            buttonAbout_BSA.Text = "О Программе";
            buttonAbout_BSA.UseVisualStyleBackColor = true;
            buttonAbout_BSA.Click += buttonAbout_BSA_Click;
            // 
            // buttonLoadDriver_BSA
            // 
            buttonLoadDriver_BSA.Location = new Point(12, 30);
            buttonLoadDriver_BSA.Name = "buttonLoadDriver_BSA";
            buttonLoadDriver_BSA.Size = new Size(112, 76);
            buttonLoadDriver_BSA.TabIndex = 0;
            buttonLoadDriver_BSA.Text = "Загрузить";
            buttonLoadDriver_BSA.UseVisualStyleBackColor = true;
            buttonLoadDriver_BSA.Click += buttonLoadDriver_BSA_Click;
            // 
            // buttonDeleteDriver_BSA
            // 
            buttonDeleteDriver_BSA.Location = new Point(484, 30);
            buttonDeleteDriver_BSA.Name = "buttonDeleteDriver_BSA";
            buttonDeleteDriver_BSA.Size = new Size(112, 76);
            buttonDeleteDriver_BSA.TabIndex = 3;
            buttonDeleteDriver_BSA.Text = "Удалить";
            buttonDeleteDriver_BSA.UseVisualStyleBackColor = true;
            buttonDeleteDriver_BSA.Click += buttonDeleteDriver_BSA_Click;
            // 
            // buttonSaveDriver_BSA
            // 
            buttonSaveDriver_BSA.Location = new Point(130, 30);
            buttonSaveDriver_BSA.Name = "buttonSaveDriver_BSA";
            buttonSaveDriver_BSA.Size = new Size(112, 76);
            buttonSaveDriver_BSA.TabIndex = 2;
            buttonSaveDriver_BSA.Text = "Сохранить";
            buttonSaveDriver_BSA.UseVisualStyleBackColor = true;
            buttonSaveDriver_BSA.Click += buttonSaveDriver_BSA_Click;
            // 
            // buttonAddDriver_BSA
            // 
            buttonAddDriver_BSA.Location = new Point(248, 30);
            buttonAddDriver_BSA.Name = "buttonAddDriver_BSA";
            buttonAddDriver_BSA.Size = new Size(112, 76);
            buttonAddDriver_BSA.TabIndex = 5;
            buttonAddDriver_BSA.Text = "Добавить";
            buttonAddDriver_BSA.UseVisualStyleBackColor = true;
            buttonAddDriver_BSA.Click += buttonAddDriver_BSA_Click;
            // 
            // buttonEditDriver_BSA
            // 
            buttonEditDriver_BSA.Location = new Point(366, 30);
            buttonEditDriver_BSA.Name = "buttonEditDriver_BSA";
            buttonEditDriver_BSA.Size = new Size(112, 76);
            buttonEditDriver_BSA.TabIndex = 8;
            buttonEditDriver_BSA.Text = "Изменить";
            buttonEditDriver_BSA.UseVisualStyleBackColor = true;
            buttonEditDriver_BSA.Click += buttonEditDriver_BSA_Click;
            // 
            // buttonSearchDriver_BSA
            // 
            buttonSearchDriver_BSA.Location = new Point(172, 51);
            buttonSearchDriver_BSA.Name = "buttonSearchDriver_BSA";
            buttonSearchDriver_BSA.Size = new Size(80, 41);
            buttonSearchDriver_BSA.TabIndex = 1;
            buttonSearchDriver_BSA.Text = "Поиск";
            buttonSearchDriver_BSA.UseVisualStyleBackColor = true;
            buttonSearchDriver_BSA.Click += buttonSearchDriver_BSA_Click;
            // 
            // buttonSortDriver_BSA
            // 
            buttonSortDriver_BSA.Location = new Point(976, 30);
            buttonSortDriver_BSA.Name = "buttonSortDriver_BSA";
            buttonSortDriver_BSA.Size = new Size(245, 62);
            buttonSortDriver_BSA.TabIndex = 4;
            buttonSortDriver_BSA.Text = "Сортировать по зарплате";
            buttonSortDriver_BSA.UseVisualStyleBackColor = true;
            buttonSortDriver_BSA.Click += buttonSortDriver_BSA_Click;
            // 
            // buttonFilterDriver_BSA
            // 
            buttonFilterDriver_BSA.Location = new Point(505, 48);
            buttonFilterDriver_BSA.Name = "buttonFilterDriver_BSA";
            buttonFilterDriver_BSA.Size = new Size(112, 34);
            buttonFilterDriver_BSA.TabIndex = 6;
            buttonFilterDriver_BSA.Text = "Фильтр";
            buttonFilterDriver_BSA.UseVisualStyleBackColor = true;
            buttonFilterDriver_BSA.Click += buttonFilterDriver_BSA_Click;
            // 
            // buttonStatistics_BSA
            // 
            buttonStatistics_BSA.Location = new Point(12, 550);
            buttonStatistics_BSA.Name = "buttonStatistics_BSA";
            buttonStatistics_BSA.Size = new Size(112, 66);
            buttonStatistics_BSA.TabIndex = 7;
            buttonStatistics_BSA.Text = "Статистика";
            buttonStatistics_BSA.UseVisualStyleBackColor = true;
            buttonStatistics_BSA.Click += buttonStatistics_BSA_Click;
            // 
            // groupBoxFilter_BSA
            // 
            groupBoxFilter_BSA.Controls.Add(textBoxMaxExperience_BSA);
            groupBoxFilter_BSA.Controls.Add(textBoxMinExperience_BSA);
            groupBoxFilter_BSA.Controls.Add(labelMax_BSA);
            groupBoxFilter_BSA.Controls.Add(labelMin_BSA);
            groupBoxFilter_BSA.Controls.Add(labelLa_BSA);
            groupBoxFilter_BSA.Controls.Add(textBoxSearch_BSA);
            groupBoxFilter_BSA.Controls.Add(labelWhat_BSA);
            groupBoxFilter_BSA.Controls.Add(buttonSearchDriver_BSA);
            groupBoxFilter_BSA.Controls.Add(buttonFilterDriver_BSA);
            groupBoxFilter_BSA.Controls.Add(buttonSortDriver_BSA);
            groupBoxFilter_BSA.Location = new Point(0, 117);
            groupBoxFilter_BSA.Name = "groupBoxFilter_BSA";
            groupBoxFilter_BSA.Size = new Size(1231, 110);
            groupBoxFilter_BSA.TabIndex = 8;
            groupBoxFilter_BSA.TabStop = false;
            groupBoxFilter_BSA.Text = "Фильтр";
            // 
            // textBoxMaxExperience_BSA
            // 
            textBoxMaxExperience_BSA.Location = new Point(418, 52);
            textBoxMaxExperience_BSA.Name = "textBoxMaxExperience_BSA";
            textBoxMaxExperience_BSA.Size = new Size(66, 31);
            textBoxMaxExperience_BSA.TabIndex = 13;
            // 
            // textBoxMinExperience_BSA
            // 
            textBoxMinExperience_BSA.Location = new Point(303, 52);
            textBoxMinExperience_BSA.Name = "textBoxMinExperience_BSA";
            textBoxMinExperience_BSA.Size = new Size(71, 31);
            textBoxMinExperience_BSA.TabIndex = 12;
            // 
            // labelMax_BSA
            // 
            labelMax_BSA.AutoSize = true;
            labelMax_BSA.Location = new Point(381, 55);
            labelMax_BSA.Name = "labelMax_BSA";
            labelMax_BSA.Size = new Size(33, 25);
            labelMax_BSA.TabIndex = 11;
            labelMax_BSA.Text = "до";
            // 
            // labelMin_BSA
            // 
            labelMin_BSA.AutoSize = true;
            labelMin_BSA.Location = new Point(272, 55);
            labelMin_BSA.Name = "labelMin_BSA";
            labelMin_BSA.Size = new Size(33, 25);
            labelMin_BSA.TabIndex = 10;
            labelMin_BSA.Text = "От";
            // 
            // labelLa_BSA
            // 
            labelLa_BSA.AutoSize = true;
            labelLa_BSA.Location = new Point(275, 21);
            labelLa_BSA.Name = "labelLa_BSA";
            labelLa_BSA.Size = new Size(152, 25);
            labelLa_BSA.TabIndex = 9;
            labelLa_BSA.Text = "Фильтр по стажу:";
            // 
            // textBoxSearch_BSA
            // 
            textBoxSearch_BSA.Location = new Point(12, 59);
            textBoxSearch_BSA.Name = "textBoxSearch_BSA";
            textBoxSearch_BSA.Size = new Size(150, 31);
            textBoxSearch_BSA.TabIndex = 8;
            // 
            // labelWhat_BSA
            // 
            labelWhat_BSA.AutoSize = true;
            labelWhat_BSA.Location = new Point(12, 30);
            labelWhat_BSA.Name = "labelWhat_BSA";
            labelWhat_BSA.Size = new Size(67, 25);
            labelWhat_BSA.TabIndex = 7;
            labelWhat_BSA.Text = "Поиск:";
            // 
            // textBoxStatistics_BSA
            // 
            textBoxStatistics_BSA.Location = new Point(130, 550);
            textBoxStatistics_BSA.Multiline = true;
            textBoxStatistics_BSA.Name = "textBoxStatistics_BSA";
            textBoxStatistics_BSA.Size = new Size(1091, 66);
            textBoxStatistics_BSA.TabIndex = 9;
            textBoxStatistics_BSA.TextChanged += textBoxStatistics_BSA_TextChanged;
            // 
            // dataGridViewDrivers_BSA
            // 
            dataGridViewDrivers_BSA.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewDrivers_BSA.Location = new Point(12, 243);
            dataGridViewDrivers_BSA.Name = "dataGridViewDrivers_BSA";
            dataGridViewDrivers_BSA.RowHeadersWidth = 62;
            dataGridViewDrivers_BSA.Size = new Size(1209, 290);
            dataGridViewDrivers_BSA.TabIndex = 14;
            dataGridViewDrivers_BSA.CellContentClick += dataGridViewDrivers_BSA_CellContentClick;
            // 
            // FormMain_BSA
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1233, 628);
            Controls.Add(dataGridViewDrivers_BSA);
            Controls.Add(textBoxStatistics_BSA);
            Controls.Add(groupBoxFilter_BSA);
            Controls.Add(groupBoxTap_BSA);
            Controls.Add(buttonStatistics_BSA);
            Name = "FormMain_BSA";
            Text = "База Данных";
            groupBoxTap_BSA.ResumeLayout(false);
            groupBoxFilter_BSA.ResumeLayout(false);
            groupBoxFilter_BSA.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewDrivers_BSA).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox groupBoxTap_BSA;
        private Button buttonAbout_BSA;
        private Button buttonLoadDriver_BSA;
        private Button buttonSaveDriver_BSA;
        private Button buttonAddDriver_BSA;
        private Button buttonSearchDriver_BSA;
        private Button buttonDeleteDriver_BSA;
        private Button buttonSortDriver_BSA;
        private Button buttonFilterDriver_BSA;
        private Button buttonStatistics_BSA;
        private Button buttonEditDriver_BSA;
        private GroupBox groupBoxFilter_BSA;
        private Label labelWhat_BSA;
        private Label labelMax_BSA;
        private Label labelMin_BSA;
        private Label labelLa_BSA;
        private TextBox textBoxSearch_BSA;
        private TextBox textBoxMaxExperience_BSA;
        private TextBox textBoxMinExperience_BSA;
        private TextBox textBoxStatistics_BSA;
        private DataGridView dataGridViewDrivers_BSA;
    }
}
