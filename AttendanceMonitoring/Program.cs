using System;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using AttendanceMonitoring.Data;
using AttendanceMonitoring.Logging;
using AttendanceMonitoring.Repositories;
using AttendanceMonitoring.Services;

namespace AttendanceMonitoring
{
    class Program
    {
        static void Main(string[] args)
        {
            ILogger? logger = null;
            try
            {
                // Set up configuration
                var builder = new ConfigurationBuilder()
                    .SetBasePath(AppContext.BaseDirectory)
                    .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                    // Real connection details go here. This file is git-ignored.
                    .AddJsonFile("appsettings.Development.json", optional: true, reloadOnChange: true);

                var configuration = builder.Build();

                string? connectionString = configuration.GetConnectionString("DefaultConnection");
                string? logFilePath = configuration["Logging:LogFilePath"];

                if (string.IsNullOrEmpty(connectionString))
                {
                    throw new InvalidOperationException("Database connection string is not configured in appsettings.json.");
                }

                if (string.IsNullOrEmpty(logFilePath))
                {
                    logFilePath = "logs/attendance_monitoring.log";
                }

                // Initialize Logger
                logger = new AppLogger(logFilePath);
                logger.LogInfo("Application Started");

                // Set up Dependency Injection
                var serviceProvider = new ServiceCollection()
                    .AddSingleton<IConfiguration>(configuration)
                    .AddSingleton<ILogger>(logger)
                    .AddSingleton<IDatabaseHelper>(sp => new DatabaseHelper(connectionString, logger))
                    .AddSingleton<IMemberRepository, MemberRepository>()
                    .AddSingleton<IAttendanceRepository, AttendanceRepository>()
                    .AddSingleton<IManagerRepository, ManagerRepository>()
                    .AddSingleton<ISMSRepository, SMSRepository>()
                    .AddSingleton<ISmsService, SmsService>()
                    .AddSingleton<IAttendanceService, AttendanceService>()
                    .BuildServiceProvider();

                // Run Application Workflow
                Console.WriteLine("======================================");
                Console.WriteLine("Attendance Monitoring System");
                Console.WriteLine("======================================");
                Console.WriteLine();

                // Connect to SQL Server
                var dbHelper = serviceProvider.GetRequiredService<IDatabaseHelper>();
                dbHelper.TestConnection();
                Console.WriteLine();

                // Run the attendance service check
                var attendanceService = serviceProvider.GetRequiredService<IAttendanceService>();
                attendanceService.RunMonitoringProcess();

                logger.LogInfo("Process Completed Successfully.");
                logger.LogInfo("Application Finished");
            }
            catch (Exception ex)
            {
                if (logger != null)
                {
                    logger.LogError("An error occurred during application execution.", ex);
                    logger.LogInfo("Application Finished");
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.Error.WriteLine($"[CRITICAL] Initialization Error: {ex.Message}");
                    Console.ResetColor();
                }
            }
        }
    }
}
