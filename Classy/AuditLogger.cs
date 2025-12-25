using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Net;
using MySqlConnector;

namespace Pstman
{
    public class AuditLogger
    {
        private DB db;
        private string currentUser;
        private string ipAddress;

        public AuditLogger()
        {
            db = new DB();
            currentUser = Environment.UserName;
            ipAddress = GetLocalIPAddress();
        }

        public AuditLogger(string userName)
        {
            db = new DB();
            currentUser = userName;
            ipAddress = GetLocalIPAddress();
        }

        private string GetLocalIPAddress()
        {
            try
            {
                string hostName = Dns.GetHostName();
                IPAddress[] addresses = Dns.GetHostAddresses(hostName);
                foreach (IPAddress address in addresses)
                {
                    if (address.AddressFamily == System.Net.Sockets.AddressFamily.InterNetwork)
                    {
                        return address.ToString();
                    }
                }
                return "127.0.0.1";
            }
            catch
            {
                return "Unknown";
            }
        }

        
        public void LogAction(string tableName, string actionType, int recordId,
                            object oldValues = null, object newValues = null,
                            string description = null)
        {
            try
            {
                string oldJson = oldValues != null ? JsonSerializer.Serialize(oldValues) : null;
                string newJson = newValues != null ? JsonSerializer.Serialize(newValues) : null;

                string query = @"
                    INSERT INTO AuditLogs 
                    (TableName, ActionType, RecordID, UserName, OldValues, NewValues, IPAddress, Description)
                    VALUES (@TableName, @ActionType, @RecordID, @UserName, @OldValues, @NewValues, @IPAddress, @Description)";

                var parameters = new[]
                {
                    new MySqlParameter("@TableName", tableName),
                    new MySqlParameter("@ActionType", actionType),
                    new MySqlParameter("@RecordID", recordId),
                    new MySqlParameter("@UserName", currentUser),
                    new MySqlParameter("@OldValues", oldJson ?? (object)DBNull.Value),
                    new MySqlParameter("@NewValues", newJson ?? (object)DBNull.Value),
                    new MySqlParameter("@IPAddress", ipAddress),
                    new MySqlParameter("@Description", description ?? (object)DBNull.Value)
                };

                db.ExecuteNonQuery(query, parameters);
            }
            catch (Exception ex)
            {
                
                System.Diagnostics.Debug.WriteLine($"Ошибка при логировании: {ex.Message}");
                
            }
        }

        
        public void LogInsert(string tableName, int recordId, object newValues, string description = null)
        {
            LogAction(tableName, "INSERT", recordId, null, newValues, description);
        }

        public void LogUpdate(string tableName, int recordId, object oldValues, object newValues, string description = null)
        {
            LogAction(tableName, "UPDATE", recordId, oldValues, newValues, description);
        }

        public void LogDelete(string tableName, int recordId, object oldValues, string description = null)
        {
            LogAction(tableName, "DELETE", recordId, oldValues, null, description);
        }

        
        public List<AuditLogEntry> GetLogs(DateTime? fromDate = null, DateTime? toDate = null,
                                          string tableName = null, string actionType = null)
        {
            var logs = new List<AuditLogEntry>();

            string query = @"
                SELECT LogID, TableName, ActionType, RecordID, UserName, 
                       ActionDate, OldValues, NewValues, IPAddress, Description
                FROM AuditLogs
                WHERE 1=1";

            var parameters = new List<MySqlParameter>();

            if (fromDate.HasValue)
            {
                query += " AND ActionDate >= @FromDate";
                parameters.Add(new MySqlParameter("@FromDate", fromDate.Value));
            }

            if (toDate.HasValue)
            {
                query += " AND ActionDate <= @ToDate";
                parameters.Add(new MySqlParameter("@ToDate", toDate.Value));
            }

            if (!string.IsNullOrEmpty(tableName))
            {
                query += " AND TableName = @TableName";
                parameters.Add(new MySqlParameter("@TableName", tableName));
            }

            if (!string.IsNullOrEmpty(actionType))
            {
                query += " AND ActionType = @ActionType";
                parameters.Add(new MySqlParameter("@ActionType", actionType));
            }

            query += " ORDER BY ActionDate DESC";

            using (var reader = db.ExecuteReader(query, parameters.ToArray()))
            {
                while (reader.Read())
                {
                    var log = new AuditLogEntry
                    {
                        LogID = Convert.ToInt32(reader["LogID"]),
                        TableName = reader["TableName"].ToString(),
                        ActionType = reader["ActionType"].ToString(),
                        RecordID = Convert.ToInt32(reader["RecordID"]),
                        UserName = reader["UserName"].ToString(),
                        ActionDate = Convert.ToDateTime(reader["ActionDate"]),
                        IPAddress = reader["IPAddress"].ToString(),
                        Description = reader["Description"]?.ToString()
                    };

                    
                    string oldJson = reader["OldValues"]?.ToString();
                    string newJson = reader["NewValues"]?.ToString();

                    if (!string.IsNullOrEmpty(oldJson))
                        log.OldValues = JsonSerializer.Deserialize<Dictionary<string, object>>(oldJson);

                    if (!string.IsNullOrEmpty(newJson))
                        log.NewValues = JsonSerializer.Deserialize<Dictionary<string, object>>(newJson);

                    logs.Add(log);
                }
            }

            return logs;
        }

        
        public void ExportLogsToCsv(string filePath, DateTime fromDate, DateTime toDate,
                                  string tableName, string actionType)
        {
            var logs = GetLogs(fromDate, toDate, tableName, actionType);

            using (var writer = new System.IO.StreamWriter(filePath, false, System.Text.Encoding.UTF8))
            {
               
                writer.WriteLine("Дата/Время;Таблица;Действие;ID записи;Пользователь;IP адрес;Описание;Старые значения;Новые значения");

               
                foreach (var log in logs)
                {
                    string oldValues = log.OldValues != null ?
                        JsonSerializer.Serialize(log.OldValues) : "";
                    string newValues = log.NewValues != null ?
                        JsonSerializer.Serialize(log.NewValues) : "";

                    writer.WriteLine(
                        $"{log.ActionDate:dd.MM.yyyy HH:mm:ss};" +
                        $"{log.TableName};" +
                        $"{log.ActionType};" +
                        $"{log.RecordID};" +
                        $"{log.UserName};" +
                        $"{log.IPAddress};" +
                        $"\"{log.Description ?? ""}\";" +
                        $"\"{oldValues.Replace("\"", "\"\"")}\";" +
                        $"\"{newValues.Replace("\"", "\"\"")}\""
                    );
                }
            }
        }
    }

   
    public class AuditLogEntry
    {
        public int LogID { get; set; }
        public string TableName { get; set; }
        public string ActionType { get; set; }
        public int RecordID { get; set; }
        public string UserName { get; set; }
        public DateTime ActionDate { get; set; }
        public Dictionary<string, object> OldValues { get; set; }
        public Dictionary<string, object> NewValues { get; set; }
        public string IPAddress { get; set; }
        public string Description { get; set; }
    }
}