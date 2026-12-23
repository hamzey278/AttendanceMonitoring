using AttendanceMonitoring.Models;

namespace AttendanceMonitoring.Repositories
{
    public interface ISMSRepository
    {
        void SaveSMS(SMS sms);
    }
}
