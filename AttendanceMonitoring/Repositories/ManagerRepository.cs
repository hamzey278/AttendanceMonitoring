using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using AttendanceMonitoring.Data;
using AttendanceMonitoring.Models;
using AttendanceMonitoring.Logging;

namespace AttendanceMonitoring.Repositories
{
    public class ManagerRepository : IManagerRepository
    {
        private readonly IDatabaseHelper _dbHelper;
        private readonly ILogger _logger;

        public ManagerRepository(IDatabaseHelper dbHelper, ILogger logger)
        {
            _dbHelper = dbHelper;
            _logger = logger;
        }

        public IEnumerable<Manager> GetAllManagers()
        {
            var managers = new List<Manager>();
            try
            {
                using var conn = _dbHelper.GetConnection();
                conn.Open();
                
                string query = "SELECT SQN, ManagerName, Phone, CreatedDate FROM Managers;";
                using var cmd = new SqlCommand(query, conn);
                using var reader = cmd.ExecuteReader();
                
                while (reader.Read())
                {
                    managers.Add(new Manager
                    {
                        SQN = reader.GetInt32(0),
                        ManagerName = reader.GetString(1),
                        Phone = reader.GetString(2),
                        CreatedDate = reader.GetDateTime(3)
                    });
                }
            }
            catch (Exception ex)
            {
                _logger.LogError("Error loading managers from database.", ex);
                throw;
            }
            return managers;
        }

        public Manager? GetManagerBySQN(int sqn)
        {
            try
            {
                using var conn = _dbHelper.GetConnection();
                conn.Open();
                
                string query = "SELECT SQN, ManagerName, Phone, CreatedDate FROM Managers WHERE SQN = @SQN;";
                using var cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@SQN", sqn);
                
                using var reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    return new Manager
                    {
                        SQN = reader.GetInt32(0),
                        ManagerName = reader.GetString(1),
                        Phone = reader.GetString(2),
                        CreatedDate = reader.GetDateTime(3)
                    };
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error loading manager with SQN {sqn} from database.", ex);
                throw;
            }
            return null;
        }
    }
}
