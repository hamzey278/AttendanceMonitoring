using AttendanceMonitoring.Models;

namespace AttendanceMonitoring.Services
{
    public interface ISmsService
    {
        void SendAbsenteeSms(Manager manager, string message);
    }
}
