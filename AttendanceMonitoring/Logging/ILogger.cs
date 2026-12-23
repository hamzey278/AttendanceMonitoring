using System;

namespace AttendanceMonitoring.Logging
{
    public interface ILogger
    {
        void LogInfo(string message);
        void LogError(string message, Exception? ex = null);
    }
}
