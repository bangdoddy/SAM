-- Stored Procedures for Outlook Sync Integration
-- Execute these in your database to support the Outlook sync functionality

-- 1. Stored procedure for managing Outlook sync settings
CREATE PROCEDURE [dbo].[sp_OutlookSync_Settings]
    @Action NVARCHAR(10), -- 'SELECT' or 'UPSERT'
    @ClientId NVARCHAR(255) = NULL,
    @ClientSecret NVARCHAR(500) = NULL,
    @TenantId NVARCHAR(255) = NULL,
    @ApiKey NVARCHAR(500) = NULL,
    @IsRealTimeSync BIT = NULL,
    @LastSyncDate DATETIME = NULL,
    @UserId NVARCHAR(50) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    
    IF @Action = 'SELECT'
    BEGIN
        SELECT 
            ClientId,
            ClientSecret,
            TenantId,
            ApiKey,
            IsRealTimeSync,
            LastSyncDate,
            CreatedDate,
            ModifiedDate
        FROM OutlookSyncSettings
        WHERE Id = 1; -- Single row configuration
    END
    ELSE IF @Action = 'UPSERT'
    BEGIN
        IF EXISTS (SELECT 1 FROM OutlookSyncSettings WHERE Id = 1)
        BEGIN
            UPDATE OutlookSyncSettings
            SET 
                ClientId = @ClientId,
                ClientSecret = @ClientSecret,
                TenantId = @TenantId,
                ApiKey = @ApiKey,
                IsRealTimeSync = @IsRealTimeSync,
                LastSyncDate = ISNULL(@LastSyncDate, LastSyncDate),
                ModifiedDate = GETDATE(),
                ModifiedBy = @UserId
            WHERE Id = 1;
        END
        ELSE
        BEGIN
            INSERT INTO OutlookSyncSettings 
            (Id, ClientId, ClientSecret, TenantId, ApiKey, IsRealTimeSync, LastSyncDate, CreatedDate, CreatedBy)
            VALUES 
            (1, @ClientId, @ClientSecret, @TenantId, @ApiKey, @IsRealTimeSync, @LastSyncDate, GETDATE(), @UserId);
        END
        
        SELECT 'Settings saved successfully' AS Result;
    END
END
GO

-- 2. Stored procedure for managing appointment sync status
CREATE PROCEDURE [dbo].[sp_OutlookSync_Status]
    @Action NVARCHAR(10), -- 'SELECT', 'UPDATE', or 'STATS'
    @AppointmentId INT = NULL,
    @UserEmail NVARCHAR(255) = NULL,
    @IsSynced BIT = NULL,
    @OutlookEventId NVARCHAR(255) = NULL,
    @SyncDate DATETIME = NULL,
    @ErrorMessage NVARCHAR(MAX) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    
    IF @Action = 'SELECT'
    BEGIN
        SELECT 
            AppointmentId,
            IsSynced,
            OutlookEventId,
            SyncDate,
            ErrorMessage
        FROM OutlookSyncStatus
        WHERE (@UserEmail IS NULL OR UserEmail = @UserEmail)
        ORDER BY SyncDate DESC;
    END
    ELSE IF @Action = 'SELECT_BY_EVENT_ID'
    BEGIN
        SELECT TOP 1 AppointmentId, UserEmail, IsSynced, SyncDate
        FROM OutlookSyncStatus
        WHERE OutlookEventId = @OutlookEventId
        ORDER BY SyncDate DESC;
    END
    ELSE IF @Action = 'GET_EVENT_ID'
    BEGIN
        SELECT TOP 1 OutlookEventId
        FROM OutlookSyncStatus
        WHERE AppointmentId = @AppointmentId
        ORDER BY SyncDate DESC;
    END
    ELSE IF @Action = 'UPDATE'
    BEGIN
        IF EXISTS (SELECT 1 FROM OutlookSyncStatus WHERE AppointmentId = @AppointmentId)
        BEGIN
            UPDATE OutlookSyncStatus
            SET 
                IsSynced = @IsSynced,
                OutlookEventId = @OutlookEventId,
                SyncDate = @SyncDate,
                ErrorMessage = @ErrorMessage
            WHERE AppointmentId = @AppointmentId;
        END
        ELSE
        BEGIN
            INSERT INTO OutlookSyncStatus 
            (AppointmentId, UserEmail, IsSynced, OutlookEventId, SyncDate, ErrorMessage)
            VALUES 
            (@AppointmentId, @UserEmail, @IsSynced, @OutlookEventId, @SyncDate, @ErrorMessage);
        END
    END
    ELSE IF @Action = 'STATS'
    BEGIN
        SELECT 
            COUNT(*) AS TotalAppointments,
            SUM(CASE WHEN oss.IsSynced = 1 THEN 1 ELSE 0 END) AS SyncedAppointments,
            SUM(CASE WHEN oss.IsSynced = 0 OR oss.AppointmentId IS NULL THEN 1 ELSE 0 END) AS PendingAppointments
        FROM 
        (
            SELECT DISTINCT a.ID as AppointmentId
            FROM Appointment a
            INNER JOIN users u ON a.Userid = u.LoginID
            WHERE (@UserEmail IS NULL OR u.email = @UserEmail)
        ) appointments
        LEFT JOIN OutlookSyncStatus oss ON appointments.AppointmentId = oss.AppointmentId;
    END
END
GO

-- 3. Queue table for decoupled Outlook sync jobs
IF OBJECT_ID('dbo.OutlookSyncQueue', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.OutlookSyncQueue
    (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        AppointmentId INT NOT NULL,
        UserEmail NVARCHAR(255) NOT NULL,
        Direction NVARCHAR(20) NOT NULL, -- to_outlook | from_outlook
        JobAction NVARCHAR(20) NOT NULL, -- upsert | delete
        OutlookEventId NVARCHAR(255) NULL,
        Status NVARCHAR(20) NOT NULL DEFAULT('queued'), -- queued | processing | done | failed
        ErrorMessage NVARCHAR(MAX) NULL,
        CreatedAt DATETIME NOT NULL DEFAULT(GETUTCDATE()),
        UpdatedAt DATETIME NOT NULL DEFAULT(GETUTCDATE())
    );
END
GO

-- 4. Stored procedure to manage Outlook sync queue
IF OBJECT_ID('dbo.sp_OutlookSync_Queue', 'P') IS NOT NULL
    DROP PROCEDURE dbo.sp_OutlookSync_Queue;
GO

-- 5. Delta token storage for per-user Outlook delta queries
IF OBJECT_ID('dbo.OutlookDeltaTokens', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.OutlookDeltaTokens
    (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        UserEmail NVARCHAR(255) NOT NULL UNIQUE,
        DeltaLink NVARCHAR(MAX) NULL,
        UpdatedAt DATETIME NOT NULL DEFAULT(GETUTCDATE())
    );
END
GO

IF OBJECT_ID('dbo.sp_OutlookDeltaTokens', 'P') IS NOT NULL
    DROP PROCEDURE dbo.sp_OutlookDeltaTokens;
GO
CREATE PROCEDURE dbo.sp_OutlookDeltaTokens
    @Action NVARCHAR(20), -- GET, UPSERT
    @UserEmail NVARCHAR(255),
    @DeltaLink NVARCHAR(MAX) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    IF @Action = 'GET'
    BEGIN
        SELECT TOP 1 DeltaLink FROM dbo.OutlookDeltaTokens WHERE UserEmail = @UserEmail;
        RETURN;
    END

    IF @Action = 'UPSERT'
    BEGIN
        IF EXISTS(SELECT 1 FROM dbo.OutlookDeltaTokens WHERE UserEmail = @UserEmail)
        BEGIN
            UPDATE dbo.OutlookDeltaTokens
            SET DeltaLink = @DeltaLink, UpdatedAt = GETUTCDATE()
            WHERE UserEmail = @UserEmail;
        END
        ELSE
        BEGIN
            INSERT INTO dbo.OutlookDeltaTokens(UserEmail, DeltaLink)
            VALUES(@UserEmail, @DeltaLink);
        END
        RETURN;
    END
END
GO
CREATE PROCEDURE dbo.sp_OutlookSync_Queue
    @Action NVARCHAR(50),
    @Id INT = NULL,
    @AppointmentId INT = NULL,
    @UserEmail NVARCHAR(255) = NULL,
    @Direction NVARCHAR(20) = NULL,
    @JobAction NVARCHAR(20) = NULL,
    @OutlookEventId NVARCHAR(255) = NULL,
    @MaxBatch INT = 10,
    @Error NVARCHAR(2000) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    IF @Action = 'INSERT'
    BEGIN
        INSERT INTO dbo.OutlookSyncQueue (AppointmentId, UserEmail, Direction, JobAction, OutlookEventId, Status)
        VALUES (@AppointmentId, @UserEmail, @Direction, @JobAction, @OutlookEventId, 'queued');

        SELECT SCOPE_IDENTITY() AS InsertedId;
        RETURN;
    END

    IF @Action = 'FETCH_NEXT'
    BEGIN
        ;WITH cte AS (
            SELECT TOP(@MaxBatch) *
            FROM dbo.OutlookSyncQueue WITH (ROWLOCK, READPAST)
            WHERE Status = 'queued'
            ORDER BY CreatedAt ASC
        )
        SELECT * FROM cte;
        RETURN;
    END

    IF @Action = 'MARK_PROCESSING'
    BEGIN
        UPDATE dbo.OutlookSyncQueue
        SET Status = 'processing', UpdatedAt = GETUTCDATE()
        WHERE Id = @Id AND Status IN ('queued');
        RETURN;
    END

    IF @Action = 'MARK_DONE'
    BEGIN
        UPDATE dbo.OutlookSyncQueue
        SET Status = 'done', UpdatedAt = GETUTCDATE(), ErrorMessage = NULL
        WHERE Id = @Id;
        RETURN;
    END

    IF @Action = 'MARK_FAILED'
    BEGIN
        UPDATE dbo.OutlookSyncQueue
        SET Status = 'failed', UpdatedAt = GETUTCDATE(), ErrorMessage = @Error
        WHERE Id = @Id;
        RETURN;
    END
END
GO

-- 3. Stored procedure for logging sync activities
CREATE PROCEDURE [dbo].[sp_OutlookSync_Log]
    @Action NVARCHAR(10), -- 'INSERT' or 'SELECT'
    @AppointmentId INT = NULL,
    @UserEmail NVARCHAR(255) = NULL,
    @SyncType NVARCHAR(50) = NULL, -- 'CREATE', 'UPDATE', 'DELETE', 'ERROR'
    @Status NVARCHAR(20) = NULL, -- 'SUCCESS', 'FAILED'
    @Message NVARCHAR(MAX) = NULL,
    @ErrorDetails NVARCHAR(MAX) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    
    IF @Action = 'INSERT'
    BEGIN
        INSERT INTO OutlookSyncLog 
        (AppointmentId, UserEmail, SyncType, Status, Message, ErrorDetails, LogDate)
        VALUES 
        (@AppointmentId, @UserEmail, @SyncType, @Status, @Message, @ErrorDetails, GETDATE());
    END
    ELSE IF @Action = 'SELECT'
    BEGIN
        SELECT TOP 100
            AppointmentId,
            UserEmail,
            SyncType,
            Status,
            Message,
            ErrorDetails,
            LogDate
        FROM OutlookSyncLog
        WHERE (@UserEmail IS NULL OR UserEmail = @UserEmail)
        ORDER BY LogDate DESC;
    END
END
GO

-- Create the required tables if they don't exist

-- Table for storing Outlook sync settings
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='OutlookSyncSettings' AND xtype='U')
BEGIN
    CREATE TABLE [dbo].[OutlookSyncSettings] (
        [Id] INT PRIMARY KEY,
        [ClientId] NVARCHAR(255) NULL,
        [ClientSecret] NVARCHAR(500) NULL,
        [TenantId] NVARCHAR(255) NULL,
        [ApiKey] NVARCHAR(500) NULL,
        [IsRealTimeSync] BIT DEFAULT 0,
        [LastSyncDate] DATETIME NULL,
        [CreatedDate] DATETIME DEFAULT GETDATE(),
        [CreatedBy] NVARCHAR(50) NULL,
        [ModifiedDate] DATETIME NULL,
        [ModifiedBy] NVARCHAR(50) NULL
    );
END
GO

-- Table for storing appointment sync status
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='OutlookSyncStatus' AND xtype='U')
BEGIN
    CREATE TABLE [dbo].[OutlookSyncStatus] (
        [Id] INT IDENTITY(1,1) PRIMARY KEY,
        [AppointmentId] INT NOT NULL,
        [UserEmail] NVARCHAR(255) NOT NULL,
        [IsSynced] BIT DEFAULT 0,
        [OutlookEventId] NVARCHAR(255) NULL,
        [SyncDate] DATETIME NULL,
        [ErrorMessage] NVARCHAR(MAX) NULL,
        UNIQUE(AppointmentId)
    );
END
GO

-- Table for logging sync activities
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='OutlookSyncLog' AND xtype='U')
BEGIN
    CREATE TABLE [dbo].[OutlookSyncLog] (
        [Id] INT IDENTITY(1,1) PRIMARY KEY,
        [AppointmentId] INT NULL,
        [UserEmail] NVARCHAR(255) NULL,
        [SyncType] NVARCHAR(50) NULL, -- 'CREATE', 'UPDATE', 'DELETE', 'ERROR'
        [Status] NVARCHAR(20) NULL, -- 'SUCCESS', 'FAILED'
        [Message] NVARCHAR(MAX) NULL,
        [ErrorDetails] NVARCHAR(MAX) NULL,
        [LogDate] DATETIME DEFAULT GETDATE()
    );
END
GO

PRINT 'Outlook Sync stored procedures and tables created successfully!';
PRINT 'Please execute this script in your database before using the Outlook sync functionality.';
PRINT '';
PRINT 'Next steps:';
PRINT '1. Install Microsoft Graph API NuGet packages';
PRINT '2. Configure Azure AD application for Outlook API access';
PRINT '3. Access the Outlook Sync Settings page to configure API credentials';