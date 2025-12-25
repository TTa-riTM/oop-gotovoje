using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace Pstman
{
    public partial class PublicationsForm : Form
    {
        private PublicationManager publicationManager;
        private List<Client> currentPublicationClients;

        private SaveFileDialog saveFileDialog;
        private OpenFileDialog openFileDialog;

        public PublicationsForm()
        {
            InitializeComponent();
            publicationManager = new PublicationManager();
            InitializeFileDialogs();
            LoadPublications();
            SetupCheckedListBox();
        }

        private void InitializeFileDialogs()
        {
            saveFileDialog = new SaveFileDialog
            {
                Filter = "Excel Files (*.xlsx)|*.xlsx|All Files (*.*)|*.*",
                FilterIndex = 1,
                Title = "Экспорт изданий в Excel",
                DefaultExt = "xlsx",
                FileName = $"Издания_{DateTime.Now:yyyy-MM-dd_HH-mm}.xlsx"
            };

            openFileDialog = new OpenFileDialog
            {
                Filter = "Excel Files (*.xlsx)|*.xlsx|All Files (*.*)|*.*",
                FilterIndex = 1,
                Title = "Импорт изданий из Excel",
                Multiselect = false,
                CheckFileExists = true
            };
        }

        private void SetupCheckedListBox()
        {
            checkedListBox1.Items.Clear();
            checkedListBox1.Items.Add("Газета");
            checkedListBox1.Items.Add("Журнал");
        }

        private void LoadPublications()
        {
            publicationManager.FillDataGridView(dataGridView1);
        }

        private void dataGridView1_SelectionChanged(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                DataGridViewRow row = dataGridView1.SelectedRows[0];

                textBox1.Text = row.Cells["Id"]?.Value?.ToString() ?? "";
                textBox2.Text = row.Cells["Title"]?.Value?.ToString() ?? "";
                textBox3.Text = row.Cells["Price"]?.Value?.ToString() ?? "";

                if (row.Cells["InStock"]?.Value != null)
                {
                    textBoxInStock.Text = row.Cells["InStock"].Value.ToString();
                }

                if (row.Cells["Periodicity"]?.Value != null)
                {
                    if (int.TryParse(row.Cells["Periodicity"].Value.ToString(), out int periodicity))
                        numericUpDown1.Value = periodicity;
                }
                else
                {
                    numericUpDown1.Value = 1;
                }

                string publicationType = row.Cells["Type"]?.Value?.ToString() ?? "";
                SetPublicationType(publicationType);
            }
        }

        private Publication GetPublicationFromFields()
        {
            int id = 0;
            if (!string.IsNullOrWhiteSpace(textBox1.Text))
            {
                int.TryParse(textBox1.Text, out id);
            }

            decimal price = 0;
            decimal.TryParse(textBox3.Text, out price);

            int inStock = 0;
            int.TryParse(textBoxInStock.Text, out inStock);

            return new Publication(
                id,
                textBox2.Text.Trim(),
                GetSelectedPublicationType(),
                (int)numericUpDown1.Value,
                price,
                inStock
            );
        }

        private void SetPublicationType(string type)
        {
            for (int i = 0; i < checkedListBox1.Items.Count; i++)
            {
                checkedListBox1.SetItemChecked(i, false);
            }

            if (type == "Газета")
            {
                if (checkedListBox1.Items.Count > 0)
                    checkedListBox1.SetItemChecked(0, true);
            }
            else if (type == "Журнал")
            {
                if (checkedListBox1.Items.Count > 1)
                    checkedListBox1.SetItemChecked(1, true);
            }
        }

        private string GetSelectedPublicationType()
        {
            for (int i = 0; i < checkedListBox1.Items.Count; i++)
            {
                if (checkedListBox1.GetItemChecked(i))
                {
                    return checkedListBox1.Items[i].ToString();
                }
            }
            return "";
        }

        private void ClearFields()
        {
            textBox1.Text = "";
            textBox2.Text = "";
            textBox3.Text = "";
            textBoxInStock.Text = "";
            numericUpDown1.Value = 1;

            for (int i = 0; i < checkedListBox1.Items.Count; i++)
            {
                checkedListBox1.SetItemChecked(i, false);
            }
        }

        private bool ValidateFields()
        {
            if (string.IsNullOrWhiteSpace(textBox2.Text))
            {
                MessageBox.Show("Введите название издания", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBox2.Focus();
                return false;
            }

            if (string.IsNullOrEmpty(GetSelectedPublicationType()))
            {
                MessageBox.Show("Выберите тип издания", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                checkedListBox1.Focus();
                return false;
            }

            if (numericUpDown1.Value <= 0)
            {
                MessageBox.Show("Периодичность должна быть больше 0", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                numericUpDown1.Focus();
                return false;
            }

            if (!decimal.TryParse(textBox3.Text, out decimal price) || price <= 0)
            {
                MessageBox.Show("Введите корректную цену (больше 0)", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBox3.Focus();
                return false;
            }

            if (!int.TryParse(textBoxInStock.Text, out int inStock) || inStock < 0)
            {
                MessageBox.Show("Введите корректное количество (0 или больше)", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBoxInStock.Focus();
                return false;
            }

            return true;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (!ValidateFields())
                return;

            Publication newPublication = GetPublicationFromFields();

            DialogResult result = MessageBox.Show(
                $"Добавить новое издание?\n\nНазвание: {newPublication.Title}\nТип: {newPublication.Type}\n" +
                $"Периодичность: {newPublication.Periodicity} дней\nЦена: {newPublication.Price:C}",
                "Подтверждение добавления",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                if (publicationManager.AddPublication(newPublication))
                {
                    MessageBox.Show("Издание успешно добавлено", "Успех",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadPublications();
                    ClearFields();
                }
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox1.Text))
            {
                MessageBox.Show("Введите ID издания для изменения", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!ValidateFields())
                return;

            Publication publicationToUpdate = GetPublicationFromFields();

            DialogResult result = MessageBox.Show(
                $"Вы уверены, что хотите изменить данные издания?\n\n" +
                $"Название: {publicationToUpdate.Title}\nТип: {publicationToUpdate.Type}\n" +
                $"Периодичность: {publicationToUpdate.Periodicity} дней\nЦена: {publicationToUpdate.Price:C}",
                "Подтверждение изменения",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                if (publicationManager.UpdatePublication(publicationToUpdate))
                {
                    MessageBox.Show("Данные издания успешно обновлены", "Успех",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadPublications();
                }
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox1.Text))
            {
                MessageBox.Show("Введите ID издания для удаления", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(textBox1.Text, out int publicationId))
            {
                MessageBox.Show("ID должен быть числом", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult result = MessageBox.Show(
                "Вы уверены, что хотите удалить это издание?",
                "Подтверждение удаления",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                if (publicationManager.DeletePublication(publicationId))
                {
                    MessageBox.Show("Издание успешно удалено", "Успех",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadPublications();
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

        private void textBoxInStock_KeyPress(object sender, KeyPressEventArgs e)
        {
            char ch = e.KeyChar;

            if (!Char.IsDigit(ch) && ch != 8 && ch != '-' && ch != '+')
            {
                e.Handled = true;
            }

            if ((ch == '-' || ch == '+') && ((TextBox)sender).SelectionStart > 0)
            {
                e.Handled = true;
            }
        }

        private void textBox3_KeyPress(object sender, KeyPressEventArgs e)
        {
            char ch = e.KeyChar;
            if (!Char.IsDigit(ch) && ch != 8)
            {
                e.Handled = true;
            }
        }

        private void PublicationsForm_Load(object sender, EventArgs e)
        {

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

                    if (publicationManager.ExportPublicationsToExcel(filePath))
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
                        "Импорт изданий из Excel файла.\n" +
                        "Формат файла (без столбца ID):\n" +
                        "• Название (обязательно)\n" +
                        "• Тип (обязательно, 'Газета' или 'Журнал')\n" +
                        "• Периодичность (обязательно, целое число > 0)\n" +
                        "• Цена (обязательно, число > 0)\n" +
                        "• Первая строка - заголовки\n" +
                        "• Дубликаты будут автоматически пропущены\n\n" +
                        "Продолжить импорт?",
                        "Подтверждение импорта",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Warning);

                    if (confirmResult != DialogResult.Yes)
                        return;

                    Cursor = Cursors.WaitCursor;

                    var result = publicationManager.ImportPublicationsFromExcel(filePath);

                    Cursor = Cursors.Default;

                    if (result.success)
                    {
                        string message = $"Добавлено изданий: {result.importedCount}";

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
                        else if (result.warnings.Any() || result.skippedCount > 0)
                        {
                            if (result.skippedCount > 0)
                            {
                                message += $"\nПропущено дубликатов: {result.skippedCount}";
                            }

                            MessageBox.Show(message, "Импорт успешен",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        else
                        {
                            MessageBox.Show(message, "Импорт успешен",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }

                        LoadPublications();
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
                    FileName = "Шаблон_импорта_изданий.xlsx",
                    Title = "Сохранить шаблон импорта"
                };

                if (templateDialog.ShowDialog() == DialogResult.OK)
                {
                    using (var package = new OfficeOpenXml.ExcelPackage())
                    {
                        var worksheet = package.Workbook.Worksheets.Add("Издания");

                        worksheet.Cells[1, 1].Value = "Название*";
                        worksheet.Cells[1, 2].Value = "Тип*";
                        worksheet.Cells[1, 3].Value = "Периодичность (дней)*";
                        worksheet.Cells[1, 4].Value = "Цена*";

                        worksheet.Cells[2, 1].Value = "Известия";
                        worksheet.Cells[2, 2].Value = "Газета";
                        worksheet.Cells[2, 3].Value = 7;
                        worksheet.Cells[2, 4].Value = 50.00;

                        worksheet.Cells[3, 1].Value = "National Geographic";
                        worksheet.Cells[3, 2].Value = "Журнал";
                        worksheet.Cells[3, 3].Value = 30;
                        worksheet.Cells[3, 4].Value = 350.00;

                        worksheet.Cells[1, 1].AddComment("Обязательное поле", "Система");
                        worksheet.Cells[1, 2].AddComment("Обязательное поле. Допустимые значения: 'Газета' или 'Журнал'", "Система");
                        worksheet.Cells[1, 3].AddComment("Обязательное поле. Целое число > 0", "Система");
                        worksheet.Cells[1, 4].AddComment("Обязательное поле. Число > 0", "Система");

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
                        worksheet.Cells[7, 1].Value = "2. Допустимые типы изданий: 'Газета' или 'Журнал'";
                        worksheet.Cells[8, 1].Value = "3. Периодичность должна быть целым числом > 0";
                        worksheet.Cells[9, 1].Value = "4. Цена должна быть числом > 0";
                        worksheet.Cells[10, 1].Value = "5. При импорте дубликаты (по названию) будут пропущены";

                        worksheet.Cells.AutoFitColumns();

                        package.SaveAs(new FileInfo(templateDialog.FileName));

                        MessageBox.Show($"Шаблон успешно сохранен:\n{templateDialog.FileName}\n\n" +
                                      "Столбцы шаблона (без ID):\n" +
                                      "1. Название* (обязательно)\n" +
                                      "2. Тип* (обязательно, 'Газета' или 'Журнал')\n" +
                                      "3. Периодичность (дней)* (обязательно, целое число > 0)\n" +
                                      "4. Цена* (обязательно, число > 0)\n\n" +
                                      "При импорте проверяются дубликаты по названию издания.",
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