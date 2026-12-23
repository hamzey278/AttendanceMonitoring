using System.Collections.Generic;
using AttendanceMonitoring.Models;

namespace AttendanceMonitoring.Repositories
{
    public interface IManagerRepository
    {
        IEnumerable<Manager> GetAllManagers();
        Manager? GetManagerBySQN(int sqn);
    }
}
