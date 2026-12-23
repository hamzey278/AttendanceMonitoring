# Attendance Monitoring and SMS Notification System

A .NET 8 console application that compares the staff list with today's attendance records and prepares an alert for each manager listing the team members who have not signed in. SMS sending is simulated: each message is shown in the console and saved to a SQL Server table. Each run is also written to a log file.

---

## Technical Stack
* **Language/Platform**: C# (.NET 8)
* **Data Access**: ADO.NET (`SqlConnection`, `SqlCommand`, `SqlDataReader`)
* **Database**: Microsoft SQL Server
* **Test Suite**: xUnit & Moq

---

## Directory Structure
```text
AttendanceMonitoring/
│
├── Models/
│     Member.cs
│     Manager.cs
│     Attendance.cs
│     SMS.cs
│
├── Data/
│     DatabaseHelper.cs
│
├── Repositories/
│     MemberRepository.cs
│     AttendanceRepository.cs
│     ManagerRepository.cs
│     SMSRepository.cs
│
├── Services/
│     AttendanceService.cs
│     SmsService.cs
│
├── Logging/
│     ILogger.cs
│     Logger.cs
│
├── appsettings.json
├── Program.cs
│
AttendanceMonitoring.Tests/
│     AttendanceMonitoringTests.cs
│
schema.sql
README.md
```

---

## Project Summary & Core Architecture

### Key Capabilities
* **What the project does**: It checks daily attendance records against the employee list and automatically sends mock SMS notifications to managers listing team members who have not signed in today.
* **What it entails**:
  * A SQL Server database with `Members`, `Managers`, `Attendance`, and `SMS` tables.
  * A C# console application that reads configuration settings from [appsettings.json](AttendanceMonitoring/appsettings.json).
  * Direct database access implemented using ADO.NET (`SqlConnection`, `SqlCommand`, `SqlDataReader`).
  * Process logging output to a local text log file and SMS history recorded in the database.

### Main Components & Sequence
1. **[Program.cs](AttendanceMonitoring/Program.cs)**: The application entry point. It loads configuration, initializes the dependency injection container, activates the logger and database helper, tests the database connection, and executes the attendance monitoring process.
2. **[DatabaseHelper.cs](AttendanceMonitoring/Data/DatabaseHelper.cs)**: Handles database connectivity and performs initial test connection checks.
3. **[MemberRepository.cs](AttendanceMonitoring/Repositories/MemberRepository.cs)**: Queries and loads all registered employees from the `Members` table.
4. **[AttendanceRepository.cs](AttendanceMonitoring/Repositories/AttendanceRepository.cs)**: Fetches today's attendance records to determine who has signed in today.
5. **[AttendanceService.cs](AttendanceMonitoring/Services/AttendanceService.cs)**: Contains the core business logic. It compares all members against today's attendance records, identifies missing employees, groups them by their manager, constructs an alert message, and invokes the SMS notification process.
6. **[SmsService.cs](AttendanceMonitoring/Services/SmsService.cs)**: Outputs the SMS notification to the console logs and persists the generated message into the `SMS` database table.

---

## Database Setup (Virtual Machine)

Before running the application, initialize the database on your SQL Server virtual machine using the provided script:

1. Connect to your SQL Server instance (e.g., via SSMS or Azure Data Studio).
2. Execute the queries inside [schema.sql](schema.sql). This will:
   * Create the `AttendanceDB` database (if not exists).
   * Create the required schema tables: `Managers`, `Members`, `Attendance`, and `SMS`.
   * Seed test data representing 3 managers and 5 employees, where some have signed in today and others have not.

---

## Configuration

The committed [appsettings.json](AttendanceMonitoring/appsettings.json) holds placeholders only. Never put real connection details in it.

Create `AttendanceMonitoring/appsettings.Development.json` on your own machine. It is git-ignored and overrides the placeholders:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=YOUR_SERVER,1433;Database=AttendanceDB;User Id=attendance_app;Password=YOUR_PASSWORD;TrustServerCertificate=True;"
  }
}
```

`TrustServerCertificate=True` is for local development. Remove it when the server has a trusted certificate.

Use a limited login for the application, not `sa`. After running `schema.sql`, an administrator can create one:

```sql
USE master;
CREATE LOGIN attendance_app WITH PASSWORD = 'CHOOSE_A_STRONG_PASSWORD';
GO
USE AttendanceDB;
CREATE USER attendance_app FOR LOGIN attendance_app;
GRANT SELECT ON dbo.Managers TO attendance_app;
GRANT SELECT ON dbo.Members TO attendance_app;
GRANT SELECT ON dbo.Attendance TO attendance_app;
GRANT INSERT ON dbo.SMS TO attendance_app;
GO
```

---

## Execution

To run the console application, execute:
```bash
dotnet run --project AttendanceMonitoring/AttendanceMonitoring.csproj
```

The application performs the following workflow:
1. Connects to the SQL Server database using the connection string from your configuration.
2. Loads all members and today's attendance records.
3. Identifies employees who have not signed in today.
4. Groups missing employees by their manager.
5. Sends a mock SMS (logged to the `SMS` table) to each manager listing the absent employees.
6. Logs the entire process to a file defined by `Logging:LogFilePath`.

### Run Tests
To run the test suite:
```bash
dotnet test
```

---

## Logging
The application maintains a local text log file containing timestamped execution logs, exceptions, and statuses:
* Path: Configured via `Logging:LogFilePath` in `appsettings.json` (defaults to `AttendanceMonitoring/bin/Debug/net8.0/logs/attendance_monitoring.log` or similar).
* Example log entries:
  ```text
  [2026-07-13 11:23:12] [INFO] Application Started
  [2026-07-13 11:23:13] [INFO] SQL Server Connected.
  [2026-07-13 11:23:13] [INFO] Members Loaded.
  [2026-07-13 11:23:13] [INFO] Attendance Loaded.
  [2026-07-13 11:23:13] [INFO] Checking Missing Employees...
  [2026-07-13 11:23:13] [INFO] Missing Employees Found.
  [2026-07-13 11:23:14] [INFO] SMS Saved Successfully.
  [2026-07-13 11:23:14] [INFO] Process Completed Successfully.
  [2026-07-13 11:23:14] [INFO] Application Finished
  ```
