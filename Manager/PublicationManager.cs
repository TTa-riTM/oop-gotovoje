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
    public class PublicationManager
    {
        private DB db;
        private AuditLogger logger;

        public PublicationManager()
        {
            db = new DB();
            logger = new AuditLogger();

            ExcelPackage.License.SetNonCommercialPersonal("Алексей");
        }

        public List<Publication> GetAllPublications()
        {
            List<Publication> publications = new List<Publication>();

            try
            {
                string query = "SELECT PublicationID, Title, Type, Periodicity, Price, InStock FROM Publications ORDER BY Title";

                using (var reader = db.ExecuteReader(query))
                {
                    while (reader.Read())
                    {
                        publications.Add(new Publication(
                            Convert.ToInt32(reader["PublicationID"]),
                            reader["Title"].ToString(),
                            reader["Type"].ToString(),
                            Convert.ToInt32(reader["Periodicity"]),
                            Convert.ToDecimal(reader["Price"]),
                            Convert.ToInt32(reader["InStock"])
                        ));
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке изданий: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            return publications;
        }

        public bool AddPublication(Publication publication)
        {
            try
            {
                publication.Validate();

                string query = @"INSERT INTO Publications (Title, Type, Periodicity, Price, InStock) 
                            VALUES (@Title, @Type, @Periodicity, @Price, @InStock)";

                var parameters = new[]
                {
                new MySqlParameter("@Title", publication.Title),
                new MySqlParameter("@Type", publication.Type),
                new MySqlParameter("@Periodicity", publication.Periodicity),
                new MySqlParameter("@Price", publication.Price),
                new MySqlParameter("@InStock", publication.InStock)
            };

                int result = db.ExecuteNonQuery(query, parameters);

                if (result > 0)
                {
                    int newId = GetLastInsertedId();
                    logger.LogInsert("Publications", newId, new
                    {
                        publication.Title,
                        publication.Type,
                        publication.Periodicity,
                        publication.Price,
                        publication.InStock
                    }, $"Добавлено издание: {publication.Title} (в наличии: {publication.InStock})");

                    return true;
                }
                return false;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при добавлении издания: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        public bool UpdatePublication(Publication publication)
        {
            try
            {
                Publication oldPublication = GetPublicationById(publication.Id);
                if (oldPublication == null)
                    return false;

                publication.Validate();

                string query = @"UPDATE Publications 
                            SET Title = @Title, 
                                Type = @Type, 
                                Periodicity = @Periodicity, 
                                Price = @Price,
                                InStock = @InStock 
                            WHERE PublicationID = @PublicationID";

                var parameters = new[]
                {
                new MySqlParameter("@Title", publication.Title),
                new MySqlParameter("@Type", publication.Type),
                new MySqlParameter("@Periodicity", publication.Periodicity),
                new MySqlParameter("@Price", publication.Price),
                new MySqlParameter("@InStock", publication.InStock),
                new MySqlParameter("@PublicationID", publication.Id)
            };

                int result = db.ExecuteNonQuery(query, parameters);

                if (result > 0)
                {
                    logger.LogUpdate("Publications", publication.Id, new
                    {
                        oldPublication.Title,
                        oldPublication.Type,
                        oldPublication.Periodicity,
                        oldPublication.Price,
                        oldPublication.InStock
                    }, new
                    {
                        publication.Title,
                        publication.Type,
                        publication.Periodicity,
                        publication.Price,
                        publication.InStock
                    }, $"Обновлено издание: {publication.Title} (количество: {oldPublication.InStock} -> {publication.InStock})");

                    return true;
                }
                return false;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при обновлении издания: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        public bool DeletePublication(int publicationId)
        {
            try
            {
                Publication publicationToDelete = GetPublicationById(publicationId);
                if (publicationToDelete == null)
                    return false;

                string checkQuery = "SELECT COUNT(*) FROM Subscriptions WHERE PublicationID = @PublicationID";
                var checkParam = new MySqlParameter("@PublicationID", publicationId);

                var subscriptionCount = Convert.ToInt32(db.ExecuteScalar(checkQuery, checkParam));

                if (subscriptionCount > 0)
                {
                    DialogResult result = MessageBox.Show(
                        $"На это издание есть {subscriptionCount} активных подписок. Удалить издание и все подписки на него?",
                        "Подтверждение удаления",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Warning);

                    if (result == DialogResult.No)
                        return false;

                    string deleteSubscriptionsQuery = "DELETE FROM Subscriptions WHERE PublicationID = @PublicationID";
                    db.ExecuteNonQuery(deleteSubscriptionsQuery, checkParam);
                }

                string deleteDeliveriesQuery = "DELETE FROM Deliveries WHERE PublicationID = @PublicationID";
                db.ExecuteNonQuery(deleteDeliveriesQuery, checkParam);

                string query = "DELETE FROM Publications WHERE PublicationID = @PublicationID";
                int rowsAffected = db.ExecuteNonQuery(query, checkParam);

                if (rowsAffected > 0)
                {
                    logger.LogDelete("Publications", publicationId, new
                    {
                        publicationToDelete.Title,
                        publicationToDelete.Type,
                        publicationToDelete.Periodicity,
                        publicationToDelete.Price,
                        publicationToDelete.InStock
                    }, $"Удалено издание: {publicationToDelete.Title}. Удалено подписок: {subscriptionCount}");

                    return true;
                }
                return false;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при удалении издания: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        private int GetLastInsertedId()
        {
            string query = "SELECT LAST_INSERT_ID()";
            return Convert.ToInt32(db.ExecuteScalar(query));
        }

        private Publication GetPublicationById(int id)
        {
            try
            {
                string query = "SELECT PublicationID, Title, Type, Periodicity, Price, InStock FROM Publications WHERE PublicationID = @Id";
                var parameter = new MySqlParameter("@Id", id);

                using (var reader = db.ExecuteReader(query, parameter))
                {
                    if (reader.Read())
                    {
                        return new Publication(
                            Convert.ToInt32(reader["PublicationID"]),
                            reader["Title"].ToString(),
                            reader["Type"].ToString(),
                            Convert.ToInt32(reader["Periodicity"]),
                            Convert.ToDecimal(reader["Price"]),
                            Convert.ToInt32(reader["InStock"])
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

        public void FillDataGridView(DataGridView dataGridView)
        {
            try
            {
                var publications = GetAllPublications();
                dataGridView.DataSource = publications;
                ConfigureDataGridView(dataGridView);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке данных: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ConfigureDataGridView(DataGridView dataGridView)
        {
            if (dataGridView.Columns.Count > 0)
            {
                if (dataGridView.Columns.Contains("Id"))
                    dataGridView.Columns["Id"].Visible = false;

                if (dataGridView.Columns.Contains("FullInfo"))
                    dataGridView.Columns["FullInfo"].Visible = false;

                if (dataGridView.Columns.Contains("Title"))
                {
                    dataGridView.Columns["Title"].HeaderText = "Название";
                    dataGridView.Columns["Title"].DisplayIndex = 0;
                }

                if (dataGridView.Columns.Contains("Type"))
                {
                    dataGridView.Columns["Type"].HeaderText = "Тип";
                    dataGridView.Columns["Type"].DisplayIndex = 1;
                }

                if (dataGridView.Columns.Contains("Periodicity"))
                {
                    dataGridView.Columns["Periodicity"].HeaderText = "Периодичность (дней)";
                    dataGridView.Columns["Periodicity"].DisplayIndex = 2;
                }

                if (dataGridView.Columns.Contains("Price"))
                {
                    dataGridView.Columns["Price"].HeaderText = "Цена";
                    dataGridView.Columns["Price"].DisplayIndex = 3;
                    dataGridView.Columns["Price"].DefaultCellStyle.Format = "C2";
                }

                if (dataGridView.Columns.Contains("InStock"))
                {
                    dataGridView.Columns["InStock"].HeaderText = "В наличии";
                    dataGridView.Columns["InStock"].DisplayIndex = 4;
                    dataGridView.Columns["InStock"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                }

                dataGridView.ReadOnly = true;
                dataGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                dataGridView.RowHeadersVisible = false;
            }
        }

        public bool UpdateStockQuantity(int publicationId, int quantityChange)
        {
            try
            {
                string query = @"UPDATE Publications 
                            SET InStock = InStock + @QuantityChange
                            WHERE PublicationID = @PublicationID 
                            AND InStock + @QuantityChange >= 0";

                var parameters = new[]
                {
                new MySqlParameter("@QuantityChange", quantityChange),
                new MySqlParameter("@PublicationID", publicationId)
            };

                int result = db.ExecuteNonQuery(query, parameters);

                if (result > 0)
                {
                    logger.LogAction("Publications", "UPDATE_STOCK", publicationId, null, null,
                        $"Изменено количество издания ID {publicationId} на {quantityChange}");

                    return true;
                }
                return false;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при обновлении количества: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        public DataTable GetDeliveryHistory(int publicationId)
        {
            DataTable dt = new DataTable();

            try
            {
                string query = @"SELECT DeliveryID, OrderDate, Quantity, Status 
                            FROM Deliveries 
                            WHERE PublicationID = @PublicationID 
                            ORDER BY OrderDate DESC";

                var parameter = new MySqlParameter("@PublicationID", publicationId);

                using (var reader = db.ExecuteReader(query, parameter))
                {
                    dt.Load(reader);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке истории поставок: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            return dt;
        }

        public bool AddDelivery(int publicationId, int quantity, string status = "Заказано")
        {
            try
            {
                string query = @"INSERT INTO Deliveries (PublicationID, OrderDate, Quantity, Status) 
                            VALUES (@PublicationID, CURDATE(), @Quantity, @Status)";

                var parameters = new[]
                {
                new MySqlParameter("@PublicationID", publicationId),
                new MySqlParameter("@Quantity", quantity),
                new MySqlParameter("@Status", status)
            };

                int result = db.ExecuteNonQuery(query, parameters);

                if (result > 0)
                {
                    int newDeliveryId = GetLastInsertedId();
                    logger.LogInsert("Deliveries", newDeliveryId, new
                    {
                        PublicationID = publicationId,
                        Quantity = quantity,
                        Status = status
                    }, $"Добавлена новая поставка для издания ID {publicationId}, количество: {quantity}, статус: {status}");

                    return true;
                }
                return false;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при добавлении поставки: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        public bool ExportPublicationsToExcel(string filePath)
        {
            try
            {
                var publications = GetAllPublications();

                using (var package = new ExcelPackage())
                {
                    var worksheet = package.Workbook.Worksheets.Add("Издания");

                    worksheet.Cells[1, 1].Value = "Название";
                    worksheet.Cells[1, 2].Value = "Тип";
                    worksheet.Cells[1, 3].Value = "Периодичность (дней)";
                    worksheet.Cells[1, 4].Value = "Цена";
                    worksheet.Cells[1, 5].Value = "В наличии";

                    using (var range = worksheet.Cells[1, 1, 1, 5])
                    {
                        range.Style.Font.Bold = true;
                        range.Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                        range.Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.LightBlue);
                        range.Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;
                    }

                    int row = 2;
                    foreach (var publication in publications)
                    {
                        worksheet.Cells[row, 1].Value = publication.Title;
                        worksheet.Cells[row, 2].Value = publication.Type;
                        worksheet.Cells[row, 3].Value = publication.Periodicity;
                        worksheet.Cells[row, 4].Value = publication.Price;
                        worksheet.Cells[row, 5].Value = publication.InStock;

                        worksheet.Cells[row, 4].Style.Numberformat.Format = "#,##0.00";
                        row++;
                    }

                    if (worksheet.Dimension != null)
                    {
                        worksheet.Cells[worksheet.Dimension.Address].AutoFitColumns();
                    }

                    FileInfo excelFile = new FileInfo(filePath);
                    package.SaveAs(excelFile);

                    logger.LogAction("Publications", "EXPORT", 0, null, null,
                        $"Экспортировано {publications.Count} изданий в файл: {Path.GetFileName(filePath)}");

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
            ImportPublicationsFromExcel(string filePath)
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

                    int columnCount = worksheet.Dimension?.Columns ?? 0;
                    bool hasStockColumn = columnCount >= 5;

                    for (int row = 2; row <= rowCount; row++)
                    {
                        try
                        {
                            string title = worksheet.Cells[row, 1]?.Text?.Trim();
                            string type = worksheet.Cells[row, 2]?.Text?.Trim();
                            string periodicityText = worksheet.Cells[row, 3]?.Text?.Trim();
                            string priceText = worksheet.Cells[row, 4]?.Text?.Trim();
                            string inStockText = hasStockColumn ? worksheet.Cells[row, 5]?.Text?.Trim() : "0";

                            if (string.IsNullOrWhiteSpace(title))
                            {
                                errors.Add($"Строка {row}: Не указано название издания");
                                continue;
                            }

                            if (string.IsNullOrWhiteSpace(type))
                            {
                                errors.Add($"Строка {row}: Не указан тип издания");
                                continue;
                            }

                            if (!int.TryParse(periodicityText, out int periodicity) || periodicity <= 0)
                            {
                                errors.Add($"Строка {row}: Неверный формат периодичности. Должно быть целое число > 0");
                                continue;
                            }

                            if (!decimal.TryParse(priceText, out decimal price) || price <= 0)
                            {
                                errors.Add($"Строка {row}: Неверный формат цены. Должно быть число > 0");
                                continue;
                            }

                            if (!int.TryParse(inStockText, out int inStock) || inStock < 0)
                            {
                                warnings.Add($"Строка {row}: Неверный формат количества. Установлено значение 0");
                                inStock = 0;
                            }

                            if (type != "Газета" && type != "Журнал")
                            {
                                errors.Add($"Строка {row}: Тип издания должен быть 'Газета' или 'Журнал'");
                                continue;
                            }

                            if (PublicationExists(title))
                            {
                                warnings.Add($"Строка {row}: Издание '{title}' уже существует в базе данных. Пропуск.");
                                skippedCount++;
                                continue;
                            }

                            var publication = new Publication(0, title, type, periodicity, price, inStock);

                            try
                            {
                                publication.Validate();
                            }
                            catch (Exception ex)
                            {
                                errors.Add($"Строка {row}: Ошибка валидации - {ex.Message}");
                                continue;
                            }

                            string query = @"INSERT INTO Publications (Title, Type, Periodicity, Price, InStock) 
                                        VALUES (@Title, @Type, @Periodicity, @Price, @InStock)";

                            var parameters = new[]
                            {
                            new MySqlParameter("@Title", publication.Title),
                            new MySqlParameter("@Type", publication.Type),
                            new MySqlParameter("@Periodicity", publication.Periodicity),
                            new MySqlParameter("@Price", publication.Price),
                            new MySqlParameter("@InStock", publication.InStock)
                        };

                            int result = db.ExecuteNonQuery(query, parameters);

                            if (result > 0)
                            {
                                importedCount++;
                                int newId = GetLastInsertedId();
                                logger.LogInsert("Publications", newId, new
                                {
                                    publication.Title,
                                    publication.Type,
                                    publication.Periodicity,
                                    publication.Price,
                                    publication.InStock
                                }, $"Импортировано издание из Excel: {publication.Title} (в наличии: {publication.InStock})");
                            }
                        }
                        catch (Exception ex)
                        {
                            errors.Add($"Строка {row}: Ошибка обработки - {ex.Message}");
                        }
                    }
                }

                logger.LogAction("Publications", "IMPORT", 0, null, null,
                    $"Импорт из Excel завершен. Добавлено: {importedCount}, Пропущено (дубликаты): {skippedCount}");

                return (true, importedCount, skippedCount, errors, warnings);
            }
            catch (Exception ex)
            {
                errors.Add($"Общая ошибка импорта: {ex.Message}");
                return (false, importedCount, skippedCount, errors, warnings);
            }
        }

        public List<Client> GetClientsByPublication(int publicationId)
        {
            List<Client> clients = new List<Client>();

            try
            {
                string query = @"SELECT c.ClientID, c.LastName, c.FirstName, c.MiddleName, c.Address, c.Phone
                            FROM Clients c
                            INNER JOIN Subscriptions s ON c.ClientID = s.ClientID
                            WHERE s.PublicationID = @PublicationID 
                            AND CURDATE() BETWEEN s.StartDate AND s.EndDate
                            ORDER BY c.LastName, c.FirstName";

                var parameter = new MySqlParameter("@PublicationID", publicationId);

                using (var reader = db.ExecuteReader(query, parameter))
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

        private bool PublicationExists(string title)
        {
            try
            {
                string query = "SELECT COUNT(*) FROM Publications WHERE Title = @Title";
                var parameter = new MySqlParameter("@Title", title);

                int count = Convert.ToInt32(db.ExecuteScalar(query, parameter));
                return count > 0;
            }
            catch
            {
                return false;
            }
        }

        public DataTable GetPublicationsAsDataTable()
        {
            DataTable dt = new DataTable();

            try
            {
                string query = "SELECT PublicationID, Title, Type, Periodicity, Price, InStock FROM Publications ORDER BY Title";

                using (var reader = db.ExecuteReader(query))
                {
                    dt.Load(reader);

                    dt.Columns["PublicationID"].ColumnName = "ID";
                    dt.Columns["Title"].ColumnName = "Название";
                    dt.Columns["Type"].ColumnName = "Тип";
                    dt.Columns["Periodicity"].ColumnName = "Периодичность (дней)";
                    dt.Columns["Price"].ColumnName = "Цена";
                    dt.Columns["InStock"].ColumnName = "В наличии";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при получении данных: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            return dt;
        }
    }
}