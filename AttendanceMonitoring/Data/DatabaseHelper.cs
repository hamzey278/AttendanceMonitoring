using System;
using Microsoft.Data.SqlClient;
using AttendanceMonitoring.Logging;

namespace AttendanceMonitoring.Data
{
    public class DatabaseHelper : IDatabaseHelper
    {
        private readonly string _connectionString;
        private readonly ILogger _logger;

        public DatabaseHelper(string connectionString, ILogger logger)
        {
            _connectionString = connectionString;
            _logger = logger;
        }

        public SqlConnection GetConnection()
        {
            return new SqlConnection(_connectionString);
        }

        public void TestConnection()
        {
            try
            {
                using var conn = GetConnection();
                conn.Open();
                _logger.LogInfo("SQL Server Connected.");
            }
            catch (Exception ex)
            {
                _logger.LogError("SQL Server connection failure.", ex);
                throw;
            }
        }
    }
}
