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
    public class ClientManager
    {
        private DB db;
        private AuditLogger logger;

        public ClientManager()
        {
            db = new DB();
            logger = new AuditLogger();

            ExcelPackage.License.SetNonCommercialPersonal("Алексей");
        }

        public List<Client> GetAllClients()
        {
            List<Client> clients = new List<Client>();

            try
            {
                string query = "SELECT ClientID, LastName, FirstName, MiddleName, Address, Phone FROM Clients ORDER BY LastName, FirstName";

                using (var reader = db.ExecuteReader(query))
                {
                    while (reader.Read())
                    {
                        clients.Add(new Client(
                            Convert.ToInt32(reader["ClientID"]),
                            reader["LastName"].ToString(),
                            reader["FirstName"].ToString(),
                            reader["MiddleName"].ToString(),
                            reader["Address"].ToString(),
                            reader["Phone"].ToString()
                        ));
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке клиентов: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            return clients;
        }

        public bool AddClient(Client client)
        {
            try
            {
                client.Validate();

                string query = @"INSERT INTO Clients (LastName, FirstName, MiddleName, Address, Phone) 
                                VALUES (@LastName, @FirstName, @MiddleName, @Address, @Phone)";

                var parameters = new[]
                {
                    new MySqlParameter("@LastName", client.LastName),
                    new MySqlParameter("@FirstName", client.FirstName),
                    new MySqlParameter("@MiddleName", client.MiddleName),
                    new MySqlParameter("@Address", client.Address),
                    new MySqlParameter("@Phone", client.Phone)
                };

                int result = db.ExecuteNonQuery(query, parameters);

                if (result > 0)
                {
                    // Логируем добавление
                    int newId = GetLastInsertedId();
                    logger.LogInsert("Clients", newId, new
                    {
                        client.LastName,
                        client.FirstName,
                        client.MiddleName,
                        client.Address,
                        client.Phone
                    }, $"Добавлен клиент: {client.LastName} {client.FirstName} {client.MiddleName}");

                    return true;
                }
                return false;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при добавлении клиента: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        public bool UpdateClient(Client client)
        {
            try
            {
                
                Client oldClient = GetClientById(client.Id);
                if (oldClient == null)
                    return false;

                client.Validate();

                string query = @"UPDATE Clients 
                                SET LastName = @LastName, 
                                    FirstName = @FirstName, 
                                    MiddleName = @MiddleName, 
                                    Address = @Address, 
                                    Phone = @Phone 
                                WHERE ClientID = @ClientID";

                var parameters = new[]
                {
                    new MySqlParameter("@LastName", client.LastName),
                    new MySqlParameter("@FirstName", client.FirstName),
                    new MySqlParameter("@MiddleName", client.MiddleName),
                    new MySqlParameter("@Address", client.Address),
                    new MySqlParameter("@Phone", client.Phone),
                    new MySqlParameter("@ClientID", client.Id)
                };

                int result = db.ExecuteNonQuery(query, parameters);

                if (result > 0)
                {
                    
                    logger.LogUpdate("Clients", client.Id, new
                    {
                        oldClient.LastName,
                        oldClient.FirstName,
                        oldClient.MiddleName,
                        oldClient.Address,
                        oldClient.Phone
                    }, new
                    {
                        client.LastName,
                        client.FirstName,
                        client.MiddleName,
                        client.Address,
                        client.Phone
                    }, $"Обновлен клиент: {client.LastName} {client.FirstName}");

                    return true;
                }
                return false;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при обновлении клиента: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        public bool DeleteClient(int clientId)
        {
            try
            {
                
                Client clientToDelete = GetClientById(clientId);
                if (clientToDelete == null)
                    return false;

                string checkQuery = "SELECT COUNT(*) FROM Subscriptions WHERE ClientID = @ClientID";
                var checkParam = new MySqlParameter("@ClientID", clientId);

                var subscriptionCount = Convert.ToInt32(db.ExecuteScalar(checkQuery, checkParam));

                if (subscriptionCount > 0)
                {
                    DialogResult result = MessageBox.Show(
                        $"У клиента есть {subscriptionCount} активных подписок. Удалить клиента и все его подписки?",
                        "Подтверждение удаления",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Warning);

                    if (result == DialogResult.No)
                        return false;

                    string deleteSubscriptionsQuery = "DELETE FROM Subscriptions WHERE ClientID = @ClientID";
                    db.ExecuteNonQuery(deleteSubscriptionsQuery, checkParam);
                }

                string query = "DELETE FROM Clients WHERE ClientID = @ClientID";
                int rowsAffected = db.ExecuteNonQuery(query, checkParam);

                if (rowsAffected > 0)
                {
                    
                    logger.LogDelete("Clients", clientId, new
                    {
                        clientToDelete.LastName,
                        clientToDelete.FirstName,
                        clientToDelete.MiddleName,
                        clientToDelete.Address,
                        clientToDelete.Phone
                    }, $"Удален клиент: {clientToDelete.LastName} {clientToDelete.FirstName}. Удалено подписок: {subscriptionCount}");

                    return true;
                }
                return false;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при удалении клиента: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        private int GetLastInsertedId()
        {
            string query = "SELECT LAST_INSERT_ID()";
            return Convert.ToInt32(db.ExecuteScalar(query));
        }

        private Client GetClientById(int id)
        {
            try
            {
                string query = "SELECT ClientID, LastName, FirstName, MiddleName, Address, Phone FROM Clients WHERE ClientID = @Id";
                var parameter = new MySqlParameter("@Id", id);

                using (var reader = db.ExecuteReader(query, parameter))
                {
                    if (reader.Read())
                    {
                        return new Client(
                            Convert.ToInt32(reader["ClientID"]),
                            reader["LastName"].ToString(),
                            reader["FirstName"].ToString(),
                            reader["MiddleName"].ToString(),
                            reader["Address"].ToString(),
                            reader["Phone"].ToString()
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

        // НОВЫЙ МЕТОД: Проверка существования клиента
        private bool ClientExists(string lastName, string firstName, string middleName, string phone)
        {
            try
            {
                // Проверяем по комбинации ФИО и телефона
                string query = @"SELECT COUNT(*) FROM Clients 
                                WHERE LastName = @LastName 
                                AND FirstName = @FirstName 
                                AND (MiddleName = @MiddleName OR (MiddleName IS NULL AND @MiddleName IS NULL) OR (MiddleName = '' AND @MiddleName = ''))
                                AND Phone = @Phone";

                var parameters = new[]
                {
                    new MySqlParameter("@LastName", lastName),
                    new MySqlParameter("@FirstName", firstName),
                    new MySqlParameter("@MiddleName", string.IsNullOrWhiteSpace(middleName) ? DBNull.Value : (object)middleName),
                    new MySqlParameter("@Phone", phone)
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
                var clients = GetAllClients();
                dataGridView.DataSource = clients;
                ConfigureDataGridView(dataGridView);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке данных: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public bool ExportClientsToExcel(string filePath)
        {
            try
            {
                var clients = GetAllClients();

                using (var package = new ExcelPackage())
                {
                    var worksheet = package.Workbook.Worksheets.Add("Клиенты");

                    // Заголовки столбцов (БЕЗ ID)
                    worksheet.Cells[1, 1].Value = "Фамилия";
                    worksheet.Cells[1, 2].Value = "Имя";
                    worksheet.Cells[1, 3].Value = "Отчество";
                    worksheet.Cells[1, 4].Value = "Адрес";
                    worksheet.Cells[1, 5].Value = "Телефон";

                    // Стиль для заголовков
                    using (var range = worksheet.Cells[1, 1, 1, 5])
                    {
                        range.Style.Font.Bold = true;
                        range.Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                        range.Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.LightBlue);
                        range.Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;
                    }

                    // Данные (БЕЗ ID)
                    int row = 2;
                    foreach (var client in clients)
                    {
                        worksheet.Cells[row, 1].Value = client.LastName;
                        worksheet.Cells[row, 2].Value = client.FirstName;
                        worksheet.Cells[row, 3].Value = client.MiddleName;
                        worksheet.Cells[row, 4].Value = client.Address;
                        worksheet.Cells[row, 5].Value = client.Phone;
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

                    logger.LogAction("Clients", "EXPORT", 0, null, null,
                        $"Экспортировано {clients.Count} клиентов в файл: {Path.GetFileName(filePath)}");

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

        public (bool success, int importedCount, int skippedCount, List<string> errors, List<string> warnings) 
            ImportClientsFromExcel(string filePath)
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
                            // ИЗМЕНЕНО: Теперь читаем с колонки 1, а не с 2 (так как убрали ID)
                            string lastName = worksheet.Cells[row, 1]?.Text?.Trim();
                            string firstName = worksheet.Cells[row, 2]?.Text?.Trim();
                            string middleName = worksheet.Cells[row, 3]?.Text?.Trim();
                            string address = worksheet.Cells[row, 4]?.Text?.Trim();
                            string phone = worksheet.Cells[row, 5]?.Text?.Trim();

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

                            if (string.IsNullOrWhiteSpace(address))
                            {
                                errors.Add($"Строка {row}: Не указан адрес");
                                continue;
                            }

                            // НОВОЕ: Проверка на дубликат
                            if (ClientExists(lastName, firstName, middleName, phone))
                            {
                                warnings.Add($"Строка {row}: Клиент '{lastName} {firstName} {middleName}' уже существует в базе данных. Пропуск.");
                                skippedCount++;
                                continue;
                            }

                            var client = new Client(0, lastName, firstName, middleName, address, phone);

                            try
                            {
                                client.Validate();

                                string query = @"INSERT INTO Clients (LastName, FirstName, MiddleName, Address, Phone) 
                                                VALUES (@LastName, @FirstName, @MiddleName, @Address, @Phone)";

                                var parameters = new[]
                                {
                                    new MySqlParameter("@LastName", client.LastName),
                                    new MySqlParameter("@FirstName", client.FirstName),
                                    new MySqlParameter("@MiddleName", client.MiddleName),
                                    new MySqlParameter("@Address", client.Address),
                                    new MySqlParameter("@Phone", client.Phone)
                                };

                                int result = db.ExecuteNonQuery(query, parameters);

                                if (result > 0)
                                {
                                    importedCount++;
                                    int newId = GetLastInsertedId();
                                    logger.LogInsert("Clients", newId, new
                                    {
                                        client.LastName,
                                        client.FirstName,
                                        client.MiddleName,
                                        client.Address,
                                        client.Phone
                                    }, $"Импортирован клиент из Excel: {client.LastName} {client.FirstName}");
                                }
                            }
                            catch (Exception ex)
                            {
                                errors.Add($"Строка {row}: {ex.Message}");
                            }
                        }
                        catch (Exception ex)
                        {
                            errors.Add($"Строка {row}: Ошибка обработки - {ex.Message}");
                        }
                    }
                }

                logger.LogAction("Clients", "IMPORT", 0, null, null,
                    $"Импорт из Excel завершен. Добавлено: {importedCount}, Пропущено (дубликаты): {skippedCount}");

                return (true, importedCount, skippedCount, errors, warnings);
            }
            catch (Exception ex)
            {
                errors.Add($"Общая ошибка импорта: {ex.Message}");
                return (false, importedCount, skippedCount, errors, warnings);
            }
        }

        public DataTable GetClientsAsDataTable()
        {
            DataTable dt = new DataTable();

            try
            {
                string query = "SELECT ClientID, LastName, FirstName, MiddleName, Address, Phone FROM Clients ORDER BY LastName, FirstName";

                using (var reader = db.ExecuteReader(query))
                {
                    dt.Load(reader);

                    // Переименовываем столбцы для удобства
                    dt.Columns["ClientID"].ColumnName = "ID";
                    dt.Columns["LastName"].ColumnName = "Фамилия";
                    dt.Columns["FirstName"].ColumnName = "Имя";
                    dt.Columns["MiddleName"].ColumnName = "Отчество";
                    dt.Columns["Address"].ColumnName = "Адрес";
                    dt.Columns["Phone"].ColumnName = "Телефон";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при получении данных: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            return dt;
        }

        private void ConfigureDataGridView(DataGridView dataGridView)
        {
            if (dataGridView.Columns.Count > 0)
            {
                if (dataGridView.Columns.Contains("Id"))
                    dataGridView.Columns["Id"].Visible = false;

                if (dataGridView.Columns.Contains("FullName"))
                    dataGridView.Columns["FullName"].Visible = false;

                if (dataGridView.Columns.Contains("LastName"))
                {
                    dataGridView.Columns["LastName"].HeaderText = "Фамилия";
                    dataGridView.Columns["LastName"].DisplayIndex = 0;
                }

                if (dataGridView.Columns.Contains("FirstName"))
                {
                    dataGridView.Columns["FirstName"].HeaderText = "Имя";
                    dataGridView.Columns["FirstName"].DisplayIndex = 1;
                }

                if (dataGridView.Columns.Contains("MiddleName"))
                {
                    dataGridView.Columns["MiddleName"].HeaderText = "Отчество";
                    dataGridView.Columns["MiddleName"].DisplayIndex = 2;
                }

                if (dataGridView.Columns.Contains("Address"))
                {
                    dataGridView.Columns["Address"].HeaderText = "Адрес";
                    dataGridView.Columns["Address"].DisplayIndex = 3;
                }

                if (dataGridView.Columns.Contains("Phone"))
                {
                    dataGridView.Columns["Phone"].HeaderText = "Телефон";
                    dataGridView.Columns["Phone"].DisplayIndex = 4;
                }

                dataGridView.ReadOnly = true;
                dataGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                dataGridView.RowHeadersVisible = false;
            }
        }
    }
}