using System;

namespace AttendanceMonitoring.Models
{
    public class Attendance
    {
        public int AttendanceID { get; set; }
        public string EmpID { get; set; } = string.Empty;
        public int SQN { get; set; }
        public DateTime CreatedDate { get; set; }
    }
}
