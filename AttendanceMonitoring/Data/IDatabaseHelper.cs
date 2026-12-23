using Microsoft.Data.SqlClient;

namespace AttendanceMonitoring.Data
{
    public interface IDatabaseHelper
    {
        SqlConnection GetConnection();
        void TestConnection();
    }
}
