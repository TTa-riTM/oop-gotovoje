// DB.cs
using MySqlConnector;
using System;

namespace Pstman
{
    public class DB : IDisposable
    {
        private string connectionString;
        private MySqlConnection connection;

        public DB()
        {
            connectionString = "Server=localhost;Database=postman;Uid=root;Pwd=root;";
            connection = new MySqlConnection(connectionString);
        }

        public bool TestConnection()
        {   
            try
            {
                connection.Open();
                connection.Close();
                return true;
            }
            catch (MySqlException ex)
            {
                return false;
            }
        }

        public int ExecuteNonQuery(string query, params MySqlParameter[] parameters)
        {
            try
            {
                connection.Open();
                using (MySqlCommand command = new MySqlCommand(query, connection))
                {
                    if (parameters != null)
                        command.Parameters.AddRange(parameters);
                    return command.ExecuteNonQuery();
                }
            }
            catch (MySqlException ex)
            {
                throw new Exception($"Ошибка выполнения запроса: {ex.Message}");
            }
            finally
            {
                if (connection.State == System.Data.ConnectionState.Open)
                    connection.Close();
            }
        }

        public MySqlDataReader ExecuteReader(string query, params MySqlParameter[] parameters)
        {
            try
            {
                if (connection.State != System.Data.ConnectionState.Open)
                    connection.Open();

                MySqlCommand command = new MySqlCommand(query, connection);
                if (parameters != null)
                    command.Parameters.AddRange(parameters);

                return command.ExecuteReader(System.Data.CommandBehavior.CloseConnection);
            }
            catch (MySqlException ex)
            {
                throw new Exception($"Ошибка выполнения запроса: {ex.Message}");
            }
        }

        public object ExecuteScalar(string query, params MySqlParameter[] parameters)
        {
            try
            {
                connection.Open();
                using (MySqlCommand command = new MySqlCommand(query, connection))
                {
                    if (parameters != null)
                        command.Parameters.AddRange(parameters);
                    return command.ExecuteScalar();
                }
            }
            catch (MySqlException ex)
            {
                throw new Exception($"Ошибка выполнения запроса: {ex.Message}");
            }
            finally
            {
                if (connection.State == System.Data.ConnectionState.Open)
                    connection.Close();
            }
        }

        public void Dispose()
        {
            if (connection != null && connection.State == System.Data.ConnectionState.Open)
                connection.Close();
            connection?.Dispose();
        }
    }
}