using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using AttendanceMonitoring.Data;
using AttendanceMonitoring.Logging;

namespace AttendanceMonitoring.Repositories
{
    public class AttendanceRepository : IAttendanceRepository
    {
        private readonly IDatabaseHelper _dbHelper;
        private readonly ILogger _logger;

        public AttendanceRepository(IDatabaseHelper dbHelper, ILogger logger)
        {
            _dbHelper = dbHelper;
            _logger = logger;
        }

        public IEnumerable<string> GetTodayAttendedEmpIDs()
        {
            var empIds = new List<string>();
            try
            {
                using var conn = _dbHelper.GetConnection();
                conn.Open();
                
                string query = "SELECT EmpID FROM Attendance WHERE CAST(CreatedDate AS DATE)=CAST(GETDATE() AS DATE);";
                using var cmd = new SqlCommand(query, conn);
                using var reader = cmd.ExecuteReader();
                
                while (reader.Read())
                {
                    empIds.Add(reader.GetValue(0).ToString());
                }
                
                _logger.LogInfo("Attendance Loaded.");
            }
            catch (Exception ex)
            {
                _logger.LogError("Error loading today's attendance from database.", ex);
                throw;
            }
            return empIds;
        }
    }
}
