using System;
using System.Collections.Generic;
using System.Linq;
using Moq;
using Xunit;
using AttendanceMonitoring.Models;
using AttendanceMonitoring.Repositories;
using AttendanceMonitoring.Services;
using AttendanceMonitoring.Logging;
using AttendanceMonitoring.Data;
using Microsoft.Data.SqlClient;

namespace AttendanceMonitoring.Tests
{
    public class AttendanceMonitoringTests
    {
        private readonly Mock<IMemberRepository> _mockMemberRepo;
        private readonly Mock<IAttendanceRepository> _mockAttendanceRepo;
        private readonly Mock<IManagerRepository> _mockManagerRepo;
        private readonly Mock<ISMSRepository> _mockSmsRepo;
        private readonly Mock<ISmsService> _mockSmsService;
        private readonly Mock<ILogger> _mockLogger;

        public AttendanceMonitoringTests()
        {
            _mockMemberRepo = new Mock<IMemberRepository>();
            _mockAttendanceRepo = new Mock<IAttendanceRepository>();
            _mockManagerRepo = new Mock<IManagerRepository>();
            _mockSmsRepo = new Mock<ISMSRepository>();
            _mockSmsService = new Mock<ISmsService>();
            _mockLogger = new Mock<ILogger>();
        }

        [Fact]
        public void Test_EveryoneAttended_NoSmsSent()
        {
            // Arrange
            var members = new List<Member>
            {
                new Member { EmpID = "E01", FullName = "Amin Yusuf", ManagerSQN = 1 },
                new Member { EmpID = "E02", FullName = "Khalid Ali", ManagerSQN = 2 }
            };
            _mockMemberRepo.Setup(r => r.GetAllMembers()).Returns(members);
            _mockAttendanceRepo.Setup(r => r.GetTodayAttendedEmpIDs()).Returns(new List<string> { "E01", "E02" });

            var service = new AttendanceService(
                _mockMemberRepo.Object,
                _mockAttendanceRepo.Object,
                _mockManagerRepo.Object,
                _mockSmsService.Object,
                _mockLogger.Object);

            // Act
            service.RunMonitoringProcess();

            // Assert
            _mockSmsService.Verify(s => s.SendAbsenteeSms(It.IsAny<Manager>(), It.IsAny<string>()), Times.Never);
            _mockLogger.Verify(l => l.LogInfo("Checking Missing Employees..."), Times.Once);
        }

        [Fact]
        public void Test_OneEmployeeAbsent_SendsOneSms()
        {
            // Arrange
            var members = new List<Member>
            {
                new Member { EmpID = "E01", FullName = "Amin Yusuf", ManagerSQN = 1 },
                new Member { EmpID = "E02", FullName = "Khalid Ali", ManagerSQN = 1 }
            };
            var manager = new Manager { SQN = 1, ManagerName = "Ahmed Hassan", Phone = "+252611111111" };

            _mockMemberRepo.Setup(r => r.GetAllMembers()).Returns(members);
            _mockAttendanceRepo.Setup(r => r.GetTodayAttendedEmpIDs()).Returns(new List<string> { "E02" }); // E01 absent
            _mockManagerRepo.Setup(r => r.GetManagerBySQN(1)).Returns(manager);

            var service = new AttendanceService(
                _mockMemberRepo.Object,
                _mockAttendanceRepo.Object,
                _mockManagerRepo.Object,
                _mockSmsService.Object,
                _mockLogger.Object);

            // Act
            service.RunMonitoringProcess();

            // Assert
            _mockSmsService.Verify(s => s.SendAbsenteeSms(
                It.Is<Manager>(m => m.SQN == 1),
                It.Is<string>(msg => msg.Contains("Amin Yusuf") && !msg.Contains("Khalid Ali"))),
                Times.Once);
        }

        [Fact]
        public void Test_MultipleEmployeesAbsent_SendsSmsGroupedByManager()
        {
            // Arrange
            var members = new List<Member>
            {
                new Member { EmpID = "E01", FullName = "Amin Yusuf", ManagerSQN = 1 },
                new Member { EmpID = "E02", FullName = "Khalid Ali", ManagerSQN = 2 },
                new Member { EmpID = "E03", FullName = "Zakariye Noor", ManagerSQN = 1 }
            };
            var manager1 = new Manager { SQN = 1, ManagerName = "Ahmed Hassan", Phone = "+252611111111" };
            var manager2 = new Manager { SQN = 2, ManagerName = "Yusuf Ahmed", Phone = "+252622222222" };

            _mockMemberRepo.Setup(r => r.GetAllMembers()).Returns(members);
            _mockAttendanceRepo.Setup(r => r.GetTodayAttendedEmpIDs()).Returns(new List<string>()); // Everyone absent
            _mockManagerRepo.Setup(r => r.GetManagerBySQN(1)).Returns(manager1);
            _mockManagerRepo.Setup(r => r.GetManagerBySQN(2)).Returns(manager2);

            var service = new AttendanceService(
                _mockMemberRepo.Object,
                _mockAttendanceRepo.Object,
                _mockManagerRepo.Object,
                _mockSmsService.Object,
                _mockLogger.Object);

            // Act
            service.RunMonitoringProcess();

            // Assert
            _mockSmsService.Verify(s => s.SendAbsenteeSms(
                It.Is<Manager>(m => m.SQN == 1),
                It.Is<string>(msg => msg.Contains("Amin Yusuf") && msg.Contains("Zakariye Noor"))),
                Times.Once);

            _mockSmsService.Verify(s => s.SendAbsenteeSms(
                It.Is<Manager>(m => m.SQN == 2),
                It.Is<string>(msg => msg.Contains("Khalid Ali"))),
                Times.Once);
        }

        [Fact]
        public void Test_EmptyMembersTable_ThrowsException()
        {
            // Arrange
            _mockMemberRepo.Setup(r => r.GetAllMembers()).Returns(new List<Member>());

            var service = new AttendanceService(
                _mockMemberRepo.Object,
                _mockAttendanceRepo.Object,
                _mockManagerRepo.Object,
                _mockSmsService.Object,
                _mockLogger.Object);

            // Act & Assert
            Assert.Throws<InvalidOperationException>(() => service.RunMonitoringProcess());
        }

        [Fact]
        public void Test_NoAttendanceRecords_AllReportedAbsent()
        {
            // Arrange
            var members = new List<Member>
            {
                new Member { EmpID = "E01", FullName = "Amin Yusuf", ManagerSQN = 1 }
            };
            var manager = new Manager { SQN = 1, ManagerName = "Ahmed Hassan", Phone = "+252611111111" };

            _mockMemberRepo.Setup(r => r.GetAllMembers()).Returns(members);
            _mockAttendanceRepo.Setup(r => r.GetTodayAttendedEmpIDs()).Returns(new List<string>()); // Empty attendance
            _mockManagerRepo.Setup(r => r.GetManagerBySQN(1)).Returns(manager);

            var service = new AttendanceService(
                _mockMemberRepo.Object,
                _mockAttendanceRepo.Object,
                _mockManagerRepo.Object,
                _mockSmsService.Object,
                _mockLogger.Object);

            // Act
            service.RunMonitoringProcess();

            // Assert
            _mockSmsService.Verify(s => s.SendAbsenteeSms(
                It.Is<Manager>(m => m.SQN == 1),
                It.Is<string>(msg => msg.Contains("Amin Yusuf"))),
                Times.Once);
        }

        [Fact]
        public void Test_DatabaseHelper_TestConnection_ThrowsOnFailure()
        {
            // Arrange
            var invalidDbHelper = new DatabaseHelper("Server=invalid_server;Database=NonExistentDB;User Id=invalid;Password=invalid;Connection Timeout=1;", _mockLogger.Object);

            // Act & Assert
            Assert.Throws<SqlException>(() => invalidDbHelper.TestConnection());
            _mockLogger.Verify(l => l.LogError(It.Is<string>(s => s.Contains("SQL Server connection failure.")), It.IsAny<SqlException>()), Times.Once);
        }
    }
}
