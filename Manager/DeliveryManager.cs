using MySqlConnector;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Pstman
{
    public class DeliveryManager
    {
        private DB db;
        private PublicationManager publicationManager;
        private AuditLogger logger;

        public DeliveryManager()
        {
            db = new DB();
            publicationManager = new PublicationManager();
            logger = new AuditLogger();
        }

        public List<Delivery> GetAllDeliveries()
        {
            List<Delivery> deliveries = new List<Delivery>();

            try
            {
                string query = @"SELECT d.DeliveryID, d.PublicationID, d.OrderDate, d.Quantity, d.Status,
                            p.Title AS PublicationTitle, p.Type AS PublicationType
                            FROM Deliveries d
                            LEFT JOIN Publications p ON d.PublicationID = p.PublicationID
                            ORDER BY d.OrderDate DESC";

                using (var reader = db.ExecuteReader(query))
                {
                    while (reader.Read())
                    {
                        deliveries.Add(new Delivery(
                            Convert.ToInt32(reader["DeliveryID"]),
                            Convert.ToInt32(reader["PublicationID"]),
                            reader["PublicationTitle"].ToString(),
                            reader["PublicationType"].ToString(),
                            Convert.ToDateTime(reader["OrderDate"]),
                            Convert.ToInt32(reader["Quantity"]),
                            reader["Status"].ToString()
                        ));
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке поставок/заказов: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            return deliveries;
        }

        public List<Delivery> GetDeliveriesByDateRange(DateTime startDate, DateTime endDate)
        {
            List<Delivery> deliveries = new List<Delivery>();

            try
            {
                string query = @"SELECT d.DeliveryID, d.PublicationID, d.OrderDate, d.Quantity, d.Status,
                            p.Title AS PublicationTitle, p.Type AS PublicationType
                            FROM Deliveries d
                            LEFT JOIN Publications p ON d.PublicationID = p.PublicationID
                            WHERE d.OrderDate BETWEEN @StartDate AND @EndDate
                            ORDER BY d.OrderDate DESC";

                var parameters = new[]
                {
                new MySqlParameter("@StartDate", startDate),
                new MySqlParameter("@EndDate", endDate)
            };

                using (var reader = db.ExecuteReader(query, parameters))
                {
                    while (reader.Read())
                    {
                        deliveries.Add(new Delivery(
                            Convert.ToInt32(reader["DeliveryID"]),
                            Convert.ToInt32(reader["PublicationID"]),
                            reader["PublicationTitle"].ToString(),
                            reader["PublicationType"].ToString(),
                            Convert.ToDateTime(reader["OrderDate"]),
                            Convert.ToInt32(reader["Quantity"]),
                            reader["Status"].ToString()
                        ));
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке поставок: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            return deliveries;
        }

        public bool AddDelivery(Delivery delivery)
        {
            try
            {
                delivery.Validate();

                string query = @"INSERT INTO Deliveries (PublicationID, OrderDate, Quantity, Status) 
                            VALUES (@PublicationID, @OrderDate, @Quantity, @Status)";

                var parameters = new[]
                {
                new MySqlParameter("@PublicationID", delivery.PublicationId),
                new MySqlParameter("@OrderDate", delivery.OrderDate),
                new MySqlParameter("@Quantity", delivery.Quantity),
                new MySqlParameter("@Status", delivery.Status)
            };

                int result = db.ExecuteNonQuery(query, parameters);

                if (result > 0)
                {
                    if (delivery.Status == "Поступило")
                    {
                        publicationManager.UpdateStockQuantity(delivery.PublicationId, delivery.Quantity);
                    }

                    int newId = GetLastInsertedId();
                    logger.LogInsert("Deliveries", newId, new
                    {
                        PublicationID = delivery.PublicationId,
                        delivery.OrderDate,
                        delivery.Quantity,
                        delivery.Status
                    }, $"Добавлена поставка для издания ID: {delivery.PublicationId}, количество: {delivery.Quantity}, статус: {delivery.Status}");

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

        public bool UpdateDelivery(Delivery delivery)
        {
            try
            {
                Delivery oldDelivery = GetDeliveryById(delivery.Id);
                if (oldDelivery == null)
                    return false;

                delivery.Validate();

                string query = @"UPDATE Deliveries 
                            SET PublicationID = @PublicationID, 
                                OrderDate = @OrderDate, 
                                Quantity = @Quantity, 
                                Status = @Status 
                            WHERE DeliveryID = @DeliveryID";

                var parameters = new[]
                {
                new MySqlParameter("@PublicationID", delivery.PublicationId),
                new MySqlParameter("@OrderDate", delivery.OrderDate),
                new MySqlParameter("@Quantity", delivery.Quantity),
                new MySqlParameter("@Status", delivery.Status),
                new MySqlParameter("@DeliveryID", delivery.Id)
            };

                int result = db.ExecuteNonQuery(query, parameters);

                if (result > 0)
                {
                    if (oldDelivery.Status != delivery.Status)
                    {
                        if (oldDelivery.Status == "Поступило" && delivery.Status == "Заказано")
                        {
                            publicationManager.UpdateStockQuantity(delivery.PublicationId, -oldDelivery.Quantity);
                        }
                        else if (oldDelivery.Status == "Заказано" && delivery.Status == "Поступило")
                        {
                            publicationManager.UpdateStockQuantity(delivery.PublicationId, delivery.Quantity);
                        }
                        else if (oldDelivery.Status == "Поступило" && delivery.Status == "Поступило" && oldDelivery.Quantity != delivery.Quantity)
                        {
                            int quantityDifference = delivery.Quantity - oldDelivery.Quantity;
                            publicationManager.UpdateStockQuantity(delivery.PublicationId, quantityDifference);
                        }
                    }

                    logger.LogUpdate("Deliveries", delivery.Id, new
                    {
                        oldDelivery.PublicationId,
                        oldDelivery.OrderDate,
                        oldDelivery.Quantity,
                        oldDelivery.Status
                    }, new
                    {
                        delivery.PublicationId,
                        delivery.OrderDate,
                        delivery.Quantity,
                        delivery.Status
                    }, $"Обновлена поставка ID: {delivery.Id}");

                    return true;
                }
                return false;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при обновлении поставки: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        public bool DeleteDelivery(int deliveryId)
        {
            try
            {
                Delivery deliveryToDelete = GetDeliveryById(deliveryId);
                if (deliveryToDelete == null)
                    return false;

                DialogResult result = MessageBox.Show(
                    "Вы уверены, что хотите удалить эту поставку/заказ?",
                    "Подтверждение удаления",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (result == DialogResult.No)
                    return false;

                if (deliveryToDelete.Status == "Поступило")
                {
                    publicationManager.UpdateStockQuantity(deliveryToDelete.PublicationId, -deliveryToDelete.Quantity);
                }

                string query = "DELETE FROM Deliveries WHERE DeliveryID = @DeliveryID";
                var parameter = new MySqlParameter("@DeliveryID", deliveryId);

                int rowsAffected = db.ExecuteNonQuery(query, parameter);

                if (rowsAffected > 0)
                {
                    logger.LogDelete("Deliveries", deliveryId, new
                    {
                        deliveryToDelete.PublicationId,
                        deliveryToDelete.OrderDate,
                        deliveryToDelete.Quantity,
                        deliveryToDelete.Status
                    }, $"Удалена поставка ID: {deliveryId}");

                    return true;
                }
                return false;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при удалении поставки: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        private int GetLastInsertedId()
        {
            string query = "SELECT LAST_INSERT_ID()";
            return Convert.ToInt32(db.ExecuteScalar(query));
        }

        private Delivery GetDeliveryById(int id)
        {
            try
            {
                string query = @"SELECT d.DeliveryID, d.PublicationID, d.OrderDate, d.Quantity, d.Status,
                            p.Title AS PublicationTitle, p.Type AS PublicationType
                            FROM Deliveries d
                            LEFT JOIN Publications p ON d.PublicationID = p.PublicationID
                            WHERE d.DeliveryID = @Id";

                var parameter = new MySqlParameter("@Id", id);

                using (var reader = db.ExecuteReader(query, parameter))
                {
                    if (reader.Read())
                    {
                        return new Delivery(
                            Convert.ToInt32(reader["DeliveryID"]),
                            Convert.ToInt32(reader["PublicationID"]),
                            reader["PublicationTitle"].ToString(),
                            reader["PublicationType"].ToString(),
                            Convert.ToDateTime(reader["OrderDate"]),
                            Convert.ToInt32(reader["Quantity"]),
                            reader["Status"].ToString()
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

        public void AutoUpdateDeliveredStatus()
        {
            try
            {
                string query = @"UPDATE Deliveries 
                            SET Status = 'Поступило'
                            WHERE Status = 'Заказано'
                              AND DATEDIFF(CURDATE(), OrderDate) >= 7";

                int rowsAffected = db.ExecuteNonQuery(query);

                if (rowsAffected > 0)
                {
                    string updateStockQuery = @"UPDATE Publications p
                                           JOIN (
                                               SELECT PublicationID, SUM(Quantity) as TotalQuantity
                                               FROM Deliveries
                                               WHERE Status = 'Поступило'
                                                 AND DATEDIFF(CURDATE(), OrderDate) >= 7
                                               GROUP BY PublicationID
                                           ) d ON p.PublicationID = d.PublicationID
                                           SET p.InStock = p.InStock + d.TotalQuantity";

                    db.ExecuteNonQuery(updateStockQuery);

                    logger.LogAction("Deliveries", "AUTO_UPDATE_STATUS", 0, null, null,
                        $"Автоматически обновлено {rowsAffected} поставок с 'Заказано' на 'Поступило'");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при автоматическом обновлении статусов: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public void FillDeliveriesDataGridView(DataGridView dataGridView)
        {
            try
            {
                var deliveries = GetAllDeliveries();
                dataGridView.DataSource = deliveries;
                ConfigureDeliveriesDataGridView(dataGridView);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке данных: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ConfigureDeliveriesDataGridView(DataGridView dataGridView)
        {
            if (dataGridView.Columns.Count > 0)
            {
                if (dataGridView.Columns.Contains("Id"))
                    dataGridView.Columns["Id"].Visible = false;
                if (dataGridView.Columns.Contains("PublicationId"))
                    dataGridView.Columns["PublicationId"].Visible = false;
                if (dataGridView.Columns.Contains("FullInfo"))
                    dataGridView.Columns["FullInfo"].Visible = false;

                if (dataGridView.Columns.Contains("PublicationTitle"))
                {
                    dataGridView.Columns["PublicationTitle"].HeaderText = "Издание";
                    dataGridView.Columns["PublicationTitle"].DisplayIndex = 0;
                }

                if (dataGridView.Columns.Contains("PublicationType"))
                {
                    dataGridView.Columns["PublicationType"].HeaderText = "Тип";
                    dataGridView.Columns["PublicationType"].DisplayIndex = 1;
                }

                if (dataGridView.Columns.Contains("OrderDate"))
                {
                    dataGridView.Columns["OrderDate"].HeaderText = "Дата заказа";
                    dataGridView.Columns["OrderDate"].DisplayIndex = 2;
                    dataGridView.Columns["OrderDate"].DefaultCellStyle.Format = "dd.MM.yyyy";
                }

                if (dataGridView.Columns.Contains("Quantity"))
                {
                    dataGridView.Columns["Quantity"].HeaderText = "Количество";
                    dataGridView.Columns["Quantity"].DisplayIndex = 3;
                }

                if (dataGridView.Columns.Contains("Status"))
                {
                    dataGridView.Columns["Status"].HeaderText = "Статус";
                    dataGridView.Columns["Status"].DisplayIndex = 4;
                }

                dataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                dataGridView.ReadOnly = true;
                dataGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                dataGridView.RowHeadersVisible = false;

                dataGridView.CellFormatting += (sender, e) =>
                {
                    if (dataGridView.Columns.Contains("Status") &&
                        e.ColumnIndex == dataGridView.Columns["Status"].Index &&
                        e.Value != null)
                    {
                        string status = e.Value.ToString();
                        if (status == "Поступило")
                            e.CellStyle.ForeColor = System.Drawing.Color.Green;
                        else if (status == "Заказано")
                            e.CellStyle.ForeColor = System.Drawing.Color.Orange;
                    }
                };
            }
        }

        public void FillPublicationsDataGridView(DataGridView dataGridView)
        {
            try
            {
                publicationManager.FillDataGridView(dataGridView);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке изданий: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public List<string> GetDeliveryStatuses()
        {
            return new List<string> { "Заказано", "Поступило" };
        }

        public List<DeliveryReport> GetPublicationsDeliveryReport(DateTime? startDate = null, DateTime? endDate = null)
        {
            List<DeliveryReport> report = new List<DeliveryReport>();

            try
            {
                string query = @"SELECT p.PublicationID, p.Title, p.Type, p.InStock,
                            COUNT(d.DeliveryID) AS DeliveryCount,
                            SUM(CASE WHEN d.Status = 'Поступило' THEN d.Quantity ELSE 0 END) AS TotalDelivered,
                            SUM(CASE WHEN d.Status = 'Заказано' THEN d.Quantity ELSE 0 END) AS TotalOrdered
                            FROM Publications p
                            LEFT JOIN Deliveries d ON p.PublicationID = d.PublicationID";

                List<MySqlParameter> parameters = new List<MySqlParameter>();

                if (startDate.HasValue && endDate.HasValue)
                {
                    query += " WHERE d.OrderDate BETWEEN @StartDate AND @EndDate";
                    parameters.Add(new MySqlParameter("@StartDate", startDate.Value));
                    parameters.Add(new MySqlParameter("@EndDate", endDate.Value));
                }

                query += " GROUP BY p.PublicationID, p.Title, p.Type, p.InStock ORDER BY p.Title";

                using (var reader = db.ExecuteReader(query, parameters.ToArray()))
                {
                    while (reader.Read())
                    {
                        report.Add(new DeliveryReport
                        {
                            PublicationId = Convert.ToInt32(reader["PublicationID"]),
                            Title = reader["Title"].ToString(),
                            Type = reader["Type"].ToString(),
                            InStock = Convert.ToInt32(reader["InStock"]),
                            DeliveryCount = Convert.ToInt32(reader["DeliveryCount"]),
                            TotalDelivered = Convert.ToInt32(reader["TotalDelivered"]),
                            TotalOrdered = Convert.ToInt32(reader["TotalOrdered"])
                        });
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при формировании отчета: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            return report;
        }

        public List<Delivery> GetPendingDeliveries()
        {
            return GetAllDeliveries()
                .Where(d => d.Status == "Заказано")
                .OrderBy(d => d.OrderDate)
                .ToList();
        }

        public List<Delivery> GetRecentDeliveries(int days = 30)
        {
            DateTime startDate = DateTime.Now.AddDays(-days);

            return GetDeliveriesByDateRange(startDate, DateTime.Now)
                .Where(d => d.Status == "Поступило")
                .ToList();
        }
    }

    public class DeliveryReport
    {
        public int PublicationId { get; set; }
        public string Title { get; set; }
        public string Type { get; set; }
        public int InStock { get; set; }
        public int DeliveryCount { get; set; }
        public int TotalDelivered { get; set; }
        public int TotalOrdered { get; set; }
    }
}