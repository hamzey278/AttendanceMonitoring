using System;
using AttendanceMonitoring.Models;
using AttendanceMonitoring.Repositories;
using AttendanceMonitoring.Logging;

namespace AttendanceMonitoring.Services
{
    public class SmsService : ISmsService
    {
        private readonly ISMSRepository _smsRepository;
        private readonly ILogger _logger;

        public SmsService(ISMSRepository smsRepository, ILogger logger)
        {
            _smsRepository = smsRepository;
            _logger = logger;
        }

  public void SendAbsenteeSms(Manager manager, string message)
{
    Console.WriteLine($"Manager: {manager.ManagerName}");
    Console.WriteLine($"SMS TO: {manager.Phone}");
    Console.WriteLine();
    Console.WriteLine("Message:");
    Console.WriteLine(message);
    Console.WriteLine();


            // Record in SMS table
           var sms = new SMS
    {
        SQN = manager.SQN,
        ManagerPhone = manager.Phone,
        Message = message,
        Status = "Sent"
    };

    _smsRepository.SaveSMS(sms);
    _logger.LogInfo("SMS Saved Successfully.");

    Console.WriteLine("SMS saved to database.");
    Console.WriteLine("--------------------------------------");
    Console.WriteLine();
        }
    }
}
