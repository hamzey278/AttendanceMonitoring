using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using AttendanceMonitoring.Data;
using AttendanceMonitoring.Models;
using AttendanceMonitoring.Logging;

namespace AttendanceMonitoring.Repositories
{
    public class MemberRepository : IMemberRepository
    {
        private readonly IDatabaseHelper _dbHelper;
        private readonly ILogger _logger;

        public MemberRepository(IDatabaseHelper dbHelper, ILogger logger)
        {
            _dbHelper = dbHelper;
            _logger = logger;
        }

        public IEnumerable<Member> GetAllMembers()
        {
            var members = new List<Member>();
            try
            {
                using var conn = _dbHelper.GetConnection();
                conn.Open();
                
                string query = "SELECT EmpID, FullName, HireDate, DeptID, Phone, ManagerSQN FROM Members;";
                using var cmd = new SqlCommand(query, conn);
                using var reader = cmd.ExecuteReader();
                
                while (reader.Read())
                {
                    members.Add(new Member
                    {
                        EmpID = reader.GetValue(0).ToString() ?? string.Empty,
                        FullName = reader.GetString(1),
                        HireDate = reader.GetDateTime(2),
                        DeptID = reader.GetValue(3).ToString() ?? string.Empty,
                        Phone = reader.GetString(4),
                        ManagerSQN = reader.GetInt32(5)
                    });
                }
                
                _logger.LogInfo("Members Loaded.");
            }
            catch (Exception ex)
            {
                _logger.LogError("Error loading members from database.", ex);
                throw;
            }
            
            return members;
        }
    }
}
