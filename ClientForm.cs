using System;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace Pstman
{
    public partial class ClientForm : Form
    {
        private ClientManager clientManager;
        private SaveFileDialog saveFileDialog;
        private OpenFileDialog openFileDialog;

        public ClientForm()
        {
            InitializeComponent();
            clientManager = new ClientManager();
            InitializeFileDialogs();
            LoadClients();
        }

        private void InitializeFileDialogs()
        {
            saveFileDialog = new SaveFileDialog
            {
                Filter = "Excel Files (*.xlsx)|*.xlsx|All Files (*.*)|*.*",
                FilterIndex = 1,
                Title = "Экспорт клиентов в Excel",
                DefaultExt = "xlsx",
                FileName = $"Клиенты_{DateTime.Now:yyyy-MM-dd_HH-mm}.xlsx"
            };

            openFileDialog = new OpenFileDialog
            {
                Filter = "Excel Files (*.xlsx)|*.xlsx|All Files (*.*)|*.*",
                FilterIndex = 1,
                Title = "Импорт клиентов из Excel",
                Multiselect = false,
                CheckFileExists = true
            };
        }

        private void LoadClients()
        {
            clientManager.FillDataGridView(dataGridView1);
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
                textBox5.Text = row.Cells["Address"].Value?.ToString() ?? "";
                maskedTextBox1.Text = row.Cells["Phone"].Value?.ToString() ?? "";
            }
        }

        private void ClearFields()
        {
            textBox1.Text = "";
            textBox2.Text = "";
            textBox3.Text = "";
            textBox4.Text = "";
            textBox5.Text = "";
            maskedTextBox1.Text = "";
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

            if (string.IsNullOrWhiteSpace(textBox5.Text))
            {
                MessageBox.Show("Введите адрес", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBox5.Focus();
                return false;
            }

            return true;
        }

        private Client GetClientFromFields()
        {
            int id = 0;
            if (!string.IsNullOrWhiteSpace(textBox1.Text))
            {
                int.TryParse(textBox1.Text, out id);
            }

            return new Client(
                id,
                textBox2.Text.Trim(),
                textBox3.Text.Trim(),
                textBox4.Text.Trim(),
                textBox5.Text.Trim(),
                maskedTextBox1.Text.Trim()
            );
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (!ValidateFieldsForAdd())
                return;

            Client newClient = GetClientFromFields();

            DialogResult result = MessageBox.Show(
                "Добавить нового клиента?",
                "Подтверждение добавления",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                if (clientManager.AddClient(newClient))
                {
                    MessageBox.Show("Клиент успешно добавлен", "Успех",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadClients();
                    ClearFields();
                }
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox1.Text))
            {
                MessageBox.Show("Введите ID клиента для изменения", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!ValidateFieldsForAdd())
                return;

            Client clientToUpdate = GetClientFromFields();

            DialogResult result = MessageBox.Show(
                "Вы уверены, что хотите изменить данные клиента?",
                "Подтверждение изменения",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                if (clientManager.UpdateClient(clientToUpdate))
                {
                    MessageBox.Show("Данные клиента успешно обновлены", "Успех",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadClients();
                }
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            int clientId = Int32.Parse(textBox1.Text);

            DialogResult result = MessageBox.Show(
                "Вы уверены, что хотите удалить этого клиента?",
                "Подтверждение удаления",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                if (clientManager.DeleteClient(clientId))
                {
                    MessageBox.Show("Клиент успешно удален", "Успех",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadClients();
                    ClearFields();
                }
            }
        }

        private void ClientForm_Load(object sender, EventArgs e)
        {

        }

        private void textBox5_TextChanged(object sender, EventArgs e)
        {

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

        private void textBox6_TextChanged(object sender, EventArgs e)
        {
            string searchText = textBox6.Text.Trim().ToLower();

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

                    if (clientManager.ExportClientsToExcel(filePath))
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
                        "Импорт клиентов из Excel файла.\n" +
                        "Формат файла (без столбца ID):\n" +
                        "• Фамилия, Имя, Отчество, Адрес, Телефон\n" +
                        "• Первая строка - заголовки\n" +
                        "• Дубликаты будут автоматически пропущены\n\n" +
                        "Продолжить импорт?",
                        "Подтверждение импорта",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Warning);

                    if (confirmResult != DialogResult.Yes)
                        return;

                    Cursor = Cursors.WaitCursor;
                    var result = clientManager.ImportClientsFromExcel(filePath);
                    Cursor = Cursors.Default;

                    if (result.success)
                    {
                        string message = $"Добавлено клиентов: {result.importedCount}";

                        if (result.errors.Any())
                        {
                            message += $"\n\nОшибки ({result.errors.Count}):\n";
                            message += string.Join("\n", result.errors.Take(5));

                            MessageBox.Show(message, "Импорт с ошибками",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                        else if (result.skippedCount > 0)
                        {
                            MessageBox.Show($"{message}\n\nПропущено дубликатов: {result.skippedCount}",
                                "Импорт успешен",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        else
                        {
                            MessageBox.Show(message, "Импорт успешен",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }

                        LoadClients();
                    }
                    else
                    {
                        MessageBox.Show($"Ошибки при импорте:\n{string.Join("\n", result.errors.Take(10))}",
                            "Ошибка импорта",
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
                    FileName = "Шаблон_импорта_клиентов.xlsx",
                    Title = "Сохранить шаблон импорта"
                };

                if (templateDialog.ShowDialog() == DialogResult.OK)
                {
                    using (var package = new OfficeOpenXml.ExcelPackage())
                    {
                        var worksheet = package.Workbook.Worksheets.Add("Клиенты");

                        worksheet.Cells[1, 1].Value = "ID";
                        worksheet.Cells[1, 2].Value = "Фамилия*";
                        worksheet.Cells[1, 3].Value = "Имя*";
                        worksheet.Cells[1, 4].Value = "Отчество";
                        worksheet.Cells[1, 5].Value = "Адрес*";
                        worksheet.Cells[1, 6].Value = "Телефон";

                        worksheet.Cells[2, 1].Value = "(авто)";
                        worksheet.Cells[2, 2].Value = "Иванов";
                        worksheet.Cells[2, 3].Value = "Иван";
                        worksheet.Cells[2, 4].Value = "Иванович";
                        worksheet.Cells[2, 5].Value = "г. Москва, ул. Примерная, д. 1";
                        worksheet.Cells[2, 6].Value = "+7 (999) 123-45-67";

                        worksheet.Cells[1, 2].AddComment("Обязательное поле", "Система");
                        worksheet.Cells[1, 3].AddComment("Обязательное поле", "Система");
                        worksheet.Cells[1, 5].AddComment("Обязательное поле", "Система");

                        using (var range = worksheet.Cells[1, 1, 1, 6])
                        {
                            range.Style.Font.Bold = true;
                            range.Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                            range.Style.Fill.BackgroundColor.SetColor(Color.LightGreen);
                        }

                        worksheet.Cells[2, 2, 2, 6].Style.Font.Italic = true;
                        worksheet.Cells[2, 2, 2, 6].Style.Font.Color.SetColor(Color.Gray);

                        worksheet.Cells.AutoFitColumns();

                        package.SaveAs(new FileInfo(templateDialog.FileName));

                        MessageBox.Show($"Шаблон успешно сохранен:\n{templateDialog.FileName}\n\n" +
                                      "Заполните данные начиная со второй строки.\n" +
                                      "Поля со * - обязательные для заполнения.",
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