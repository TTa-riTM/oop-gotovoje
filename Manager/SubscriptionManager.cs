using MySqlConnector;
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace Pstman
{
    public class SubscriptionManager
    {
        private DB db;
        private ClientManager clientManager;
        private PublicationManager publicationManager;
        private PostalWorkerManager postalWorkerManager;
        private AuditLogger logger; 

        public SubscriptionManager()
        {
            db = new DB();
            clientManager = new ClientManager();
            publicationManager = new PublicationManager();
            postalWorkerManager = new PostalWorkerManager();
            logger = new AuditLogger(); 
        }

        public List<Subscription> GetAllSubscriptions()
        {
            List<Subscription> subscriptions = new List<Subscription>();

            try
            {
                string query = @"SELECT s.SubscriptionID, s.ClientID, s.PublicationID, s.WorkerID, 
                                s.StartDate, s.EndDate,
                                c.LastName AS ClientLastName, c.FirstName AS ClientFirstName, 
                                c.MiddleName AS ClientMiddleName,
                                p.Title AS PublicationTitle,
                                pw.LastName AS WorkerLastName, pw.FirstName AS WorkerFirstName,
                                pw.MiddleName AS WorkerMiddleName
                                FROM Subscriptions s
                                LEFT JOIN Clients c ON s.ClientID = c.ClientID
                                LEFT JOIN Publications p ON s.PublicationID = p.PublicationID
                                LEFT JOIN PostalWorkers pw ON s.WorkerID = pw.WorkerID
                                ORDER BY s.StartDate DESC";

                using (var reader = db.ExecuteReader(query))
                {
                    while (reader.Read())
                    {
                        var subscription = new Subscription(
                            Convert.ToInt32(reader["SubscriptionID"]),
                            Convert.ToInt32(reader["ClientID"]),
                            Convert.ToInt32(reader["PublicationID"]),
                            Convert.ToInt32(reader["WorkerID"]),
                            Convert.ToDateTime(reader["StartDate"]),
                            Convert.ToDateTime(reader["EndDate"])
                        )
                        {
                            ClientName = $"{reader["ClientLastName"]} {reader["ClientFirstName"]} {reader["ClientMiddleName"]}",
                            PublicationTitle = reader["PublicationTitle"].ToString(),
                            WorkerName = $"{reader["WorkerLastName"]} {reader["WorkerFirstName"]} {reader["WorkerMiddleName"]}"
                        };

                        subscriptions.Add(subscription);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке подписок: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            return subscriptions;
        }

        public bool AddSubscription(Subscription subscription)
        {
            try
            {
                subscription.Validate();

                // Проверка на пересечение периодов подписок
                string checkQuery = @"SELECT COUNT(*) FROM Subscriptions 
                            WHERE ClientID = @ClientID AND PublicationID = @PublicationID
                            AND NOT (StartDate > @EndDate OR EndDate < @StartDate)";

                var checkParameters = new[]
                {
            new MySqlParameter("@ClientID", subscription.ClientId),
            new MySqlParameter("@PublicationID", subscription.PublicationId),
            new MySqlParameter("@StartDate", subscription.StartDate),
            new MySqlParameter("@EndDate", subscription.EndDate)
        };

                var overlappingCount = Convert.ToInt32(db.ExecuteScalar(checkQuery, checkParameters));

                if (overlappingCount > 0)
                {
                    MessageBox.Show(
                        "У клиента уже есть активная подписка на это издание в указанный период. " +
                        "Пожалуйста, выберите другой период или дождитесь окончания текущей подписки.",
                        "Конфликт подписок",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return false;
                }

                string query = @"INSERT INTO Subscriptions (ClientID, PublicationID, WorkerID, StartDate, EndDate) 
                        VALUES (@ClientID, @PublicationID, @WorkerID, @StartDate, @EndDate)";

                var parameters = new[]
                {
            new MySqlParameter("@ClientID", subscription.ClientId),
            new MySqlParameter("@PublicationID", subscription.PublicationId),
            new MySqlParameter("@WorkerID", subscription.WorkerId),
            new MySqlParameter("@StartDate", subscription.StartDate),
            new MySqlParameter("@EndDate", subscription.EndDate)
        };

                int resultCount = db.ExecuteNonQuery(query, parameters);

                if (resultCount > 0)
                {
                    // Логируем добавление
                    int newId = GetLastInsertedId();
                    logger.LogInsert("Subscriptions", newId, new
                    {
                        ClientID = subscription.ClientId,
                        PublicationID = subscription.PublicationId,
                        WorkerID = subscription.WorkerId,
                        subscription.StartDate,
                        subscription.EndDate
                    }, $"Добавлена подписка для клиента ID: {subscription.ClientId} на издание ID: {subscription.PublicationId}");

                    return true;
                }
                return false;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при добавлении подписки: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }
        public bool UpdateSubscription(Subscription subscription)
        {
            try
            {
                Subscription oldSubscription = GetSubscriptionById(subscription.Id);
                if (oldSubscription == null)
                    return false;

                subscription.Validate();

                // Проверка на пересечение периодов с другими подписками (исключая текущую)
                string checkQuery = @"SELECT COUNT(*) FROM Subscriptions 
                            WHERE ClientID = @ClientID 
                            AND PublicationID = @PublicationID
                            AND SubscriptionID != @SubscriptionID
                            AND NOT (StartDate > @EndDate OR EndDate < @StartDate)";

                var checkParameters = new[]
                {
            new MySqlParameter("@ClientID", subscription.ClientId),
            new MySqlParameter("@PublicationID", subscription.PublicationId),
            new MySqlParameter("@SubscriptionID", subscription.Id),
            new MySqlParameter("@StartDate", subscription.StartDate),
            new MySqlParameter("@EndDate", subscription.EndDate)
        };

                var overlappingCount = Convert.ToInt32(db.ExecuteScalar(checkQuery, checkParameters));

                if (overlappingCount > 0)
                {
                    MessageBox.Show(
                        "У клиента уже есть активная подписка на это издание в указанный период. " +
                        "Пожалуйста, выберите другой период или дождитесь окончания текущей подписки.",
                        "Конфликт подписок",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return false;
                }

                string query = @"UPDATE Subscriptions 
                        SET ClientID = @ClientID, 
                            PublicationID = @PublicationID, 
                            WorkerID = @WorkerID, 
                            StartDate = @StartDate, 
                            EndDate = @EndDate 
                        WHERE SubscriptionID = @SubscriptionID";

                var parameters = new[]
                {
            new MySqlParameter("@ClientID", subscription.ClientId),
            new MySqlParameter("@PublicationID", subscription.PublicationId),
            new MySqlParameter("@WorkerID", subscription.WorkerId),
            new MySqlParameter("@StartDate", subscription.StartDate),
            new MySqlParameter("@EndDate", subscription.EndDate),
            new MySqlParameter("@SubscriptionID", subscription.Id)
        };

                int result = db.ExecuteNonQuery(query, parameters);

                if (result > 0)
                {
                    logger.LogUpdate("Subscriptions", subscription.Id, new
                    {
                        oldSubscription.ClientId,
                        oldSubscription.PublicationId,
                        oldSubscription.WorkerId,
                        oldSubscription.StartDate,
                        oldSubscription.EndDate
                    }, new
                    {
                        subscription.ClientId,
                        subscription.PublicationId,
                        subscription.WorkerId,
                        subscription.StartDate,
                        subscription.EndDate
                    }, $"Обновлена подписка ID: {subscription.Id}");

                    return true;
                }
                return false;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при обновлении подписки: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        public bool DeleteSubscription(int subscriptionId)
        {
            try
            {
                
                Subscription subscriptionToDelete = GetSubscriptionById(subscriptionId);
                if (subscriptionToDelete == null)
                    return false;

                DialogResult result = MessageBox.Show(
                    "Вы уверены, что хотите удалить эту подписку?",
                    "Подтверждение удаления",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (result == DialogResult.No)
                    return false;

                string query = "DELETE FROM Subscriptions WHERE SubscriptionID = @SubscriptionID";
                var parameter = new MySqlParameter("@SubscriptionID", subscriptionId);

                int rowsAffected = db.ExecuteNonQuery(query, parameter);

                if (rowsAffected > 0)
                {
                    
                    logger.LogDelete("Subscriptions", subscriptionId, new
                    {
                        subscriptionToDelete.ClientId,
                        subscriptionToDelete.PublicationId,
                        subscriptionToDelete.WorkerId,
                        subscriptionToDelete.StartDate,
                        subscriptionToDelete.EndDate
                    }, $"Удалена подписка ID: {subscriptionId}");

                    return true;
                }
                return false;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при удалении подписки: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        private int GetLastInsertedId()
        {
            string query = "SELECT LAST_INSERT_ID()";
            return Convert.ToInt32(db.ExecuteScalar(query));
        }

        private Subscription GetSubscriptionById(int id)
        {
            try
            {
                string query = @"SELECT s.SubscriptionID, s.ClientID, s.PublicationID, s.WorkerID, 
                                s.StartDate, s.EndDate,
                                c.LastName AS ClientLastName, c.FirstName AS ClientFirstName, 
                                c.MiddleName AS ClientMiddleName,
                                p.Title AS PublicationTitle,
                                pw.LastName AS WorkerLastName, pw.FirstName AS WorkerFirstName,
                                pw.MiddleName AS WorkerMiddleName
                                FROM Subscriptions s
                                LEFT JOIN Clients c ON s.ClientID = c.ClientID
                                LEFT JOIN Publications p ON s.PublicationID = p.PublicationID
                                LEFT JOIN PostalWorkers pw ON s.WorkerID = pw.WorkerID
                                WHERE s.SubscriptionID = @Id";

                var parameter = new MySqlParameter("@Id", id);

                using (var reader = db.ExecuteReader(query, parameter))
                {
                    if (reader.Read())
                    {
                        return new Subscription(
                            Convert.ToInt32(reader["SubscriptionID"]),
                            Convert.ToInt32(reader["ClientID"]),
                            Convert.ToInt32(reader["PublicationID"]),
                            Convert.ToInt32(reader["WorkerID"]),
                            Convert.ToDateTime(reader["StartDate"]),
                            Convert.ToDateTime(reader["EndDate"])
                        )
                        {
                            ClientName = $"{reader["ClientLastName"]} {reader["ClientFirstName"]} {reader["ClientMiddleName"]}",
                            PublicationTitle = reader["PublicationTitle"].ToString(),
                            WorkerName = $"{reader["WorkerLastName"]} {reader["WorkerFirstName"]} {reader["WorkerMiddleName"]}"
                        };
                    }
                }
                return null;
            }
            catch
            {
                return null;
            }
        }

        
        public void FillSubscriptionsDataGridView(DataGridView dataGridView)
        {
            try
            {
                var subscriptions = GetAllSubscriptions();
                dataGridView.DataSource = subscriptions;
                ConfigureSubscriptionsDataGridView(dataGridView);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке подписок: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ConfigureSubscriptionsDataGridView(DataGridView dataGridView)
        {
            if (dataGridView.Columns.Count > 0)
            {
                if (dataGridView.Columns.Contains("Id"))
                    dataGridView.Columns["Id"].Visible = false;
                if (dataGridView.Columns.Contains("ClientId"))
                    dataGridView.Columns["ClientId"].Visible = false;
                if (dataGridView.Columns.Contains("PublicationId"))
                    dataGridView.Columns["PublicationId"].Visible = false;
                if (dataGridView.Columns.Contains("WorkerId"))
                    dataGridView.Columns["WorkerId"].Visible = false;

                if (dataGridView.Columns.Contains("ClientName"))
                {
                    dataGridView.Columns["ClientName"].HeaderText = "Клиент";
                    dataGridView.Columns["ClientName"].DisplayIndex = 0;
                }

                if (dataGridView.Columns.Contains("PublicationTitle"))
                {
                    dataGridView.Columns["PublicationTitle"].HeaderText = "Издание";
                    dataGridView.Columns["PublicationTitle"].DisplayIndex = 1;
                }

                if (dataGridView.Columns.Contains("WorkerName"))
                {
                    dataGridView.Columns["WorkerName"].HeaderText = "Почтальон";
                    dataGridView.Columns["WorkerName"].DisplayIndex = 2;
                }

                if (dataGridView.Columns.Contains("StartDate"))
                {
                    dataGridView.Columns["StartDate"].HeaderText = "Дата начала";
                    dataGridView.Columns["StartDate"].DisplayIndex = 3;
                    dataGridView.Columns["StartDate"].DefaultCellStyle.Format = "dd.MM.yyyy";
                }

                if (dataGridView.Columns.Contains("EndDate"))
                {
                    dataGridView.Columns["EndDate"].HeaderText = "Дата окончания";
                    dataGridView.Columns["EndDate"].DisplayIndex = 4;
                    dataGridView.Columns["EndDate"].DefaultCellStyle.Format = "dd.MM.yyyy";
                }

                if (dataGridView.Columns.Contains("IsActive"))
                {
                    dataGridView.Columns["IsActive"].HeaderText = "Активна";
                    dataGridView.Columns["IsActive"].DisplayIndex = 5;
                }

                dataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                dataGridView.ReadOnly = true;
                dataGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                dataGridView.RowHeadersVisible = false;

                dataGridView.CellFormatting += (sender, e) =>
                {
                    if (e.ColumnIndex == dataGridView.Columns["IsActive"].Index && e.Value != null)
                    {
                        bool isActive = (bool)e.Value;
                        e.CellStyle.ForeColor = isActive ? System.Drawing.Color.Green : System.Drawing.Color.Red;
                    }
                };
            }
        }

        public void FillClientsDataGridView(DataGridView dataGridView)
        {
            try
            {
                clientManager.FillDataGridView(dataGridView);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке клиентов: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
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

        public void FillPostalWorkersDataGridView(DataGridView dataGridView)
        {
            try
            {
                postalWorkerManager.FillDataGridView(dataGridView);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке почтальонов: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}