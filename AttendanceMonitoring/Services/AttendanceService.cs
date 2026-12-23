using System;
using System.Linq;
using System.Text;
using System.Collections.Generic;
using AttendanceMonitoring.Repositories;
using AttendanceMonitoring.Logging;
using AttendanceMonitoring.Models;

namespace AttendanceMonitoring.Services
{
    public class AttendanceService : IAttendanceService
    {
        private readonly IMemberRepository _memberRepository;
        private readonly IAttendanceRepository _attendanceRepository;
        private readonly IManagerRepository _managerRepository;
        private readonly ISmsService _smsService;
        private readonly ILogger _logger;

        public AttendanceService(
            IMemberRepository memberRepository,
            IAttendanceRepository attendanceRepository,
            IManagerRepository managerRepository,
            ISmsService smsService,
            ILogger logger)
        {
            _memberRepository = memberRepository;
            _attendanceRepository = attendanceRepository;
            _managerRepository = managerRepository;
            _smsService = smsService;
            _logger = logger;
        }

        public void RunMonitoringProcess()
        {
            // 1. Load Members
            var members = _memberRepository.GetAllMembers().ToList();
            if (members.Count == 0)
            {
                throw new InvalidOperationException("Members table is empty. Cannot perform monitoring.");
            }

            // 2. Load Today's Attendance
            var todayAttendedIds = _attendanceRepository.GetTodayAttendedEmpIDs().ToHashSet();

            // 3. Find Missing Employees
            _logger.LogInfo("Checking Missing Employees...");
            var absentMembers = members.Where(m => !todayAttendedIds.Contains(m.EmpID)).ToList();
            
            _logger.LogInfo("Missing Employees Found.");

            if (absentMembers.Count == 0)
            {
                _logger.LogInfo("All employees signed in today. No SMS alerts generated.");
                return;
            }

            // 4. Group Employees by Manager
            var groupedAbsentees = absentMembers.GroupBy(m => m.ManagerSQN);

            foreach (var group in groupedAbsentees)
            {
                int managerSqn = group.Key;
                var absentees = group.ToList();

                // Retrieve Manager Details
                var manager = _managerRepository.GetManagerBySQN(managerSqn);
                if (manager == null)
                {
                    _logger.LogError($"Manager not found for SQN: {managerSqn}. Skipping notifications for this group.");
                    continue;
                }

                // Generate SMS message
                var sb = new StringBuilder();
                sb.AppendLine("Attendance Alert");
                sb.AppendLine();
                sb.AppendLine("The following employees have not signed in today:");
                sb.AppendLine();
                foreach (var employee in absentees)
                {
                    sb.AppendLine($"- {employee.FullName}");
                }

                // Send SMS (mocks display and logs to SQL)
                _smsService.SendAbsenteeSms(manager, sb.ToString().TrimEnd());
            }
        }
    }
}
