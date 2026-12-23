-- Attendance Monitoring System DB Schema Initialization
-- Target: SQL Server (AttendanceDB)

IF NOT EXISTS (SELECT * FROM sys.databases WHERE name = 'AttendanceDB')
BEGIN
    CREATE DATABASE AttendanceDB;
END
GO

USE AttendanceDB;
GO

-- 1. Create Managers Table
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Managers]') AND type in (N'U'))
BEGIN
    CREATE TABLE Managers (
        SQN INT IDENTITY(1,1) PRIMARY KEY,
        ManagerName NVARCHAR(100) NOT NULL,
        Phone NVARCHAR(20) NOT NULL,
        CreatedDate DATETIME NOT NULL DEFAULT GETDATE()
    );
END
GO

-- 2. Create Members Table
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Members]') AND type in (N'U'))
BEGIN
    CREATE TABLE Members (
        EmpID NVARCHAR(50) PRIMARY KEY,
        FullName NVARCHAR(100) NOT NULL,
        HireDate DATETIME NOT NULL,
        DeptID NVARCHAR(50) NOT NULL,
        Phone NVARCHAR(20) NOT NULL,
        ManagerSQN INT NOT NULL,
        CONSTRAINT FK_Members_Managers FOREIGN KEY (ManagerSQN) REFERENCES Managers(SQN)
    );
END
GO

-- 3. Create Attendance Table
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Attendance]') AND type in (N'U'))
BEGIN
    CREATE TABLE Attendance (
        AttendanceID INT IDENTITY(1,1) PRIMARY KEY,
        EmpID NVARCHAR(50) NOT NULL,
        SQN INT NOT NULL,
        CreatedDate DATETIME NOT NULL DEFAULT GETDATE(),
        CONSTRAINT FK_Attendance_Members FOREIGN KEY (EmpID) REFERENCES Members(EmpID),
        CONSTRAINT FK_Attendance_Managers FOREIGN KEY (SQN) REFERENCES Managers(SQN)
    );
END
GO

-- 4. Create SMS Table
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[SMS]') AND type in (N'U'))
BEGIN
    CREATE TABLE SMS (
        SMSID INT IDENTITY(1,1) PRIMARY KEY,
        SQN INT NOT NULL,
        ManagerPhone NVARCHAR(20) NOT NULL,
        Message NVARCHAR(MAX) NOT NULL,
        SentDate DATETIME NOT NULL DEFAULT GETDATE(),
        Status NVARCHAR(10) NOT NULL,
        CONSTRAINT FK_SMS_Managers FOREIGN KEY (SQN) REFERENCES Managers(SQN)
    );
END
GO

-- 5. Seed Test Data
SET IDENTITY_INSERT Managers ON;
IF NOT EXISTS (SELECT 1 FROM Managers WHERE SQN = 1)
    INSERT INTO Managers (SQN, ManagerName, Phone, CreatedDate) VALUES (1, N'Ahmed Hassan', N'+252611111111', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Managers WHERE SQN = 2)
    INSERT INTO Managers (SQN, ManagerName, Phone, CreatedDate) VALUES (2, N'Yusuf Ahmed', N'+252622222222', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Managers WHERE SQN = 3)
    INSERT INTO Managers (SQN, ManagerName, Phone, CreatedDate) VALUES (3, N'Mohamed Noor', N'+252633333333', GETDATE());
SET IDENTITY_INSERT Managers OFF;

IF NOT EXISTS (SELECT 1 FROM Members WHERE EmpID = N'E01')
    INSERT INTO Members (EmpID, FullName, HireDate, DeptID, Phone, ManagerSQN) VALUES (N'E01', N'Amin Yusuf', '2022-01-15', N'HR', N'+252615555555', 1);
IF NOT EXISTS (SELECT 1 FROM Members WHERE EmpID = N'E02')
    INSERT INTO Members (EmpID, FullName, HireDate, DeptID, Phone, ManagerSQN) VALUES (N'E02', N'Khalid Ali', '2022-03-20', N'IT', N'+252616666666', 2);
IF NOT EXISTS (SELECT 1 FROM Members WHERE EmpID = N'E03')
    INSERT INTO Members (EmpID, FullName, HireDate, DeptID, Phone, ManagerSQN) VALUES (N'E03', N'Zakariye Noor', '2023-05-10', N'Sales', N'+252617777777', 3);
IF NOT EXISTS (SELECT 1 FROM Members WHERE EmpID = N'E04')
    INSERT INTO Members (EmpID, FullName, HireDate, DeptID, Phone, ManagerSQN) VALUES (N'E04', N'Farhan Osman', '2023-06-01', N'HR', N'+252618888888', 1);
IF NOT EXISTS (SELECT 1 FROM Members WHERE EmpID = N'E05')
    INSERT INTO Members (EmpID, FullName, HireDate, DeptID, Phone, ManagerSQN) VALUES (N'E05', N'Hassan Warsame', '2023-07-15', N'IT', N'+252619999999', 2);

-- Seed attendance records for today
IF NOT EXISTS (SELECT 1 FROM Attendance WHERE EmpID = N'E04' AND CAST(CreatedDate AS DATE) = CAST(GETDATE() AS DATE))
    INSERT INTO Attendance (EmpID, SQN, CreatedDate) VALUES (N'E04', 1, GETDATE());

IF NOT EXISTS (SELECT 1 FROM Attendance WHERE EmpID = N'E05' AND CAST(CreatedDate AS DATE) = CAST(GETDATE() AS DATE))
    INSERT INTO Attendance (EmpID, SQN, CreatedDate) VALUES (N'E05', 2, GETDATE());

-- Seed yesterday's attendance for Amin Yusuf (E01)
IF NOT EXISTS (SELECT 1 FROM Attendance WHERE EmpID = N'E01' AND CAST(CreatedDate AS DATE) = CAST(DATEADD(day, -1, GETDATE()) AS DATE))
    INSERT INTO Attendance (EmpID, SQN, CreatedDate) VALUES (N'E01', 1, DATEADD(day, -1, GETDATE()));
GO
