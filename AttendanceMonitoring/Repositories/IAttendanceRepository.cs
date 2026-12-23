using System.Collections.Generic;

namespace AttendanceMonitoring.Repositories
{
    public interface IAttendanceRepository
    {
        IEnumerable<string> GetTodayAttendedEmpIDs();
    }
}
