USE master;
GO
IF DB_ID(N'SmartCampusPractical11') IS NULL
    CREATE DATABASE SmartCampusPractical11;
GO
USE SmartCampusPractical11;
GO
IF OBJECT_ID(N'dbo.ServiceRequests', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.ServiceRequests (
        RequestId INT IDENTITY(1,1) PRIMARY KEY,
        StudentName NVARCHAR(100) NOT NULL,
        Department NVARCHAR(50) NOT NULL,
        ServiceType NVARCHAR(50) NOT NULL,
        Description NVARCHAR(500) NOT NULL,
        Priority NVARCHAR(20) NOT NULL,
        Status NVARCHAR(30) NOT NULL CONSTRAINT DF_ServiceRequests_Status DEFAULT ('Pending'),
        RequestDate DATETIME NOT NULL CONSTRAINT DF_ServiceRequests_Date DEFAULT (GETDATE())
    );

    INSERT INTO dbo.ServiceRequests
        (StudentName, Department, ServiceType, Description, Priority, Status)
    VALUES
        ('Avinash Kumar', 'CE', 'IT Support', 'Lab PC Wi-Fi authentication issue in Block C', 'High', 'In Progress'),
        ('Riya Shah', 'CE', 'Library', 'Need IEEE digital library remote access reset', 'Medium', 'Pending'),
        ('Ankit Patel', 'IT', 'Maintenance', 'Projector HDMI port not working in Room 304', 'High', 'Resolved'),
        ('Neha Joshi', 'EC', 'Transport', 'Bus pass renewal for Route 4', 'Low', 'Pending');
END;
GO
