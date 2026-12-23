using System;

namespace AttendanceMonitoring.Models
{
    public class SMS
    {
        public int SMSID { get; set; }
        public int SQN { get; set; }
        public string ManagerPhone { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
        public DateTime SentDate { get; set; }
        public string Status { get; set; } = "Sent";
    }
}
