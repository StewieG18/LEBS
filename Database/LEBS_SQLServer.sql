/* ============================================================
   LEBS - Laboratory Equipment Borrowing System
   Microsoft SQL Server database creation script
   Target : SQL Server 2012 or newer (local instance)
   Usage  : Open in SQL Server Management Studio (SSMS) and Execute,
            or let the application run this script automatically on
            first launch.
   ============================================================ */

SET NOCOUNT ON;
GO

IF DB_ID(N'LEBS') IS NULL
BEGIN
    CREATE DATABASE [LEBS];
END
GO

USE [LEBS];
GO

/* ------------------------------------------------------------
   1. USERS
   ------------------------------------------------------------ */
IF OBJECT_ID(N'dbo.Users', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Users
    (
        UserID          INT             IDENTITY(1,1) NOT NULL,
        Username        NVARCHAR(100)   NOT NULL,
        PasswordHash    NVARCHAR(500)   NOT NULL,
        FullName        NVARCHAR(200)   NOT NULL,
        Email           NVARCHAR(255)   NULL,
        Contact         NVARCHAR(50)    NULL,
        Role            NVARCHAR(20)    NOT NULL
            CONSTRAINT DF_Users_Role DEFAULT (N'Admin'),
        IsActive        BIT             NOT NULL
            CONSTRAINT DF_Users_IsActive DEFAULT (1),
        CreatedAt       DATETIME2(0)    NOT NULL
            CONSTRAINT DF_Users_CreatedAt DEFAULT (SYSDATETIME()),

        CONSTRAINT PK_Users PRIMARY KEY CLUSTERED (UserID),
        CONSTRAINT UQ_Users_Username UNIQUE (Username),
        CONSTRAINT CK_Users_Role CHECK (Role IN (N'Admin', N'Staff'))
    );
END
GO

/* ------------------------------------------------------------
   2. STUDENTS
   ------------------------------------------------------------ */
IF OBJECT_ID(N'dbo.Students', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Students
    (
        StudentID       INT             IDENTITY(1,1) NOT NULL,
        StudentNumber   NVARCHAR(50)    NOT NULL,
        FirstName       NVARCHAR(100)   NOT NULL,
        MiddleName      NVARCHAR(100)   NULL,
        LastName        NVARCHAR(100)   NOT NULL,
        Course          NVARCHAR(150)   NULL,
        YearLevel       NVARCHAR(50)    NULL,
        Section         NVARCHAR(50)    NULL,
        Contact         NVARCHAR(50)    NULL,
        Email           NVARCHAR(255)   NULL,
        Address         NVARCHAR(255)   NULL,
        Status          NVARCHAR(20)    NOT NULL
            CONSTRAINT DF_Students_Status DEFAULT (N'Active'),
        DateAdded       DATETIME2(0)    NOT NULL
            CONSTRAINT DF_Students_DateAdded DEFAULT (SYSDATETIME()),

        CONSTRAINT PK_Students PRIMARY KEY CLUSTERED (StudentID),
        CONSTRAINT UQ_Students_StudentNumber UNIQUE (StudentNumber),
        CONSTRAINT CK_Students_Status CHECK (Status IN (N'Active', N'Inactive'))
    );
END
GO

/* ------------------------------------------------------------
   3. STAFF
   ------------------------------------------------------------ */
IF OBJECT_ID(N'dbo.Staff', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Staff
    (
        StaffID         INT             IDENTITY(1,1) NOT NULL,
        StaffNumber     NVARCHAR(50)    NOT NULL,
        FirstName       NVARCHAR(100)   NOT NULL,
        MiddleName      NVARCHAR(100)   NULL,
        LastName        NVARCHAR(100)   NOT NULL,
        Position        NVARCHAR(100)   NULL,
        Department      NVARCHAR(100)   NULL,
        Contact         NVARCHAR(50)    NULL,
        Email           NVARCHAR(255)   NULL,
        Status          NVARCHAR(20)    NOT NULL
            CONSTRAINT DF_Staff_Status DEFAULT (N'Active'),
        DateAdded       DATETIME2(0)    NOT NULL
            CONSTRAINT DF_Staff_DateAdded DEFAULT (SYSDATETIME()),

        CONSTRAINT PK_Staff PRIMARY KEY CLUSTERED (StaffID),
        CONSTRAINT UQ_Staff_StaffNumber UNIQUE (StaffNumber),
        CONSTRAINT CK_Staff_Status CHECK (Status IN (N'Active', N'Inactive'))
    );
END
GO

/* ------------------------------------------------------------
   4. EQUIPMENT
   ------------------------------------------------------------ */
IF OBJECT_ID(N'dbo.Equipment', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Equipment
    (
        EquipmentID         INT             IDENTITY(1,1) NOT NULL,
        EquipmentCode       NVARCHAR(50)    NOT NULL,
        EquipmentName       NVARCHAR(200)   NOT NULL,
        Category            NVARCHAR(100)   NULL,
        Description         NVARCHAR(500)   NULL,
        Quantity            INT             NOT NULL
            CONSTRAINT DF_Equipment_Quantity DEFAULT (0),
        AvailableQuantity   INT             NOT NULL
            CONSTRAINT DF_Equipment_AvailableQuantity DEFAULT (0),
        EquipmentCondition  NVARCHAR(30)    NOT NULL
            CONSTRAINT DF_Equipment_Condition DEFAULT (N'Good'),
        Location            NVARCHAR(150)   NULL,
        DateAdded           DATETIME2(0)    NOT NULL
            CONSTRAINT DF_Equipment_DateAdded DEFAULT (SYSDATETIME()),

        CONSTRAINT PK_Equipment PRIMARY KEY CLUSTERED (EquipmentID),
        CONSTRAINT UQ_Equipment_EquipmentCode UNIQUE (EquipmentCode),
        CONSTRAINT CK_Equipment_Quantity CHECK (Quantity >= 0),
        CONSTRAINT CK_Equipment_AvailableQuantity CHECK (AvailableQuantity >= 0),
        CONSTRAINT CK_Equipment_AvailableNotAboveTotal CHECK (AvailableQuantity <= Quantity),
        CONSTRAINT CK_Equipment_Condition CHECK
            (EquipmentCondition IN (N'Good', N'Damaged', N'Under Maintenance'))
    );
END
GO

/* ------------------------------------------------------------
   5. BORROW RECORDS
   ------------------------------------------------------------ */
IF OBJECT_ID(N'dbo.BorrowRecords', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.BorrowRecords
    (
        BorrowID            INT             IDENTITY(1,1) NOT NULL,
        StudentID           INT             NOT NULL,
        EquipmentID         INT             NOT NULL,
        Quantity            INT             NOT NULL,
        BorrowDate          DATE            NOT NULL,
        ExpectedReturnDate  DATE            NOT NULL,
        Purpose             NVARCHAR(255)   NULL,
        Status              NVARCHAR(30)    NOT NULL
            CONSTRAINT DF_BorrowRecords_Status DEFAULT (N'Borrowed'),
        ProcessedBy         INT             NULL,
        Remarks             NVARCHAR(500)   NULL,
        CreatedAt           DATETIME2(0)    NOT NULL
            CONSTRAINT DF_BorrowRecords_CreatedAt DEFAULT (SYSDATETIME()),

        CONSTRAINT PK_BorrowRecords PRIMARY KEY CLUSTERED (BorrowID),
        CONSTRAINT CK_BorrowRecords_Quantity CHECK (Quantity > 0),
        CONSTRAINT CK_BorrowRecords_Status CHECK
            (Status IN
            (
                N'Pending',
                N'Approved',
                N'Borrowed',
                N'Partially Returned',
                N'Returned',
                N'Overdue',
                N'Rejected'
            )),
        CONSTRAINT FK_BorrowRecords_Students FOREIGN KEY (StudentID)
            REFERENCES dbo.Students (StudentID),
        CONSTRAINT FK_BorrowRecords_Equipment FOREIGN KEY (EquipmentID)
            REFERENCES dbo.Equipment (EquipmentID),
        CONSTRAINT FK_BorrowRecords_Staff FOREIGN KEY (ProcessedBy)
            REFERENCES dbo.Staff (StaffID)
    );
END
GO

/* ------------------------------------------------------------
   6. RETURN RECORDS
   ------------------------------------------------------------ */
IF OBJECT_ID(N'dbo.ReturnRecords', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.ReturnRecords
    (
        ReturnID            INT             IDENTITY(1,1) NOT NULL,
        BorrowID            INT             NOT NULL,
        QuantityReturned    INT             NOT NULL,
        ReturnDate          DATE            NOT NULL,
        ConditionOnReturn   NVARCHAR(20)    NOT NULL
            CONSTRAINT DF_ReturnRecords_Condition DEFAULT (N'Good'),
        Remarks             NVARCHAR(500)   NULL,
        ProcessedBy         INT             NULL,

        CONSTRAINT PK_ReturnRecords PRIMARY KEY CLUSTERED (ReturnID),
        CONSTRAINT CK_ReturnRecords_Quantity CHECK (QuantityReturned > 0),
        CONSTRAINT CK_ReturnRecords_Condition CHECK
            (ConditionOnReturn IN (N'Good', N'Damaged')),
        CONSTRAINT FK_ReturnRecords_BorrowRecords FOREIGN KEY (BorrowID)
            REFERENCES dbo.BorrowRecords (BorrowID),
        CONSTRAINT FK_ReturnRecords_Staff FOREIGN KEY (ProcessedBy)
            REFERENCES dbo.Staff (StaffID)
    );
END
GO

/* ------------------------------------------------------------
   7. SYSTEM SETTINGS
   ------------------------------------------------------------ */
IF OBJECT_ID(N'dbo.SystemSettings', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.SystemSettings
    (
        SettingID       INT             IDENTITY(1,1) NOT NULL,
        SettingName     NVARCHAR(100)   NOT NULL,
        SettingValue    NVARCHAR(500)   NULL,

        CONSTRAINT PK_SystemSettings PRIMARY KEY CLUSTERED (SettingID),
        CONSTRAINT UQ_SystemSettings_SettingName UNIQUE (SettingName)
    );
END
GO

/* ------------------------------------------------------------
   INDEXES
   ------------------------------------------------------------ */
IF NOT EXISTS
(
    SELECT 1 FROM sys.indexes
    WHERE name = N'idx_borrow_student'
      AND object_id = OBJECT_ID(N'dbo.BorrowRecords')
)
CREATE INDEX idx_borrow_student ON dbo.BorrowRecords (StudentID);
GO

IF NOT EXISTS
(
    SELECT 1 FROM sys.indexes
    WHERE name = N'idx_borrow_equipment'
      AND object_id = OBJECT_ID(N'dbo.BorrowRecords')
)
CREATE INDEX idx_borrow_equipment ON dbo.BorrowRecords (EquipmentID);
GO

IF NOT EXISTS
(
    SELECT 1 FROM sys.indexes
    WHERE name = N'idx_borrow_status'
      AND object_id = OBJECT_ID(N'dbo.BorrowRecords')
)
CREATE INDEX idx_borrow_status ON dbo.BorrowRecords (Status);
GO

IF NOT EXISTS
(
    SELECT 1 FROM sys.indexes
    WHERE name = N'idx_return_borrow'
      AND object_id = OBJECT_ID(N'dbo.ReturnRecords')
)
CREATE INDEX idx_return_borrow ON dbo.ReturnRecords (BorrowID);
GO

/* ------------------------------------------------------------
   DEFAULT SYSTEM SETTINGS
   ------------------------------------------------------------ */
IF NOT EXISTS (SELECT 1 FROM dbo.SystemSettings WHERE SettingName = N'SystemName')
    INSERT INTO dbo.SystemSettings (SettingName, SettingValue) VALUES (N'SystemName', N'LEBS');
IF NOT EXISTS (SELECT 1 FROM dbo.SystemSettings WHERE SettingName = N'LaboratoryName')
    INSERT INTO dbo.SystemSettings (SettingName, SettingValue) VALUES (N'LaboratoryName', N'');
IF NOT EXISTS (SELECT 1 FROM dbo.SystemSettings WHERE SettingName = N'LaboratoryLocation')
    INSERT INTO dbo.SystemSettings (SettingName, SettingValue) VALUES (N'LaboratoryLocation', N'');
IF NOT EXISTS (SELECT 1 FROM dbo.SystemSettings WHERE SettingName = N'MaxBorrowQuantity')
    INSERT INTO dbo.SystemSettings (SettingName, SettingValue) VALUES (N'MaxBorrowQuantity', N'5');
IF NOT EXISTS (SELECT 1 FROM dbo.SystemSettings WHERE SettingName = N'BorrowPeriodDays')
    INSERT INTO dbo.SystemSettings (SettingName, SettingValue) VALUES (N'BorrowPeriodDays', N'7');
IF NOT EXISTS (SELECT 1 FROM dbo.SystemSettings WHERE SettingName = N'AllowMultipleBorrow')
    INSERT INTO dbo.SystemSettings (SettingName, SettingValue) VALUES (N'AllowMultipleBorrow', N'1');
IF NOT EXISTS (SELECT 1 FROM dbo.SystemSettings WHERE SettingName = N'RequireStaffApproval')
    INSERT INTO dbo.SystemSettings (SettingName, SettingValue) VALUES (N'RequireStaffApproval', N'0');
IF NOT EXISTS (SELECT 1 FROM dbo.SystemSettings WHERE SettingName = N'OverdueNotification')
    INSERT INTO dbo.SystemSettings (SettingName, SettingValue) VALUES (N'OverdueNotification', N'1');
IF NOT EXISTS (SELECT 1 FROM dbo.SystemSettings WHERE SettingName = N'ReturnedNotification')
    INSERT INTO dbo.SystemSettings (SettingName, SettingValue) VALUES (N'ReturnedNotification', N'1');
IF NOT EXISTS (SELECT 1 FROM dbo.SystemSettings WHERE SettingName = N'DamagedNotification')
    INSERT INTO dbo.SystemSettings (SettingName, SettingValue) VALUES (N'DamagedNotification', N'1');
IF NOT EXISTS (SELECT 1 FROM dbo.SystemSettings WHERE SettingName = N'LowStockNotification')
    INSERT INTO dbo.SystemSettings (SettingName, SettingValue) VALUES (N'LowStockNotification', N'1');
GO

/* ------------------------------------------------------------
   EXISTING SQLITE DATA (migrated to SQL Server)
   ------------------------------------------------------------ */
IF NOT EXISTS (SELECT 1 FROM dbo.SystemSettings WHERE SettingName = N'InitialDataSeeded')
BEGIN
    IF NOT EXISTS (SELECT 1 FROM dbo.Students)
    BEGIN
        SET IDENTITY_INSERT dbo.Students ON;
        INSERT INTO dbo.Students
        (StudentID, StudentNumber, FirstName, MiddleName, LastName, Course, YearLevel, Section, Contact, Email, Address, Status, DateAdded)
        VALUES
        (1, N'2026-0001', N'Juan', N'Santos', N'Dela Cruz', N'BS Information Technology', N'1st Year', N'IT-1A', N'09171230001', N'juan.delacruz@example.com', N'Cebu City', N'Active', CONVERT(DATETIME2(0), N'2026-11-27 10:36:06', 120)),
        (2, N'2026-0002', N'Maria', N'Reyes', N'Santos', N'BS Computer Science', N'2nd Year', N'CS-2A', N'09171230002', N'maria.santos@example.com', N'Mandaue City', N'Active', CONVERT(DATETIME2(0), N'2026-11-27 10:36:06', 120)),
        (3, N'2026-0003', N'Pedro', N'Garcia', N'Ramos', N'BS Information Technology', N'3rd Year', N'IT-3B', N'09171230003', N'pedro.ramos@example.com', N'Lapu-Lapu City', N'Active', CONVERT(DATETIME2(0), N'2026-11-27 10:36:06', 120)),
        (4, N'2026-0004', N'Ana', N'Lopez', N'Garcia', N'BS Information Technology', N'1st Year', N'IT-1B', N'09171230004', N'ana.garcia@example.com', N'Talisay City', N'Active', CONVERT(DATETIME2(0), N'2026-11-27 10:36:06', 120)),
        (5, N'2026-0005', N'Mark', N'Villanueva', N'Reyes', N'BS Computer Science', N'4th Year', N'CS-4A', N'09171230005', N'mark.reyes@example.com', N'Cebu City', N'Active', CONVERT(DATETIME2(0), N'2026-11-27 10:36:06', 120)),
        (6, N'2026-0006', N'Sofia', N'Mendoza', N'Cruz', N'BS Information Technology', N'2nd Year', N'IT-2A', N'09171230006', N'sofia.cruz@example.com', N'Consolacion', N'Active', CONVERT(DATETIME2(0), N'2026-11-27 10:36:06', 120)),
        (7, N'2026-0007', N'Carlo', N'Bautista', N'Flores', N'BS Information Systems', N'3rd Year', N'IS-3A', N'09171230007', N'carlo.flores@example.com', N'Cebu City', N'Active', CONVERT(DATETIME2(0), N'2026-11-27 10:36:06', 120)),
        (8, N'2026-0008', N'Angela', N'Aquino', N'Torres', N'BS Computer Science', N'1st Year', N'CS-1A', N'09171230008', N'angela.torres@example.com', N'Minglanilla', N'Active', CONVERT(DATETIME2(0), N'2026-11-27 10:36:06', 120)),
        (9, N'2026-0009', N'Gabriel', N'Castillo', N'Perez', N'BS Information Technology', N'2nd Year', N'IT-2B', N'09171230009', N'gabriel.perez@example.com', N'Lapu-Lapu City', N'Active', CONVERT(DATETIME2(0), N'2026-11-27 10:36:06', 120)),
        (10, N'2026-0010', N'Isabella', N'Navarro', N'Lim', N'BS Information Systems', N'4th Year', N'IS-4A', N'09171230010', N'isabella.lim@example.com', N'Cebu City', N'Active', CONVERT(DATETIME2(0), N'2026-11-27 10:36:06', 120)),
        (11, N'2026-0011', N'Daniel', N'Rivera', N'Tan', N'BS Information Technology', N'1st Year', N'IT-1A', N'09171230011', N'daniel.tan@example.com', N'Mandaue City', N'Active', CONVERT(DATETIME2(0), N'2026-11-27 10:36:06', 120)),
        (12, N'2026-0012', N'Patricia', N'Morales', N'Diaz', N'BS Computer Science', N'3rd Year', N'CS-3A', N'09171230012', N'patricia.diaz@example.com', N'Talisay City', N'Active', CONVERT(DATETIME2(0), N'2026-11-27 10:36:06', 120)),
        (13, N'2026-0013', N'Joshua', N'Gonzales', N'Aquino', N'BS Information Technology', N'2nd Year', N'IT-2A', N'09171230013', N'joshua.aquino@example.com', N'Cebu City', N'Active', CONVERT(DATETIME2(0), N'2026-11-27 10:36:06', 120)),
        (14, N'2026-0014', N'Camille', N'Fernandez', N'Lopez', N'BS Information Systems', N'1st Year', N'IS-1A', N'09171230014', N'camille.lopez@example.com', N'Lapu-Lapu City', N'Active', CONVERT(DATETIME2(0), N'2026-11-27 10:36:06', 120)),
        (15, N'2026-0015', N'Nathan', N'Hernandez', N'Bautista', N'BS Computer Science', N'4th Year', N'CS-4B', N'09171230015', N'nathan.bautista@example.com', N'Mandaue City', N'Active', CONVERT(DATETIME2(0), N'2026-11-27 10:36:06', 120)),
        (16, N'2026-0016', N'Nicole', N'Pascual', N'Mendoza', N'BS Information Technology', N'3rd Year', N'IT-3A', N'09171230016', N'nicole.mendoza@example.com', N'Cebu City', N'Active', CONVERT(DATETIME2(0), N'2026-11-27 10:36:06', 120)),
        (17, N'2026-0017', N'Adrian', N'Manalo', N'Rivera', N'BS Information Systems', N'2nd Year', N'IS-2A', N'09171230017', N'adrian.rivera@example.com', N'Consolacion', N'Active', CONVERT(DATETIME2(0), N'2026-11-27 10:36:06', 120)),
        (18, N'2026-0018', N'Chloe', N'Soriano', N'Navarro', N'BS Computer Science', N'1st Year', N'CS-1B', N'09171230018', N'chloe.navarro@example.com', N'Talisay City', N'Active', CONVERT(DATETIME2(0), N'2026-11-27 10:36:06', 120)),
        (19, N'2026-0019', N'Miguel', N'Dizon', N'Castillo', N'BS Information Technology', N'4th Year', N'IT-4A', N'09171230019', N'miguel.castillo@example.com', N'Cebu City', N'Active', CONVERT(DATETIME2(0), N'2026-11-27 10:36:06', 120)),
        (20, N'2026-0020', N'Samantha', N'Valdez', N'Morales', N'BS Information Systems', N'3rd Year', N'IS-3B', N'09171230020', N'samantha.morales@example.com', N'Minglanilla', N'Active', CONVERT(DATETIME2(0), N'2026-11-27 10:36:06', 120)),
        (21, N'2026-0021', N'Kevin', N'Padilla', N'Fernandez', N'BS Computer Science', N'2nd Year', N'CS-2B', N'09171230021', N'kevin.fernandez@example.com', N'Cebu City', N'Active', CONVERT(DATETIME2(0), N'2026-11-27 10:36:06', 120)),
        (22, N'2026-0022', N'Ashley', N'Delos Reyes', N'Gonzales', N'BS Information Technology', N'1st Year', N'IT-1B', N'09171230022', N'ashley.gonzales@example.com', N'Mandaue City', N'Active', CONVERT(DATETIME2(0), N'2026-11-27 10:36:06', 120)),
        (23, N'2026-0023', N'Rafael', N'Ocampo', N'Hernandez', N'BS Information Systems', N'4th Year', N'IS-4B', N'09171230023', N'rafael.hernandez@example.com', N'Lapu-Lapu City', N'Active', CONVERT(DATETIME2(0), N'2026-11-27 10:36:06', 120)),
        (24, N'2026-0024', N'Beatrice', N'Estrada', N'Manalo', N'BS Computer Science', N'3rd Year', N'CS-3B', N'09171230024', N'beatrice.manalo@example.com', N'Cebu City', N'Active', CONVERT(DATETIME2(0), N'2026-11-27 10:36:06', 120)),
        (25, N'2026-0025', N'Christian', N'Luna', N'Pascual', N'BS Information Technology', N'2nd Year', N'IT-2B', N'09171230025', N'christian.pascual@example.com', N'Talisay City', N'Active', CONVERT(DATETIME2(0), N'2026-11-27 10:36:06', 120)),
        (26, N'2026-0026', N'Francesca', N'Abad', N'Soriano', N'BS Information Systems', N'1st Year', N'IS-1B', N'09171230026', N'francesca.soriano@example.com', N'Consolacion', N'Active', CONVERT(DATETIME2(0), N'2026-11-27 10:36:06', 120)),
        (27, N'2026-0027', N'Vincent', N'Aguilar', N'Dizon', N'BS Computer Science', N'4th Year', N'CS-4A', N'09171230027', N'vincent.dizon@example.com', N'Cebu City', N'Active', CONVERT(DATETIME2(0), N'2026-11-27 10:36:06', 120)),
        (28, N'2026-0028', N'Jasmine', N'Alvarez', N'Valdez', N'BS Information Technology', N'3rd Year', N'IT-3B', N'09171230028', N'jasmine.valdez@example.com', N'Mandaue City', N'Active', CONVERT(DATETIME2(0), N'2026-11-27 10:36:06', 120)),
        (29, N'2026-0029', N'Patrick', N'Bernardo', N'Padilla', N'BS Information Systems', N'2nd Year', N'IS-2B', N'09171230029', N'patrick.padilla@example.com', N'Lapu-Lapu City', N'Active', CONVERT(DATETIME2(0), N'2026-11-27 10:36:06', 120)),
        (30, N'2026-0030', N'Danica', N'Cabrera', N'Ocampo', N'BS Computer Science', N'1st Year', N'CS-1A', N'09171230030', N'danica.ocampo@example.com', N'Cebu City', N'Active', CONVERT(DATETIME2(0), N'2026-11-27 10:36:06', 120)),
        (31, N'2026-0031', N'Francis', N'Domingo', N'Estrada', N'BS Information Technology', N'4th Year', N'IT-4B', N'09171230031', N'francis.estrada@example.com', N'Minglanilla', N'Active', CONVERT(DATETIME2(0), N'2026-11-27 10:36:06', 120)),
        (32, N'2026-0032', N'Kristine', N'Evangelista', N'Luna', N'BS Information Systems', N'3rd Year', N'IS-3A', N'09171230032', N'kristine.luna@example.com', N'Cebu City', N'Active', CONVERT(DATETIME2(0), N'2026-11-27 10:36:06', 120)),
        (33, N'2026-0033', N'Jerome', N'Francisco', N'Abad', N'BS Computer Science', N'2nd Year', N'CS-2A', N'09171230033', N'jerome.abad@example.com', N'Talisay City', N'Active', CONVERT(DATETIME2(0), N'2026-11-27 10:36:06', 120)),
        (34, N'2026-0034', N'Michelle', N'Guevarra', N'Aguilar', N'BS Information Technology', N'1st Year', N'IT-1A', N'09171230034', N'michelle.aguilar@example.com', N'Mandaue City', N'Active', CONVERT(DATETIME2(0), N'2026-11-27 10:36:06', 120)),
        (35, N'2026-0035', N'Alexander', N'Hilario', N'Alvarez', N'BS Information Systems', N'4th Year', N'IS-4A', N'09171230035', N'alexander.alvarez@example.com', N'Cebu City', N'Active', CONVERT(DATETIME2(0), N'2026-11-27 10:36:06', 120)),
        (36, N'2026-0036', N'Trisha', N'Ignacio', N'Bernardo', N'BS Computer Science', N'3rd Year', N'CS-3A', N'09171230036', N'trisha.bernardo@example.com', N'Lapu-Lapu City', N'Active', CONVERT(DATETIME2(0), N'2026-11-27 10:36:06', 120)),
        (37, N'2026-0037', N'Ryan', N'Jacinto', N'Cabrera', N'BS Information Technology', N'2nd Year', N'IT-2A', N'09171230037', N'ryan.cabrera@example.com', N'Consolacion', N'Active', CONVERT(DATETIME2(0), N'2026-11-27 10:36:06', 120)),
        (38, N'2026-0038', N'Ella', N'Katigbak', N'Domingo', N'BS Information Systems', N'1st Year', N'IS-1A', N'09171230038', N'ella.domingo@example.com', N'Cebu City', N'Active', CONVERT(DATETIME2(0), N'2026-11-27 10:36:06', 120)),
        (39, N'2026-0039', N'Sean', N'Lorenzo', N'Evangelista', N'BS Computer Science', N'4th Year', N'CS-4B', N'09171230039', N'sean.evangelista@example.com', N'Minglanilla', N'Active', CONVERT(DATETIME2(0), N'2026-11-27 10:36:06', 120)),
        (40, N'2026-0040', N'Bianca', N'Macaraeg', N'Francisco', N'BS Information Technology', N'3rd Year', N'IT-3A', N'09171230040', N'bianca.francisco@example.com', N'Talisay City', N'Active', CONVERT(DATETIME2(0), N'2026-11-27 10:36:06', 120)),
        (41, N'2026-0041', N'Kyle', N'Natividad', N'Guevarra', N'BS Information Systems', N'2nd Year', N'IS-2A', N'09171230041', N'kyle.guevarra@example.com', N'Cebu City', N'Active', CONVERT(DATETIME2(0), N'2026-11-27 10:36:06', 120)),
        (42, N'2026-0042', N'Mikaela', N'Ong', N'Hilario', N'BS Computer Science', N'1st Year', N'CS-1B', N'09171230042', N'mikaela.hilario@example.com', N'Mandaue City', N'Active', CONVERT(DATETIME2(0), N'2026-11-27 10:36:06', 120)),
        (43, N'2026-0043', N'Enzo', N'Pineda', N'Ignacio', N'BS Information Technology', N'4th Year', N'IT-4A', N'09171230043', N'enzo.ignacio@example.com', N'Lapu-Lapu City', N'Active', CONVERT(DATETIME2(0), N'2026-11-27 10:36:06', 120)),
        (44, N'2026-0044', N'Andrea', N'Quizon', N'Jacinto', N'BS Information Systems', N'3rd Year', N'IS-3B', N'09171230044', N'andrea.jacinto@example.com', N'Cebu City', N'Active', CONVERT(DATETIME2(0), N'2026-11-27 10:36:06', 120)),
        (45, N'2026-0045', N'Luis', N'Rosales', N'Katigbak', N'BS Computer Science', N'2nd Year', N'CS-2B', N'09171230045', N'luis.katigbak@example.com', N'Consolacion', N'Active', CONVERT(DATETIME2(0), N'2026-11-27 10:36:06', 120)),
        (46, N'2026-0046', N'Gabrielle', N'Salazar', N'Lorenzo', N'BS Information Technology', N'1st Year', N'IT-1B', N'09171230046', N'gabrielle.lorenzo@example.com', N'Talisay City', N'Active', CONVERT(DATETIME2(0), N'2026-11-27 10:36:06', 120)),
        (47, N'2026-0047', N'Marco', N'Tejada', N'Macaraeg', N'BS Information Systems', N'4th Year', N'IS-4B', N'09171230047', N'marco.macaraeg@example.com', N'Cebu City', N'Active', CONVERT(DATETIME2(0), N'2026-11-27 10:36:06', 120)),
        (48, N'2026-0048', N'Celine', N'Uy', N'Natividad', N'BS Computer Science', N'3rd Year', N'CS-3B', N'09171230048', N'celine.natividad@example.com', N'Mandaue City', N'Active', CONVERT(DATETIME2(0), N'2026-11-27 10:36:06', 120)),
        (49, N'2026-0049', N'Harold', N'Villafuerte', N'Ong', N'BS Information Technology', N'2nd Year', N'IT-2B', N'09171230049', N'harold.ong@example.com', N'Lapu-Lapu City', N'Active', CONVERT(DATETIME2(0), N'2026-11-27 10:36:06', 120)),
        (50, N'2026-0050', N'Katrina', N'Yap', N'Pineda', N'BS Information Systems', N'1st Year', N'IS-1B', N'09171230050', N'katrina.pineda@example.com', N'Cebu City', N'Active', CONVERT(DATETIME2(0), N'2026-11-27 10:36:06', 120))
        SET IDENTITY_INSERT dbo.Students OFF;
    END

    IF NOT EXISTS (SELECT 1 FROM dbo.Staff)
    BEGIN
        SET IDENTITY_INSERT dbo.Staff ON;
        INSERT INTO dbo.Staff
        (StaffID, StaffNumber, FirstName, MiddleName, LastName, Position, Department, Contact, Email, Status, DateAdded)
        VALUES
        (1, N'STF-001', N'John', N'Reyes', N'Santos', N'Laboratory Assistant', N'Science Department', N'09171234001', N'john.santos@example.com', N'Active', CONVERT(DATETIME2(0), N'2026-11-27 10:43:33', 120)),
        (2, N'STF-002', N'Maria', N'Garcia', N'Dela Cruz', N'Laboratory Technician', N'Chemistry Department', N'09171234002', N'maria.delacruz@example.com', N'Active', CONVERT(DATETIME2(0), N'2026-11-27 10:43:33', 120)),
        (3, N'STF-003', N'Robert', N'Lopez', N'Mendoza', N'Laboratory Instructor', N'Physics Department', N'09171234003', N'robert.mendoza@example.com', N'Active', CONVERT(DATETIME2(0), N'2026-11-27 10:43:33', 120)),
        (4, N'STF-004', N'Angela', N'Santos', N'Reyes', N'Department Head', N'Science Department', N'09171234004', N'angela.reyes@example.com', N'Active', CONVERT(DATETIME2(0), N'2026-11-27 10:43:33', 120)),
        (5, N'STF-005', N'Michael', N'Torres', N'Garcia', N'Laboratory Assistant', N'Biology Department', N'09171234005', N'michael.garcia@example.com', N'Active', CONVERT(DATETIME2(0), N'2026-11-27 10:43:33', 120)),
        (6, N'STF-006', N'Patricia', N'Flores', N'Ramos', N'Laboratory Technician', N'Chemistry Department', N'09171234006', N'patricia.ramos@example.com', N'Active', CONVERT(DATETIME2(0), N'2026-11-27 10:43:33', 120)),
        (7, N'STF-007', N'Daniel', N'Rivera', N'Aquino', N'Laboratory Instructor', N'Physics Department', N'09171234007', N'daniel.aquino@example.com', N'Active', CONVERT(DATETIME2(0), N'2026-11-27 10:43:33', 120)),
        (8, N'STF-008', N'Samantha', N'Lim', N'Torres', N'Laboratory Assistant', N'Biology Department', N'09171234008', N'samantha.torres@example.com', N'Active', CONVERT(DATETIME2(0), N'2026-11-27 10:43:33', 120)),
        (9, N'STF-009', N'Carlos', N'Cruz', N'Bautista', N'Inventory Officer', N'Science Department', N'09171234009', N'carlos.bautista@example.com', N'Active', CONVERT(DATETIME2(0), N'2026-11-27 10:43:33', 120)),
        (10, N'STF-010', N'Nicole', N'Diaz', N'Fernandez', N'Laboratory Technician', N'Chemistry Department', N'09171234010', N'nicole.fernandez@example.com', N'Active', CONVERT(DATETIME2(0), N'2026-11-27 10:43:33', 120)),
        (11, N'STF-011', N'Joshua', N'Perez', N'Castillo', N'Laboratory Assistant', N'Physics Department', N'09171234011', N'joshua.castillo@example.com', N'Active', CONVERT(DATETIME2(0), N'2026-11-27 10:43:33', 120)),
        (12, N'STF-012', N'Camille', N'Morales', N'Navarro', N'Laboratory Instructor', N'Biology Department', N'09171234012', N'camille.navarro@example.com', N'Active', CONVERT(DATETIME2(0), N'2026-11-27 10:43:33', 120)),
        (13, N'STF-013', N'Nathan', N'Tan', N'Rivera', N'Department Head', N'Chemistry Department', N'09171234013', N'nathan.rivera@example.com', N'Active', CONVERT(DATETIME2(0), N'2026-11-27 10:43:33', 120)),
        (14, N'STF-014', N'Isabella', N'Gonzales', N'Pascual', N'Laboratory Assistant', N'Science Department', N'09171234014', N'isabella.pascual@example.com', N'Active', CONVERT(DATETIME2(0), N'2026-11-27 10:43:33', 120)),
        (15, N'STF-015', N'Adrian', N'Hernandez', N'Morales', N'Laboratory Technician', N'Physics Department', N'09171234015', N'adrian.morales@example.com', N'Active', CONVERT(DATETIME2(0), N'2026-11-27 10:43:33', 120)),
        (16, N'STF-016', N'Chloe', N'Dizon', N'Villanueva', N'Laboratory Assistant', N'Biology Department', N'09171234016', N'chloe.villanueva@example.com', N'Active', CONVERT(DATETIME2(0), N'2026-11-27 10:43:33', 120)),
        (17, N'STF-017', N'Miguel', N'Manalo', N'Lopez', N'Inventory Officer', N'Science Department', N'09171234017', N'miguel.lopez@example.com', N'Active', CONVERT(DATETIME2(0), N'2026-11-27 10:43:33', 120)),
        (18, N'STF-018', N'Andrea', N'Aquino', N'Gonzales', N'Laboratory Instructor', N'Chemistry Department', N'09171234018', N'andrea.gonzales@example.com', N'Active', CONVERT(DATETIME2(0), N'2026-11-27 10:43:33', 120)),
        (19, N'STF-019', N'Kevin', N'Bautista', N'Hernandez', N'Laboratory Technician', N'Physics Department', N'09171234019', N'kevin.hernandez@example.com', N'Active', CONVERT(DATETIME2(0), N'2026-11-27 10:43:33', 120)),
        (20, N'STF-020', N'Bianca', N'Fernandez', N'Mendoza', N'Laboratory Assistant', N'Biology Department', N'09171234020', N'bianca.mendoza@example.com', N'Active', CONVERT(DATETIME2(0), N'2026-11-27 10:43:33', 120)),
        (21, N'STF-021', N'Patrick', N'Valdez', N'Dizon', N'Department Head', N'Science Department', N'09171234021', N'patrick.dizon@example.com', N'Active', CONVERT(DATETIME2(0), N'2026-11-27 10:43:33', 120)),
        (22, N'STF-022', N'Jasmine', N'Padilla', N'Flores', N'Laboratory Assistant', N'Chemistry Department', N'09171234022', N'jasmine.flores@example.com', N'Active', CONVERT(DATETIME2(0), N'2026-11-27 10:43:33', 120)),
        (23, N'STF-023', N'Vincent', N'Ocampo', N'Padilla', N'Laboratory Technician', N'Physics Department', N'09171234023', N'vincent.padilla@example.com', N'Active', CONVERT(DATETIME2(0), N'2026-11-27 10:43:33', 120)),
        (24, N'STF-024', N'Ella', N'Estrada', N'Ocampo', N'Laboratory Instructor', N'Biology Department', N'09171234024', N'ella.ocampo@example.com', N'Active', CONVERT(DATETIME2(0), N'2026-11-27 10:43:33', 120)),
        (25, N'STF-025', N'Ryan', N'Luna', N'Estrada', N'Inventory Officer', N'Science Department', N'09171234025', N'ryan.estrada@example.com', N'Active', CONVERT(DATETIME2(0), N'2026-11-27 10:43:33', 120)),
        (26, N'STF-026', N'Kristine', N'Abad', N'Luna', N'Laboratory Assistant', N'Chemistry Department', N'09171234026', N'kristine.luna@example.com', N'Active', CONVERT(DATETIME2(0), N'2026-11-27 10:43:33', 120)),
        (27, N'STF-027', N'Jerome', N'Aguilar', N'Abad', N'Laboratory Technician', N'Physics Department', N'09171234027', N'jerome.abad@example.com', N'Active', CONVERT(DATETIME2(0), N'2026-11-27 10:43:33', 120)),
        (28, N'STF-028', N'Michelle', N'Bernardo', N'Aguilar', N'Laboratory Assistant', N'Biology Department', N'09171234028', N'michelle.aguilar@example.com', N'Active', CONVERT(DATETIME2(0), N'2026-11-27 10:43:33', 120)),
        (29, N'STF-029', N'Alexander', N'Cabrera', N'Bernardo', N'Department Head', N'Science Department', N'09171234029', N'alexander.bernardo@example.com', N'Active', CONVERT(DATETIME2(0), N'2026-11-27 10:43:33', 120)),
        (30, N'STF-030', N'Trisha', N'Domingo', N'Cabrera', N'Laboratory Instructor', N'Chemistry Department', N'09171234030', N'trisha.cabrera@example.com', N'Active', CONVERT(DATETIME2(0), N'2026-11-27 10:43:33', 120)),
        (31, N'STF-031', N'Francis', N'Evangelista', N'Domingo', N'Laboratory Assistant', N'Physics Department', N'09171234031', N'francis.domingo@example.com', N'Active', CONVERT(DATETIME2(0), N'2026-11-27 10:43:33', 120)),
        (32, N'STF-032', N'Danica', N'Francisco', N'Evangelista', N'Laboratory Technician', N'Biology Department', N'09171234032', N'danica.evangelista@example.com', N'Active', CONVERT(DATETIME2(0), N'2026-11-27 10:43:33', 120)),
        (33, N'STF-033', N'Sean', N'Guevarra', N'Francisco', N'Inventory Officer', N'Science Department', N'09171234033', N'sean.francisco@example.com', N'Active', CONVERT(DATETIME2(0), N'2026-11-27 10:43:33', 120)),
        (34, N'STF-034', N'Gabrielle', N'Hilario', N'Guevarra', N'Laboratory Assistant', N'Chemistry Department', N'09171234034', N'gabrielle.guevarra@example.com', N'Active', CONVERT(DATETIME2(0), N'2026-11-27 10:43:33', 120)),
        (35, N'STF-035', N'Marco', N'Ignacio', N'Hilario', N'Laboratory Instructor', N'Physics Department', N'09171234035', N'marco.hilario@example.com', N'Active', CONVERT(DATETIME2(0), N'2026-11-27 10:43:33', 120)),
        (36, N'STF-036', N'Celine', N'Jacinto', N'Ignacio', N'Laboratory Technician', N'Biology Department', N'09171234036', N'celine.ignacio@example.com', N'Active', CONVERT(DATETIME2(0), N'2026-11-27 10:43:33', 120)),
        (37, N'STF-037', N'Harold', N'Katigbak', N'Jacinto', N'Department Head', N'Science Department', N'09171234037', N'harold.jacinto@example.com', N'Active', CONVERT(DATETIME2(0), N'2026-11-27 10:43:33', 120)),
        (38, N'STF-038', N'Katrina', N'Lorenzo', N'Katigbak', N'Laboratory Assistant', N'Chemistry Department', N'09171234038', N'katrina.katigbak@example.com', N'Active', CONVERT(DATETIME2(0), N'2026-11-27 10:43:33', 120)),
        (39, N'STF-039', N'Luis', N'Macaraeg', N'Lorenzo', N'Inventory Officer', N'Physics Department', N'09171234039', N'luis.lorenzo@example.com', N'Active', CONVERT(DATETIME2(0), N'2026-11-27 10:43:33', 120)),
        (40, N'STF-040', N'Mikaela', N'Natividad', N'Macaraeg', N'Laboratory Technician', N'Biology Department', N'09171234040', N'mikaela.macaraeg@example.com', N'Active', CONVERT(DATETIME2(0), N'2026-11-27 10:43:33', 120)),
        (41, N'STF-041', N'Enzo', N'Ong', N'Natividad', N'Laboratory Assistant', N'Science Department', N'09171234041', N'enzo.natividad@example.com', N'Active', CONVERT(DATETIME2(0), N'2026-11-27 10:43:33', 120)),
        (42, N'STF-042', N'Beatrice', N'Pineda', N'Ong', N'Laboratory Instructor', N'Chemistry Department', N'09171234042', N'beatrice.ong@example.com', N'Active', CONVERT(DATETIME2(0), N'2026-11-27 10:43:33', 120)),
        (43, N'STF-043', N'Kyle', N'Quizon', N'Pineda', N'Laboratory Technician', N'Physics Department', N'09171234043', N'kyle.pineda@example.com', N'Active', CONVERT(DATETIME2(0), N'2026-11-27 10:43:33', 120)),
        (44, N'STF-044', N'Francesca', N'Rosales', N'Quizon', N'Laboratory Assistant', N'Biology Department', N'09171234044', N'francesca.quizon@example.com', N'Active', CONVERT(DATETIME2(0), N'2026-11-27 10:43:33', 120)),
        (45, N'STF-045', N'Rafael', N'Salazar', N'Rosales', N'Department Head', N'Science Department', N'09171234045', N'rafael.rosales@example.com', N'Active', CONVERT(DATETIME2(0), N'2026-11-27 10:43:33', 120)),
        (46, N'STF-046', N'Ashley', N'Tejada', N'Salazar', N'Laboratory Instructor', N'Chemistry Department', N'09171234046', N'ashley.salazar@example.com', N'Active', CONVERT(DATETIME2(0), N'2026-11-27 10:43:33', 120)),
        (47, N'STF-047', N'Christian', N'Uy', N'Tejada', N'Inventory Officer', N'Physics Department', N'09171234047', N'christian.tejada@example.com', N'Active', CONVERT(DATETIME2(0), N'2026-11-27 10:43:33', 120)),
        (48, N'STF-048', N'Sofia', N'Villafuerte', N'Uy', N'Laboratory Technician', N'Biology Department', N'09171234048', N'sofia.uy@example.com', N'Active', CONVERT(DATETIME2(0), N'2026-11-27 10:43:33', 120)),
        (49, N'STF-049', N'Gabriel', N'Yap', N'Villafuerte', N'Laboratory Assistant', N'Science Department', N'09171234049', N'gabriel.villafuerte@example.com', N'Active', CONVERT(DATETIME2(0), N'2026-11-27 10:43:33', 120)),
        (50, N'STF-050', N'Patricia', N'Dela Cruz', N'Yap', N'Laboratory Instructor', N'Chemistry Department', N'09171234050', N'patricia.yap@example.com', N'Active', CONVERT(DATETIME2(0), N'2026-11-27 10:43:33', 120))
        SET IDENTITY_INSERT dbo.Staff OFF;
    END

    IF NOT EXISTS (SELECT 1 FROM dbo.Equipment)
    BEGIN
        SET IDENTITY_INSERT dbo.Equipment ON;
        INSERT INTO dbo.Equipment
        (EquipmentID, EquipmentCode, EquipmentName, Category, Description, Quantity, AvailableQuantity, EquipmentCondition, Location, DateAdded)
        VALUES
        (1, N'EQ-001', N'Beaker 100ml', N'Glassware', N'100ml glass beaker', 30, 30, N'Good', N'Cabinet A1', CONVERT(DATETIME2(0), N'2026-11-27 10:49:45', 120)),
        (2, N'EQ-002', N'Beaker 250ml', N'Glassware', N'250ml glass beaker', 25, 25, N'Good', N'Cabinet A1', CONVERT(DATETIME2(0), N'2026-11-27 10:49:45', 120)),
        (3, N'EQ-003', N'Beaker 500ml', N'Glassware', N'500ml glass beaker', 20, 20, N'Good', N'Cabinet A1', CONVERT(DATETIME2(0), N'2026-11-27 10:49:45', 120)),
        (4, N'EQ-004', N'Beaker 1000ml', N'Glassware', N'1000ml glass beaker', 15, 15, N'Good', N'Cabinet A1', CONVERT(DATETIME2(0), N'2026-11-27 10:49:45', 120)),
        (5, N'EQ-005', N'Test Tube', N'Glassware', N'Standard glass test tube', 100, 100, N'Good', N'Cabinet A2', CONVERT(DATETIME2(0), N'2026-11-27 10:49:45', 120)),
        (6, N'EQ-006', N'Test Tube Rack', N'Laboratory Apparatus', N'Plastic test tube holder', 20, 20, N'Good', N'Cabinet A2', CONVERT(DATETIME2(0), N'2026-11-27 10:49:45', 120)),
        (7, N'EQ-007', N'Graduated Cylinder 50ml', N'Measuring Equipment', N'50ml measuring cylinder', 15, 15, N'Good', N'Cabinet B1', CONVERT(DATETIME2(0), N'2026-11-27 10:49:45', 120)),
        (8, N'EQ-008', N'Graduated Cylinder 100ml', N'Measuring Equipment', N'100ml measuring cylinder', 15, 15, N'Good', N'Cabinet B1', CONVERT(DATETIME2(0), N'2026-11-27 10:49:45', 120)),
        (9, N'EQ-009', N'Graduated Cylinder 250ml', N'Measuring Equipment', N'250ml measuring cylinder', 10, 10, N'Good', N'Cabinet B1', CONVERT(DATETIME2(0), N'2026-11-27 10:49:45', 120)),
        (10, N'EQ-010', N'Graduated Cylinder 500ml', N'Measuring Equipment', N'500ml measuring cylinder', 10, 10, N'Good', N'Cabinet B1', CONVERT(DATETIME2(0), N'2026-11-27 10:49:45', 120)),
        (11, N'EQ-011', N'Volumetric Flask 100ml', N'Glassware', N'100ml volumetric flask', 12, 12, N'Good', N'Cabinet B2', CONVERT(DATETIME2(0), N'2026-11-27 10:49:45', 120)),
        (12, N'EQ-012', N'Volumetric Flask 250ml', N'Glassware', N'250ml volumetric flask', 10, 10, N'Good', N'Cabinet B2', CONVERT(DATETIME2(0), N'2026-11-27 10:49:45', 120)),
        (13, N'EQ-013', N'Erlenmeyer Flask 250ml', N'Glassware', N'250ml conical flask', 20, 20, N'Good', N'Cabinet B2', CONVERT(DATETIME2(0), N'2026-11-27 10:49:45', 120)),
        (14, N'EQ-014', N'Erlenmeyer Flask 500ml', N'Glassware', N'500ml conical flask', 15, 15, N'Good', N'Cabinet B2', CONVERT(DATETIME2(0), N'2026-11-27 10:49:45', 120)),
        (15, N'EQ-015', N'Funnel', N'Laboratory Apparatus', N'Glass laboratory funnel', 25, 25, N'Good', N'Cabinet C1', CONVERT(DATETIME2(0), N'2026-11-27 10:49:45', 120)),
        (16, N'EQ-016', N'Filter Paper', N'Laboratory Apparatus', N'Qualitative filter paper', 100, 100, N'Good', N'Cabinet C1', CONVERT(DATETIME2(0), N'2026-11-27 10:49:45', 120)),
        (17, N'EQ-017', N'Glass Stirring Rod', N'Laboratory Apparatus', N'Glass mixing rod', 40, 40, N'Good', N'Cabinet C1', CONVERT(DATETIME2(0), N'2026-11-27 10:49:45', 120)),
        (18, N'EQ-018', N'Watch Glass', N'Glassware', N'Circular glass watch glass', 30, 30, N'Good', N'Cabinet C1', CONVERT(DATETIME2(0), N'2026-11-27 10:49:45', 120)),
        (19, N'EQ-019', N'Petri Dish', N'Glassware', N'Glass petri dish', 25, 25, N'Good', N'Cabinet C2', CONVERT(DATETIME2(0), N'2026-11-27 10:49:45', 120)),
        (20, N'EQ-020', N'Pipette 10ml', N'Measuring Equipment', N'10ml measuring pipette', 20, 20, N'Good', N'Cabinet C2', CONVERT(DATETIME2(0), N'2026-11-27 10:49:45', 120)),
        (21, N'EQ-021', N'Microscope', N'Laboratory Apparatus', N'Compound laboratory microscope', 10, 10, N'Good', N'Laboratory Table 1', CONVERT(DATETIME2(0), N'2026-11-27 10:49:45', 120)),
        (22, N'EQ-022', N'Microscope Slides', N'Laboratory Apparatus', N'Glass microscope slides', 100, 100, N'Good', N'Cabinet D1', CONVERT(DATETIME2(0), N'2026-11-27 10:49:45', 120)),
        (23, N'EQ-023', N'Cover Slips', N'Laboratory Apparatus', N'Microscope cover glass', 100, 100, N'Good', N'Cabinet D1', CONVERT(DATETIME2(0), N'2026-11-27 10:49:45', 120)),
        (24, N'EQ-024', N'Digital Balance', N'Measuring Equipment', N'Electronic weighing balance', 8, 8, N'Good', N'Laboratory Table 2', CONVERT(DATETIME2(0), N'2026-11-27 10:49:45', 120)),
        (25, N'EQ-025', N'Triple Beam Balance', N'Measuring Equipment', N'Mechanical weighing balance', 5, 5, N'Good', N'Laboratory Table 2', CONVERT(DATETIME2(0), N'2026-11-27 10:49:45', 120)),
        (26, N'EQ-026', N'Thermometer', N'Measuring Equipment', N'Laboratory thermometer', 20, 20, N'Good', N'Cabinet D2', CONVERT(DATETIME2(0), N'2026-11-27 10:49:45', 120)),
        (27, N'EQ-027', N'Stopwatch', N'Measuring Equipment', N'Digital laboratory stopwatch', 12, 12, N'Good', N'Cabinet D2', CONVERT(DATETIME2(0), N'2026-11-27 10:49:45', 120)),
        (28, N'EQ-028', N'pH Meter', N'Measuring Equipment', N'Digital pH testing device', 5, 5, N'Good', N'Laboratory Table 3', CONVERT(DATETIME2(0), N'2026-11-27 10:49:45', 120)),
        (29, N'EQ-029', N'Bunsen Burner', N'Laboratory Apparatus', N'Gas burner for heating', 15, 15, N'Good', N'Cabinet E1', CONVERT(DATETIME2(0), N'2026-11-27 10:49:45', 120)),
        (30, N'EQ-030', N'Tripod Stand', N'Laboratory Apparatus', N'Metal tripod stand', 15, 15, N'Good', N'Cabinet E1', CONVERT(DATETIME2(0), N'2026-11-27 10:49:45', 120)),
        (31, N'EQ-031', N'Wire Gauze', N'Laboratory Apparatus', N'Metal wire gauze with ceramic center', 20, 20, N'Good', N'Cabinet E1', CONVERT(DATETIME2(0), N'2026-11-27 10:49:45', 120)),
        (32, N'EQ-032', N'Crucible Tongs', N'Laboratory Apparatus', N'Metal laboratory tongs', 15, 15, N'Good', N'Cabinet E2', CONVERT(DATETIME2(0), N'2026-11-27 10:49:45', 120)),
        (33, N'EQ-033', N'Laboratory Spatula', N'Laboratory Apparatus', N'Stainless steel spatula', 30, 30, N'Good', N'Cabinet E2', CONVERT(DATETIME2(0), N'2026-11-27 10:49:45', 120)),
        (34, N'EQ-034', N'Forceps', N'Laboratory Apparatus', N'Stainless steel laboratory forceps', 20, 20, N'Good', N'Cabinet E2', CONVERT(DATETIME2(0), N'2026-11-27 10:49:45', 120)),
        (35, N'EQ-035', N'Safety Goggles', N'Safety Equipment', N'Protective laboratory eyewear', 40, 40, N'Good', N'Safety Cabinet', CONVERT(DATETIME2(0), N'2026-11-27 10:49:45', 120)),
        (36, N'EQ-036', N'Lab Coat', N'Safety Equipment', N'Protective laboratory coat', 25, 25, N'Good', N'Safety Cabinet', CONVERT(DATETIME2(0), N'2026-11-27 10:49:45', 120)),
        (37, N'EQ-037', N'Nitrile Gloves', N'Safety Equipment', N'Disposable protective gloves', 100, 100, N'Good', N'Safety Cabinet', CONVERT(DATETIME2(0), N'2026-11-27 10:49:45', 120)),
        (38, N'EQ-038', N'Face Mask', N'Safety Equipment', N'Disposable protective mask', 100, 100, N'Good', N'Safety Cabinet', CONVERT(DATETIME2(0), N'2026-11-27 10:49:45', 120)),
        (39, N'EQ-039', N'Fire Extinguisher', N'Safety Equipment', N'Laboratory fire extinguisher', 5, 5, N'Good', N'Safety Area', CONVERT(DATETIME2(0), N'2026-11-27 10:49:45', 120)),
        (40, N'EQ-040', N'First Aid Kit', N'Safety Equipment', N'Emergency medical supply kit', 4, 4, N'Good', N'Safety Area', CONVERT(DATETIME2(0), N'2026-11-27 10:49:45', 120)),
        (41, N'EQ-041', N'Hot Plate', N'Electrical Equipment', N'Electric laboratory heating plate', 8, 8, N'Good', N'Laboratory Table 4', CONVERT(DATETIME2(0), N'2026-11-27 10:49:45', 120)),
        (42, N'EQ-042', N'Magnetic Stirrer', N'Electrical Equipment', N'Electric magnetic mixing device', 6, 6, N'Good', N'Laboratory Table 4', CONVERT(DATETIME2(0), N'2026-11-27 10:49:45', 120)),
        (43, N'EQ-043', N'Centrifuge', N'Electrical Equipment', N'Laboratory sample centrifuge', 4, 4, N'Good', N'Laboratory Table 5', CONVERT(DATETIME2(0), N'2026-11-27 10:49:45', 120)),
        (44, N'EQ-044', N'Water Bath', N'Electrical Equipment', N'Digital laboratory water bath', 5, 5, N'Good', N'Laboratory Table 5', CONVERT(DATETIME2(0), N'2026-11-27 10:49:45', 120)),
        (45, N'EQ-045', N'Micropipette', N'Measuring Equipment', N'Adjustable laboratory micropipette', 10, 10, N'Good', N'Cabinet F1', CONVERT(DATETIME2(0), N'2026-11-27 10:49:45', 120)),
        (46, N'EQ-046', N'Pipette Bulb', N'Laboratory Apparatus', N'Rubber pipette filler', 15, 15, N'Good', N'Cabinet F1', CONVERT(DATETIME2(0), N'2026-11-27 10:49:45', 120)),
        (47, N'EQ-047', N'Wash Bottle', N'Laboratory Apparatus', N'Plastic laboratory wash bottle', 20, 20, N'Good', N'Cabinet F1', CONVERT(DATETIME2(0), N'2026-11-27 10:49:45', 120)),
        (48, N'EQ-048', N'Mortar and Pestle', N'Laboratory Apparatus', N'Porcelain grinding equipment', 8, 8, N'Good', N'Cabinet F2', CONVERT(DATETIME2(0), N'2026-11-27 10:49:45', 120)),
        (49, N'EQ-049', N'Desiccator', N'Laboratory Apparatus', N'Glass laboratory desiccator', 5, 5, N'Good', N'Cabinet F2', CONVERT(DATETIME2(0), N'2026-11-27 10:49:45', 120)),
        (50, N'EQ-050', N'Retort Stand', N'Laboratory Apparatus', N'Metal support stand with base', 10, 10, N'Good', N'Cabinet F2', CONVERT(DATETIME2(0), N'2026-11-27 10:49:45', 120))
        SET IDENTITY_INSERT dbo.Equipment OFF;
    END

    INSERT INTO dbo.SystemSettings (SettingName, SettingValue)
    VALUES (N'InitialDataSeeded', N'1');
END
GO

