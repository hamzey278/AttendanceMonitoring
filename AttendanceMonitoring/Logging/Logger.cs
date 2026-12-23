using System;
using System.IO;

namespace AttendanceMonitoring.Logging
{
    public class AppLogger : ILogger
    {
        private readonly string _logFilePath;
        private readonly object _lock = new();

        public AppLogger(string logFilePath)
        {
            _logFilePath = logFilePath;
            EnsureLogDirectoryExists();
        }

        private void EnsureLogDirectoryExists()
        {
            try
            {
                var directory = Path.GetDirectoryName(_logFilePath);
                if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
                {
                    Directory.CreateDirectory(directory);
                }
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"[CRITICAL] Failed to create log directory: {ex.Message}");
            }
        }

        public void LogInfo(string message)
        {
            WriteLog("INFO", message);
        }

        public void LogError(string message, Exception? ex = null)
        {
            var fullMessage = ex != null ? $"{message} | Exception: {ex.Message}\n{ex.StackTrace}" : message;
            WriteLog("ERROR", fullMessage);
        }

        private void WriteLog(string level, string message)
        {
            var logEntry = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] [{level}] {message}";
            
            // Console output (clean, matching example output)
            if (level == "ERROR")
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.Error.WriteLine($"Error: {message}");
                Console.ResetColor();
            }
            else
            {
                Console.WriteLine(message);
            }

            // File output
            try
            {
                lock (_lock)
                {
                    File.AppendAllText(_logFilePath, logEntry + Environment.NewLine);
                }
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"[CRITICAL] Failed to write to log file: {ex.Message}");
            }
        }
    }
}
