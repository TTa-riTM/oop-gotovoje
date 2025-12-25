namespace Pstman
{
    partial class ReportsForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.comboBoxPublications = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.btnGenerateReport1 = new System.Windows.Forms.Button();
            this.btnSaveReport1 = new System.Windows.Forms.Button();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.label2 = new System.Windows.Forms.Label();
            this.dateTimePickerFrom = new System.Windows.Forms.DateTimePicker();
            this.label3 = new System.Windows.Forms.Label();
            this.dateTimePickerTo = new System.Windows.Forms.DateTimePicker();
            this.btnGenerateReport2 = new System.Windows.Forms.Button();
            this.btnSaveReport2 = new System.Windows.Forms.Button();
            this.tabPage3 = new System.Windows.Forms.TabPage();
            this.label4 = new System.Windows.Forms.Label();
            this.comboBoxPostalWorkers = new System.Windows.Forms.ComboBox();
            this.checkBoxAllWorkers = new System.Windows.Forms.CheckBox();
            this.btnGenerateReport3 = new System.Windows.Forms.Button();
            this.btnSaveReport3 = new System.Windows.Forms.Button();
            this.tabPage4 = new System.Windows.Forms.TabPage();
            this.label5 = new System.Windows.Forms.Label();
            this.btnGenerateReport4 = new System.Windows.Forms.Button();
            this.btnSaveReport4 = new System.Windows.Forms.Button();
            this.tabControl1.SuspendLayout();
            this.tabPage1.SuspendLayout();
            this.tabPage2.SuspendLayout();
            this.tabPage3.SuspendLayout();
            this.tabPage4.SuspendLayout();
            this.SuspendLayout();
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabPage1);
            this.tabControl1.Controls.Add(this.tabPage2);
            this.tabControl1.Controls.Add(this.tabPage3);
            this.tabControl1.Controls.Add(this.tabPage4);
            this.tabControl1.Location = new System.Drawing.Point(10, 10);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(570, 350);
            this.tabControl1.TabIndex = 0;
            // 
            // tabPage1
            // 
            this.tabPage1.Controls.Add(this.btnSaveReport1);
            this.tabPage1.Controls.Add(this.btnGenerateReport1);
            this.tabPage1.Controls.Add(this.label1);
            this.tabPage1.Controls.Add(this.comboBoxPublications);
            this.tabPage1.Location = new System.Drawing.Point(4, 22);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(562, 324);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "Клиенты по изданию";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // comboBoxPublications
            // 
            this.comboBoxPublications.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxPublications.FormattingEnabled = true;
            this.comboBoxPublications.Location = new System.Drawing.Point(20, 50);
            this.comboBoxPublications.Name = "comboBoxPublications";
            this.comboBoxPublications.Size = new System.Drawing.Size(300, 21);
            this.comboBoxPublications.TabIndex = 0;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(20, 20);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(99, 13);
            this.label1.TabIndex = 1;
            this.label1.Text = "Выберите издание:";
            // 
            // btnGenerateReport1
            // 
            this.btnGenerateReport1.Location = new System.Drawing.Point(20, 90);
            this.btnGenerateReport1.Name = "btnGenerateReport1";
            this.btnGenerateReport1.Size = new System.Drawing.Size(150, 30);
            this.btnGenerateReport1.TabIndex = 2;
            this.btnGenerateReport1.Text = "Сформировать отчет";
            this.btnGenerateReport1.UseVisualStyleBackColor = true;
            this.btnGenerateReport1.Click += new System.EventHandler(this.BtnGenerateReport1_Click);
            // 
            // btnSaveReport1
            // 
            this.btnSaveReport1.Location = new System.Drawing.Point(180, 90);
            this.btnSaveReport1.Name = "btnSaveReport1";
            this.btnSaveReport1.Size = new System.Drawing.Size(150, 30);
            this.btnSaveReport1.TabIndex = 3;
            this.btnSaveReport1.Text = "Сохранить отчет как...";
            this.btnSaveReport1.UseVisualStyleBackColor = true;
            this.btnSaveReport1.Click += new System.EventHandler(this.BtnSaveReport1_Click);
            // 
            // tabPage2
            // 
            this.tabPage2.Controls.Add(this.btnSaveReport2);
            this.tabPage2.Controls.Add(this.btnGenerateReport2);
            this.tabPage2.Controls.Add(this.dateTimePickerTo);
            this.tabPage2.Controls.Add(this.label3);
            this.tabPage2.Controls.Add(this.dateTimePickerFrom);
            this.tabPage2.Controls.Add(this.label2);
            this.tabPage2.Location = new System.Drawing.Point(4, 22);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage2.Size = new System.Drawing.Size(562, 324);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "Поступления изданий";
            this.tabPage2.UseVisualStyleBackColor = true;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(20, 20);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(60, 13);
            this.label2.TabIndex = 0;
            this.label2.Text = "Период с:";
            // 
            // dateTimePickerFrom
            // 
            this.dateTimePickerFrom.Location = new System.Drawing.Point(100, 20);
            this.dateTimePickerFrom.Name = "dateTimePickerFrom";
            this.dateTimePickerFrom.Size = new System.Drawing.Size(150, 20);
            this.dateTimePickerFrom.TabIndex = 1;
            this.dateTimePickerFrom.Value = System.DateTime.Now.AddMonths(-1);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(20, 60);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(23, 13);
            this.label3.TabIndex = 2;
            this.label3.Text = "по:";
            // 
            // dateTimePickerTo
            // 
            this.dateTimePickerTo.Location = new System.Drawing.Point(100, 60);
            this.dateTimePickerTo.Name = "dateTimePickerTo";
            this.dateTimePickerTo.Size = new System.Drawing.Size(150, 20);
            this.dateTimePickerTo.TabIndex = 3;
            this.dateTimePickerTo.Value = System.DateTime.Now;
            // 
            // btnGenerateReport2
            // 
            this.btnGenerateReport2.Location = new System.Drawing.Point(20, 100);
            this.btnGenerateReport2.Name = "btnGenerateReport2";
            this.btnGenerateReport2.Size = new System.Drawing.Size(150, 30);
            this.btnGenerateReport2.TabIndex = 4;
            this.btnGenerateReport2.Text = "Сформировать отчет";
            this.btnGenerateReport2.UseVisualStyleBackColor = true;
            this.btnGenerateReport2.Click += new System.EventHandler(this.BtnGenerateReport2_Click);
            // 
            // btnSaveReport2
            // 
            this.btnSaveReport2.Location = new System.Drawing.Point(180, 100);
            this.btnSaveReport2.Name = "btnSaveReport2";
            this.btnSaveReport2.Size = new System.Drawing.Size(150, 30);
            this.btnSaveReport2.TabIndex = 5;
            this.btnSaveReport2.Text = "Сохранить отчет как...";
            this.btnSaveReport2.UseVisualStyleBackColor = true;
            this.btnSaveReport2.Click += new System.EventHandler(this.BtnSaveReport2_Click);
            // 
            // tabPage3
            // 
            this.tabPage3.Controls.Add(this.btnSaveReport3);
            this.tabPage3.Controls.Add(this.btnGenerateReport3);
            this.tabPage3.Controls.Add(this.checkBoxAllWorkers);
            this.tabPage3.Controls.Add(this.comboBoxPostalWorkers);
            this.tabPage3.Controls.Add(this.label4);
            this.tabPage3.Location = new System.Drawing.Point(4, 22);
            this.tabPage3.Name = "tabPage3";
            this.tabPage3.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage3.Size = new System.Drawing.Size(562, 324);
            this.tabPage3.TabIndex = 2;
            this.tabPage3.Text = "Отчет по почтальонам";
            this.tabPage3.UseVisualStyleBackColor = true;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(20, 20);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(119, 13);
            this.label4.TabIndex = 0;
            this.label4.Text = "Выберите почтальона:";
            // 
            // comboBoxPostalWorkers
            // 
            this.comboBoxPostalWorkers.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxPostalWorkers.FormattingEnabled = true;
            this.comboBoxPostalWorkers.Location = new System.Drawing.Point(20, 50);
            this.comboBoxPostalWorkers.Name = "comboBoxPostalWorkers";
            this.comboBoxPostalWorkers.Size = new System.Drawing.Size(300, 21);
            this.comboBoxPostalWorkers.TabIndex = 1;
            // 
            // checkBoxAllWorkers
            // 
            this.checkBoxAllWorkers.AutoSize = true;
            this.checkBoxAllWorkers.Location = new System.Drawing.Point(330, 52);
            this.checkBoxAllWorkers.Name = "checkBoxAllWorkers";
            this.checkBoxAllWorkers.Size = new System.Drawing.Size(109, 17);
            this.checkBoxAllWorkers.TabIndex = 2;
            this.checkBoxAllWorkers.Text = "Все почтальоны";
            this.checkBoxAllWorkers.UseVisualStyleBackColor = true;
            this.checkBoxAllWorkers.CheckedChanged += new System.EventHandler(this.CheckBoxAllWorkers_CheckedChanged);
            // 
            // btnGenerateReport3
            // 
            this.btnGenerateReport3.Location = new System.Drawing.Point(20, 90);
            this.btnGenerateReport3.Name = "btnGenerateReport3";
            this.btnGenerateReport3.Size = new System.Drawing.Size(150, 30);
            this.btnGenerateReport3.TabIndex = 3;
            this.btnGenerateReport3.Text = "Сформировать отчет";
            this.btnGenerateReport3.UseVisualStyleBackColor = true;
            this.btnGenerateReport3.Click += new System.EventHandler(this.BtnGenerateReport3_Click);
            // 
            // btnSaveReport3
            // 
            this.btnSaveReport3.Location = new System.Drawing.Point(180, 90);
            this.btnSaveReport3.Name = "btnSaveReport3";
            this.btnSaveReport3.Size = new System.Drawing.Size(150, 30);
            this.btnSaveReport3.TabIndex = 4;
            this.btnSaveReport3.Text = "Сохранить отчет как...";
            this.btnSaveReport3.UseVisualStyleBackColor = true;
            this.btnSaveReport3.Click += new System.EventHandler(this.BtnSaveReport3_Click);
            // 
            // tabPage4
            // 
            this.tabPage4.Controls.Add(this.btnSaveReport4);
            this.tabPage4.Controls.Add(this.btnGenerateReport4);
            this.tabPage4.Controls.Add(this.label5);
            this.tabPage4.Location = new System.Drawing.Point(4, 22);
            this.tabPage4.Name = "tabPage4";
            this.tabPage4.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage4.Size = new System.Drawing.Size(562, 324);
            this.tabPage4.TabIndex = 3;
            this.tabPage4.Text = "Активные подписки";
            this.tabPage4.UseVisualStyleBackColor = true;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label5.Location = new System.Drawing.Point(20, 20);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(254, 17);
            this.label5.TabIndex = 0;
            this.label5.Text = "Отчет по всем активным подпискам";
            // 
            // btnGenerateReport4
            // 
            this.btnGenerateReport4.Location = new System.Drawing.Point(20, 60);
            this.btnGenerateReport4.Name = "btnGenerateReport4";
            this.btnGenerateReport4.Size = new System.Drawing.Size(150, 30);
            this.btnGenerateReport4.TabIndex = 1;
            this.btnGenerateReport4.Text = "Сформировать отчет";
            this.btnGenerateReport4.UseVisualStyleBackColor = true;
            this.btnGenerateReport4.Click += new System.EventHandler(this.BtnGenerateReport4_Click);
            // 
            // btnSaveReport4
            // 
            this.btnSaveReport4.Location = new System.Drawing.Point(180, 60);
            this.btnSaveReport4.Name = "btnSaveReport4";
            this.btnSaveReport4.Size = new System.Drawing.Size(150, 30);
            this.btnSaveReport4.TabIndex = 2;
            this.btnSaveReport4.Text = "Сохранить отчет как...";
            this.btnSaveReport4.UseVisualStyleBackColor = true;
            this.btnSaveReport4.Click += new System.EventHandler(this.BtnSaveReport4_Click);
            // 
            // ReportsForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(600, 400);
            this.Controls.Add(this.tabControl1);
            this.Name = "ReportsForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Формирование отчетов (PDF)";
            this.tabControl1.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.tabPage1.PerformLayout();
            this.tabPage2.ResumeLayout(false);
            this.tabPage2.PerformLayout();
            this.tabPage3.ResumeLayout(false);
            this.tabPage3.PerformLayout();
            this.tabPage4.ResumeLayout(false);
            this.tabPage4.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.ComboBox comboBoxPublications;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnGenerateReport1;
        private System.Windows.Forms.Button btnSaveReport1;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.DateTimePicker dateTimePickerFrom;
        private System.Windows.Forms.Button btnSaveReport2;
        private System.Windows.Forms.Button btnGenerateReport2;
        private System.Windows.Forms.DateTimePicker dateTimePickerTo;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TabPage tabPage3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.ComboBox comboBoxPostalWorkers;
        private System.Windows.Forms.CheckBox checkBoxAllWorkers;
        private System.Windows.Forms.Button btnSaveReport3;
        private System.Windows.Forms.Button btnGenerateReport3;
        private System.Windows.Forms.TabPage tabPage4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Button btnSaveReport4;
        private System.Windows.Forms.Button btnGenerateReport4;
    }
}