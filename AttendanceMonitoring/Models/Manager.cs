using System;

namespace AttendanceMonitoring.Models
{
    public class Manager
    {
        public int SQN { get; set; }
        public string ManagerName { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public DateTime CreatedDate { get; set; }
    }
}
