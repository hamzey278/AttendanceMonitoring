using System;
using Microsoft.Data.SqlClient;
using AttendanceMonitoring.Data;
using AttendanceMonitoring.Models;
using AttendanceMonitoring.Logging;

namespace AttendanceMonitoring.Repositories
{
    public class SMSRepository : ISMSRepository
    {
        private readonly IDatabaseHelper _dbHelper;
        private readonly ILogger _logger;

        public SMSRepository(IDatabaseHelper dbHelper, ILogger logger)
        {
            _dbHelper = dbHelper;
            _logger = logger;
        }

        public void SaveSMS(SMS sms)
        {
            try
            {
                using var conn = _dbHelper.GetConnection();
                conn.Open();
                
                string query = @"
                    INSERT INTO SMS
                    (
                        SQN,
                        ManagerPhone,
                        Message,
                        Status
                    )
                    VALUES
                    (
                        @SQN,
                        @ManagerPhone,
                        @Message,
                        'Sent'
                    );";
                
                using var cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@SQN", sms.SQN);
                cmd.Parameters.AddWithValue("@ManagerPhone", sms.ManagerPhone);
                cmd.Parameters.AddWithValue("@Message", sms.Message);
                
                cmd.ExecuteNonQuery();
                _logger.LogInfo("SMS Saved Successfully.");
            }
            catch (Exception ex)
            {
                _logger.LogError("SMS insert failure.", ex);
                throw;
            }
        }
    }
}
