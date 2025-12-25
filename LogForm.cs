using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Windows.Forms;

namespace Pstman
{
    public partial class LogForm : Form
    {
        private AuditLogger logger;
        private List<AuditLogEntry> currentLogs;

        public LogForm()
        {
            InitializeComponent();
            logger = new AuditLogger();

            // Устанавливаем даты по умолчанию (последние 7 дней)
            dateTimePickerFrom.Value = DateTime.Now.AddDays(-7);
            dateTimePickerTo.Value = DateTime.Now;
        }

        private void LogForm_Load(object sender, EventArgs e)
        {
            // Загружаем данные при открытии формы
            LoadData();
        }

        private void ConfigureDataGridView()
        {
            // Настраиваем автоматическое определение ширины столбцов
            dataGridViewLogs.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            // Устанавливаем стили для строк
            dataGridViewLogs.RowsDefaultCellStyle.BackColor = Color.White;
            dataGridViewLogs.AlternatingRowsDefaultCellStyle.BackColor = Color.AliceBlue;

            // Настраиваем заголовки столбцов
            if (dataGridViewLogs.Columns.Count > 0)
            {
                // Скрываем не нужные колонки
                foreach (DataGridViewColumn column in dataGridViewLogs.Columns)
                {
                    switch (column.Name)
                    {
                        case "LogID":
                        case "OldValues":
                        case "NewValues":
                            column.Visible = false;
                            break;
                        case "ActionDate":
                            column.HeaderText = "Дата/Время";
                            column.DefaultCellStyle.Format = "dd.MM.yyyy HH:mm:ss";
                            break;
                        case "TableName":
                            column.HeaderText = "Таблица";
                            break;
                        case "ActionType":
                            column.HeaderText = "Действие";
                            break;
                        case "RecordID":
                            column.HeaderText = "ID записи";
                            break;
                        case "UserName":
                            column.HeaderText = "Пользователь";
                            break;
                        case "IPAddress":
                            column.HeaderText = "IP адрес";
                            break;
                        case "Description":
                            column.HeaderText = "Описание";
                            break;
                    }
                }
            }
        }

        private void LoadData()
        {
            try
            {
                Cursor = Cursors.WaitCursor;

                string tableName = comboBoxTableName.SelectedIndex > 0 ?
                    comboBoxTableName.SelectedItem.ToString() : null;

                string actionType = comboBoxActionType.SelectedIndex > 0 ?
                    comboBoxActionType.SelectedItem.ToString() : null;

                // Получаем логи с фильтрами
                currentLogs = logger.GetLogs(
                    dateTimePickerFrom.Value,
                    dateTimePickerTo.Value,
                    tableName,
                    actionType
                );

                // Устанавливаем источник данных
                dataGridViewLogs.DataSource = null;
                dataGridViewLogs.DataSource = currentLogs;

                // Настраиваем DataGridView
                ConfigureDataGridView();

                // Обновляем статус
                UpdateStatusLabel();

                Cursor = Cursors.Default;
            }
            catch (Exception ex)
            {
                Cursor = Cursors.Default;
                MessageBox.Show($"Ошибка при загрузке логов: {ex.Message}",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void UpdateStatusLabel()
        {
            int count = currentLogs?.Count ?? 0;
            string status = $"Найдено записей: {count}";

            // Можно добавить статусную строку или изменить текст формы
            this.Text = $"Журнал изменений системы ({count} записей)";
        }

        private void DataGridViewLogs_SelectionChanged(object sender, EventArgs e)
        {
            if (dataGridViewLogs.SelectedRows.Count > 0)
            {
                var selectedRow = dataGridViewLogs.SelectedRows[0];
                if (selectedRow.DataBoundItem is AuditLogEntry logEntry)
                {
                    DisplayLogDetails(logEntry);
                }
            }
            else
            {
                textBoxDetails.Text = "Выберите запись для просмотра деталей...";
            }
        }

        private void DisplayLogDetails(AuditLogEntry logEntry)
        {
            try
            {
                // Явно устанавливаем моноширинный шрифт
                textBoxDetails.Font = new Font("Consolas", 9.5f);

                // Используем StringBuilder для эффективности
                StringBuilder sb = new StringBuilder();

                // Верхняя граница - используем обычные символы
                sb.AppendLine("================================ ЖУРНАЛ ИЗМЕНЕНИЙ ================================");
                sb.AppendLine();

                // Основная информация с правильным форматированием
                sb.AppendLine($"Дата и время:   {logEntry.ActionDate:dd.MM.yyyy HH:mm:ss}");
                sb.AppendLine($"Таблица:        {logEntry.TableName}");
                sb.AppendLine($"Действие:       {GetActionTypeName(logEntry.ActionType)}");
                sb.AppendLine($"ID записи:      {logEntry.RecordID}");
                sb.AppendLine($"Пользователь:   {logEntry.UserName}");
                sb.AppendLine($"IP адрес:       {logEntry.IPAddress}");

                if (!string.IsNullOrEmpty(logEntry.Description))
                {
                    sb.AppendLine($"Описание:       {logEntry.Description}");
                }

                sb.AppendLine();
                sb.AppendLine("================================================================================");
                sb.AppendLine();

                // Старые значения
                sb.AppendLine("СТАРЫЕ ЗНАЧЕНИЯ:");
                sb.AppendLine("--------------------------------------------------------------------------------");

                if (logEntry.OldValues != null && logEntry.OldValues.Count > 0)
                {
                    DisplayFormattedValues(sb, logEntry.OldValues);
                }
                else
                {
                    sb.AppendLine("Нет данных");
                }

                sb.AppendLine();
                sb.AppendLine("НОВЫЕ ЗНАЧЕНИЯ:");
                sb.AppendLine("--------------------------------------------------------------------------------");

                if (logEntry.NewValues != null && logEntry.NewValues.Count > 0)
                {
                    DisplayFormattedValues(sb, logEntry.NewValues);
                }
                else
                {
                    sb.AppendLine("Нет данных");
                }

                sb.AppendLine();
                sb.AppendLine("================================================================================");

                textBoxDetails.Text = sb.ToString();

                // Настройки TextBox
                textBoxDetails.WordWrap = false; // Отключаем перенос для моноширинного текста
                textBoxDetails.ScrollBars = ScrollBars.Both; // И горизонтальная и вертикальная прокрутка
                textBoxDetails.Multiline = true;

                // Автоматически подбираем размер шрифта под ширину
                AutoSizeFontToFit();
            }
            catch (Exception ex)
            {
                textBoxDetails.Text = $"Ошибка при отображении деталей: {ex.Message}";
            }
        }

        private void DisplayFormattedValues(StringBuilder sb, Dictionary<string, object> values)
        {
            if (values == null || values.Count == 0)
                return;

            // Находим максимальную длину ключа для выравнивания
            int maxKeyLength = values.Keys.Max(k => k?.Length ?? 0);
            int columnWidth = Math.Min(maxKeyLength, 30); // Ограничиваем максимальную ширину

            foreach (var kvp in values.OrderBy(x => x.Key))
            {
                string key = kvp.Key ?? "[БЕЗ ИМЕНИ]";
                string value = FormatValue(kvp.Value);

                // Форматируем с выравниванием
                string formattedLine = $"{key.PadRight(columnWidth)} : {value}";
                sb.AppendLine(formattedLine);
            }
        }

        // Автоматическая подстройка размера шрифта
        private void AutoSizeFontToFit()
        {
            try
            {
                // Получаем длину самой длинной строки
                string[] lines = textBoxDetails.Text.Split('\n');
                int maxLength = lines.Max(line => line.Length);

                
                float charWidth = 7f;
                float availableWidth = textBoxDetails.ClientSize.Width - 20;

                if (maxLength * charWidth > availableWidth)
                {
                    float scaleFactor = availableWidth / (maxLength * charWidth);
                    float newSize = textBoxDetails.Font.Size * scaleFactor;

                    // Ограничиваем минимальный размер шрифта
                    if (newSize > 7)
                    {
                        textBoxDetails.Font = new Font("Consolas", newSize);
                    }
                }
            }
            catch
            {
                // Игнорируем ошибки при автонастройке
            }
        }

        // Также можно добавить обработчик изменения размера окна
        private void Form_Resize(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(textBoxDetails.Text))
            {
                AutoSizeFontToFit();
            }
        }

        private string GetActionTypeName(string actionType)
        {
            switch (actionType)
            {
                case "INSERT":
                    return "Добавление";
                case "UPDATE":
                    return "Изменение";
                case "DELETE":
                    return "Удаление";
                default:
                    return actionType;
            }
        }

        private string FormatValue(object value)
        {
            if (value == null || value is DBNull)
                return "[NULL]";

            if (value is DateTime dateTime)
                return dateTime.ToString("dd.MM.yyyy HH:mm:ss");

            string stringValue = value.ToString();

            if (string.IsNullOrWhiteSpace(stringValue))
                return "[ПУСТО]";

            // Если строка длинная, делаем перенос
            if (stringValue.Length > 50)
            {
                return stringValue.Substring(0, 47) + "...";
            }

            return stringValue;
        }

        private void BtnFilter_Click(object sender, EventArgs e)
        {
            LoadData();
        }

        private void BtnRefresh_Click(object sender, EventArgs e)
        {
            LoadData();
        }

        private void BtnExport_Click(object sender, EventArgs e)
        {
            try
            {
                SaveFileDialog saveDialog = new SaveFileDialog
                {
                    Filter = "CSV файлы (*.csv)|*.csv|Все файлы (*.*)|*.*",
                    FileName = $"Журнал_изменений_{DateTime.Now:yyyyMMdd_HHmm}.csv",
                    Title = "Экспорт журнала изменений",
                    DefaultExt = "csv",
                    AddExtension = true
                };

                if (saveDialog.ShowDialog() == DialogResult.OK)
                {
                    Cursor = Cursors.WaitCursor;

                    string tableName = comboBoxTableName.SelectedIndex > 0 ?
                        comboBoxTableName.SelectedItem.ToString() : null;

                    string actionType = comboBoxActionType.SelectedIndex > 0 ?
                        comboBoxActionType.SelectedItem.ToString() : null;

                    // Экспортируем логи с фильтрами
                    logger.ExportLogsToCsv(saveDialog.FileName,
                        dateTimePickerFrom.Value,
                        dateTimePickerTo.Value,
                        tableName,
                        actionType);

                    Cursor = Cursors.Default;

                    MessageBox.Show($"Журнал изменений успешно экспортирован в файл:\n{saveDialog.FileName}",
                        "Экспорт завершен", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                Cursor = Cursors.Default;
                MessageBox.Show($"Ошибка при экспорте: {ex.Message}",
                    "Ошибка экспорта", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}