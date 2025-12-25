using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Pstman
{
    public partial class ReportsForm : Form
    {
        private ReportGenerator reportGenerator;
        private PublicationManager publicationManager;
        private PostalWorkerManager postalWorkerManager;

        public ReportsForm()
        {
            InitializeComponent();
            reportGenerator = new ReportGenerator();
            publicationManager = new PublicationManager();
            postalWorkerManager = new PostalWorkerManager();

            LoadPublications();
            LoadPostalWorkers();
        }

        private void LoadPublications()
        {
            try
            {
                var publications = publicationManager.GetAllPublications();
                comboBoxPublications.Items.Clear();

                foreach (var publication in publications)
                {
                    comboBoxPublications.Items.Add(new PublicationItem
                    {
                        Id = publication.Id,
                        DisplayText = $"{publication.Title} ({publication.Type})"
                    });
                }

                if (comboBoxPublications.Items.Count > 0)
                    comboBoxPublications.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке изданий: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadPostalWorkers()
        {
            try
            {
                var workers = postalWorkerManager.GetAllPostalWorkers();
                comboBoxPostalWorkers.Items.Clear();

                // Добавляем "Все почтальоны" как первый элемент
                comboBoxPostalWorkers.Items.Add(new PostalWorkerItem
                {
                    Id = 0,
                    DisplayText = "Все почтальоны"
                });

                foreach (var worker in workers)
                {
                    comboBoxPostalWorkers.Items.Add(new PostalWorkerItem
                    {
                        Id = worker.Id,
                        DisplayText = $"{worker.LastName} {worker.FirstName} {worker.MiddleName}"
                    });
                }

                if (comboBoxPostalWorkers.Items.Count > 0)
                    comboBoxPostalWorkers.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке почтальонов: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Вспомогательные классы для ComboBox
        private class PublicationItem
        {
            public int Id { get; set; }
            public string DisplayText { get; set; }
            public override string ToString() => DisplayText;
        }

        private class PostalWorkerItem
        {
            public int Id { get; set; }
            public string DisplayText { get; set; }
            public override string ToString() => DisplayText;
        }

        // Обработчики событий
        private void CheckBoxAllWorkers_CheckedChanged(object sender, EventArgs e)
        {
            comboBoxPostalWorkers.Enabled = !checkBoxAllWorkers.Checked;
            if (checkBoxAllWorkers.Checked)
                comboBoxPostalWorkers.SelectedIndex = 0;
        }

        private string GetSaveFilePath(string defaultFileName)
        {
            SaveFileDialog saveDialog = new SaveFileDialog
            {
                Filter = "PDF files (*.pdf)|*.pdf",
                FileName = defaultFileName,
                Title = "Сохранить отчет как PDF",
                DefaultExt = "pdf"
            };

            if (saveDialog.ShowDialog() == DialogResult.OK)
            {
                return saveDialog.FileName;
            }

            return null;
        }

        // Отчет 1: Клиенты по изданию
        private void BtnGenerateReport1_Click(object sender, EventArgs e)
        {
            if (comboBoxPublications.SelectedItem == null)
            {
                MessageBox.Show("Выберите издание", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            PublicationItem selectedPub = (PublicationItem)comboBoxPublications.SelectedItem;
            string filePath = GetSaveFilePath($"Клиенты_по_изданию_{DateTime.Now:yyyyMMdd}.pdf");

            if (!string.IsNullOrEmpty(filePath))
            {
                reportGenerator.GenerateClientsByPublicationReport(selectedPub.Id, filePath);
            }
        }

        private void BtnSaveReport1_Click(object sender, EventArgs e)
        {
            BtnGenerateReport1_Click(sender, e);
        }

        // Отчет 2: Поступления изданий
        private void BtnGenerateReport2_Click(object sender, EventArgs e)
        {
            if (dateTimePickerFrom.Value > dateTimePickerTo.Value)
            {
                MessageBox.Show("Дата начала не может быть позже даты окончания", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string filePath = GetSaveFilePath($"Поступления_{DateTime.Now:yyyyMMdd}.pdf");

            if (!string.IsNullOrEmpty(filePath))
            {
                reportGenerator.GeneratePublicationsDeliveryReport(
                    dateTimePickerFrom.Value,
                    dateTimePickerTo.Value,
                    filePath);
            }
        }

        private void BtnSaveReport2_Click(object sender, EventArgs e)
        {
            BtnGenerateReport2_Click(sender, e);
        }

        // Отчет 3: Почтальоны
        private void BtnGenerateReport3_Click(object sender, EventArgs e)
        {
            string filePath = GetSaveFilePath($"Почтальоны_{DateTime.Now:yyyyMMdd}.pdf");

            if (!string.IsNullOrEmpty(filePath))
            {
                if (checkBoxAllWorkers.Checked)
                {
                    // Отчет по всем почтальонам
                    reportGenerator.GeneratePostalWorkersReport(null, filePath);
                }
                else
                {
                    // Отчет по конкретному почтальону
                    if (comboBoxPostalWorkers.SelectedItem == null ||
                        comboBoxPostalWorkers.SelectedIndex == 0)
                    {
                        MessageBox.Show("Выберите почтальона", "Ошибка",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    PostalWorkerItem selectedWorker = (PostalWorkerItem)comboBoxPostalWorkers.SelectedItem;
                    if (selectedWorker.Id == 0)
                    {
                        reportGenerator.GeneratePostalWorkersReport(null, filePath);
                    }
                    else
                    {
                        reportGenerator.GeneratePostalWorkersReport(selectedWorker.Id, filePath);
                    }
                }
            }
        }

        private void BtnSaveReport3_Click(object sender, EventArgs e)
        {
            BtnGenerateReport3_Click(sender, e);
        }

        // Отчет 4: Активные подписки
        private void BtnGenerateReport4_Click(object sender, EventArgs e)
        {
            string filePath = GetSaveFilePath($"Активные_подписки_{DateTime.Now:yyyyMMdd}.pdf");

            if (!string.IsNullOrEmpty(filePath))
            {
                reportGenerator.GenerateActiveSubscriptionsReport(filePath);
            }
        }

        private void BtnSaveReport4_Click(object sender, EventArgs e)
        {
            BtnGenerateReport4_Click(sender, e);
        }
    }
}