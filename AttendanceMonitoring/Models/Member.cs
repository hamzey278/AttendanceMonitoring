using System;

namespace AttendanceMonitoring.Models
{
    public class Member
    {
        public string EmpID { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public DateTime HireDate { get; set; }
        public string DeptID { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public int ManagerSQN { get; set; }
    }
}
