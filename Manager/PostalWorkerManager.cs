using MySqlConnector;
using OfficeOpenXml;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace Pstman
{
    public class PostalWorkerManager
    {
        private DB db;
        private AuditLogger logger;

        public PostalWorkerManager()
        {
            db = new DB();
            logger = new AuditLogger();

            ExcelPackage.License.SetNonCommercialPersonal("Алексей");
        }

        public List<PostalWorker> GetAllPostalWorkers()
        {
            List<PostalWorker> workers = new List<PostalWorker>();

            try
            {
                string query = "SELECT WorkerID, LastName, FirstName, MiddleName, EmploymentDate FROM PostalWorkers ORDER BY LastName, FirstName";

                using (var reader = db.ExecuteReader(query))
                {
                    while (reader.Read())
                    {
                        workers.Add(new PostalWorker(
                            Convert.ToInt32(reader["WorkerID"]),
                            reader["LastName"].ToString(),
                            reader["FirstName"].ToString(),
                            reader["MiddleName"].ToString(),
                            Convert.ToDateTime(reader["EmploymentDate"])
                        ));
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке почтальонов: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            return workers;
        }



        public bool AddPostalWorker(PostalWorker worker)
        {
            try
            {
                string query = @"INSERT INTO PostalWorkers (LastName, FirstName, MiddleName, EmploymentDate) 
                                VALUES (@LastName, @FirstName, @MiddleName, @EmploymentDate)";

                var parameters = new[]
                {
                    new MySqlParameter("@LastName", worker.LastName),
                    new MySqlParameter("@FirstName", worker.FirstName),
                    new MySqlParameter("@MiddleName", worker.MiddleName),
                    new MySqlParameter("@EmploymentDate", worker.EmploymentDate)
                };

                int result = db.ExecuteNonQuery(query, parameters);

                if (result > 0)
                {
                    
                    int newId = GetLastInsertedId();
                    logger.LogInsert("PostalWorkers", newId, new
                    {
                        worker.LastName,
                        worker.FirstName,
                        worker.MiddleName,
                        worker.EmploymentDate
                    }, $"Добавлен почтальон: {worker.LastName} {worker.FirstName}");

                    return true;
                }
                return false;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при добавлении почтальона: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        public bool UpdatePostalWorker(PostalWorker worker)
        {
            try
            {
                
                PostalWorker oldWorker = GetPostalWorkerById(worker.Id);
                if (oldWorker == null)
                    return false;

                string query = @"UPDATE PostalWorkers 
                                SET LastName = @LastName, 
                                    FirstName = @FirstName, 
                                    MiddleName = @MiddleName, 
                                    EmploymentDate = @EmploymentDate 
                                WHERE WorkerID = @WorkerID";

                var parameters = new[]
                {
                    new MySqlParameter("@LastName", worker.LastName),
                    new MySqlParameter("@FirstName", worker.FirstName),
                    new MySqlParameter("@MiddleName", worker.MiddleName),
                    new MySqlParameter("@EmploymentDate", worker.EmploymentDate),
                    new MySqlParameter("@WorkerID", worker.Id)
                };

                int result = db.ExecuteNonQuery(query, parameters);

                if (result > 0)
                {
                   
                    logger.LogUpdate("PostalWorkers", worker.Id, new
                    {
                        oldWorker.LastName,
                        oldWorker.FirstName,
                        oldWorker.MiddleName,
                        oldWorker.EmploymentDate
                    }, new
                    {
                        worker.LastName,
                        worker.FirstName,
                        worker.MiddleName,
                        worker.EmploymentDate
                    }, $"Обновлен почтальон: {worker.LastName} {worker.FirstName}");

                    return true;
                }
                return false;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при обновлении почтальона: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        public bool DeletePostalWorker(int workerId)
        {
            try
            {
                
                PostalWorker workerToDelete = GetPostalWorkerById(workerId);
                if (workerToDelete == null)
                    return false;

                string checkQuery = "SELECT COUNT(*) FROM Subscriptions WHERE WorkerID = @WorkerID";
                var checkParam = new MySqlParameter("@WorkerID", workerId);

                var subscriptionCount = Convert.ToInt32(db.ExecuteScalar(checkQuery, checkParam));

                if (subscriptionCount > 0)
                {
                    DialogResult result = MessageBox.Show(
                        $"У почтальона есть {subscriptionCount} активных подписок. Удалить почтальона и все его подписки?",
                        "Подтверждение удаления",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Warning);

                    if (result == DialogResult.No)
                        return false;

                    string deleteSubscriptionsQuery = "DELETE FROM Subscriptions WHERE WorkerID = @WorkerID";
                    db.ExecuteNonQuery(deleteSubscriptionsQuery, checkParam);
                }

                string query = "DELETE FROM PostalWorkers WHERE WorkerID = @WorkerID";
                int rowsAffected = db.ExecuteNonQuery(query, checkParam);

                if (rowsAffected > 0)
                {
                    
                    logger.LogDelete("PostalWorkers", workerId, new
                    {
                        workerToDelete.LastName,
                        workerToDelete.FirstName,
                        workerToDelete.MiddleName,
                        workerToDelete.EmploymentDate
                    }, $"Удален почтальон: {workerToDelete.LastName} {workerToDelete.FirstName}. Удалено подписок: {subscriptionCount}");

                    return true;
                }
                return false;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при удалении почтальона: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        private int GetLastInsertedId()
        {
            string query = "SELECT LAST_INSERT_ID()";
            return Convert.ToInt32(db.ExecuteScalar(query));
        }

        private PostalWorker GetPostalWorkerById(int id)
        {
            try
            {
                string query = "SELECT WorkerID, LastName, FirstName, MiddleName, EmploymentDate FROM PostalWorkers WHERE WorkerID = @Id";
                var parameter = new MySqlParameter("@Id", id);

                using (var reader = db.ExecuteReader(query, parameter))
                {
                    if (reader.Read())
                    {
                        return new PostalWorker(
                            Convert.ToInt32(reader["WorkerID"]),
                            reader["LastName"].ToString(),
                            reader["FirstName"].ToString(),
                            reader["MiddleName"].ToString(),
                            Convert.ToDateTime(reader["EmploymentDate"])
                        );
                    }
                }
                return null;
            }
            catch
            {
                return null;
            }
        }

        private bool PostalWorkerExists(string lastName, string firstName, string middleName)
        {
            try
            {
                // Проверяем только по ФИО (без даты приема)
                string query = @"SELECT COUNT(*) FROM PostalWorkers 
                        WHERE LastName = @LastName 
                        AND FirstName = @FirstName 
                        AND (MiddleName = @MiddleName OR (MiddleName IS NULL AND @MiddleName IS NULL) OR (MiddleName = '' AND @MiddleName = ''))";

                var parameters = new[]
                {
            new MySqlParameter("@LastName", lastName),
            new MySqlParameter("@FirstName", firstName),
            new MySqlParameter("@MiddleName", string.IsNullOrWhiteSpace(middleName) ? DBNull.Value : (object)middleName)
        };

                int count = Convert.ToInt32(db.ExecuteScalar(query, parameters));
                return count > 0;
            }
            catch
            {
                return false;
            }
        }


        public void FillDataGridView(DataGridView dataGridView)
        {
            try
            {
                var workers = GetAllPostalWorkers();
                dataGridView.DataSource = workers;

                if (dataGridView.Columns.Count > 0)
                {
                    dataGridView.Columns["Id"].HeaderText = "ID";
                    dataGridView.Columns["Id"].Visible = false;
                    dataGridView.Columns["FullName"].Visible = false;

                    dataGridView.Columns["LastName"].HeaderText = "Фамилия";
                    dataGridView.Columns["FirstName"].HeaderText = "Имя";
                    dataGridView.Columns["MiddleName"].HeaderText = "Отчество";
                    dataGridView.Columns["EmploymentDate"].HeaderText = "Дата приема";
                    dataGridView.Columns["ExperienceYears"].HeaderText = "Стаж (лет)";

                    dataGridView.Columns["EmploymentDate"].DefaultCellStyle.Format = "dd.MM.yyyy";

                    SetColumnOrder(dataGridView);

                    dataGridView.RowHeadersVisible = false;
                    dataGridView.ReadOnly = true;
                    dataGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке данных: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // НОВЫЙ МЕТОД: Экспорт почтальонов в Excel
        public bool ExportPostalWorkersToExcel(string filePath)
        {
            try
            {
                var workers = GetAllPostalWorkers();

                using (var package = new ExcelPackage())
                {
                    var worksheet = package.Workbook.Worksheets.Add("Почтальоны");

                    // Заголовки столбцов (БЕЗ ID)
                    worksheet.Cells[1, 1].Value = "Фамилия";
                    worksheet.Cells[1, 2].Value = "Имя";
                    worksheet.Cells[1, 3].Value = "Отчество";
                    worksheet.Cells[1, 4].Value = "Дата приема";

                    // Стиль для заголовков
                    using (var range = worksheet.Cells[1, 1, 1, 4])
                    {
                        range.Style.Font.Bold = true;
                        range.Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                        range.Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.LightBlue);
                        range.Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;
                    }

                    // Данные (БЕЗ ID)
                    int row = 2;
                    foreach (var worker in workers)
                    {
                        worksheet.Cells[row, 1].Value = worker.LastName;
                        worksheet.Cells[row, 2].Value = worker.FirstName;
                        worksheet.Cells[row, 3].Value = worker.MiddleName;
                        worksheet.Cells[row, 4].Value = worker.EmploymentDate;
                        worksheet.Cells[row, 4].Style.Numberformat.Format = "dd.MM.yyyy"; // Формат даты
                        row++;
                    }

                    // Автоматическая ширина столбцов
                    if (worksheet.Dimension != null)
                    {
                        worksheet.Cells[worksheet.Dimension.Address].AutoFitColumns();
                    }

                    // Сохраняем файл
                    FileInfo excelFile = new FileInfo(filePath);
                    package.SaveAs(excelFile);

                    logger.LogAction("PostalWorkers", "EXPORT", 0, null, null,
                        $"Экспортировано {workers.Count} почтальонов в файл: {Path.GetFileName(filePath)}");

                    return true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при экспорте в Excel: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        // НОВЫЙ МЕТОД: Импорт почтальонов из Excel
        public (bool success, int importedCount, int skippedCount, List<string> errors, List<string> warnings)
            ImportPostalWorkersFromExcel(string filePath)
        {
            var errors = new List<string>();
            var warnings = new List<string>();
            int importedCount = 0;
            int skippedCount = 0;

            try
            {
                if (!File.Exists(filePath))
                {
                    errors.Add($"Файл не найден: {filePath}");
                    return (false, 0, 0, errors, warnings);
                }

                using (var package = new ExcelPackage(new FileInfo(filePath)))
                {
                    var worksheet = package.Workbook.Worksheets.FirstOrDefault();
                    if (worksheet == null)
                    {
                        errors.Add("В файле не найдены листы");
                        return (false, 0, 0, errors, warnings);
                    }

                    int rowCount = worksheet.Dimension?.Rows ?? 0;
                    if (rowCount < 2)
                    {
                        errors.Add("Файл не содержит данных для импорта");
                        return (false, 0, 0, errors, warnings);
                    }

                    // Пропускаем заголовок (первая строка)
                    for (int row = 2; row <= rowCount; row++)
                    {
                        try
                        {
                            string lastName = worksheet.Cells[row, 1]?.Text?.Trim();
                            string firstName = worksheet.Cells[row, 2]?.Text?.Trim();
                            string middleName = worksheet.Cells[row, 3]?.Text?.Trim();
                            string dateText = worksheet.Cells[row, 4]?.Text?.Trim();

                            // Проверка обязательных полей
                            if (string.IsNullOrWhiteSpace(lastName))
                            {
                                errors.Add($"Строка {row}: Не указана фамилия");
                                continue;
                            }

                            if (string.IsNullOrWhiteSpace(firstName))
                            {
                                errors.Add($"Строка {row}: Не указано имя");
                                continue;
                            }

                            // Проверка даты
                            if (!DateTime.TryParse(dateText, out DateTime employmentDate))
                            {
                                errors.Add($"Строка {row}: Неверный формат даты. Ожидается: dd.MM.yyyy");
                                continue;
                            }

                            // Проверка, что дата не в будущем
                            if (employmentDate > DateTime.Now)
                            {
                                errors.Add($"Строка {row}: Дата приема не может быть в будущем");
                                continue;
                            }

                            // Проверка на дубликат
                            if (PostalWorkerExists(lastName, firstName, middleName))
                            {
                                warnings.Add($"Строка {row}: Почтальон '{lastName} {firstName} {middleName}' уже существует в базе данных. Пропуск.");
                                skippedCount++;
                                continue;
                            }

                            var worker = new PostalWorker(0, lastName, firstName, middleName, employmentDate);

                            string query = @"INSERT INTO PostalWorkers (LastName, FirstName, MiddleName, EmploymentDate) 
                                            VALUES (@LastName, @FirstName, @MiddleName, @EmploymentDate)";

                            var parameters = new[]
                            {
                                new MySqlParameter("@LastName", worker.LastName),
                                new MySqlParameter("@FirstName", worker.FirstName),
                                new MySqlParameter("@MiddleName", worker.MiddleName),
                                new MySqlParameter("@EmploymentDate", worker.EmploymentDate)
                            };

                            int result = db.ExecuteNonQuery(query, parameters);

                            if (result > 0)
                            {
                                importedCount++;
                                int newId = GetLastInsertedId();
                                logger.LogInsert("PostalWorkers", newId, new
                                {
                                    worker.LastName,
                                    worker.FirstName,
                                    worker.MiddleName,
                                    worker.EmploymentDate
                                }, $"Импортирован почтальон из Excel: {worker.LastName} {worker.FirstName}");
                            }
                        }
                        catch (Exception ex)
                        {
                            errors.Add($"Строка {row}: Ошибка обработки - {ex.Message}");
                        }
                    }
                }

                logger.LogAction("PostalWorkers", "IMPORT", 0, null, null,
                    $"Импорт из Excel завершен. Добавлено: {importedCount}, Пропущено (дубликаты): {skippedCount}");

                return (true, importedCount, skippedCount, errors, warnings);
            }
            catch (Exception ex)
            {
                errors.Add($"Общая ошибка импорта: {ex.Message}");
                return (false, importedCount, skippedCount, errors, warnings);
            }
        }

        // НОВЫЙ МЕТОД: Создание DataTable (для возможного использования)
        public DataTable GetPostalWorkersAsDataTable()
        {
            DataTable dt = new DataTable();

            try
            {
                string query = "SELECT WorkerID, LastName, FirstName, MiddleName, EmploymentDate FROM PostalWorkers ORDER BY LastName, FirstName";

                using (var reader = db.ExecuteReader(query))
                {
                    dt.Load(reader);

                    // Переименовываем столбцы для удобства
                    dt.Columns["WorkerID"].ColumnName = "ID";
                    dt.Columns["LastName"].ColumnName = "Фамилия";
                    dt.Columns["FirstName"].ColumnName = "Имя";
                    dt.Columns["MiddleName"].ColumnName = "Отчество";
                    dt.Columns["EmploymentDate"].ColumnName = "Дата приема";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при получении данных: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            return dt;
        }

        private void SetColumnOrder(DataGridView dataGridView)
        {
            if (dataGridView.Columns.Contains("LastName"))
                dataGridView.Columns["LastName"].DisplayIndex = 0;

            if (dataGridView.Columns.Contains("FirstName"))
                dataGridView.Columns["FirstName"].DisplayIndex = 1;

            if (dataGridView.Columns.Contains("MiddleName"))
                dataGridView.Columns["MiddleName"].DisplayIndex = 2;

            if (dataGridView.Columns.Contains("EmploymentDate"))
                dataGridView.Columns["EmploymentDate"].DisplayIndex = 3;

            if (dataGridView.Columns.Contains("ExperienceYears"))
                dataGridView.Columns["ExperienceYears"].DisplayIndex = 4;
        }

        
    }
}