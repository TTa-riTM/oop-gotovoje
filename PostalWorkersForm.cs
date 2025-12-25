using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace Pstman
{
    public partial class PostalWorkersForm : Form
    {
        private PostalWorkerManager postalWorkerManager;
        private SaveFileDialog saveFileDialog;
        private OpenFileDialog openFileDialog;

        public PostalWorkersForm()
        {
            InitializeComponent();
            postalWorkerManager = new PostalWorkerManager();
            InitializeFileDialogs();
            LoadPostalWorkers();
        }

        private void InitializeFileDialogs()
        {
            saveFileDialog = new SaveFileDialog
            {
                Filter = "Excel Files (*.xlsx)|*.xlsx|All Files (*.*)|*.*",
                FilterIndex = 1,
                Title = "Экспорт почтальонов в Excel",
                DefaultExt = "xlsx",
                FileName = $"Почтальоны_{DateTime.Now:yyyy-MM-dd_HH-mm}.xlsx"
            };

            openFileDialog = new OpenFileDialog
            {
                Filter = "Excel Files (*.xlsx)|*.xlsx|All Files (*.*)|*.*",
                FilterIndex = 1,
                Title = "Импорт почтальонов из Excel",
                Multiselect = false,
                CheckFileExists = true
            };
        }

        private void LoadPostalWorkers()
        {
            postalWorkerManager.FillDataGridView(dataGridView1);
        }

        private void dataGridView1_SelectionChanged(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                DataGridViewRow row = dataGridView1.SelectedRows[0];

                textBox1.Text = row.Cells["Id"].Value?.ToString() ?? "";
                textBox2.Text = row.Cells["LastName"].Value?.ToString() ?? "";
                textBox3.Text = row.Cells["FirstName"].Value?.ToString() ?? "";
                textBox4.Text = row.Cells["MiddleName"].Value?.ToString() ?? "";

                if (DateTime.TryParse(row.Cells["EmploymentDate"].Value?.ToString(), out DateTime employmentDate))
                {
                    dateTimePicker1.Value = employmentDate;
                }
                else
                {
                    dateTimePicker1.Value = DateTime.Now;
                }
            }
        }

        private void ClearFields()
        {
            textBox1.Text = "";
            textBox2.Text = "";
            textBox3.Text = "";
            textBox4.Text = "";
            dateTimePicker1.Value = DateTime.Now;
        }

        private bool ValidateFieldsForAdd()
        {
            if (string.IsNullOrWhiteSpace(textBox2.Text))
            {
                MessageBox.Show("Введите фамилию", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBox2.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(textBox3.Text))
            {
                MessageBox.Show("Введите имя", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBox3.Focus();
                return false;
            }

            if (dateTimePicker1.Value > DateTime.Now)
            {
                MessageBox.Show("Дата приема не может быть в будущем", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                dateTimePicker1.Focus();
                return false;
            }

            return true;
        }

        private PostalWorker GetPostalWorkerFromFields()
        {
            int id = 0;
            if (!string.IsNullOrWhiteSpace(textBox1.Text))
            {
                int.TryParse(textBox1.Text, out id);
            }

            return new PostalWorker(
                id,
                textBox2.Text.Trim(),
                textBox3.Text.Trim(),
                textBox4.Text.Trim(),
                dateTimePicker1.Value
            );
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (!ValidateFieldsForAdd())
                return;

            PostalWorker newPostalWorker = GetPostalWorkerFromFields();

            DialogResult result = MessageBox.Show(
                $"Добавить нового почтальона?\n\n{newPostalWorker.FullName}\nДата приема: {newPostalWorker.EmploymentDate:dd.MM.yyyy}",
                "Подтверждение добавления",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                if (postalWorkerManager.AddPostalWorker(newPostalWorker))
                {
                    MessageBox.Show("Почтальон успешно добавлен", "Успех",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadPostalWorkers();
                    ClearFields();
                }
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox1.Text))
            {
                MessageBox.Show("Введите ID почтальона для изменения", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!ValidateFieldsForAdd())
                return;

            PostalWorker postalWorkerToUpdate = GetPostalWorkerFromFields();

            DialogResult result = MessageBox.Show(
                $"Вы уверены, что хотите изменить данные почтальона?\n\n{postalWorkerToUpdate.FullName}\nДата приема: {postalWorkerToUpdate.EmploymentDate:dd.MM.yyyy}",
                "Подтверждение изменения",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                if (postalWorkerManager.UpdatePostalWorker(postalWorkerToUpdate))
                {
                    MessageBox.Show("Данные почтальона успешно обновлены", "Успех",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadPostalWorkers();
                }
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox1.Text))
            {
                MessageBox.Show("Введите ID почтальона для удаления", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(textBox1.Text, out int workerId))
            {
                MessageBox.Show("ID должен быть числом", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult result = MessageBox.Show(
                "Вы уверены, что хотите удалить этого почтальона?",
                "Подтверждение удаления",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                if (postalWorkerManager.DeletePostalWorker(workerId))
                {
                    MessageBox.Show("Почтальон успешно удален", "Успех",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadPostalWorkers();
                    ClearFields();
                }
            }
        }

        private void textBox2_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) &&
        !Regex.IsMatch(e.KeyChar.ToString(), @"[а-яА-Яa-zA-Z]"))
            {
                e.Handled = true;
            }
        }

        private void textBox3_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) &&
        !Regex.IsMatch(e.KeyChar.ToString(), @"[а-яА-Яa-zA-Z]"))
            {
                e.Handled = true;
            }
        }

        private void textBox4_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) &&
        !Regex.IsMatch(e.KeyChar.ToString(), @"[а-яА-Яa-zA-Z]"))
            {
                e.Handled = true;
            }
        }

        private void textBox5_TextChanged(object sender, EventArgs e)
        {
            string searchText = textBox5.Text.Trim().ToLower();

            if (string.IsNullOrWhiteSpace(searchText))
            {
                foreach (DataGridViewRow row in dataGridView1.Rows)
                {
                    if (!row.IsNewRow)
                    {
                        row.DefaultCellStyle.BackColor = Color.White;
                        row.DefaultCellStyle.SelectionBackColor = dataGridView1.DefaultCellStyle.SelectionBackColor;
                    }
                }
                return;
            }

            bool found = false;
            Color highlightColor = Color.LightYellow;
            Color selectionColor = Color.Gold;
            Color originalSelectionColor = dataGridView1.DefaultCellStyle.SelectionBackColor;

            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                if (row.IsNewRow) continue;

                bool rowMatches = false;

                foreach (DataGridViewColumn column in dataGridView1.Columns)
                {
                    if (column.Visible && row.Cells[column.Name].Value != null)
                    {
                        string cellValue = row.Cells[column.Name].Value.ToString().ToLower();
                        if (cellValue.Contains(searchText))
                        {
                            rowMatches = true;
                            break;
                        }
                    }
                }

                if (rowMatches)
                {
                    row.DefaultCellStyle.BackColor = highlightColor;
                    row.DefaultCellStyle.SelectionBackColor = selectionColor;

                    if (!found)
                    {
                        dataGridView1.ClearSelection();
                        row.Selected = true;
                        dataGridView1.FirstDisplayedScrollingRowIndex = row.Index;
                        found = true;
                    }
                }
                else
                {
                    row.DefaultCellStyle.BackColor = Color.White;
                    row.DefaultCellStyle.SelectionBackColor = originalSelectionColor;
                }
            }
        }

        private void btnExport_Click(object sender, EventArgs e)
        {
            try
            {
                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    string filePath = saveFileDialog.FileName;

                    if (!Path.GetExtension(filePath).Equals(".xlsx", StringComparison.OrdinalIgnoreCase))
                    {
                        filePath = Path.ChangeExtension(filePath, ".xlsx");
                    }

                    Cursor = Cursors.WaitCursor;

                    if (postalWorkerManager.ExportPostalWorkersToExcel(filePath))
                    {
                        MessageBox.Show($"Данные успешно экспортированы в файл:\n{filePath}",
                            "Экспорт завершен",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);

                        DialogResult openResult = MessageBox.Show(
                            "Открыть экспортированный файл?",
                            "Открыть файл",
                            MessageBoxButtons.YesNo,
                            MessageBoxIcon.Question);

                        if (openResult == DialogResult.Yes)
                        {
                            System.Diagnostics.Process.Start(filePath);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при экспорте: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                Cursor = Cursors.Default;
            }
        }

        private void btnImport_Click(object sender, EventArgs e)
        {
            try
            {
                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    string filePath = openFileDialog.FileName;

                    DialogResult confirmResult = MessageBox.Show(
                        "Импорт почтальонов из Excel файла.\n" +
                        "Формат файла (без столбца ID):\n" +
                        "• Фамилия, Имя, Отчество, Дата приема\n" +
                        "• Первая строка - заголовки\n" +
                        "• Формат даты: dd.MM.yyyy\n" +
                        "• Дубликаты будут автоматически пропущены\n\n" +
                        "Продолжить импорт?",
                        "Подтверждение импорта",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Warning);

                    if (confirmResult != DialogResult.Yes)
                        return;

                    Cursor = Cursors.WaitCursor;

                    var result = postalWorkerManager.ImportPostalWorkersFromExcel(filePath);

                    Cursor = Cursors.Default;

                    if (result.success)
                    {
                        string message = $"Добавлено почтальонов: {result.importedCount}";

                        if (result.errors.Any())
                        {
                            message += $"\n\nОшибки ({result.errors.Count}):\n";
                            message += string.Join("\n", result.errors.Take(5));

                            if (result.errors.Count > 5)
                            {
                                message += $"\n... и еще {result.errors.Count - 5} ошибок";
                            }

                            MessageBox.Show(message, "Импорт с ошибками",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                        else if (result.warnings.Any())
                        {
                            if (result.skippedCount > 0 && result.importedCount > 0)
                            {
                                MessageBox.Show($"{message}\n\nПропущено дубликатов: {result.skippedCount}",
                                    "Импорт успешен",
                                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                            }
                            else if (result.skippedCount > 0 && result.importedCount == 0)
                            {
                                MessageBox.Show($"Все записи уже существуют в базе данных.\nПропущено дубликатов: {result.skippedCount}",
                                    "Импорт завершен",
                                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                            }
                            else
                            {
                                MessageBox.Show(message, "Импорт успешен",
                                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                            }
                        }
                        else
                        {
                            MessageBox.Show(message, "Импорт успешен",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }

                        LoadPostalWorkers();
                    }
                    else
                    {
                        string errorMessage = "Ошибки при импорте:\n" +
                                             string.Join("\n", result.errors.Take(10));

                        MessageBox.Show(errorMessage, "Ошибка импорта",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                Cursor = Cursors.Default;
                MessageBox.Show($"Ошибка при импорте: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnTemplate_Click(object sender, EventArgs e)
        {
            try
            {
                SaveFileDialog templateDialog = new SaveFileDialog
                {
                    Filter = "Excel Files (*.xlsx)|*.xlsx",
                    FileName = "Шаблон_импорта_почтальонов.xlsx",
                    Title = "Сохранить шаблон импорта"
                };

                if (templateDialog.ShowDialog() == DialogResult.OK)
                {
                    using (var package = new OfficeOpenXml.ExcelPackage())
                    {
                        var worksheet = package.Workbook.Worksheets.Add("Почтальоны");

                        worksheet.Cells[1, 1].Value = "Фамилия*";
                        worksheet.Cells[1, 2].Value = "Имя*";
                        worksheet.Cells[1, 3].Value = "Отчество";
                        worksheet.Cells[1, 4].Value = "Дата приема*";

                        worksheet.Cells[2, 1].Value = "Иванов";
                        worksheet.Cells[2, 2].Value = "Иван";
                        worksheet.Cells[2, 3].Value = "Иванович";
                        worksheet.Cells[2, 4].Value = new DateTime(2023, 1, 15);
                        worksheet.Cells[2, 4].Style.Numberformat.Format = "dd.MM.yyyy";

                        worksheet.Cells[3, 1].Value = "Петрова";
                        worksheet.Cells[3, 2].Value = "Мария";
                        worksheet.Cells[3, 3].Value = "";
                        worksheet.Cells[3, 4].Value = new DateTime(2024, 6, 1);
                        worksheet.Cells[3, 4].Style.Numberformat.Format = "dd.MM.yyyy";

                        worksheet.Cells[1, 1].AddComment("Обязательное поле", "Система");
                        worksheet.Cells[1, 2].AddComment("Обязательное поле", "Система");
                        worksheet.Cells[1, 4].AddComment("Обязательное поле. Формат: дд.мм.гггг", "Система");

                        using (var range = worksheet.Cells[1, 1, 1, 4])
                        {
                            range.Style.Font.Bold = true;
                            range.Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                            range.Style.Fill.BackgroundColor.SetColor(Color.LightGreen);
                        }

                        worksheet.Cells[2, 1, 3, 4].Style.Font.Italic = true;
                        worksheet.Cells[2, 1, 3, 4].Style.Font.Color.SetColor(Color.Gray);

                        worksheet.Cells[5, 1].Value = "Примечание:";
                        worksheet.Cells[6, 1].Value = "1. Поля со * - обязательные для заполнения";
                        worksheet.Cells[7, 1].Value = "2. При импорте дубликаты будут пропущены";
                        worksheet.Cells[8, 1].Value = "3. Проверка дубликатов: Фамилия + Имя + Отчество + Дата приема";
                        worksheet.Cells[9, 1].Value = "4. Дата приема не может быть в будущем";

                        worksheet.Cells.AutoFitColumns();

                        package.SaveAs(new FileInfo(templateDialog.FileName));

                        MessageBox.Show($"Шаблон успешно сохранен:\n{templateDialog.FileName}\n\n" +
                                      "Столбцы шаблона (без ID):\n" +
                                      "1. Фамилия* (обязательно)\n" +
                                      "2. Имя* (обязательно)\n" +
                                      "3. Отчество\n" +
                                      "4. Дата приема* (обязательно, формат: дд.мм.гггг)\n\n" +
                                      "При импорте проверяются дубликаты по ФИО и дате приема.",
                                      "Шаблон сохранен",
                                      MessageBoxButtons.OK,
                                      MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при создании шаблона: {ex.Message}",
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

    }
}