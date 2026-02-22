using Npgsql;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace demka1.DataAccess
{
    public class DBHelper
    {
        private const string CONNECTION_STRING = "Host=localhost;Port=5432;Database=ZooShop;Username=postgres;Password=1234567";

        public DataTable ExecuteQuery(string query, Dictionary<string, object>? parameters = null)
        {
            var dataTable = new DataTable();
            using(var connection = new NpgsqlConnection(CONNECTION_STRING))
            using(var command = new NpgsqlCommand(query, connection))
            {
                try
                {
                    if(parameters != null)
                    {
                        foreach(var parameter in parameters)
                        {
                            command.Parameters.AddWithValue(parameter.Key, parameter.Value);
                        }
                    }
                    connection.Open();
                    using(var reader = command.ExecuteReader())
                    {
                        dataTable.Load(reader);
                    }
                    return dataTable;
                }
                catch(Exception ex)
                {
                    MessageBox.Show($"Не удалось выполнить запрос на получение данных: {ex.Message}", 
                        "Ошибка", 
                        MessageBoxButtons.OK, 
                        MessageBoxIcon.Error);
                    return dataTable;
                }
            }
        }

        public int ExecuteNonQuery(string query, Dictionary<string, object>? parameters = null)
        {
            using (var connection = new NpgsqlConnection(CONNECTION_STRING))
            using (var command = new NpgsqlCommand(query, connection))
            {
                try
                {
                    if (parameters != null)
                    {
                        foreach (var parameter in parameters)
                        {
                            command.Parameters.AddWithValue(parameter.Key, parameter.Value);
                        }
                    }
                    connection.Open();
                    var affectedRow = command.ExecuteNonQuery();
                    return affectedRow;
                }
                catch(Exception ex)
                {
                    MessageBox.Show($"Не удалось выполнить запрос на получение данных: {ex.Message}",
                        "Ошибка",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                    throw;
                }
            }
        }
    }
}
