namespace Pstman
{
    partial class MainForm
    {
        /// <summary>
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором форм Windows

        /// <summary>
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            this.panel1 = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.ClientButton = new System.Windows.Forms.Button();
            this.PostalWorkersButton = new System.Windows.Forms.Button();
            this.PublicationsButton = new System.Windows.Forms.Button();
            this.DeliveriesButton = new System.Windows.Forms.Button();
            this.SubscriptionsButton = new System.Windows.Forms.Button();
            this.button6 = new System.Windows.Forms.Button();
            this.button7 = new System.Windows.Forms.Button();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.panel1.Controls.Add(this.label1);
            this.panel1.Location = new System.Drawing.Point(-3, -4);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(952, 137);
            this.panel1.TabIndex = 0;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Perpetua", 36F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.label1.Location = new System.Drawing.Point(389, 32);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(178, 69);
            this.label1.TabIndex = 0;
            this.label1.Text = "Почта";
            // 
            // ClientButton
            // 
            this.ClientButton.Location = new System.Drawing.Point(12, 388);
            this.ClientButton.Name = "ClientButton";
            this.ClientButton.Size = new System.Drawing.Size(180, 50);
            this.ClientButton.TabIndex = 1;
            this.ClientButton.Text = "Клиенты";
            this.ClientButton.UseVisualStyleBackColor = true;
            this.ClientButton.Click += new System.EventHandler(this.ClientButton_Click);
            // 
            // PostalWorkersButton
            // 
            this.PostalWorkersButton.Location = new System.Drawing.Point(198, 388);
            this.PostalWorkersButton.Name = "PostalWorkersButton";
            this.PostalWorkersButton.Size = new System.Drawing.Size(180, 50);
            this.PostalWorkersButton.TabIndex = 2;
            this.PostalWorkersButton.Text = "Почтальоны";
            this.PostalWorkersButton.UseVisualStyleBackColor = true;
            this.PostalWorkersButton.Click += new System.EventHandler(this.PostalWorkersButton_Click);
            // 
            // PublicationsButton
            // 
            this.PublicationsButton.Location = new System.Drawing.Point(384, 388);
            this.PublicationsButton.Name = "PublicationsButton";
            this.PublicationsButton.Size = new System.Drawing.Size(180, 50);
            this.PublicationsButton.TabIndex = 3;
            this.PublicationsButton.Text = "Номенклатура";
            this.PublicationsButton.UseVisualStyleBackColor = true;
            this.PublicationsButton.Click += new System.EventHandler(this.PublicationsButton_Click);
            // 
            // DeliveriesButton
            // 
            this.DeliveriesButton.Location = new System.Drawing.Point(570, 388);
            this.DeliveriesButton.Name = "DeliveriesButton";
            this.DeliveriesButton.Size = new System.Drawing.Size(180, 50);
            this.DeliveriesButton.TabIndex = 4;
            this.DeliveriesButton.Text = "Поступления";
            this.DeliveriesButton.UseVisualStyleBackColor = true;
            this.DeliveriesButton.Click += new System.EventHandler(this.DeliveriesButton_Click);
            // 
            // SubscriptionsButton
            // 
            this.SubscriptionsButton.Location = new System.Drawing.Point(756, 388);
            this.SubscriptionsButton.Name = "SubscriptionsButton";
            this.SubscriptionsButton.Size = new System.Drawing.Size(180, 50);
            this.SubscriptionsButton.TabIndex = 5;
            this.SubscriptionsButton.Text = "Подписки";
            this.SubscriptionsButton.UseVisualStyleBackColor = true;
            this.SubscriptionsButton.Click += new System.EventHandler(this.SubscriptionsButton_Click);
            // 
            // button6
            // 
            this.button6.Location = new System.Drawing.Point(12, 139);
            this.button6.Name = "button6";
            this.button6.Size = new System.Drawing.Size(180, 50);
            this.button6.TabIndex = 6;
            this.button6.Text = "Отчёт";
            this.button6.UseVisualStyleBackColor = true;
            this.button6.Click += new System.EventHandler(this.button6_Click);
            // 
            // button7
            // 
            this.button7.Location = new System.Drawing.Point(757, 139);
            this.button7.Name = "button7";
            this.button7.Size = new System.Drawing.Size(180, 50);
            this.button7.TabIndex = 7;
            this.button7.Text = "Просмотр логов";
            this.button7.UseVisualStyleBackColor = true;
            this.button7.Click += new System.EventHandler(this.button7_Click);
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(949, 450);
            this.Controls.Add(this.button7);
            this.Controls.Add(this.button6);
            this.Controls.Add(this.SubscriptionsButton);
            this.Controls.Add(this.DeliveriesButton);
            this.Controls.Add(this.PublicationsButton);
            this.Controls.Add(this.PostalWorkersButton);
            this.Controls.Add(this.ClientButton);
            this.Controls.Add(this.panel1);
            this.Name = "MainForm";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.MainForm_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button ClientButton;
        private System.Windows.Forms.Button PostalWorkersButton;
        private System.Windows.Forms.Button PublicationsButton;
        private System.Windows.Forms.Button DeliveriesButton;
        private System.Windows.Forms.Button SubscriptionsButton;
        private System.Windows.Forms.Button button6;
        private System.Windows.Forms.Button button7;
    }
}

